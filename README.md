
# Castiel SDK

Castiel is an SDK and helper toolset for building and modding SDSG games.

It provides a lightweight HTML/JavaScript game framework with a built-in game loop, keyboard and mouse input, drawing, objects, collision detection, camera controls, timers, images, audio, file access, and editor integration.

This repository contains the Castiel desktop editor, project templates, SDK source, and documentation.

Current SDK version: 3.0.0

A full HTML reference is available at:

docs/castiel_sdk_documentation.html

---

## Key features

- Create or mod SDSG-compatible HTML/JS games
- Automatically generate a complete Castiel project
- Built-in run.html, style.css, game.js, and sdk.js templates
- Canvas-based 2D rendering
- Delta-time game loop
- Keyboard and mouse input
- Rectangle and circle game objects
- Object groups
- Collision detection
- Camera following, zoom, and screen shake
- Timers
- Math and random helpers
- Image loading and rendering
- Audio playback
- Host file read/write support
- Editor-integrated logging
- Live preview through the Castiel desktop editor

---

## Quick start

### Using the Castiel editor

1. Run Castiel.exe.
2. Open or create an SDSG game project.
3. Castiel will create or detect the required project files.
4. Edit game.js for your game logic.
5. Use the preview to run the game.

A normal Castiel project contains:

run.html
style.css
game.js
sdk.js

### Using Castiel manually

If you are not using the editor, copy sdk.js into your game's directory and include it from run.html:

<script src="sdk.js"></script>
<script src="game.js"></script>

Your HTML must contain a canvas with the ID game:

<canvas id="game"></canvas>

The SDK automatically starts after the page loads.

---

## Project layout

A project created by Castiel looks like:

src/pai/assets/[GameName]/
├── run.html
├── style.css
├── game.js
└── sdk.js

### run.html

The main HTML entry point.

### style.css

Controls the page and canvas layout.

### game.js

Contains the game's logic and uses the global Castiel API.

### sdk.js

Contains the Castiel 3.0 runtime.

---

# Basic game

The simplest Castiel game is:

Castiel.game({
    init() {
        this.player = Castiel.rect(
            300,
            200,
            40,
            40,
            '#716fee'
        );
    },

    update(dt) {
        Castiel.clear();

        Castiel.move(
            this.player,
            200,
            dt
        );

        this.player.draw();
    }
});

init() runs once when the game starts.

update(dt) runs every frame.

dt is the time elapsed since the previous frame, in seconds.

---

# Game lifecycle

## Castiel.game(definition)

Registers the game.

Castiel.game({
    init() {
    },

    update(dt) {
    },

    destroy() {
    }
});

update(dt) is required.

init() and destroy() are optional.

init() may be asynchronous:

Castiel.game({
    async init() {
        const image = await Castiel.loadImage('player.png');
        this.playerImage = image;
    },

    update(dt) {
    }
});

---

## Castiel.start()

Starts the game loop.

The SDK normally calls this automatically after the page loads.

---

## Castiel.stop()

Stops the game loop and destroys active runtime objects and timers.

---

## Castiel.restart()

Reloads the game.

Castiel.restart();

---

## Castiel.pause()

Pauses game updates.

---

## Castiel.resume()

Resumes the game.

---

## Castiel.paused()

Returns whether the game is currently paused.

if (Castiel.paused()) {
    // Game is paused
}

---

## Castiel.time()

Returns the total game time in seconds.

---

## Castiel.deltaTime()

Returns the time elapsed during the current frame.

---

## Castiel.fps()

Returns the current estimated FPS.

---

# Canvas

## Castiel.width()

Returns the current canvas width.

const width = Castiel.width();

## Castiel.height()

Returns the current canvas height.

const height = Castiel.height();

---

## Castiel.fullscreen()

Requests fullscreen mode.

Castiel.fullscreen();

---

## Castiel.exitFullscreen()

Leaves fullscreen mode.

Castiel.exitFullscreen();

---

## Castiel.isFullscreen()

Returns whether the game is currently fullscreen.

if (Castiel.isFullscreen()) {
}

---

## Castiel.setCursor(cursor)

Changes the canvas cursor.

Castiel.setCursor('crosshair');

---

# Objects

Castiel provides built-in rectangle and circle objects.

Objects automatically become part of Castiel's object list when created.

---

## Castiel.rect(x, y, width, height, color)

Creates a rectangle.

const player = Castiel.rect(
    100,
    100,
    50,
    50,
    '#716fee'
);

A rectangle has properties including:

player.x
player.y
player.width
player.height
player.color
player.rotation
player.opacity
player.visible
player.destroyed
player.tag

---

## Castiel.circle(x, y, radius, color)

Creates a circle.

const ball = Castiel.circle(
    200,
    200,
    25,
    'red'
);

