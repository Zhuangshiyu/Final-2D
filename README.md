# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
When implementing the player's jumping function, I initially used the ordinary if statement and the boolean variable _isGrounded to determine whether the player was in contact with the ground. However, during the actual testing process, I found that sometimes the player's landing status could not be updated correctly. To solve this problem, I looked up relevant materials online and discovered that HashSet is very suitable for managing the ground contact status. Using HashSet<Collider2D>, private HashSet<Collider2D> _groundContacts = new HashSet<Collider2D>(); I can record all the ground collision bodies that the player has contacted with relatively concise code, and avoid repeatedly recording the same collision body. At the same time, by checking whether the Y component of the collision normal is greater than 0.5f, which can be coded as contact.normal.y > 0.5f, I can distinguish whether the player is in contact with the ground or the wall. When the player leaves the ground, I will remove the corresponding collision body from the HashSet. This method makes the ground detection more stable, and also enables me to further understand the connection between data structures and the Unity physics system.

### Milestone 2
In Milestone 2, the problem I encountered was that the rarity count did not display properly at the beginning of the game. I first checked the Unity Console and found that the NullReferenceException pointed to HUD.UpdatePointsText(). Then, I went to the Inspector to check the HUD and discovered that the text references for the common, rare, and rare types were not bound. I dragged the three TextMeshPro texts in the upper left corner to the fields of the HUD and made UpdatePointsText() write the three types of counts into the corresponding texts. Thus, at the start, the count would show as 0, and after kicking the item, the HUD could update the corresponding quantity of rarity.

## Playtesting Reports
### Milestone 1
#### Report 1
To: Lexie - https://ra9xxx.itch.io/milestone1-31

Overall, the indoor environment design of this game is very rich, and the arrangement of furniture and items has a clear hierarchy. The overall playing experience is good. However, I found a small issue. Players can jump out of the map from the top of the room, and some items can also be kicked out of the room. I suggest adding Room Bounds, which can be used to set collision bodies at the edges of the room to limit players and interactive items within an effective game area, then avoiding item loss or players leaving the map

#### Report 2
To: Aria — https://frenchfries666.itch.io/milestone1-2d

Overall, this is a purely 2D platform game. The gameplay is smooth and no obvious bugs were found. However, I think the game could benefit from improvements in layer arrangement and collision detection. For instance, the protagonist can directly pass through the sofa. It is recommended to check and add the Box Collider 2D component. At the same time, the layer relationship between the character and the furniture can be appropriately adjusted to make the scene's front and back occlusion effect more natural, enhancing the game's spatial sense and immersion.

### Milestone 2
#### Report 1
To: Aria — https://frenchfries666.itch.io/milestone2

I really enjoyed playing this game. The gameplay experience was smooth, and the difficulty was well-balanced, making the game engaging without being too challenging. However, I noticed that some objects in the environment only serve as background decorations, allowing the player to walk directly through them. I would suggest adding Box Collider2D components to some of these objects to prevent the player from passing through them. This could make the environment feel more realistic, improve the interaction between the character and the surroundings, and enhance the overall sense of immersion.

#### Report 2
To: Lexie - https://ra9xxx.itch.io/final-milestone2

I think the overall gaming experience of this game is quite good, and the difficulty level is relatively moderate. It's very easy to get started. However, there is one aspect that I find a bit strange. Players can jump onto the bookshelves, but when walking, they can simply pass through the bookshelves. I think if the bookshelves could block the players, it might make the gaming experience more natural. No bug found.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
