FROM mcr.microsoft.com/dotnet/core/sdk:3.0

WORKDIR /app
COPY . .

EXPOSE 5000

CMD ["sh", "-c", "dotnet tool restore && dotnet ef database update && dotnet run --no-launch-profile -- --urls=http://0.0.0.0:5000"]
