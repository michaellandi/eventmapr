# EventMapr

[![CI](https://github.com/michaellandi/eventmapr/actions/workflows/ci.yml/badge.svg)](https://github.com/michaellandi/eventmapr/actions/workflows/ci.yml)
[![MIT License](https://img.shields.io/github/license/michaellandi/eventmapr)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)](src/EventMapr/EventMapr.csproj)

## What is EventMapr?
EventMapr is a tool for displaying real-time eventing data on a map.  It consists of a map front-end, powered by MapBox (https://www.mapbox.com/), and a back-end API which can be used to push event-data to the map.

![Animated map of the United States showing line events to sites and marker events at their origins](docs/map-all.gif)

*Overview: line events travel from a geo-point to a site, and marker events pulse at a geo-point.*

## Event Types
EventMapr works by pushing events from a back-end API to a front-end map via SignalR.  EventMapr supports two types of events:
 - Line Events: events originating at a geo-point and going to a site (or data center)
 - Marker Events: events originating at a geo-point

The back-end API is viewable in swagger at `/swagger`.

### Line Event
Line Events can be created by calling the `event` API while passing in a `site`, `event type`, `latitude` and `longitude`.  The API call will draw a line from the geo-point specified to the given site.  The line will be visible for the `LineDuration` interval specified in configuration.

Example CURL:
```
curl -XPOST http://localhost:5000/api/event -H "content-type:application/json" -d '{"siteId":"ny","typeId":"event1","latitude":40.7608,"longitude":-111.8910}'
```

![Animated map drawing a line from a geo-point to a site](docs/map-line.gif)

*Line event: a line is drawn from the posted coordinates to the given site and stays visible for `LineDuration`.*

### Marker Event
Marker Events can be created the same way as Line Events with the difference that the `site` is left empty.  A Marker Event will draw a circular pattern around the `latitude` and `longitude` selected.  The Marker will be visible for the `MarkerDuration` interval specified in the configuration.

Example CURL:
```
curl -XPOST http://localhost:5000/api/event -H "content-type:application/json" -d '{"typeId":"event1","latitude":40.7608,"longitude":-111.8910}'
```

![Animated map showing a circular marker around a geo-point](docs/map-marker.gif)

*Marker event: a circle is drawn at the posted coordinates and stays visible for `MarkerDuration`.*

## API Reference

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/event` | Push a single event to the map |
| `POST` | `/api/event/demo?count=100` | Push a batch of random demo events. `count` controls the number of events (default: 100). Optionally pass `eventClass=0` for line events or `eventClass=1` for marker events. |
| `GET`  | `/api/configuration` | Returns the current server configuration as JSON |

## Running from Source
EventMapr targets `net10.0`. Run it from source with the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (10.0.405, the version pinned in `global.json`):
```
cd src/EventMapr
dotnet run
```

The app listens on port 5000. Swagger is at [http://localhost:5000/swagger](http://localhost:5000/swagger).

## Running from Docker
Build the image from this repository. The Dockerfile uses `mcr.microsoft.com/dotnet/sdk:10.0` to publish and `mcr.microsoft.com/dotnet/aspnet:10.0` to run. The container listens on port 5000.

```
docker build -t eventmapr -f src/EventMapr/Dockerfile src/EventMapr
docker run -d --name eventmapr -p 5000:5000 eventmapr
```

To override configuration, mount a JSON file and set `EVENTMAPR_CONFIG_PATH`. EventMapr loads that file on top of `appsettings.json`.

```
docker run -d --name eventmapr -e EVENTMAPR_CONFIG_PATH=/etc/eventmapr/eventmapr.json -v ~/eventmapr/:/etc/eventmapr -p 5000:5000 eventmapr
```

The image previously published as `michaellandi/eventmapr:latest` is the .NET Core 2.1 build from 2019. This repository does not publish a replacement image; build the one above.

## Configuration
Many configuration options are available and can be overridden.  See the default configuration file [src/EventMapr/appsettings.json](src/EventMapr/appsettings.json).

*NOTE*: You will need to replace the `ApiKey` setting with your API key from Mapbox.
```
{
  "Settings": {
    "Map": {
      "LineDuration": 3000,

      "MarkerDuration": 10000,
      "MarkerHeight": 12,
      "MarkerWidth": 12,

      "Theme": "mapbox://styles/mapbox/dark-v10",
      "DivId": "map",
      "CenterLatitude": 39.8333333,
      "CenterLongitude": -98.585522,
      "Zoom": "3.5",
      "ApiKey": "{{MAPBOX_API_KEY}}",
      "LegendTitle": "Event Type",

      "SiteIcon": "img/marker.png",
      "SiteHeight": 40,
      "SiteWidth": 20
    },
    "Types": {
      "Event1": "#13B2A6",
      "Event2": "#A67657",
      "Event3": "#CEE4AC"
    },
    "Sites": [
      {
        "Name": "ny",
        "Latitude": 40.7167,
        "Longitude": -74
      },
      {
        "Name": "ch",
        "Latitude": 41.881832,
        "Longitude": -87.623177
      },
      {
        "Name": "sf",
        "Latitude": 37.774929,
        "Longitude": -122.419416
      }
    ]
  }
}

```

## License, etc.

EventMapr uses [Mapbox](https://www.mapbox.com/) which is licensed [separately](https://github.com/mapbox/mapbox-gl-js/blob/master/LICENSE.txt)

EventMapr is Copyright © 2019 Michael Landi
