# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ../ContactConsumer.Worker/ContactConsumer.Worker.csproj ContactConsumer.Worker/
COPY ../ContactConsumer.Application/ContactConsumer.Application.csproj ContactConsumer.Application/
COPY ../ContactConsumer.Domain/ContactConsumer.Domain.csproj ContactConsumer.Domain/
COPY ../TechChallange.Shared/TechChallange.Shared.csproj TechChallange.Shared/
COPY ../ContactConsumer.Infrastructure/ContactConsumer.Infrastructure.csproj ContactConsumer.Infrastructure/
RUN dotnet restore "ContactConsumer.Worker/ContactConsumer.Worker.csproj"
COPY ../ContactConsumer.Worker/ ContactConsumer.Worker/
COPY ../ContactConsumer.Application/ ContactConsumer.Application/
COPY ../ContactConsumer.Domain/ ContactConsumer.Domain/
COPY ../TechChallange.Shared/ TechChallange.Shared/
COPY ../ContactConsumer.Infrastructure/ ContactConsumer.Infrastructure/
WORKDIR "/src/ContactConsumer.Worker"
RUN dotnet build "./ContactConsumer.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ContactConsumer.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ContactConsumer.Worker.dll"]