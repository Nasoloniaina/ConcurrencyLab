
# definit l'image de base sur laquelle partir, et mettre un alias pour pouvoir le referencer plus tard. la entre autre, on utilise l'image contenant le SDK de dotnent permetant le build et publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# on dit a docker met toi dans le dossier /src, si ca n'existe pas, il cree
WORKDIR /src




COPY *.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore


# utilise une nouvelle image, ici on est on stage 2, c'est cette image qui sera utilisé par notre image finale, ici on a le runtime de .net , pas le sdk, plus leger
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# pareil, dit a docker, met toi dans le dossier /app
WORKDIR /app

# fait reference au premier reference d'image build, et copie le contenu de build du dossier /app, donc /app vers le dossier /app de l'image finale
COPY --from=build /app .

# document le port 8080, ce qui veut dire que dans les metadata de l'image, et le container executé, on affiche 8080. ca n'ouvre rien comme port
EXPOSE 8080

USER $APP_UID

# dit a docker, quand cree un container et qu'on lance, execute cette commande : comme docker run
ENTRYPOINT ["dotnet", "ConcurrencyLab.dll"]