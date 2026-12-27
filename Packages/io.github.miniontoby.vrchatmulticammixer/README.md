# io.github.miniontoby.vrchatmulticammixer by Miniontoby

A drag & drop multi-camera management system for VRChat worlds, allowing to do in-game video switching between multiple camera's to make multi cam livestreams easier to manage.


## Available Prefabs

### Video Switchers

Models:
- [ ] Atem Mini (Pro) (ISO)
  - Inputs: 4
- [x] Atem Mini Extreme
  - Inputs: 8
  - 2x MediaSource: Unsure if that will be added
  - S/SRC = SuperSource, unsure if that will be added
- [ ] Atem Constellation HD's (unsure if people need more than 8 cameras with Mini Extreme mixer. Like surely no-one would need 40 inputs, right?):
  - [ ] Atem 1 M/E Constellation HD
    - Inputs: 10
  - [ ] ATEM 2 M/E Constellation HD
    - Inputs: 20
  - [ ] ATEM 4 M/E Constellation HD
    - Inputs: 40
- [ ] Osee Gostream Omni 12 (ISO)

Features included:
- [x] Input preview selection
  - Input button becomes green when in preview
- [x] Cutting from preview into program
  - Input button becomes red when in program
- [ ] Transition/AUTO from preview into program
- [x] Output preview selection:
  - [x] PGM/Program
  - [ ] PVR/Preview
  - [x] Specific camera
  - [x] MV/Multi View (PoC has been added, you might still experience issues)
    - [x] Preview, Program and 4x2 layout
      
      ```
      [PREVIEW] [PROGRAM]
      [PREVIEW] [PROGRAM]
      [01] [02] [03] [04]
      [05] [06] [07] [08]
      ```
    - [x] 4x4 layout
      
      ```
      [01] [02] [03] [04]
      [05] [06] [07] [08]
      [09] [10] [11] [12]
      [13] [14] [15] [16]
      ```
    - [x] 2x2 + Preview/Program and 4x2 layout
      
      ```
      [01] [02] [PREVIEW]
      [03] [04] [PREVIEW]
      [05] [06] [07] [08]
      [09] [10] [11] [12]
      ```
    - [x] Preview/Program + 2x2 and 4x2 layout
      
      ```
      [PROGRAM] [01] [02]
      [PROGRAM] [03] [04]
      [05] [06] [07] [08]
      [09] [10] [11] [12]
      ```
    - [x] Or just a modular layout in general.
