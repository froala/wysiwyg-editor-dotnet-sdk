FROM mcr.microsoft.com/dotnet/sdk:10.0

COPY . /app

WORKDIR /app/demo-core

RUN ["dotnet", "restore"]

RUN ["dotnet", "build"]

EXPOSE 5002/tcp

CMD ["dotnet", "run"]
