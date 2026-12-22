using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using FroalaEditor;
using ImageMagick;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace FroalaEditorSDK.Tests
{
    // On ASP.NET Core the SDK resolves upload paths against the current
    // directory, so every test runs in its own temporary folder. The tests
    // share one class, so xUnit runs them one at a time.
    public sealed class SdkTests : IDisposable
    {
        private readonly string previousDirectory;
        private readonly string root;

        public SdkTests()
        {
            previousDirectory = Directory.GetCurrentDirectory();
            root = Path.Combine(Path.GetTempPath(), "froala-sdk-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "wwwroot", "uploads"));
            Directory.SetCurrentDirectory(root);
        }

        public void Dispose()
        {
            Directory.SetCurrentDirectory(previousDirectory);
            Directory.Delete(root, true);
        }

        private static HttpContext Multipart(string fieldName, string fileName, string contentType, byte[] content)
        {
            var context = new DefaultHttpContext();
            context.Request.ContentType = "multipart/form-data; boundary=x";
            var stream = new MemoryStream(content);
            var file = new FormFile(stream, 0, content.Length, fieldName, fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType,
            };
            context.Request.Form = new FormCollection(new Dictionary<string, StringValues>(), new FormFileCollection { file });
            return context;
        }

        private static byte[] Png(uint width, uint height)
        {
            using var image = new MagickImage(MagickColors.Red, width, height);
            image.Format = MagickFormat.Png;
            return image.ToByteArray();
        }

        private static string Link(object response)
        {
            return (string)response.GetType().GetProperty("link").GetValue(response);
        }

        [Fact]
        public void ImageUploadSavesTheFileAndReturnsAServableLink()
        {
            var response = Image.Upload(Multipart("file", "photo.png", "image/png", Png(40, 20)), "wwwroot/uploads/");

            string link = Link(response);
            Assert.StartsWith("uploads/", link);
            Assert.EndsWith(".png", link);
            Assert.True(System.IO.File.Exists(Path.Combine(root, "wwwroot", link)));
        }

        [Fact]
        public void ImageUploadResizesWithMagickNet()
        {
            var options = new ImageOptions { ResizeGeometry = new MagickGeometry(10, 10) };

            string link = Link(Image.Upload(Multipart("file", "photo.png", "image/png", Png(40, 20)), "wwwroot/uploads/", options));

            using var saved = new MagickImage(Path.Combine(root, "wwwroot", link));
            Assert.Equal(10u, saved.Width);
            Assert.Equal(5u, saved.Height);
        }

        [Fact]
        public void ImageUploadRejectsAFileThatFailsValidation()
        {
            var error = Assert.Throws<Exception>(() =>
                Image.Upload(Multipart("file", "notes.txt", "text/plain", new byte[] { 1, 2, 3 }), "wwwroot/uploads/"));

            Assert.Equal("File does not meet the validation.", error.Message);
        }

        [Fact]
        public void UploadWithTheWrongFieldNameIsRejected()
        {
            var error = Assert.Throws<Exception>(() =>
                FroalaEditor.File.Upload(Multipart("other", "notes.txt", "text/plain", new byte[] { 1 }), "wwwroot/uploads/"));

            Assert.StartsWith("Fieldname is not correct", error.Message);
        }

        [Fact]
        public void FileUploadAcceptsAnAllowedType()
        {
            string link = Link(FroalaEditor.File.Upload(Multipart("file", "notes.txt", "text/plain", new byte[] { 65, 66 }), "wwwroot/uploads/"));

            Assert.Equal("AB", System.IO.File.ReadAllText(Path.Combine(root, "wwwroot", link)));
        }

        [Fact]
        public void DeleteRemovesTheUploadedFile()
        {
            string link = Link(Image.Upload(Multipart("file", "photo.png", "image/png", Png(4, 4)), "wwwroot/uploads/"));

            Image.Delete(link);

            Assert.False(System.IO.File.Exists(Path.Combine(root, "wwwroot", link)));
        }

        [Fact]
        public void ListReturnsOnlyImages()
        {
            System.IO.File.WriteAllBytes(Path.Combine(root, "wwwroot", "uploads", "a.png"), Png(2, 2));
            System.IO.File.WriteAllText(Path.Combine(root, "wwwroot", "uploads", "b.txt"), "x");

            var list = Image.List("wwwroot/uploads/");

            var item = Assert.Single(list);
            Assert.Equal("uploads/a.png", item.GetType().GetProperty("url").GetValue(item));
            Assert.Equal("a.png", item.GetType().GetProperty("name").GetValue(item));
        }

        [Fact]
        public void S3HashIsSignedWithAwsSignatureVersion4()
        {
            var config = new S3Config
            {
                Bucket = "bucket",
                Region = "eu-west-1",
                KeyStart = "uploads/",
                Acl = "public-read",
                AccessKey = "AKIDEXAMPLE",
                SecretKey = "secret",
            };

            var hash = (Dictionary<string, object>)S3.GetHash(config);
            var parameters = (Dictionary<string, object>)hash["params"];

            Assert.Equal("s3-eu-west-1", hash["region"]);
            Assert.Equal("AWS4-HMAC-SHA256", parameters["x-amz-algorithm"]);
            Assert.Matches("^AKIDEXAMPLE/[0-9]{8}/eu-west-1/s3/aws4_request$", (string)parameters["x-amz-credential"]);

            // Recompute the signature over the returned policy.
            string date = ((string)parameters["x-amz-credential"]).Split('/')[1];
            byte[] key = Utils.HMAC256(Utils.ToBytes("AWS4secret"), date);
            key = Utils.HMAC256(key, "eu-west-1");
            key = Utils.HMAC256(key, "s3");
            key = Utils.HMAC256(key, "aws4_request");
            Assert.Equal(Utils.HexEncode(Utils.HMAC256(key, (string)parameters["policy"])), parameters["x-amz-signature"]);

            string policy = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String((string)parameters["policy"]));
            Assert.Contains("\"bucket\":\"bucket\"", policy);
            Assert.Contains("\"acl\":\"public-read\"", policy);
        }
    }
}
