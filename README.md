# Computer Graphics Project
Eduardo (Main character)

The main character is a simple marble ball. I made the camera follow it around and the player moves in a direction relative to the camera view. We wanted to make the marble ball roll when the player moves but I encountered a problem. If the hierarchy of the player prefab was as such (Player(Empty) > Playerball / Main Camera) and the scripts as well as the rigidbody were on the playerball, the camera wouldn’t move(unless I made a separate script for the camera movement). So I added the scripts to the Empty Player instead. That led to another problem because the camera kept rotating with the player. I decided to ditch the rigidbody and instead used the Character Controller. It does not handle physics so I had to handle that in the code to make the ball rotate. I did so by getting the Playerball mesh and rotating it related to the distance travelled since the last frame. The following is the code for rolling the ball.

<img width="571" height="288" alt="Screenshot 2026-10-27 203511" src="https://github.com/user-attachments/assets/6e56021c-d5a0-4bd6-826b-d3460ec21edb" />

I also did the shader for the marble ball. The shader includes Ambient + Diffuse + Rim + Reflection and is also transparent. I tried making a distortion so that the objects appearing behind it would appear a little distorted as it usually happens with marble balls but it didn’t work well so I couldn’t implement it at this time. I’ll work to implement it by the end of the project though. 

<img width="817" height="298" alt="Screenshot 2026-10-27 204159" src="https://github.com/user-attachments/assets/6b47f6ee-49a1-4c6b-92dc-4e4b63b4e99b" />

I don’t think the ambient shader is working as intended. I haven’t figured out why yet but I am working on it.

<img width="1030" height="386" alt="Screenshot 2026-10-27 204238" src="https://github.com/user-attachments/assets/b11b6c08-86f5-495b-910d-4606f7064a8c" />

The reflection works well. It reflects the light from the skybox onto the ball. There is a little distortion to the reflection though.

<img width="637" height="277" alt="Screenshot 2026-10-27 204923" src="https://github.com/user-attachments/assets/ad748802-1e84-4e7b-9c6d-c4ee072d0033" />

I plan on making the rim lighting reflect the world light. I haven’t tried to make it yet but if I can do that the ball will have a rim lighting that reflects the light it receives, so the bottom wouldn’t have any light while the top or side facing the light would.

I also tried to make flying texts that have rim light shaders on them to make them look neon or glitchy but I haven’t been able to make it look right. Instead of it becoming a neon type of text, it changes color depending on how you look at it.

<img width="405" height="194" alt="Screenshot 2026-10-27 211527" src="https://github.com/user-attachments/assets/3d4a868d-2553-4457-a821-2735a739e626" />

I also did a day/night cycle with the game directional light by animating its rotation on the x-axis.

I also added a simple win/lose condition, the player just has to reach the platform before the time expires. I added a simple rim lighting to it to make it more visible.

I also made the script to toggle the shaders on and off for showcase. I made it by changing the important values of the shaders in order to turn them off.

<img width="402" height="146" alt="Screenshot 2026-10-27 213214" src="https://github.com/user-attachments/assets/c7a72865-a96b-4250-aa3c-05fddec6ac56" />

When the key is pressed, all the shader properties are disabled. After that, the code turns on the shaders that are intended to be turned on.

<img width="573" height="183" alt="Screenshot 2026-10-27 213501" src="https://github.com/user-attachments/assets/c2ca03a4-355e-4826-ab10-5e652b57a8b1" />
<img width="577" height="275" alt="Screenshot 2026-10-27 213537" src="https://github.com/user-attachments/assets/5128ee73-ad9c-4be5-bfa2-cc0e2d78166d" />
<img width="580" height="366" alt="Screenshot 2026-10-27 213546" src="https://github.com/user-attachments/assets/86fd0957-667c-423f-86b2-2169bb5f1510" />
<img width="607" height="192" alt="Screenshot 2026-10-27 213556" src="https://github.com/user-attachments/assets/109088f9-dc76-447b-9e6d-daac866d5724" />

I added a way to toggle shaders on/off, to satisfy the requirement by pressing 1 and 2. I did so by putting a script on everything that I want the material to change and made it so that the material is swapped with the default one at the same time.

<img width="627" height="667" alt="image" src="https://github.com/user-attachments/assets/0bd0234d-da63-40eb-8a39-2ac5d6afdde4" />
<img width="1392" height="590" alt="image" src="https://github.com/user-attachments/assets/9b1c4d91-fb97-46a8-9afb-59b1a1a151ef" />

We didn't know if what the requirement meant by "Lighting and some effects (at least two) must be able to be TOGGLED on/off" meant directional light and such, so what I did is add a script that gets all the objects with the "Light" tag and disables it. Effects can also be tagged and disabled.

