# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION=Release
# Copia os csproj de cada projeto
COPY ../ContactRegistration.Application/ContactRegistration.Application.csproj ContactRegistration.Application/
COPY ../ContactRegistration.Infrastructure/ContactRegistration.Infrastructure.csproj ContactRegistration.Infrastructure/
COPY ../TechChallange.Shared/TechChallange.Shared.csproj TechChallange.Shared/
COPY ../ContactRegistration/ContactRegistration.Api.csproj ContactRegistration.Api/
RUN dotnet restore "ContactRegistration.Api/ContactRegistration.Api.csproj"
# Agora copia o restante do código-fonte
COPY ../ContactRegistration.Application/ ContactRegistration.Application/
COPY ../ContactRegistration.Infrastructure/ ContactRegistration.Infrastructure/
COPY ../TechChallange.Shared/ TechChallange.Shared/
COPY ../ContactRegistration/ ContactRegistration.Api/

WORKDIR "/src/ContactRegistration.Api/"
RUN dotnet build "ContactRegistration.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ContactRegistration.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ContactRegistration.Api.dll"]