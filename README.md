# Rhythm Defender
Rhythm game in a RPG setting created in Unity

## Demo
![Gameplay demo](https://github.com/WilsonZheng0327/rhythm-defender/blob/main/RhythmDemo.gif)

## Running in Unity

START SCENE: MainWorld  

If just want to test rhythm game portion: RhythmGame  
- Assets/StreamingAssets/ holds all available music
- change the string variable in Assets/Scenes/GameSettings.cs to change music

## Gameplay Notice

The audio-gameplay alignment has not been perfected. There could be some lag when the song starts playing, and this lag is different depending on the MACHINE, as well as the SONG.

To manually adjust to this offset, refer to Assets/Scripts/GameManager.cs:320  

_scrollerOffset = (0.1f + 0.05f * ((_bpm-20)*(_bpm-20) / (160f*160f))) * _scrollSpeed;  

change the 0.05f to adjust offset. acceptable range is usually 0.03f ~ 0.08f.