- [x] Remote control thru MIDI for using external controller instead of pressing buttons in-game
  - Uses ControlChange messages on channel 15 and control 126
  - There's code available of a [NodeJS standalone app](../../midi-control/) and there's a [Companion module](https://github.com/bitfocus/companion-module-miniontoby-midi-multicammixer) available.


### Camera's

Models:
- [x] Static camera:
  - Just a static camera for static shots
  - Cannot be operated
  - Example usecases: Drumming booth camera
- [x] Tripod camera:
  - A camera on a tripod
  - Can be operated to rotate around
  - Example usecases: talent framing shots or crowd overhead shots
- [ ] PTZ/PanTiltZoom camera:
  - Remote controlled PTZ camera
  - Can be operated to rotate around
  - Example usecases: tripod camera, but then in more tight locations without the operator needing to be in an ackward position
- [x] Dolly camera: (PoC has been added)
  - A camera on a dolly/rails
  - Can be operated to rotate around and to move along the rails (left to right) and can be moved up and down a bit
  - Example usecases: more smooth moving talent framing shots or crowd overhead shots
- [x] Crane camera:
  - A camera on a jib/crane
  - Can be operated to rotate the camera around and to move and rotate the crane
  - Please be aware of people whilst using the crane! For safety, please put fencing around the crane. We are not responsible for any injuries.
  - Example usecases: really interesting crowd shots
- [x] Cable/spider camera: (PoC has been added)
  - A camera that flies using 4 cables, also known as cable or spider camera
  - Can be operated to rotate the camera around and to move the camera in all directions and up/down
  - Please be aware of people whilst moving the camera close to the floor! We are not responsible for any injuries.
  - Example usecases: 'drone' like crowd shots, in/out moving shots
- [x] Handheld camera:
  - A camera that you can hold
  - Can be operated to rotate and move around freely with the operator
  - Example usecases: more dynamic shots, moving shots
- [x] Steady camera:
  - A handheld camera, but with horizon-lock stabilisation
  - Can be operated to rotate and move around freely with the operator, but with stabilisation on the pitch and roll axis
  - Example usecases: for VR-based operators, so they dont need to keep their hands steady themselves

- [ ] Drone attachment/link:
  - Attaches a MultiCamMixer compatible camera to an operator's VRC+ drone (links VRC+ drone to an input)
  - Operator will hop into a 'chair' and can then control their VRC+ drone like normal and the camera will follow
  - Program rendering vrchat account should turn off drones in their safety settings, if everything is recorded in the same instance (See cam-ops guide for vrchat clubs for more recommendations)
  - Example usecases: FPV flying shots


Features included:
- [x] Preview screen when operating camera
- [x] Tally light on camera
  - Red for Program
  - Green for Preview
  - White for 'Standby'
  - Gray for Not Connected to any camera or mixer
- [ ] Zoom control
  - Scroll to zoom. Doesn't really work just yet.
- [ ] Focus control
- [ ] Comms/Bolero/RTS


## Usage/installation in Unity

Before you install this package, make sure to add the [ShaderGraphVRC VCC Repository](https://z3y.github.io/vpm-package-listing/) to your VCC/Alcom, and then continue on.

First install the package to your world, either by adding the [VCC Repository](https://miniontoby.github.io/VRChatMultiCamMixer/) to your VCC/Alcom, or by importing the unitypackage from the [Github Releases](https://github.com/Miniontoby/VRChatMultiCamMixer/releases) page.  
After doing that, you must drop in a mixer from the `Runtime/Prefabs/Mixers` folder in the VRChatMultiCamMixer package folder. You will likely want to edit the Culling Mask of the Program Camera to hide the UI layers!   
After that, you can drop in camera's from the `Runtime/Prefabs/Cameras` folder in the VRChatMultiCamMixer package folder. You likely want to edit the Culling Mask of each of the Preview Camera's as well to hide UI related stuff, this is NOT done for you.  
After that, click on your mixer and then drag and drop the camera's you placed in your world, into the Input 1 thru 8 slots of the mixer properties (depending on which mixer you're using), this way the mixer knows which camera should be linked to which button.  
After that, you can go test in the editor if it works, and if it works, you can go and upload your world to test it in VRChat!  

For streaming the program feed, you'll likely want to get yourself a screenspace override shader. (As of writing this README, I am unsure if I should provide a shader for that. Lemme know in the issues tab!)  
After getting that, you make a new material with that shader and then set `Runtime/RenderTextures/ProgramFeed-RT.rendertexture` as the texture for that material.  
And then you put that material onto a sphere or cube or whatever you want, and then you can put your VRChat camera inside of that object, and then use the Spout streaming feature to import the feed into like OBS.  


### Access control

You will need to install any access control package, like AccessTXL or something similar. As long as it supports turning on/off gameObjects when a user is on a list, you should be good to use it.

To make sure not everyone can just change the selected camera on the mixer itself, you should place the mixer into a place that is blocked by a collider.  
With a group toggle (AccessTXL), you then disable that collider when the user is on the access list.  
Do not disable the whole mixer, cause that can cause issues.

To make sure people without permissions cannot change the program/preview via MIDI regardless of being able to get to the mixer, you should expand the Mixer in the Hierachy, and then disable the MIDI listener gameObject by default.  
And then do a group toggle (AccessTXL) to enable the MIDI listener gameObject when the user is on the access list.  
As long as the MIDI listener gameObject is disabled/not active, it *should* not be able to receive and process MIDI events.

Also for the camera's themselves, if you disable the pickup script specifically (not the whole camera object, but just the pickup), and then again with a group toggle enable again when user is on access list.  


## Usage in world

It works like a real life switcher. Except the camera inputs are in the game and you can switch inside the game, enabling you to only use one spout output inside a camera cube/sphere.

You select a button with a number, which links to a camera in-game. When you then click the Cut button, it will make that camera go live.  
When you then select another button with a number, then it will put that camera into preview, and then when you hit Cut again, it will make that camera go live, and the camera that was live, will now be in preview.  

There's also smaller buttons under the category "Outputs", which allow you to preview any camera at any given time. The button PGM will put you back to the Live feed.


### MIDI protocol

There's also a MIDI control protocol to control the mixer from outside of VRChat. Inside of the [../../midi-control](../../midi-control) folder there's a very basic setup with a command line based control system.  
But for more practical usages, there's an external repository that adds support for controlling via a Bitfocus Companion module (find it in the same midi-control folder).
Companion is a free and open source software which can be used to do work with streamdecks and similar devices.

The README.md in the midi-control folder will explain how to set up MIDI control and how to get and set up the companion module in more detail.

