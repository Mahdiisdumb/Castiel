namespace Castiel
{
    public static class Documentation
    {
        public const string Html = @"<!DOCTYPE html>
<html lang='en'>
<head>
<meta charset='UTF-8'>
<meta name='viewport' content='width=device-width, initial-scale=1.0'>

<title>Castiel SDK 3.0</title>

<style>
* {
    box-sizing: border-box;
}

html,
body {
    margin: 0;
    padding: 0;
    background: #1e1e1e;
    color: #eeeeee;
    font-family: Consolas, 'Courier New', monospace;
}

body {
    padding: 35px;
}

main {
    max-width: 1050px;
    margin: auto;
}

h1 {
    font-size: 36px;
    margin-bottom: 5px;
}

h2 {
    margin-top: 48px;
    padding-bottom: 8px;
    border-bottom: 1px solid #3b3b3b;
}

h3 {
    margin-top: 28px;
    color: #dddddd;
}

h4 {
    margin-top: 20px;
    color: #bbbbbb;
}

p,
li {
    color: #c8c8c8;
    line-height: 1.6;
}

code {
    background: #2b2b2b;
    padding: 2px 5px;
    border-radius: 3px;
}

pre {
    background: #141414;
    border: 1px solid #333;
    border-radius: 6px;
    padding: 16px;
    overflow-x: auto;
    color: #eeeeee;
    line-height: 1.5;
}

.note {
    background: #252525;
    border-left: 4px solid #716fee;
    padding: 12px 16px;
    margin: 20px 0;
}

.warning {
    background: #252525;
    border-left: 4px solid #d6a84f;
    padding: 12px 16px;
    margin: 20px 0;
}

.api {
    color: #716fee;
    font-weight: bold;
}

table {
    width: 100%;
    border-collapse: collapse;
    margin-top: 15px;
}

th,
td {
    border: 1px solid #3a3a3a;
    padding: 9px;
    text-align: left;
}

th {
    background: #292929;
}

td {
    background: #202020;
}

tr:hover td {
    background: #252525;
}

ul {
    line-height: 1.7;
}

.small {
    color: #888;
    font-size: 13px;
}

footer {
    margin-top: 60px;
    padding-top: 20px;
    border-top: 1px solid #333;
    color: #777;
}
</style>
</head>

<body>
<main>

<h1>Castiel SDK</h1>

<p>
Castiel is the simple game scripting SDK for SDSG.
</p>

<p>
It exists so you can make games without writing browser
boilerplate, canvas setup, event listeners, animation loops,
or giant piles of JavaScript.
</p>

<div class='note'>
<strong>Castiel 3.0.0</strong><br>
Write the game. Castiel handles the boring shit.
</div>

<div class='note'>
<strong>3.0 is a real runtime upgrade.</strong><br>
Castiel now includes objects, groups, collision,
camera controls, timing, audio, images, fullscreen,
screen effects, math utilities, and game-state controls.
</div>

<h2>The Basic Idea</h2>

<p>
A Castiel game normally only needs one file:
<code>game.js</code>.
</p>

<pre><code>Castiel.game({
    init() {
        this.player =
            Castiel.rect(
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
});</code></pre>

<p>
You do not need to create the canvas.
You do not need <code>requestAnimationFrame()</code>.
You do not need to create keyboard listeners.
You do not need to build your own game loop.
</p>

<h2>Game</h2>

<h3>Castiel.game(definition)</h3>

<p>
Creates the game.
</p>

<pre><code>Castiel.game({
    init() {
        // Runs once.
    },

    update(dt) {
        // Runs every frame.
    },

    destroy() {
        // Runs when the game stops.
    }
});</code></pre>

<p>
<code>init()</code> may be asynchronous. Castiel waits for
an async <code>init()</code> to finish before starting the
game loop.
</p>

<pre><code>Castiel.game({
    async init() {
        this.image =
            await Castiel.loadImage(
                'player.png'
            );
    },

    update(dt) {
        // Starts after init finishes.
    }
});</code></pre>

<h3>dt</h3>

<p>
<code>dt</code> is the time since the previous frame in
seconds. Use it for movement and animation so your game
does not depend on frame rate.
</p>

<pre><code>player.x += 200 * dt;</code></pre>

<p>
Castiel limits extremely large frame times to prevent
physics and movement from exploding after a pause or lag spike.
</p>

<h3>Castiel.start()</h3>

<pre><code>Castiel.start();</code></pre>

<p>
Starts the game. Castiel normally starts automatically when
the page loads, so you usually do not need to call this.
</p>

<h3>Castiel.stop()</h3>

<pre><code>Castiel.stop();</code></pre>

<p>
Stops the game, clears active Castiel timers and objects,
and calls <code>destroy()</code>.
</p>

<h3>Castiel.restart()</h3>

<pre><code>Castiel.restart();</code></pre>

<p>
Stops the current game and reloads the game page.
</p>

<h3>Castiel.pause()</h3>

<pre><code>Castiel.pause();</code></pre>

<p>
Pauses the game update loop.
</p>

<h3>Castiel.resume()</h3>

<pre><code>Castiel.resume();</code></pre>

<p>
Resumes a paused game.
</p>

<h3>Castiel.paused()</h3>

<pre><code>if (Castiel.paused()) {
    Castiel.log('Game is paused');
}</code></pre>

<p>
Returns <code>true</code> if the game is paused.
</p>

<h3>Castiel.time()</h3>

<pre><code>const elapsed =
    Castiel.time();</code></pre>

<p>
Returns the amount of game time elapsed in seconds.
</p>

<h3>Castiel.deltaTime()</h3>

<pre><code>const dt =
    Castiel.deltaTime();</code></pre>

<p>
Returns the delta time of the current frame.
</p>

<h3>Castiel.fps()</h3>

<pre><code>Castiel.text(
    'FPS: ' + Castiel.fps(),
    10,
    25
);</code></pre>

<p>
Returns the current measured frames per second.
</p>

<h2>Objects</h2>

<p>
Castiel objects are lightweight game objects that provide
position, size, rendering, collision, movement helpers,
and other common game functionality.
</p>

<h3>Castiel.rect(x, y, width, height, color)</h3>

<pre><code>player = Castiel.rect(
    100,
    100,
    50,
    50,
    'red'
);</code></pre>

<h3>Castiel.circle(x, y, radius, color)</h3>

<pre><code>ball = Castiel.circle(
    300,
    200,
    25,
    'blue'
);</code></pre>

<h3>Object Properties</h3>

<table>
<tr>
<th>Property</th>
<th>Description</th>
</tr>

<tr>
<td>x</td>
<td>Horizontal position.</td>
</tr>

<tr>
<td>y</td>
<td>Vertical position.</td>
</tr>

<tr>
<td>width</td>
<td>Object width.</td>
</tr>

<tr>
<td>height</td>
<td>Object height.</td>
</tr>

<tr>
<td>radius</td>
<td>Circle radius.</td>
</tr>

<tr>
<td>color</td>
<td>Drawing color.</td>
</tr>

<tr>
<td>visible</td>
<td>Whether the object is drawn.</td>
</tr>

<tr>
<td>destroyed</td>
<td>Whether the object has been destroyed.</td>
</tr>

<tr>
<td>rotation</td>
<td>Rotation in degrees.</td>
</tr>

<tr>
<td>opacity</td>
<td>Transparency from 0 to 1.</td>
</tr>

<tr>
<td>tag</td>
<td>User-defined string for identifying the object.</td>
</tr>
</table>

<h3>object.draw()</h3>

<pre><code>player.draw();</code></pre>

<p>
Draws the object using its current properties.
</p>

<h3>object.destroy()</h3>

<pre><code>enemy.destroy();</code></pre>

<p>
Marks the object for destruction.
Castiel removes destroyed objects automatically.
</p>

<h3>object.touching(other)</h3>

<pre><code>if (player.touching(enemy)) {
    Castiel.restart();
}</code></pre>

<p>
Checks collision between supported Castiel objects.
Rectangle-to-rectangle, circle-to-circle, and
circle-to-rectangle collisions are supported.
</p>

<h3>object.bounds()</h3>

<pre><code>const bounds =
    player.bounds();

console.log(bounds.x);
console.log(bounds.y);
console.log(bounds.width);
console.log(bounds.height);</code></pre>

<h3>object.setPosition(x, y)</h3>

<pre><code>player.setPosition(
    300,
    200
);</code></pre>

<p>
Changes the object's position and returns the object.
This allows chaining.
</p>

<h3>object.setSize(width, height)</h3>

<pre><code>player.setSize(
    80,
    80
);</code></pre>

<h3>object.setColor(color)</h3>

<pre><code>player.setColor(
    '#716fee'
);</code></pre>

<h3>object.setOpacity(value)</h3>

<pre><code>player.setOpacity(0.5);</code></pre>

<p>
Opacity ranges from <code>0</code> to <code>1</code>.
</p>

<h3>object.distanceTo(other)</h3>

<pre><code>const distance =
    player.distanceTo(enemy);</code></pre>

<p>
Returns the distance between the two objects' positions.
</p>

<h3>object.angleTo(other)</h3>

<pre><code>const angle =
    player.angleTo(enemy);</code></pre>

<p>
Returns the angle from the object to another object in degrees.
</p>

<h3>object.lookAt(other)</h3>

<pre><code>enemy.lookAt(player);</code></pre>

<p>
Rotates the object toward another object.
</p>

<h3>object.isInsideScreen()</h3>

<pre><code>if (!enemy.isInsideScreen()) {
    enemy.destroy();
}</code></pre>

<p>
Checks whether the object's bounds overlap the visible screen.
</p>

<h2>Groups</h2>

<p>
Use groups instead of manually maintaining arrays of game
objects.
</p>

<pre><code>const enemies =
    Castiel.group();

enemies.add(
    Castiel.rect(
        100,
        50,
        40,
        40,
        'green'
    )
);

enemies.each(enemy => {
    enemy.moveTowards(
        player,
        100,
        dt
    );

    enemy.draw();
});</code></pre>

<h3>group.add(object)</h3>

<p>
Adds an object to the group.
The same object will not be added twice.
</p>

<h3>group.remove(object)</h3>

<p>
Removes an object from the group.
</p>

<h3>group.clear()</h3>

<p>
Destroys all objects in the group and empties it.
</p>

<h3>group.each(callback)</h3>

<p>
Runs the callback for every living object in the group.
</p>

<h3>group.length</h3>

<pre><code>console.log(
    enemies.length
);</code></pre>

<p>
Returns the number of living objects in the group.
</p>

<h3>group.all</h3>

<pre><code>const objects =
    enemies.all;</code></pre>

<p>
Returns a copy of the group's object list.
</p>

<h3>Castiel.destroyAll()</h3>

<pre><code>Castiel.destroyAll();</code></pre>

<p>
Destroys every Castiel object currently managed by the engine.
</p>

<h2>Input</h2>

<h3>Castiel.key(key)</h3>

<p>
Returns <code>true</code> while a key is held.
</p>

<pre><code>if (Castiel.key('ArrowLeft')) {
    player.x -= 200 * dt;
}</code></pre>

<p>
Keyboard input accepts both JavaScript key names and key codes.
</p>

<pre><code>ArrowUp
ArrowDown
ArrowLeft
ArrowRight
Space
Enter
KeyW
KeyA
KeyS
KeyD</code></pre>

<h3>Castiel.keyPressed(key)</h3>

<p>
Returns <code>true</code> for one frame when a key is pressed.
</p>

<pre><code>if (Castiel.keyPressed('Space')) {
    shoot();
}</code></pre>

<h3>Castiel.keyReleased(key)</h3>

<p>
Returns <code>true</code> for one frame when a key is released.
</p>

<pre><code>if (Castiel.keyReleased('Space')) {
    Castiel.log('Released');
}</code></pre>

<h3>Castiel.mouse()</h3>

<pre><code>const mouse =
    Castiel.mouse();

mouse.x
mouse.y
mouse.down
mouse.pressed
mouse.released
mouse.button</code></pre>

<p>
Mouse coordinates are relative to the game canvas.
</p>

<table>
<tr>
<th>button</th>
<th>Mouse button</th>
</tr>

<tr>
<td>0</td>
<td>Left</td>
</tr>

<tr>
<td>1</td>
<td>Middle</td>
</tr>

<tr>
<td>2</td>
<td>Right</td>
</tr>
</table>

<h3>Castiel.mousePressed(button)</h3>

<pre><code>if (Castiel.mousePressed(0)) {
    shoot();
}</code></pre>

<p>
Returns true when the specified mouse button was pressed
during the current frame.
If no button is provided, it checks for any mouse press.
</p>

<h2>Movement</h2>

<h3>Castiel.move(object, speed, dt)</h3>

<p>
Uses WASD and arrow keys to move an object.
Diagonal movement is normalized so moving diagonally does
not make the object move faster.
</p>

<pre><code>Castiel.move(
    player,
    200,
    dt
);</code></pre>

<h3>Castiel.moveTowards(object, target, speed, dt)</h3>

<pre><code>Castiel.moveTowards(
    enemy,
    player,
    100,
    dt
);</code></pre>

<p>
Objects also expose the same functionality directly:
</p>

<pre><code>enemy.moveTowards(
    player,
    100,
    dt
);</code></pre>

<h2>Timing</h2>

<h3>Castiel.every(seconds, callback)</h3>

<p>
Runs a callback repeatedly.
Returns a timer object that can be stopped or restarted.
</p>

<pre><code>const timer =
    Castiel.every(
        1,
        () => {
            spawnEnemy();
        }
    );

timer.stop();</code></pre>

<h3>timer.restart()</h3>

<pre><code>timer.restart();</code></pre>

<p>
Restarts a stopped repeating timer.
</p>

<h3>Castiel.after(seconds, callback)</h3>

<p>
Runs a callback once after the specified delay.
</p>

<pre><code>Castiel.after(2, () => {
    Castiel.log(
        'Two seconds passed.'
    );
});</code></pre>

<h2>Drawing</h2>

<h3>Castiel.clear(color)</h3>

<pre><code>Castiel.clear();

Castiel.clear(
    'black'
);</code></pre>

<h3>Castiel.drawRect()</h3>

<pre><code>Castiel.drawRect(
    100,
    100,
    50,
    50,
    'red'
);</code></pre>

<p>
Optional rotation and opacity can also be supplied.
</p>

<pre><code>Castiel.drawRect(
    100,
    100,
    50,
    50,
    'red',
    45,
    0.5
);</code></pre>

<h3>Castiel.drawRoundedRect()</h3>

<pre><code>Castiel.drawRoundedRect(
    100,
    100,
    200,
    80,
    12,
    '#716fee'
);</code></pre>

<h3>Castiel.drawCircle()</h3>

<pre><code>Castiel.drawCircle(
    100,
    100,
    25,
    'blue'
);</code></pre>

<h3>Castiel.drawLine()</h3>

<pre><code>Castiel.drawLine(
    0,
    0,
    300,
    200,
    'white',
    2
);</code></pre>

<h3>Castiel.drawOutline()</h3>

<pre><code>Castiel.drawOutline(
    100,
    100,
    50,
    50,
    'white',
    2
);</code></pre>

<h3>Castiel.text()</h3>

<pre><code>Castiel.text(
    'Score: 100',
    20,
    30,
    20,
    'white'
);</code></pre>

<p>
The final argument can specify text alignment.
</p>

<pre><code>Castiel.text(
    'CENTER',
    Castiel.width() / 2,
    50,
    24,
    'white',
    'center'
);</code></pre>

<h2>Collision</h2>

<h3>Castiel.collide(a, b)</h3>

<pre><code>if (
    Castiel.collide(
        player,
        enemy
    )
) {
    enemy.destroy();
}</code></pre>

<p>
Automatically selects the correct collision method based
on the object types.
</p>

<h3>Castiel.rectCollide(a, b)</h3>

<pre><code>if (
    Castiel.rectCollide(
        player,
        enemy
    )
) {
    enemy.destroy();
}</code></pre>

<h3>Castiel.circleCircleCollide(a, b)</h3>

<pre><code>if (
    Castiel.circleCircleCollide(
        ball,
        enemyBall
    )
) {
    Castiel.log('Hit');
}</code></pre>

<h3>Castiel.circleRectCollide(circle, rect)</h3>

<pre><code>if (
    Castiel.circleRectCollide(
        ball,
        wall
    )
) {
    Castiel.log('Hit wall');
}</code></pre>

<h3>Castiel.pointInRect(x, y, rect)</h3>

<pre><code>const mouse =
    Castiel.mouse();

if (
    Castiel.pointInRect(
        mouse.x,
        mouse.y,
        button
    )
) {
    Castiel.log(
        'Mouse is inside button'
    );
}</code></pre>

<h3>Castiel.pointInCircle(x, y, circle)</h3>

<pre><code>const mouse =
    Castiel.mouse();

if (
    Castiel.pointInCircle(
        mouse.x,
        mouse.y,
        ball
    )
) {
    Castiel.log(
        'Mouse is inside circle'
    );
}</code></pre>

<h2>Math</h2>

<h3>Castiel.random(min, max)</h3>

<pre><code>const x =
    Castiel.random(
        0,
        Castiel.width()
    );</code></pre>

<p>
Returns a random decimal between the supplied values.
</p>

<h3>Castiel.randomInt(min, max)</h3>

<pre><code>const enemyCount =
    Castiel.randomInt(
        3,
        10
    );</code></pre>

<p>
Returns a random integer, including both endpoints.
</p>

<h3>Castiel.randomChoice(array)</h3>

<pre><code>const color =
    Castiel.randomChoice([
        'red',
        'green',
        'blue'
    ]);</code></pre>

<h3>Castiel.clamp(value, min, max)</h3>

<pre><code>player.x =
    Castiel.clamp(
        player.x,
        0,
        Castiel.width() -
        player.width
    );</code></pre>

<h3>Castiel.lerp(a, b, t)</h3>

<pre><code>camera.x =
    Castiel.lerp(
        camera.x,
        target.x,
        0.1
    );</code></pre>

<h3>Castiel.distance(x1, y1, x2, y2)</h3>

<pre><code>const distance =
    Castiel.distance(
        player.x,
        player.y,
        enemy.x,
        enemy.y
    );</code></pre>

<h3>Castiel.angle(x1, y1, x2, y2)</h3>

<pre><code>const angle =
    Castiel.angle(
        player.x,
        player.y,
        enemy.x,
        enemy.y
    );</code></pre>

<p>
Returns the angle in degrees.
</p>

<h2>Camera</h2>

<p>
The Castiel camera controls the view of the game world.
</p>

<h3>Castiel.camera.x</h3>

<pre><code>Castiel.camera.x = 100;</code></pre>

<h3>Castiel.camera.y</h3>

<pre><code>Castiel.camera.y = 200;</code></pre>

<h3>Castiel.camera.zoom</h3>

<pre><code>Castiel.camera.zoom = 2;</code></pre>

<p>
A zoom of <code>1</code> is normal size.
A zoom greater than <code>1</code> zooms in.
</p>

<h3>Castiel.camera.follow(object, speed)</h3>

<pre><code>Castiel.camera.follow(
    player,
    5
);</code></pre>

<p>
Makes the camera follow an object.
A speed of <code>0</code> makes the camera follow instantly.
</p>

<h3>Castiel.camera.stopFollowing()</h3>

<pre><code>Castiel.camera.stopFollowing();</code></pre>

<h3>Castiel.camera.reset()</h3>

<pre><code>Castiel.camera.reset();</code></pre>

<p>
Resets camera position, zoom, and following.
</p>

<h3>Castiel.camera.shake(duration, strength)</h3>

<pre><code>Castiel.camera.shake(
    0.25,
    8
);</code></pre>

<p>
Applies a temporary screen shake.
</p>

<h2>Images</h2>

<h3>Castiel.image(src)</h3>

<pre><code>const image =
    Castiel.image(
        'player.png'
    );</code></pre>

<p>
Creates an image immediately.
Use <code>loadImage()</code> when you need to wait for loading.
</p>

<h3>Castiel.loadImage(src)</h3>

<pre><code>let playerImage;

async init() {
    playerImage =
        await Castiel.loadImage(
            'player.png'
        );
}</code></pre>

<h3>Castiel.drawImage()</h3>

<pre><code>Castiel.drawImage(
    playerImage,
    100,
    100,
    64,
    64
);</code></pre>

<p>
Width and height are optional.
Rotation and opacity can also be supplied.
</p>

<pre><code>Castiel.drawImage(
    playerImage,
    100,
    100,
    64,
    64,
    0.8,
    45
);</code></pre>

<h2>Audio</h2>

<h3>Castiel.sound(src)</h3>

<pre><code>const shootSound =
    Castiel.sound(
        'shoot.wav'
    );</code></pre>

<h3>sound.play(volume)</h3>

<pre><code>shootSound.play();

shootSound.play(0.5);</code></pre>

<p>
Volume ranges from <code>0</code> to <code>1</code>.
</p>

<h3>sound.stop()</h3>

<pre><code>shootSound.stop();</code></pre>

<h3>sound.pause()</h3>

<pre><code>shootSound.pause();</code></pre>

<h3>sound.resume()</h3>

<pre><code>shootSound.resume();</code></pre>

<h3>sound.volume</h3>

<pre><code>shootSound.volume = 0.25;</code></pre>

<h3>sound.loop</h3>

<pre><code>shootSound.loop = true;</code></pre>

<h2>Screen</h2>

<h3>Castiel.width()</h3>

<pre><code>const center =
    Castiel.width() / 2;</code></pre>

<h3>Castiel.height()</h3>

<pre><code>const center =
    Castiel.height() / 2;</code></pre>

<h3>Castiel.fullscreen()</h3>

<pre><code>Castiel.fullscreen();</code></pre>

<p>
Attempts to enter fullscreen mode.
The browser may require this to happen from a user action.
</p>

<h3>Castiel.exitFullscreen()</h3>

<pre><code>Castiel.exitFullscreen();</code></pre>

<h3>Castiel.isFullscreen()</h3>

<pre><code>if (Castiel.isFullscreen()) {
    Castiel.log(
        'Fullscreen'
    );
}</code></pre>

<h3>Castiel.setCursor(cursor)</h3>

<pre><code>Castiel.setCursor(
    'none'
);</code></pre>

<p>
Changes the cursor displayed over the game canvas.
</p>

<pre><code>Castiel.setCursor(
    'crosshair'
);</code></pre>

<h2>Files</h2>

<p>
Castiel can communicate with the desktop host for simple
file operations.
</p>

<div class='warning'>
<strong>Host access:</strong><br>
File operations require the Castiel desktop host.
They are not normal browser filesystem APIs.
If the host is unavailable, the operation fails safely.
</div>

<h3>Castiel.write(path, content)</h3>

<pre><code>Castiel.write(
    'save.txt',
    'score=100'
);</code></pre>

<p>
Returns <code>true</code> when the host accepts the request.
</p>

<h3>Castiel.read(path)</h3>

<pre><code>const save =
    Castiel.read(
        'save.txt'
    );</code></pre>

<p>
Returns the file contents or an empty string when the
host cannot provide the file.
</p>

<h2>Logging</h2>

<h3>Castiel.log(message)</h3>

<pre><code>Castiel.log(
    'Enemy spawned'
);</code></pre>

<p>
Writes a normal Castiel log message.
</p>

<h3>Castiel.error(message)</h3>

<pre><code>Castiel.error(
    'Could not load level'
);</code></pre>

<p>
Writes an error message.
</p>

<h2>Complete Example</h2>

<p>
This example uses several of the 3.0 systems together.
</p>

<pre><code>Castiel.game({
    async init() {
        this.player =
            Castiel.rect(
                300,
                400,
                40,
                40,
                '#716fee'
            );

        this.player.tag =
            'player';

        this.enemies =
            Castiel.group();

        this.score = 0;

        Castiel.camera.follow(
            this.player,
            5
        );

        Castiel.every(
            1,
            () => {
                const enemy =
                    Castiel.rect(
                        Castiel.random(
                            0,
                            Castiel.width() - 40
                        ),
                        0,
                        40,
                        40,
                        'red'
                    );

                enemy.tag =
                    'enemy';

                this.enemies.add(
                    enemy
                );
            }
        );
    },

    update(dt) {
        Castiel.clear(
            '#101014'
        );

        Castiel.move(
            this.player,
            250,
            dt
        );

        this.player.x =
            Castiel.clamp(
                this.player.x,
                0,
                Castiel.width() -
                this.player.width
            );

        this.player.y =
            Castiel.clamp(
                this.player.y,
                0,
                Castiel.height() -
                this.player.height
            );

        this.enemies.each(
            enemy => {
                enemy.moveTowards(
                    this.player,
                    100,
                    dt
                );

                enemy.lookAt(
                    this.player
                );

                enemy.draw();

                if (
                    enemy.touching(
                        this.player
                    )
                ) {
                    Castiel.camera.shake(
                        0.25,
                        8
                    );

                    Castiel.restart();
                }
            }
        );

        this.player.draw();

        Castiel.text(
            'FPS: ' +
            Castiel.fps(),
            15,
            25,
            18,
            'white'
        );
    },

    destroy() {
        Castiel.log(
            'Game stopped.'
        );
    }
});</code></pre>

<h2>What Castiel Handles For You</h2>

<table>
<tr>
<th>Without Castiel</th>
<th>With Castiel</th>
</tr>

<tr>
<td>getElementById()</td>
<td>Castiel objects</td>
</tr>

<tr>
<td>getContext('2d')</td>
<td>Castiel.drawRect()</td>
</tr>

<tr>
<td>requestAnimationFrame()</td>
<td>update(dt)</td>
</tr>

<tr>
<td>keydown listeners</td>
<td>Castiel.key()</td>
</tr>

<tr>
<td>keyup listeners</td>
<td>Castiel.keyReleased()</td>
</tr>

<tr>
<td>manual mouse listeners</td>
<td>Castiel.mouse()</td>
</tr>

<tr>
<td>manual object arrays</td>
<td>Castiel.group()</td>
</tr>

<tr>
<td>setInterval()</td>
<td>Castiel.every()</td>
</tr>

<tr>
<td>setTimeout()</td>
<td>Castiel.after()</td>
</tr>

<tr>
<td>Math.random()</td>
<td>Castiel.random()</td>
</tr>

<tr>
<td>Math.sqrt() distance code</td>
<td>Castiel.distance()</td>
</tr>

<tr>
<td>manual collision math</td>
<td>object.touching()</td>
</tr>

<tr>
<td>manual movement math</td>
<td>Castiel.move()</td>
</tr>

<tr>
<td>camera transform code</td>
<td>Castiel.camera</td>
</tr>

<tr>
<td>canvas fullscreen code</td>
<td>Castiel.fullscreen()</td>
</tr>

<tr>
<td>manual image loading</td>
<td>Castiel.loadImage()</td>
</tr>

<tr>
<td>HTML Audio API boilerplate</td>
<td>Castiel.sound()</td>
</tr>
</table>

<div class='note'>
<strong>Rule:</strong><br>
If you find yourself writing browser boilerplate inside a
Castiel game, check the SDK first. Castiel probably already
has a simpler way to do it.
</div>

<h2>Version</h2>

<p>
<strong>Castiel SDK 3.0.0</strong>
</p>

<p>
SDSG Toolkit.
</p>

<footer>
Castiel SDK 3.0.0 — SDSG Toolkit
</footer>

</main>
</body>
</html>";
    }
}