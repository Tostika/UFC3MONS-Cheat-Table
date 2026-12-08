# UFC3MONS Cheat Table

Made by Tostika at 4 AM. Quality was not the priority. Sleep was not either.

A Cheat Engine table for UFC3MONS, the UFC 3 Undisputed port. It lets you stop worrying about money and actions, and turn your fighter into a 255 stat monster.

## DISCLAIMER (please read)

* I made this at 4 AM and it has been tested on exactly one computer: mine.
* It was made for the game version and port build I have. If yours is different, parts of it may not work, or may not work at all. That is not a bug, that is a lifestyle.
* The Attributes part points at a fixed spot in the exe, so a new game build can break it until I update the table.
* Back up your saves. If your career explodes, I was never here.
* Use at your own risk. I am not responsible for fighters who become too strong to be fair.

## What it does

**Enable**
The big switch. It finds the game and attaches Cheat Engine for you. Nothing else works until this is on, and turning it off turns everything else off too. It is also the only button that gets a credit popup, so you are welcome.

**Freeze Actions**
Your actions do not go down. Train like you have infinite energy drinks.

**Freeze Money**
Money does not go down when you spend it. Tick it and a dropdown shows up called Set Money Amount.
* Off: money can go up but never down
* Pick an amount (1M, 5M, 10M, 25M, 50M or 99,999,999): money gets refilled to that number after every purchase

**Attributes**
Every attribute is its own entry. Type any number from 1 to 255. Anything you put below 1 gets bumped back up to 1, because a fighter with zero cardio is a crime scene. Includes cardio, speed, strength, footwork, and offense and defense for every striking and grappling category.

**Max All**
Sets every attribute to 255 in one click. Subtlety not included.

## How to use it

1. Start the game and load a career.
2. Open the .CT file in Cheat Engine. Allow the Lua script if it asks.
3. Tick Enable.
4. Tick the options you want.
5. For Attributes, open the Attributes menu in game and scroll through it once. The values show up after that. If you skip this step the entries will just show ?? and you will think I broke it. I did not (probably).

## Known stuff

* Values above 100 might look weird in the game menus. The game was not built for 255 strength.
* If you get "Tick Enable first", you did not tick Enable first.
* If it does not work, check your game version before blaming me. Then blame me.

## Found a bug?

Open an issue and tell me your game version and what happened. I may fix it after I sleep. (prolly wont)

## Credits

Table made by Tostika (https://github.com/Tostika), sleep deprived.
UFC3MONS by monscriser. All the real work was done by him, I just poked at memory.
