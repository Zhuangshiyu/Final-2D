# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
When implementing the player's jumping function, I initially used the ordinary if statement and the boolean variable _isGrounded to determine whether the player was in contact with the ground. However, during the actual testing process, I found that sometimes the player's landing status could not be updated correctly. To solve this problem, I looked up relevant materials online and discovered that HashSet is very suitable for managing the ground contact status. Using HashSet<Collider2D>, private HashSet<Collider2D> _groundContacts = new HashSet<Collider2D>(); I can record all the ground collision bodies that the player has contacted with relatively concise code, and avoid repeatedly recording the same collision body. At the same time, by checking whether the Y component of the collision normal is greater than 0.5f, which can be coded as contact.normal.y > 0.5f, I can distinguish whether the player is in contact with the ground or the wall. When the player leaves the ground, I will remove the corresponding collision body from the HashSet. This method makes the ground detection more stable, and also enables me to further understand the connection between data structures and the Unity physics system.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Gameplay experience:
The kicks of the pixel cat are very interesting. It's very satisfying to kick the items off the shelves. The list on the top right corner also lets me know what to look for next.
Bug Found:
During the Unity trial play, when the countdown reached zero, the cat could no longer be controlled. However, there was no indication on the screen that the round was over, nor was there a retry button. At first, I thought it was a malfunction of the buttons.

#### Report 2
Xiangyi Li To: Rainco — https://raincozhang.itch.io/milestone1

Summary: The room theme with the windows and lamp looks nice, and the movement and checklist worked well. The platform layout could be adjusted a little, because some platforms are placed very close to each other.

Bugs found:
- The cat can get stuck between two platforms that are placed too close together (for example, the two platforms in the middle of the screen). The cat's head hits the platform above, so it can't jump or move out easily.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
