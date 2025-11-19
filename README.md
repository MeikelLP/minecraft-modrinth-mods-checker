# Minecraft Modrinth Mods Checker

This repository contains a small C# script (file-based app) to check [Modrinth](https://modrinth.com) whether your already installed mods are compatible with the given Minecraft version.

Useful for people who use [Minecraft Server on Docker (Java Edition)](https://docker-minecraft-server.readthedocs.io) and use Modrinth mods only.

## Usage

1. Clone or download this repo **or** just download the [`check-modrinth.cs`](./check-modrinth.cs).
2. Create a `mods.yml` which should look like this:
   
   ```yml
   VERSION: 1.21.10
   MODRINTH_PROJECTS: |
       c2me-fabric
       cloth-config
       simple-voice-chat
       spark
       cobweb
       collective
       cristel-lib
       fabric-api
       lithium
       modernfix
       noisium
       rightclickharvest
       scalablelux
       sparsestructures
       towns-and-towers
       tectonic
       terralith
       vanilla-refresh
       forge-config-api-port
       jamlib
       architectury-api
       connected-doors
       lithostitched
       distanthorizons:2.3.4-b-1.21.4
       yungs-better-dungeons
       yungs-better-nether-fortresses
       yungs-better-mineshafts
       yungs-better-ocean-monuments
       yungs-better-strongholds
       yungs-better-witch-huts
       yungs-better-jungle-temples
       yungs-better-end-island
       yungs-better-desert-temples
       yungs-bridges
       yungs-extras
       yungs-api
       deote
   ```
   You can copy your environmental variables directly out of your Docker `compose.yml` (mind the indentation).

   `VERSION` is the target version to check against. Versioned mod IDs are supported as you can see in the example above

### 2.1 With .NET SDK 10 locally installed

```sh
dotnet run check-modrinth.cs
```

### 2.2 With docker

```sh
docker run --rm --workdir /app -v mods.yml:/app/mods.yml -v check-modrinth.cs:/app/check-modrinth.cs mcr.microsoft.com/dotnet/sdk:10.0 dotnet run check-modrinth.cs
```

### Inspecting the result

```txt
Some mods are not supported on 1.21.10:
* distanthorizons:2.3.4-b-1.21.4
* modernfix
* noisium
* yungs-api
* yungs-better-desert-temples
* yungs-better-dungeons
* yungs-better-end-island
* yungs-better-jungle-temples
* yungs-better-mineshafts
* yungs-better-nether-fortresses
* yungs-better-ocean-monuments
* yungs-better-strongholds
* yungs-better-witch-huts
* yungs-bridges
* yungs-extras
```