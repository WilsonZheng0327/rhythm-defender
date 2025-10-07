[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/K9mkLa3E)

START SCENE: MainWorld  

If just want to test rhythm game portion: RhythmGame  
- Assets/StreamingAssets/ holds all available music
- change the string variable in Assets/Scenes/GameSettings.cs to change music

IMPORTANT:  

The rhythm game portion has not been perfected. There is some lag when the song starts playing, and this lag is different depending on the MACHINE, as well as the SONG. Sorry if it doesn't feel on beat, we tried our best to find a solution.  

To manually adjust to this offset, refer to Assets/Scripts/GameManager.cs:320  

_scrollerOffset = (0.1f + 0.05f * ((_bpm-20)*(_bpm-20) / (160f*160f))) * _scrollSpeed;  

change the 0.05f to adjust offset. acceptable range is usually 0.03f ~ 0.08f.
