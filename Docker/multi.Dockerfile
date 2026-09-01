# Learn about building .NET container images: https://github.com/dotnet/dotnet-docker/blob/main/samples/README.md

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID

ARG BASE_DIR
ARG COMMON_DIR
ARG PROJECT_DIR
ARG PROJECT_NAME
ENV PROJECT_NAME_DLL="${PROJECT_NAME}.dll"

WORKDIR /app

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release
ARG BASE_DIR
ARG COMMON_DIR
ARG PROJECT_DIR
ARG PROJECT_NAME

WORKDIR /src

# Copy source code and restore as distinct layers
COPY --link ["./${BASE_DIR}/${COMMON_DIR}", "./${COMMON_DIR}"]
COPY --link ["./${BASE_DIR}/${PROJECT_DIR}", "./${PROJECT_DIR}"]
RUN dotnet restore "./${PROJECT_DIR}/${PROJECT_NAME}"

# Build app
WORKDIR /src/${PROJECT_DIR}/${PROJECT_NAME}
RUN dotnet build --configuration "${BUILD_CONFIGURATION}" \
                 --output "/app/build"

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish

RUN dotnet publish --configuration "${BUILD_CONFIGURATION}" \
                   --output "/app/publish" \
                   --property:UseAppHost=false \
                   --no-restore

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final

WORKDIR /app
COPY --link --from=publish /app/publish .

# Copies your code file from your action repository to the filesystem path `/` of the container
COPY --link ./Docker/entrypoint.sh /app/entrypoint.sh

# Code file to execute when the docker container starts up (`entrypoint.sh`)
ENTRYPOINT ["sh", "/app/entrypoint.sh"]