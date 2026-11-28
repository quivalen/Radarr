FROM node:24-bookworm-slim@sha256:873f586f3794f52281bd039bf02c048a0be08fde619338f9941bad1eb6b34530 AS frontend
WORKDIR /source
COPY package.json yarn.lock .yarnrc ./
RUN yarn install --frozen-lockfile --network-timeout 120000
COPY tsconfig.json ./
COPY frontend/ frontend/
RUN yarn build --env production

FROM mcr.microsoft.com/dotnet/sdk:10.0.404@sha256:8c6edfb26c85153f236d26efebd9ad349aec403583f343f201ee67838b23658d AS backend
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
WORKDIR /source
RUN apt-get update && apt-get install -y --no-install-recommends libsqlite3-0 \
    && rm -rf /var/lib/apt/lists/*
COPY global.json .editorconfig ./
COPY Logo/ Logo/
COPY src/ src/
RUN dotnet test src/NzbDrone.Core.Test/Radarr.Core.Test.csproj \
      -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-x64 \
      --filter 'FullyQualifiedName~RootFolderTests|FullyQualifiedName~AutoTagging|FullyQualifiedName~CleanupUnusedTagsFixture'
# The console loads the Posix assembly dynamically, outside its project references.
RUN set -e; for project in Mono Console; do \
      dotnet publish "src/NzbDrone.${project}/Radarr.${project}.csproj" \
        -c Release -f net10.0 -r linux-musl-x64 --self-contained true -o /publish \
        -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-musl-x64 \
        -p:AssemblyVersion=7.0.3.10918 -p:SentryUploadSymbols=false; \
    done

# Keep LinuxServer's container entry point, PUID/PGID handling, and OS dependencies.
FROM linuxserver/radarr@sha256:044788f5508b7f67a3e0368cdd142c77c4d4cd5aec2efaba53e1a68b6b6231e7
RUN rm -rf /app/radarr/bin \
    && printf '%s\n' 'UpdateMethod=docker' 'Branch=master' \
       'PackageVersion=7.0.3.10918-tag-root-folder' \
       'PackageAuthor=[quivalen/Radarr](https://github.com/quivalen/Radarr)' \
       > /app/radarr/package_info
COPY --from=backend /publish/ /app/radarr/bin/
RUN chmod 0755 /app/radarr/bin/ffprobe
COPY --from=frontend /source/_output/UI/ /app/radarr/bin/UI/
COPY LICENSE /app/radarr/bin/
