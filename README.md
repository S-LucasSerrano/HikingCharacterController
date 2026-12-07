
# Hiking Character Controller
Simple character controller from my hiking game, *“Pocas Palabras Bastan”*, developed in a week for a game jam about creating narrative games without using words. [The game can be played for free on itch.io](https://lucasserrano.itch.io/pocas-palabras-bastan)!

The highlight of this project is an animation system that mixes keyframe animation with procedural IK to place the feet on the ground in a way that looks natural and creates an immersive hiking player fantasy.

The code is game jam code. It can be messy, but here it is in case you wanted to check out how I did it or use it as a starting point to do something similar.

[![screenshot_1](https://img.itch.zone/aW1hZ2UvNTI4MDE1MC8zMTcyMDE3NS5qcGc=/347x500/E05EPM.jpg)](https://img.itch.zone/aW1hZ2UvNTI4MDE1MC8zMTcyMDE3NS5qcGc=/original/VrcMva.jpg)
[![screenshot_1](https://img.itch.zone/aW1hZ2UvNTI4MDE1MC8zMTcyMDE3Ni5qcGc=/347x500/kg7ItL.jpg)](https://img.itch.zone/aW1hZ2UvNTI4MDE1MC8zMTcyMDE3Ni5qcGc=/original/HkdhD7.jpg)


# How it works

### Character Controller
The input is managed with the [new Unity Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@7.0/manual/index.html). When you move the left joystick, the character slowly rotates to look in that direction relative to the camera. If you push it to the left, the character looks to the left, if you push the joystick forward, the character looks away from the camera. While there is input, the character walks in his forward direction. Meaning that completely changing direction takes a little bit of time while the player rotates around while still walking forward, tracing a circle trajectory. **The controls feel responsive but create a calm and slow-paced experience.** This system makes only two animations necessary: walking forward and idle.

The right joystick rotates the camera around the player. The camera also follows his position with a smooth lerped movement.

The character has a capsule collider that floats above the ground. It only covers his upper body and its purpose is to collide the player with walls. The detection with the ground is done with a raycast that goes from the bottom of that capsule to a little below the feet. If it detects something in the ground layer, the player instantly snaps to it. This means the player is constantly aligned with slopes and that for obstacles and steps, the collider doesn’t even touch them, the raycast instantly snaps the player on top of them.

Because the collider is not touching the ground, the rigidbody has a constraint on vertical position to avoid falling. If the raycast doesn’t detect anything, that constraint is removed, making the player fall normally until a new ground is detected.

![walking_system_gif](https://file.notion.so/f/f/bf744f90-6e75-4b8b-8aa2-12a672ef4ecc/f411d562-f7d9-44d6-b399-93e47f6f083e/WalkingGif.gif?table=block&id=40e39667-5293-80a5-9c99-cf7f26c9d3cf&spaceId=bf744f90-6e75-4b8b-8aa2-12a672ef4ecc&expirationTimestamp=1796580000000&signature=Bl1qljgAmZV04JBcrRzoCx1wCvJLxEe5J0CaB8hX6Mo)


### Procedural animation
The basic idle and walking animations are done in Blender with an IK setup for the legs that I made following [this tutorial](https://www.youtube.com/watch?v=S-2v_CKmVE8). In Unity the IK uses [Daniel Erdmann’s Fast IK](https://assetstore.unity.com/packages/tools/animation/fast-ik-139972) package. To make procedural animation we need to remember [Unity’s event execution order](https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/execution-order). If you change a bone's transform during ```Update``` the keyframed animation will override it afterwards. To override the animation, the changes need to be done on the ```LateUpdate```.

This also means that at the beginning of the late update, the bones have the position, rotation and scale defined by the animation. I use this to cast a ray from the target bone of each foot towards the ground, and then placing that foot as high above the ground as it is in the animation. If the foot is touching the ground at the begining of the late update, the foot will be placed directly touching the ground below it. If it is 30cm above the ground in the animation, it will be placed 30cm above whatever we found with the raycast. This creates the illusion of intention as the character moves his foot in front of him and places it higher or lower in anticipation of the step that is below the foot.

In the same way, the spine bone is placed at the same height it has in the animation, but above the foot that happens to be lowest. This avoids having the front foot stretch and floating in the air when going downhill and makes the torso move up with the foot that goes behind when moving uphill.

Finally, instead of actually placing the foot and spine bones at those heights, I store them as target positions and slowly move the actual bones towards them. With this, if one foot is moving forward on top of a staircase for example, instead of the foot snapping upwards as it hovers over each step, it seems to smoothly go for the top one. Or as you can see in the gif above, even when the entire game object and its collider snaps up and down while moving over a step, the spine smoothly goes to meet it.

To give it even more juice, each arm has an animation layer overriding the default one that shows it grabbing the straps of the backpack. Under normal circumstances the character is looping through various stages that show him not grabbing any, grabbing one or grabbing both of the straps. But whenever the character detects that he’s going up steep terrain, it grabs the backpack with both hands to show the effort he’s making.

**All of this creates this organic and natural-looking animation system that, albeit very simple, makes the character seem to react with intention to the player's input and the actual environment he is in.**


### More!
This repo only contains a small demo scene with the character controller, but the full game has a lot of other cool features. Like randomized footstep sounds that are triggered by an [animation event](https://docs.unity3d.com/560/Documentation/Manual/AnimationEventsOnImportedClips.html) in the import settings, a cool shader graph for the jacket with the [Chowder's scrolling texture effect](https://github.com/S-LucasSerrano/ChowderShader) that I also have uploaded to GitHub, a final cinematic made with my [step system](https://github.com/S-LucasSerrano/UnityStepSystem), also on GitHub, and a small environment that I made modifying the terrain of [this](https://assetstore.unity.com/packages/3d/environments/landscapes/unity-urp-terrain-terrain-sample-project-213197) Unity demo project.

I've also used free resources from [Kenney](https://kenney.nl/) and [The Base Mesh](https://www.thebasemesh.com/). Check them out too!
