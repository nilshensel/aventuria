# Visual Testing Sandbox
branch for testing visual things. don't merge this to main, most of this stuff needs to be polished still.
feedback on these ideas would be nice.

changes so far:

- some textures are overhauled

- darkness
    (had to change the depth of all the inventory entities so they draw correctly, may be able to fix this by changing how GUI events are handled though which would make more sense tbh)

- player wand
    (seems like sometimes the player is able to shoot through walls with it though?)

- screenshake when player takes damage

- hurt animations for player and enemies
    (they won't take any further damage while the animation is playing but that could easily be changed.)

- particles
    (still a little broken. despawn a frame too early. I gotta find a better fix than just adding an empty frame to the png)

- enemies look in the direction they're walking 
    (had to change hitboxes, see next point)

- hitbox fixes
    (had to change the origin for the hitboxes to allow flipping them correctly. the hitboxes were all wonky anyway, but now this changes spawn positions so I don't know if this messes with anything?)
