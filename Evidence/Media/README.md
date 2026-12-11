# Media Evidence

Gameplay recordings demonstrating the win and lose conditions for each microgame in the portfolio.

## 1. Kitchen Waiter

**Documentation:** [Movement and Control](../../Documentation/Microgames/01-Movement-Control/README.md)  
**Overview:** Steer the waiter with the on-screen analogue stick to pick up the tray of food and deliver it to the matching table before the timer runs out, while avoiding the other tables.

| Outcome | Condition | Video |
| --- | --- | --- |
| Win | Pick up the tray and deliver it to the correct table |  [Win](./Video/WinCondition-1.mp4) |
| Lose (Wrong table) | Deliver the tray to an incorrect table | [Lose – Out of time lose](./Video/OutOfTimeLose-1.mp4) |
| Lose (Time out) | Run out of time before completing the delivery | [Lose – Out of time lose](./Video/OutOfTimeLose-1.mp4) |

## Demonstration

- [Win](./Video/WinCondition-1.mp4)
- [Lose – Wrong Table lose](./Video/WrongTableLose-1.mp4)
- [Lose – Out of time lose](./Video/OutOfTimeLose-1.mp4)

## 2. Pinball Breakout

**Documentation:** [Physics and Interaction](../../Documentation/Microgames/02-Physics-Interaction/README.md)  
**Overview:** Combines Breakout with a tilted pinball board. Move the bat with a primary touch and trigger the side flippers with a secondary touch to launch the ball upward and destroy all blocks within three lives.

| Outcome | Condition | Video |
| --- | --- | --- |
| Win | Destroy all the blocks on the board | [Win Condition Video](../../Documentation/Microgames/02-Physics-Interaction/Video/WinCondition-1.mp4) |
| Lose | Lose the ball 3 times until no lives remain | [Lose Condition Video](../../Documentation/Microgames/02-Physics-Interaction/Video/LoseCondition-1.mp4) |

## 3. Drag Racer

**Documentation:** [Timing, State and Logic](../../Documentation/Microgames/03-Timing-State-Logic/README.md)  
**Overview:** Physics-based straight-line racing microgame where the player controls on-screen accelerator, brake and clutch pedals alongside a manual gear stick to reach the finish line in a time that places on the leaderboard.

| Outcome | Condition | Video |
| --- | --- | --- |
| Win (Placed) | Finish with a time faster than an existing entry on a full leaderboard | [Win – Placed](../../Documentation/Microgames/03-Timing-State-Logic/Video/WinPlaced-1.mp4) |
| Win (Leaderboard not full) | Reach the finish while the leaderboard still has an empty slot | [Win – Leaderboard not full](../../Documentation/Microgames/03-Timing-State-Logic/Video/WinLeaderNotFull-1.mp4) |
| Lose | Finish with a time slower than 10th place (does not place on the leaderboard) | [Lose – Time slower than 10th place](../../Documentation/Microgames/03-Timing-State-Logic/Video/LoseNotInTime-1.mp4) |

## 4. Connect Across

**Documentation:** [Data, Collections and Algorithms](../../Documentation/Microgames/04-Data-Collections-Algorithms/README.md)  
**Overview:** Block-stacking microgame where coloured block shapes fall into a grid, controlled via touch movement and secondary-touch or tilt rotation. Clearing full horizontal lines progresses towards the goal, while a special destruction block clears connected same-colour groups.

| Outcome | Condition | Video |
| --- | --- | --- |
| Win | Clear 3 horizontal lines | [Win Condition](../../Documentation/Microgames/04-Data-Collections-Algorithms/Video/WinCondition-1.mp4) |
| Lose | A block is printed to the grid while any part of it is above the top line | [Lose Condition](../../Documentation/Microgames/04-Data-Collections-Algorithms/Video/LoseCondition-1.mp4) |