<img width="348" height="200" alt="image" src="https://github.com/user-attachments/assets/9c4dd06e-1d04-4d92-bf68-d25e3917e861" />
<img width="1061" height="552" alt="Screenshot 2026-12-03 223749" src="https://github.com/user-attachments/assets/6988d749-2c64-4385-b287-273ccc96fc59" />
<img width="968" height="508" alt="Screenshot 2026-12-03 223756" src="https://github.com/user-attachments/assets/2ebbcf1a-773c-4b8f-b14e-e78e5d01126a" />

I also made a camera occlusion, however some of the models were too big and ended up not being occluded properly.
<img width="1077" height="478" alt="image" src="https://github.com/user-attachments/assets/5e964beb-71d2-4b19-9beb-e74a16b49208" />
The fence and ground/grass are one big model each so the camera sees one part of it and doesn't occlude the one it isn't seeing.



Alexander (Marble ribbon, water shader, global volumes, fog)
In order to see the marble roll around, we needed an object inside of it. To do this, I added a ribbon as a child of the ball.

The ribbon has a lit shader with a texturemap, and a SineTime function that changes the color of the texture by subtracting from BaseColor.

<img width="514" height="209" alt="image" src="https://github.com/user-attachments/assets/d0285242-ae17-4e66-afda-5b875c0a12fd" />

I created a water shader by utilizing Tiling and Offset with Time. The surface type is set to be transparent. Since I don’t have a particular texture I want to use, I use gradient noise. There are two different color properties so that negative space isn't just white. 
After the first check in, I learned about the combine/split and position nodes. By using my existing noise and only feeding the vertical channel of combine, I was able to create a wave effect across the surface similar to one you might see in a lake.
<img width="925" height="570" alt="Screenshot_2026-10-28_011323" src="https://github.com/user-attachments/assets/c6c76b63-9a0d-4bdc-b7a8-d6551027e10b" />
<img width="561" height="253" alt="image" src="https://github.com/user-attachments/assets/7fafbd7d-0848-4676-9048-0ad5ae0bc278" />

Because prior feedback said our project wasn't "gamey" enough, I implemented checkpoints to guide the player through the space. Players can time themselves racing through our bumpy terrain using them.
In the game world, the checkpoints are labeled in order, have a light placed inside, and have a large spinning sign above them.
The shader uses Booleans to determine what color to present depending on where the player needs to go next, an animated checkerboard pattern similar to those found in races, and a cutout of the checkpoints number. The checkpoints current color also drives the color of their light.

<img width="574" height="233" alt="image" src="https://github.com/user-attachments/assets/bfa96289-852a-4981-b11e-c9c41b5b6bba" />
<img width="498" height="289" alt="image" src="https://github.com/user-attachments/assets/8bc543b6-8895-4107-8f4d-fcf71fc894c6" />
<img width="565" height="350" alt="image" src="https://github.com/user-attachments/assets/f8b3f523-79a0-4f03-a6db-df0d518ce6c1" />

I've also implemented two global volumes that activate conditionally on the players position.
While submerged in the water, a global volume containing a blue LUT and a lens distortion effect activates. The blue LUT helps to change the color of the floor underneath the water, while the lens distortion tries to emulate how light bends while submerged.
At the sandbox, I've implemented chromatic aberration and fog that gradually fade in and out. The fog is used to emulate a sandstorm, while the chromatic aberration tries to add a heat haze effect. I could have also added a white balance to edit the display temperature.
<img width="605" height="317" alt="image" src="https://github.com/user-attachments/assets/9eb25ef6-5b47-402d-8ada-73120b7da1a1" />
<img width="604" height="327" alt="image" src="https://github.com/user-attachments/assets/e7422598-890d-4d23-b54a-d618b3e9e438" />


Andre Fiuza (3D artist)

Attempted to make a swaying grass effect. It got really confusing since I followed a video and nothing from our classes, since we didn't learn about it yet. I struggled to understand how to make a simple wave movement, and it took too long so I gave up on it in order to focus on adding simple colors to the entire environment that I made in Blender. 
<img width="1358" height="618" alt="Screenshot 2026-10-28 010800" src="https://github.com/user-attachments/assets/fd80f9ac-40a3-4129-a455-0f9b01a76e78" />

  Course Final Notes:
  
