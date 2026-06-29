# Stage 1: Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy all source code to ensure dependencies are built
COPY . .

# Navigate to the directory containing the main application
WORKDIR /app/CP.Warehouse.Presentation

# Restore NuGet packages and build the application
RUN dotnet restore
RUN dotnet publish -c Release -o /app/out

# Stage 2: Runtime Stage (Slim Image)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Create a group and user so we are not running our container and application as root and thus user 0 which is a security issue.
RUN addgroup --system --gid 1000 appgroup \
    && adduser --system --uid 1000 --ingroup appgroup --shell /bin/sh appuser

ENV TZ=Asia/Ho_Chi_Minh
ENV ASPNETCORE_ENVIRONMENT=Production

# Copy the built application from the build stage
COPY --from=build /app/out ./
# COPY ./CP.Request.Presentation/private.pem /app/private.pem

# Give the user permissions to the folder
RUN chown -R appuser:appgroup /app

# Tell docker that all future commands should run as the appuser user, must use the user number
USER 1000
# Serve on port 8080, we cannot serve on port 80 with a app user that is not root.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CP.Warehouse.Presentation.dll"]