Circle objects provide:

ball.x
ball.y
ball.radius
ball.width
ball.height
ball.color
ball.rotation
ball.opacity
ball.visible
ball.destroyed
ball.tag

---

# Object methods

Both rectangle and circle objects provide several common methods.

## object.destroy()

Marks an object for destruction.

player.destroy();

Destroyed objects are removed from Castiel's active object list.

---

## object.setPosition(x, y)

Changes the object's position.

player.setPosition(100, 200);

Returns the object, allowing chaining.

---

## object.setSize(width, height)

Changes the object's size.

player.setSize(64, 64);

---

## object.setColor(color)

Changes the object's color.

player.setColor('red');

---

## object.setOpacity(opacity)

Sets opacity from 0 to 1.

player.setOpacity(0.5);

---

## object.distanceTo(other)

Returns the distance between two objects.

const distance = player.distanceTo(enemy);

---

## object.angleTo(other)

Returns the angle from one object to another in degrees.

const angle = player.angleTo(enemy);

---

## object.lookAt(other)

Rotates the object toward another object.

enemy.lookAt(player);

---

## object.bounds()

Returns the object's bounding rectangle.

const bounds = player.bounds();

Result:

{
    x,
    y,
    width,
    height
}

---

## object.isInsideScreen()

Returns whether the object's bounds overlap the visible screen.

if (!player.isInsideScreen()) {
    player.destroy();
}

---

# Drawing objects

Objects have a built-in draw() method.

player.draw();

A typical update loop is:

update(dt) {
    Castiel.clear();

    player.draw();
    enemy.draw();
}

---

## object.touching(other)

Checks whether two objects are colliding.

if (player.touching(enemy)) {
    enemy.destroy();
}

Works with:

- rectangle vs rectangle
- rectangle vs circle
- circle vs rectangle
- circle vs circle

---

## object.moveTowards(target, speed, dt)

Moves an object toward another object.

enemy.moveTowards(
    player,
    100,
    dt
);

The object will not overshoot its target.

---

# Groups

Groups allow multiple objects to be managed together.

const enemies = Castiel.group();

enemies.add(enemy1);
enemies.add(enemy2);
enemies.add(enemy3);

---

## group.add(object)

Adds an object.

---

## group.remove(object)

Removes an object.

---

## group.clear()

Destroys all objects in the group and clears it.

---

## group.each(callback)

Runs a callback for every active object.

enemies.each(enemy => {
    enemy.moveTowards(
        player,
        50,
        dt
    );
});

---

## group.length

Returns the number of active objects.

console.log(enemies.length);

---

## group.all

Returns a copy of the group's object array.

const objects = enemies.all;

---

## Castiel.destroyAll()

Destroys all active Castiel objects.

Castiel.destroyAll();

---

# Movement

## Castiel.move(object, speed, dt)

Moves an object using:

- Arrow keys
- WASD

Castiel.move(
    player,
    200,
    dt
);

Diagonal movement is normalized so moving diagonally does not increase the player's speed.

---

## Castiel.moveTowards(object, target, speed, dt)

Moves an object toward another object.

Castiel.moveTowards(
    enemy,
    player,
    100,
    dt
);

---

# Input

## Castiel.key(key)

Returns true while a key is held.

if (Castiel.key('Space')) {
    player.y -= 100 * dt;
}

Both keyboard key names and keyboard codes can be used.

Examples:

Castiel.key('a');
Castiel.key('A');
Castiel.key('ArrowLeft');
Castiel.key('KeyA');

---

## Castiel.keyPressed(key)

Returns true only on the frame the key was pressed.

if (Castiel.keyPressed('Enter')) {
    Castiel.log('Enter pressed');
}

---

## Castiel.keyReleased(key)

Returns true only on the frame the key was released.

if (Castiel.keyReleased('Space')) {
    Castiel.log('Space released');
}

---

## Castiel.mouse()

Returns the current mouse state.

const mouse = Castiel.mouse();

console.log(mouse.x);
console.log(mouse.y);
console.log(mouse.down);
console.log(mouse.pressed);
console.log(mouse.released);
console.log(mouse.button);

The returned object contains:

{
    x,
    y,
    down,
    pressed,
    released,
    button
}

---

## Castiel.mousePressed(button)

Checks whether the mouse was pressed during the current frame.

if (Castiel.mousePressed()) {
    Castiel.log('Mouse pressed');
}

Mouse buttons use standard browser button numbers:

0 = left
1 = middle
2 = right

Example:

if (Castiel.mousePressed(0)) {
    Castiel.log('Left click');
}

---

# Camera

Castiel 3.0 includes a built-in 2D camera.

---

## Camera position

Castiel.camera.x = 100;
Castiel.camera.y = 50;

---

## Camera zoom

Castiel.camera.zoom = 2;

