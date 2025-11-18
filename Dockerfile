FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS publish
WORKDIR /API
ARG configuration=Release
COPY --link ./*csproj .
RUN dotnet restore "RegieMaster_API/RegieMaster_API.csproj" \
    && dotnet build "RegieMaster_API/RegieMaster_API.csproj" -c $configuration -o build \
    && dotnet publish "RegieMaster_API/RegieMaster_API.csproj" -c $configuration -o publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /API
COPY --from=publish /API/publish .

EXPOSE 80
ENV ASPNETCORE_HTTP_PORTS=80
ENV DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false
ENTRYPOINT ["dotnet", "MyFavoriteThings.dll"]