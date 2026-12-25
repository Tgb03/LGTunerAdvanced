# Changelog

## v0.1.0
* Added PlugCaps being overriden properly. Most of the credit goes to Hirnuoko's LGTuner.

## v0.0.13
* Fixed bug where JSON files would not be loaded from BepInEx/GameData folder, but rather would be loaded from Steam GameData folder.
* Made the LG_Plug (plugs between geos) overrides more intuitive as now they use plugTo and plugFrom.

## v0.0.12
* Fixed bug where dimensions could not get their LG_ZoneExpanders overriden.

## v0.0.11
* Fixed bug where JSON files would not be loaded from BepInEx/GameData folder.

## v0.0.10
* Fixed bug with dimension geomorphs spawning in the "Reality" dimension
* Fixed bug with dimension geomorphs using offcentered positions (mainly from -15, -15 instead of 0, 0)

## v0.0.9
* Attempted to fix a bug where live edit reloading files throws an error. Fails less often hopefully but can still happen.
* Fixed unintuitive geomorph rotations. Now rotations accept angles (-270, -180, -90, 0, 90, 180, 270 etc + 1, 2, 3 as enum id) and the geomorph rotation as string.

## v0.0.8
* Emergency fix to README.md containing wrong info about GeoRotation

## v0.0.6
* Now the mod checks every Custom/LGTunerAdvanced folder for json files that match.

## v0.0.5
* Added ability to set exceptions to ignore certain zones in ZoneOverride

## v0.0.4
* Added visually showing room information
* Added config file

## v0.0.3
* Added hotreloading

## v0.0.2
* Fix to new zones crashing when needing to generate a new Geomorph

## v0.0.1
* Initial project created