A zoom of 2 displays the world at twice its normal size.

---

## Castiel.camera.follow(object, speed)

Makes the camera follow an object.

Castiel.camera.follow(
    player,
    5
);

A speed of 0 immediately centers the camera.

---

## Castiel.camera.stopFollowing()

Stops following an object.

Castiel.camera.stopFollowing();

---

## Castiel.camera.shake(duration, strength)

Adds screen shake.

Castiel.camera.shake(
    0.5,
    10
);

---

## Castiel.camera.reset()

Resets the camera.

Castiel.camera.reset();

This restores:

x = 0
y = 0
zoom = 1

and stops camera following.

---

# Timers

Castiel provides frame-independent timers.

## Castiel.every(seconds, callback)

Runs a callback repeatedly.

Castiel.every(1, () => {
    Castiel.log('One second passed');
});

The returned timer can be controlled:

const timer = Castiel.every(1, () => {
    Castiel.log('Tick');
});

timer.stop();

Restart it with:

timer.restart();

---

## Castiel.after(seconds, callback)

Runs a callback once after a delay.

Castiel.after(2, () => {
    Castiel.log('Two seconds passed');
});

The timer can be cancelled:

const timer = Castiel.after(5, () => {
    Castiel.log('This may never run');
});

timer.stop();

---

# Math

## Castiel.clamp(value, min, max)

Limits a value.

const health =
    Castiel.clamp(
        health,
        0,
        100
    );

---

## Castiel.lerp(a, b, t)

Linearly interpolates between two values.

const x =
    Castiel.lerp(
        player.x,
        target.x,
        0.1
    );

---

## Castiel.distance(x1, y1, x2, y2)

Returns the distance between two points.

---

## Castiel.angle(x1, y1, x2, y2)

Returns the angle between two points in degrees.

---

## Castiel.random(min, max)

Returns a random floating-point number.

const value =
    Castiel.random(0, 10);

---

## Castiel.randomInt(min, max)

Returns a random integer, including both endpoints.

const value =
    Castiel.randomInt(1, 6);

---

## Castiel.randomChoice(array)

Returns a random item from an array.

const enemy =
    Castiel.randomChoice([
        'tinky',
        'po',
        'dipsy'
    ]);

---

# Drawing

## Castiel.clear(color)

Clears the canvas.

Default:

#1e1e1e

Example:

Castiel.clear('#000000');

---

## Castiel.drawRect(...)

Draws a filled rectangle.

Castiel.drawRect(
    100,
    100,
    50,
    50,
    'red'
);

Optional parameters:

Castiel.drawRect(
    x,
    y,
    width,
    height,
    color,
    rotation,
    opacity
);

---

## Castiel.drawRoundedRect(...)

Draws a rounded rectangle.

Castiel.drawRoundedRect(
    100,
    100,
    200,
    100,
    12,
    '#716fee'
);

---

## Castiel.drawCircle(...)

Draws a filled circle.

Castiel.drawCircle(
    200,
    200,
    30,
    'red'
);

---

## Castiel.drawLine(...)

Draws a line.

Castiel.drawLine(
    0,
    0,
    300,
    200,
    'white',
    2
);

---

## Castiel.drawOutline(...)

Draws a rectangle outline.

Castiel.drawOutline(
    100,
    100,
    100,
    50,
    'white',
    2
);

---

## Castiel.text(...)

Draws text.

Castiel.text(
    'Hello Castiel',
    100,
    100,
    24,
    'white'
);

Parameters:

Castiel.text(
    text,
    x,
    y,
    size,
    color,
    align
);

Valid alignments include:

left
center
right

---

# Collision

## Castiel.rectCollide(a, b)

Checks rectangle-to-rectangle collision.

if (Castiel.rectCollide(
    player,
    wall
)) {
    // Collision
}

---

## Castiel.circleCircleCollide(a, b)

Checks circle-to-circle collision.

if (Castiel.circleCircleCollide(
    ball1,
    ball2
)) {
}

---

## Castiel.circleRectCollide(circle, rect)

Checks circle-to-rectangle collision.

if (Castiel.circleRectCollide(
    ball,
    wall
)) {
}

---

## Castiel.collide(a, b)

Automatically chooses the correct collision algorithm based on the object types.

if (Castiel.collide(
    player,
    enemy
)) {
}

---

## Castiel.pointInRect(x, y, rect)

Checks whether a point is inside a rectangle.

if (Castiel.pointInRect(
    mouse.x,
    mouse.y,
    button
)) {
}

---

## Castiel.pointInCircle(x, y, circle)

Checks whether a point is inside a circle.

if (Castiel.pointInCircle(
    mouse.x,
    mouse.y,
    target
)) {
}

---

# Images

## Castiel.image(src)

Creates an image immediately.

