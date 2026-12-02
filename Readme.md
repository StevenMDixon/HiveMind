# HiveMind
Under construction.

# Things to do:
eventually pull a random schedule from http://cnas.fandom.com/wiki/January_2,_2000 ?
and play the whole thing... I would have to figure out how to create blocks programmatically...

# Running locally

Run client
```
npm install
npm run dev
```

Run server
```
docker compose up 
or 
docker compose up -d
```

### Updating ef-core db migrations

```
sudo chown -R "$USER":"$(id -gn)"   HiveMind.Server/bin HiveMind.Server/obj
dotnet build HiveMind.Server/HiveMind.Server.csproj
dotnet ef migrations add NameOfUpdate
dotnet ef database update
```

### Truenas Deployment Yaml

```
services:
  hivemind:
    container_name: hivemind
    environment:
      - PUID=568
      - PGID=568
      - TZ=America/New_York
    image: >-
      ghcr.io/stevenmdixon/hivemind@sha256:42b24d0fac554aba311445b5abb9d8fb2b3b5535119be4fde8ea347714c6b394
    ports:
      - '8900:8080'
      - '8901:8081'
    restart: unless-stopped
    user: '568:568'
    volumes:
      - /mnt/General/hivemind2/config:/config
      - /mnt/General/Media/media_us:/media
version: '3.8'
```