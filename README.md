# Visual Testing Sandbox
I made this branch to (reliably) store changes I've done for testing. this should NOT be merged into main.
feedback on these ideas would be nice.

changes so far:

- some textures are overhauled

- darkness

- player wand
    (seems like sometimes the player is able to shoot through walls with it though?)

- screenshake when player takes damage

- hurt animations for player and enemies
    (they won't take any further damage while the animation is playing but that could easily be changed.)

- particles
    (still a little broken. despawn a frame too early. I gotta find a better fix than just adding an empty frame to the png)

- enemies look in the direction they're walking

- hitbox fixes
    (had to change the origin for the hitboxes to allow flipping them correctly. the hitboxes were all wonky anyway, but now this changes span positions so I don't know if this messes with anything?)