const image =
    Castiel.image(
        'player.png'
    );

---

## Castiel.loadImage(src)

Asynchronously loads an image.

const image =
    await Castiel.loadImage(
        'player.png'
    );

Example:

Castiel.game({
    async init() {
        this.playerImage =
            await Castiel.loadImage(
                'player.png'
            );
    },

    update(dt) {
        Castiel.clear();

        if (this.playerImage) {
            Castiel.drawImage(
                this.playerImage,
                100,
                100
            );
        }
    }
});

---

## Castiel.drawImage(...)

Draws an image.

Castiel.drawImage(
    image,
    100,
    100,
    64,
    64
);

Optional parameters:

Castiel.drawImage(
    image,
    x,
    y,
    width,
    height,
    opacity,
    rotation
);

Width and height may be omitted to use the image's native dimensions.

---

# Audio

## Castiel.sound(src)

Creates a sound object.

const music =
    Castiel.sound(
        'music.ogg'
    );

---

## Sound volume

music.volume = 0.5;

Volume ranges from 0 to 1.

---

## Sound looping

music.loop = true;

---

## sound.play(volume)

Plays the sound from the beginning.

music.play();

or:

music.play(0.5);

---

## sound.stop()

Stops playback and resets the sound.

music.stop();

---

## sound.pause()

Pauses playback.

music.pause();

---

## sound.resume()

Continues playback.

music.resume();

---

# Host file access

When Castiel is running through the desktop editor, the SDK can communicate with the Castiel host.

## Castiel.write(path, content)

Creates or overwrites a file.

Castiel.write(
    'save.txt',
    'Hello!'
);

Returns true on success.

If the Castiel host is unavailable, it returns false.

---

## Castiel.read(path)

Reads a file.

const save =
    Castiel.read(
        'save.txt'
    );

Returns an empty string if the host is unavailable or the read fails.

---

# Logging

## Castiel.log(message)

Logs a message to the browser console and forwards it to the Castiel host when available.

Castiel.log(
    'Player spawned'
);

---

## Castiel.error(message)

Logs an error and forwards it to the Castiel host.

Castiel.error(
    'Could not load level'
);

---

# Complete example

Castiel.game({
    async init() {
        this.player = Castiel.rect(
            300,
            200,
            40,
            40,
            '#716fee'
        );

        this.player.tag = 'player';

        this.enemy = Castiel.circle(
            600,
            300,
            25,
            'red'
        );

        this.score = 0;

        Castiel.camera.follow(
            this.player,
            5
        );
    },

    update(dt) {
        Castiel.clear();

        Castiel.move(
            this.player,
            200,
            dt
        );

        this.enemy.moveTowards(
            this.player,
            50,
            dt
        );

        if (
            this.player.touching(
                this.enemy
            )
        ) {
            Castiel.camera.shake(
                0.2,
                8
            );

            this.score++;
        }

        this.player.draw();
        this.enemy.draw();

        Castiel.text(
            `Score: ${this.score}`,
            20,
            40,
            24,
            'white'
        );
    }
});

---

# SDK version

The current Castiel SDK is:

3.0.0

The SDK exposes its version through:

Castiel.version

Example:

console.log(
    Castiel.version
);

The Castiel editor can detect older SDK versions and SDK files that differ from the official Castiel 3.0 SDK template.

---

# Error handling and best practices

### Use delta time

For movement and time-based behavior, use dt:

player.x += 200 * dt;

instead of moving by a fixed amount every frame.

### Keep update() lightweight

Avoid expensive or blocking operations inside update().

### Use async init() for asset loading

async init() {
    this.image =
        await Castiel.loadImage(
            'player.png'
        );
}

### Check assets before drawing

if (this.image) {
    Castiel.drawImage(
        this.image,
        100,
        100
    );
}

### Destroy unused objects

enemy.destroy();

or:

Castiel.destroyAll();

### Use groups for collections

this.enemies = Castiel.group();

This makes it easier to update and manage multiple objects.

---

# SDK compatibility

Castiel 3.0 is not API-compatible with older Castiel SDK versions in every area.

Older APIs such as:

Castiel.keyDown()
Castiel.loadAudio()
Castiel.playSound()
Castiel.createFile()
Castiel.readFile()
Castiel.Sprite

are not part of the Castiel 3.0 public API.

Use the current 3.0 equivalents documented above.

---

# Documentation

The complete HTML documentation is available at:

docs/castiel_sdk_documentation.html

The HTML documentation is standalone and can be copied into other repositories for distribution.

---

# Contributing

Contributions are welcome.

Open an issue or pull request for:

- Bug fixes
- SDK improvements
- Editor improvements
- Documentation fixes
- New helpers
- Compatibility fixes

Keep changes focused and document new public APIs.

---

# License

See LICENSE or the repository root for license information.