FROM node:24-bookworm-slim AS frontend
WORKDIR /source
COPY package.json yarn.lock .yarnrc ./
RUN yarn install --frozen-lockfile --network-timeout 120000
COPY . .
RUN yarn build --env production

FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS backend
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
WORKDIR /source
COPY . .
RUN dotnet test src/NzbDrone.Core.Test/Radarr.Core.Test.csproj \
      -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-x64 \
      --filter 'FullyQualifiedName~RootFolderTests|FullyQualifiedName~AutoTagging|FullyQualifiedName~CleanupUnusedTagsFixture'
RUN dotnet publish src/NzbDrone.Console/Radarr.Console.csproj \
      -c Release -f net10.0 -r linux-musl-x64 --self-contained true -o /publish \
      -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-musl-x64 \
      -p:AssemblyVersion=7.0.3.10918 -p:SentryUploadSymbols=false

# Keep LinuxServer's container entry point, PUID/PGID handling, and OS dependencies.
FROM linuxserver/radarr@sha256:044788f5508b7f67a3e0368cdd142c77c4d4cd5aec2efaba53e1a68b6b6231e7
RUN rm -rf /app/radarr/bin
COPY --from=backend /publish/ /app/radarr/bin/
COPY --from=frontend /source/_output/UI/ /app/radarr/bin/UI/
