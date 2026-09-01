# Learn about building .NET container images: https://github.com/dotnet/dotnet-docker/blob/main/samples/README.md

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
ARG BUILD_CONFIGURATION=Release
WORKDIR /source

# Copy project file and restore as distinct layers
COPY --link *.csproj .
RUN dotnet restore -a $TARGETARCH

# Copy source code and publish app
COPY --link . .

#RUN echo "BUILD_CONFIGURATION=${BUILD_CONFIGURATION}"
#RUN echo "PROJECT=${PROJECT}"
#RUN pwd
#RUN ls -al

RUN dotnet publish -a $TARGETARCH --no-restore -o /app
#RUN dotnet publish --no-restore --configuration "${BUILD_CONFIGURATION}" --output "/app/publish" --property:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
EXPOSE 8080
EXPOSE 8081

RUN echo "APP_UID=${APP_UID}"
RUN echo "HOME=${HOME}"

# ARG CERT_PATH # /https/aspnetapp.pfx
# ENV ASPNETCORE_URLS="https://+;http://+"
ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_HTTPS_PORTS=8081
ENV ASPNETCORE_Kestrel__Certificates__Default__Password="pwd"
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/ssl.pfx
# ENV ASPNETCORE_Kestrel__Certificates__Default__Path=$CERT_PATH

WORKDIR /app
COPY --link --from=build /app .
USER $APP_UID

#RUN echo "APP_UID=${APP_UID}"
#RUN echo "HOME=${HOME}"
#RUN pwd
#RUN ls -al

#ENTRYPOINT ["./Poc.Ef.Blazor"]
ENTRYPOINT ["/bin/bash"]