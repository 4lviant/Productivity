#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
# Copy only the project file first to allow dotnet restore to cache
# Assuming Productivity.csproj is directly in the Productivity folder relative to the build context
COPY ["Productivity/Productivity.csproj", "Productivity/"]
# Restore NuGet packages
RUN dotnet restore "Productivity/Productivity.csproj"
# Copy the rest of the source code
COPY . .
WORKDIR "/src/Productivity"
RUN dotnet build "Productivity.csproj" -c Release -o /app/build

FROM build AS publish
# IMPORTANT: Adjust "Productivity.csproj" and "Productivity.dll" to match your actual project name if different.
RUN dotnet publish "Productivity.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# THIS IS THE CRUCIAL PART:
# Tell the container to run your ASP.NET Core application
ENTRYPOINT ["dotnet", "Productivity.dll"]