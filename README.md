# Golden Crust Bakery Project
This is a simple Bakery Counter where three treats e.g Cake, Donut, Bread etc 
You check the customer order, if the customer order is Donut and Cake, you will click on the Donut and Cake it will be add to the customer order panel with price. There is the running total 





when these two treats are added to customer order panel its price are add and show in the bottom running total text. I added a clear when you click on button the next order come
with new treats



How to Open this Counter Game
First you click on the Link that i will provide. When you click on the link then you redirect to the GitHub in Browser.
In the Repository there is all Project details of Golden Crust Bakery.

## First Task 

### [Click here to Review my first task](https://play.unity.com/api/v1/games/game/19a0c15a-66bd-4909-8a9a-ab70a47a50c4/build/latest/frame/)
 
 When you click on Link you Redirect to play page of web browser.
 I am using a Unity Version 6000.5.9f1




# Second TasK



Add a start screen with **Play button** when button is press the game will be start.

Now I add the Timer in top left corner and at the bottom side of time text I add the 3 lives when i give the wrong order then live is substract by 1 and when the five order complete the Win Screen Active. 

In win screen your total orders and **You Win!** text are shown and restart button when you click on restart button your game will be restart.


When your treats are not match with the customer order then the live reduces when Live is equals to 0 the lose screen appears. 



In lose screen there is your total order text and **You Lose!** text appears if your 3 orders complete then **your total order: 3** appears. if your 4 orders complete then **your total order: 4** appears. if 1 complete then **your total order: 1** appears. I also add a restart button in lose screen.

## Second Task for Review 

### [Click here to review second task](https://play.unity.com/api/v1/games/game/7e76d206-8dc7-4230-af40-01f16485a954/build/latest/frame)

## Assets

### [Review the assets](Assets)

Click on this link if this link does not work properly then you install my package of second task you install and import in unity version 6000.5.9f1.



## Golden Crust Bakery Gameplay video


 Click here to play the video of Gameplay
### [ Play Video ](https://github.com/ahsansono110-ai/Golden-Bakery/issues/1)



## Working of Golden Crust Bakery

There is the interaction of mouse in this golden crust bakery we use mouse to play this game by click on treat.
Start Game Panel with Start button when you press on play button the game will be start
Now there is three treats as you can see. When you click on any treat from them the treat goes to customer order panel with treat price.
When the customer order come after press the play button. You see the two orders or one order come you read the name of orders or treat and click on the similar orders that matches with treats that you have place on counter table. 
If your click treats are match with the customer order then you clear order and order is increase by 1.
If customer order not match with your click treats the live decrease by 1.

If you clear the 5 orders then your total order text and win screen are active and you can see this win screen.
If your treats are not match with the customer order your lives reduces by 1 and when the lives become zero the game over panel with lose Text with your total order appears or active.
I also add the restart button in game over panel disappear and start game panel appears with play button when you press on button the game will be start.


I also add the time in every order on top left corner when order comes the time starts when you clear 1 order time will restart for next order.

 ## Data and Save file Live
1. Your save file must be live in GiHub repository.
2. Go to unity project and copy the assets folder and paste it in the GitHub repository.
3. Once you save the file then go to GitHub Desktop and press on Push Origin your local directory is live now.
4. Your game data save in PlayerPrefs inside that same IndexedDB path (/idbfs/<hash>/PlayerPrefs), with a 1 MB limit on WebGL.
5. You store the data in browser's indexed Database 
6. Unity project uses an Application.presistantDataPath web build save inside the browser indexedDB under idbfs<hash>.
7. idbfs<hash>, where <hash> is an MD5 hash generated from the directory URL hosting the web page


## Quality Check list full run test 
1. Delete existing save files in Application.persistentDataPath (or clear site data in browser DevTools under Application / Storage) before launching.
2. Print Application.persistentDataPath once at startup and confirm it resolves to idbfs<hash> on Web.
3. Launch into a fresh game with no save present and confirm default values initialize with zero Console errors.
4. Trigger your first save event (checkpoint, menu setting, or manual save) and verify the file or IndexedDB entry is created.
5. Advance through gameplay, change multiple tracked values, and trigger a second save to confirm values update cleanly.
6. Reload the scene or return to the main menu inside the same session and verify UI and gameplay state reload from saved data.
7. refresh the browser tab on Web, relaunch from the same URL directory, and verify every saved value matches the pre-exit state
8. Trigger a New Game / Reset action, save, restart again confirm previous run values.

## Console Error
1. IOException: sharing voilation on path 
2. IOException: sharing voilation from external path
3. FileNotFoundException
4. PlayerPrefsException on Webbuild
5. NullRefernceException
6. 
## How to Run
1. First go to the readme file at the bottom section I provide the gameplay link you click on it and play the game and run. If you play on unity Engine then you go there by install the package and import it in the unity version 6000.5.9f1 and test the files.
2. You run game on Unity Engine by press the play icon on top center there is three small buttons. when you press play icon button on left side.
3. your game will start.

## How to rebuild
 1. Open the unity software version 6000.5.9f1 once you complete all the steps of game that you make then go to file on top left corner go to build profile click on it.
 2. when you click a window open you select which plateform you want to build for you select the web
 3. Go to the project settings write down the company name and player. 
 4. Press on build button
 5. Your file directory are open you save your build where you save.



 
 # error console
framework.js.br?GoogleAccessId=unity-play-prd-api-sa%40unity-play-web-site-prd.iam.gserviceaccount.com&Expires=1797756012&Signature=lhSMXEwujLeHer05RTe5F8H8wRs8BIx3CfzS6fxR0%2FU3eFV0shR4FAUVB43%2FSdXy%2FbauP9P7T55%2Bf1J1%2FAFcmrUD7hheCctPgVUcI%2FoTn2mMiIX%2BxZPbt%2F9iRqfCC86KoNyhT%2B8qcfZeEf2xt4sfgMWMgm8aAAT5YvI8jJ3ioQoJ5D3TEgjg4Xbn4Si5ld62bbcYkYfjJJIVx6vEsz5I0p26z0P0YfR2X0BCwKzPkr2Lqpa%2BymJ5MxoO62kkJ0021oU2CorsJ8wSRAmFUU59NesD9SFYCN5Jua483FA%2FRUTaTvGX5bWdXLnPjqqL18W6WZgX5CgKJbX%2BYC1iPKFIYQ%3D%3D:2 OPENGL LOG: Creating OpenGL ES 3.0 graphics device ; Context level  <OpenGL ES 3.0> ; Context handle 1

it is just show in browser console for first time then it clear and close the browser console and play the game.



## Golden Crust Bakery Game

### ▶ [ Play Golden Crust Bakery Game](https://play.unity.com/api/v1/games/game/9c9fce10-76b3-4b6d-84df-3628aa399617/build/latest/frame/)