For the final project I made multiple different shaders for the environment. I started by making a simple normal and texture map in Shader Graph so that I can add multiple different details to all the objects of the scene. I also made public functions for the smoothness, metallic strength, normal strength, tiling, and tint for flexibility since this one shader can be used to make multiple materials for the scene, so I thought it was a great default shader.
<img width="1278" height="653" alt="image" src="https://github.com/user-attachments/assets/d683e7ce-20fd-4531-82f9-1c4dce6c3665" />
Multiple examples of shaders with said Normal shader.
<img width="668" height="353" alt="image" src="https://github.com/user-attachments/assets/bbee03ad-b9e3-4915-86d4-8617b0602cdb" />
All diffuse and normals I used were grabbed online. Apart from the brick and pillar diffuse and normals, I made those for modelling class. I used them only because it would take far too long to make all the shaders in the scene one by one, and we wanted to focus more on certain shaders like the glass and grass since they are more complicated to make more realistic.
<img width="654" height="339" alt="image" src="https://github.com/user-attachments/assets/6e3876ce-d184-4398-a3fc-fc824aa761d5" />

References

Fence: https://ambientcg.com/view?id=Wood092

Door 1: https://ambientcg.com/view?id=Wood066

Window Frame house 1: https://ambientcg.com/view?id=Wood051

Metal: https://ambientcg.com/view?id=Metal057B

Ground: https://ambientcg.com/view?id=Ground103 

Rock: https://ambientcg.com/view?id=Rock028

Concrete: https://ambientcg.com/view?id=Concrete044D

My Brick 
<img width="1023" height="641" alt="Screenshot 2026-12-03 113753" src="https://github.com/user-attachments/assets/ff4c490d-158c-4fb5-bf6a-7169087e7cb1" />
<img width="1032" height="647" alt="Screenshot 2026-12-03 113738" src="https://github.com/user-attachments/assets/9c3d32d8-9142-4e96-9fe6-c67cfbb26b24" />
My Pillar
<img width="1038" height="422" alt="Screenshot 2026-12-03 114025" src="https://github.com/user-attachments/assets/0be93439-8542-4e3f-9ffa-bd8cd2bf5fb2" />
<img width="1032" height="557" alt="Screenshot 2026-12-03 114015" src="https://github.com/user-attachments/assets/42c844ce-7458-4207-8564-fd0bd816b6f4" />


Grass

I then also finished my grass shader from before, by improving its frequency and also its texturing made by me and not using an online image. I did this shader by first focusing in the grass movement in the wind, this part was difficult but satisfying to complete, since it improved the liveness of the environment its naturall like movement that grass has in real life. I did this by copying the moving grass we did in class, but I then added a clamp to the bottom of the grass so that it feels like it's stuck to the floor while the top of it moves more drastically. I also made my own texture for the grass by grabbing a voronoid and scaling it extremely low, which made a very interesting and simple texture for it. I then did one pass through colour 1 and then multiplied with one minus and multiplied into colour two, then combined both colours so the grass didn't have a single colour and had more texture. The hardest part of this texture was the clamping part since I need the bottom to not move, I found out by just using multiple different nodes, but the best one I found was the clamp node to do that.
<img width="831" height="455" alt="image" src="https://github.com/user-attachments/assets/6c388641-5904-4aea-9d3e-b82b5bfe53e4" />
<img width="741" height="470" alt="image" src="https://github.com/user-attachments/assets/08b51396-664b-4c46-ae35-660dc06e31ab" />


Glass

The way that I did the glass or windows differently is that I used that same normal shader that I used and then gave it an adjustable specular. I also gave it a scaled-up noise modifier to give the glass more variety since glass in real life always has some sort of imperfection like scratches and smudges.
<img width="1278" height="653" alt="image" src="https://github.com/user-attachments/assets/a9730360-3bc7-42c6-ac0a-9cab65cdec9a" />
<img width="797" height="294" alt="image" src="https://github.com/user-attachments/assets/a3db861a-060e-4ac7-ae05-f674ea9ebd71" />


Wavy Sand

The sand was my most complicated shader graph in this project in my opinion. It uses normal, texturing, Fresnel, and moves like the grass shader I did. My goal was to make a shader that made the sand hill feel like a mirage, since you are a small marble rolling through a hill of sand. I also wanted the waving section of the sand to only work by a how far it was from the camera, but I couldn't find a way to implement it into the waving node section that I had, so I gave up with that idea. The sand hill gave the scene a great feeling that it made you imagine things due to its temperature, plus its Fresnel effect with a yellow hint allows the sand hills to feel more sandy and reflective, giving a feeling that light is reflecting from the sand into your "eyes".
<img width="1280" height="652" alt="image" src="https://github.com/user-attachments/assets/af0a7e09-d6cb-4375-84ae-c02354272055" />
<img width="746" height="347" alt="image" src="https://github.com/user-attachments/assets/131d45b4-a365-4ddd-bef3-50f002a9d42e" />
<img width="707" height="346" alt="image" src="https://github.com/user-attachments/assets/a0586b9c-669b-4f9b-aff0-e26982e761fb" />
