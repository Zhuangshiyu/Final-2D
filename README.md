# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
When implementing the player's jumping function, I initially used the ordinary if statement and the boolean variable _isGrounded to determine whether the player was in contact with the ground. However, during the actual testing process, I found that sometimes the player's landing status could not be updated correctly. To solve this problem, I looked up relevant materials online and discovered that HashSet is very suitable for managing the ground contact status. Using HashSet<Collider2D>, private HashSet<Collider2D> _groundContacts = new HashSet<Collider2D>(); I can record all the ground collision bodies that the player has contacted with relatively concise code, and avoid repeatedly recording the same collision body. At the same time, by checking whether the Y component of the collision normal is greater than 0.5f, which can be coded as contact.normal.y > 0.5f, I can distinguish whether the player is in contact with the ground or the wall. When the player leaves the ground, I will remove the corresponding collision body from the HashSet. This method makes the ground detection more stable, and also enables me to further understand the connection between data structures and the Unity physics system.

### Milestone 2
In Milestone 2, the problem I encountered was that the rarity count did not display properly at the beginning of the game. I first checked the Unity Console and found that the NullReferenceException pointed to HUD.UpdatePointsText(). Then, I went to the Inspector to check the HUD and discovered that the text references for the common, rare, and rare types were not bound. I dragged the three TextMeshPro texts in the upper left corner to the fields of the HUD and made UpdatePointsText() write the three types of counts into the corresponding texts. Thus, at the start, the count would show as 0, and after kicking the item, the HUD could update the corresponding quantity of rarity.

## Playtesting Reports
### Milestone 1
#### Report 1
Lexie: I really liked the simple and clean visual design of your game because it made the environment easy to understand and the items easy to find. However, I noticed that the items flew a little too far when I kicked them, so I think slightly reducing the kicking force could improve the gameplay experience. I did not encounter any noticeable bugs during my playtest.

#### Report 2
Xiangyi Li To: Rainco — https://raincozhang.itch.io/milestone1

Summary: The room theme with the windows and lamp looks nice, and the movement and checklist worked well. The platform layout could be adjusted a little, because some platforms are placed very close to each other.

Bugs found:
The cat can get stuck between two platforms that are placed too close together (for example, the two platforms in the middle of the screen). The cat's head hits the platform above, so it can't jump or move out easily.

### Milestone 2
#### Report 1
To: Rainco — https://raincozhang.itch.io/milestone2

Summary: Each round is only 15 seconds, so the game feels fast and tense the whole time. Movement and jumping felt smooth, kicked items exploded when they hit something, and the Common / Uncommon / Rare counters went up correctly. One suggestion: the items on the top shelves are the hardest to reach, but they are Common, while the items at the bottom are Rare — swapping them would match the difficulty better.

Bugs found:
- None that I found during my playtest.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
