namespace Castiel
{
    static class Templates
    {
        public const string RunHtml = @"<!DOCTYPE html>
<html lang='en'>
<head>
<meta charset='UTF-8'>
<meta name='viewport' content='width=device-width, initial-scale=1.0'>
<title>Castiel Game</title>
<link rel='stylesheet' href='style.css'>
<script src='sdk.js'></script>
<script src='game.js'></script>
</head>
<body>
<canvas id='game'></canvas>
</body>
</html>";

        public const string StyleCss = @"html, body {
    width: 100%;
    height: 100%;
    margin: 0;
    padding: 0;
    overflow: hidden;
    background: #1e1e1e;
}

canvas {
    display: block;
    width: 100vw;
    height: 100vh;
    outline: none;
    cursor: default;
}";

        public const string GameJs = @"Castiel.game({
    async init() {
        this.player = Castiel.rect(
            300,
            200,
            40,
            40,
            '#716fee'
        );

        this.player.tag = 'player';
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
});";

        public const string SdkJs = @"(() => {
    'use strict';

    const host =
        window.chrome?.webview?.hostObjects?.CastielHost ?? null;

    const Castiel = {
        version: '3.0.0',

        _game: null,
        _running: false,
        _paused: false,
        _initialized: false,

        _lastTime: 0,
        _frame: 0,
        _deltaTime: 0,
        _elapsed: 0,
        _fps: 0,
        _fpsFrames: 0,
        _fpsTime: 0,

        _canvas: null,
        _ctx: null,

        _width: 0,
        _height: 0,

        _keys: Object.create(null),
        _pressed: Object.create(null),
        _released: Object.create(null),

        _mouse: {
            x: 0,
            y: 0,
            down: false,
            pressed: false,
            released: false,
            button: -1
        },

        _inputReady: false,

        _timers: [],
        _objects: [],

        _camera: {
            x: 0,
            y: 0,
            zoom: 1,
            target: null,
            followSpeed: 0
        },

        _screenShake: {
            time: 0,
            strength: 0
        },

        camera: {
            get x() {
                return Castiel._camera.x;
            },

            set x(value) {
                Castiel._camera.x =
                    Number(value) || 0;
            },

            get y() {
                return Castiel._camera.y;
            },

            set y(value) {
                Castiel._camera.y =
                    Number(value) || 0;
            },

            get zoom() {
                return Castiel._camera.zoom;
            },

            set zoom(value) {
                Castiel._camera.zoom =
                    Math.max(
                        0.01,
                        Number(value) || 1
                    );
            },

            follow(object, speed = 0) {
                Castiel._camera.target = object;
                Castiel._camera.followSpeed =
                    Math.max(0, speed);
            },

            stopFollowing() {
                Castiel._camera.target = null;
            },

            shake(duration, strength = 5) {
                Castiel._screenShake.time =
                    Math.max(
                        Castiel._screenShake.time,
                        Number(duration) || 0
                    );

                Castiel._screenShake.strength =
                    Math.max(
                        Castiel._screenShake.strength,
                        Number(strength) || 0
                    );
            },

            reset() {
                Castiel._camera.x = 0;
                Castiel._camera.y = 0;
                Castiel._camera.zoom = 1;
                Castiel._camera.target = null;
            }
        },

        game(definition) {
            if (
                !definition ||
                typeof definition !== 'object'
            ) {
                Castiel.error(
                    'Invalid game definition.'
                );

                return false;
            }

            if (
                typeof definition.update !==
                'function'
            ) {
                Castiel.error(
                    'Castiel.game requires update(dt).'
                );

                return false;
            }

            Castiel._game = definition;

            return true;
        },

        async start() {
            if (Castiel._running) {
                return;
            }

            Castiel._canvas =
                document.getElementById('game');

            if (!Castiel._canvas) {
                Castiel.error(
                    'Castiel could not find #game.'
                );

                return;
            }

            Castiel._ctx =
                Castiel._canvas.getContext('2d');

            if (!Castiel._ctx) {
                Castiel.error(
                    'Castiel could not create a 2D canvas context.'
                );

                return;
            }

            Castiel._setupInput();
            Castiel._resize();

            window.addEventListener(
                'resize',
                Castiel._resize
            );

            Castiel._running = true;
            Castiel._paused = false;
            Castiel._lastTime =
                performance.now();

            try {
                const init =
                    Castiel._game?.init;

                if (typeof init === 'function') {
                    await init.call(
                        Castiel._game
                    );
                }
            }
            catch (error) {
                Castiel._handleError(error);
            }

            if (!Castiel._running) {
                return;
            }

            Castiel._frame =
                requestAnimationFrame(
                    Castiel._loop
                );
        },

        stop() {
            if (!Castiel._running) {
                return;
            }

            Castiel._running = false;
            Castiel._paused = false;

            cancelAnimationFrame(
                Castiel._frame
            );

            window.removeEventListener(
                'resize',
                Castiel._resize
            );

            Castiel._timers.length = 0;
            Castiel._objects.length = 0;

            try {
                Castiel._game?.destroy?.call(
                    Castiel._game
                );
            }
            catch (error) {
                Castiel._handleError(error);
            }
        },

        restart() {
            Castiel.stop();

            setTimeout(() => {
                location.reload();
            }, 0);
        },

        pause() {
            Castiel._paused = true;
        },

        resume() {
            if (!Castiel._running) {
                return;
            }

            Castiel._paused = false;
            Castiel._lastTime =
                performance.now();
        },

        paused() {
            return Castiel._paused;
        },

        time() {
            return Castiel._elapsed;
        },

        deltaTime() {
            return Castiel._deltaTime;
        },

        fps() {
            return Castiel._fps;
        },

        _loop(time) {
            if (!Castiel._running) {
                return;
            }

            let dt =
                (time - Castiel._lastTime) / 1000;

            Castiel._lastTime = time;

            dt = Math.min(
                Math.max(dt, 0),
                0.1
            );

            Castiel._deltaTime = dt;

            if (!Castiel._paused) {
                Castiel._elapsed += dt;

                Castiel._updateFPS(dt);
                Castiel._updateCamera(dt);
                Castiel._updateShake(dt);
                Castiel._updateTimers(dt);
                Castiel._updateObjects();

                try {
                    Castiel._game?.update?.call(
                        Castiel._game,
                        dt
                    );
                }
                catch (error) {
                    Castiel._handleError(error);
                }
            }

            Castiel._pressed =
                Object.create(null);

            Castiel._released =
                Object.create(null);

            Castiel._mouse.pressed = false;
            Castiel._mouse.released = false;

            Castiel._frame =
                requestAnimationFrame(
                    Castiel._loop
                );
        },

        _updateFPS(dt) {
            Castiel._fpsFrames++;
            Castiel._fpsTime += dt;

            if (Castiel._fpsTime >= 0.5) {
                Castiel._fps =
                    Math.round(
                        Castiel._fpsFrames /
                        Castiel._fpsTime
                    );

                Castiel._fpsFrames = 0;
                Castiel._fpsTime = 0;
            }
        },

        _resize() {
            if (!Castiel._canvas ||
                !Castiel._ctx) {
                return;
            }

            const rect =
                Castiel._canvas
                    .getBoundingClientRect();

            const dpr =
                window.devicePixelRatio || 1;

            Castiel._canvas.width =
                Math.max(
                    1,
                    Math.floor(
                        rect.width * dpr
                    )
                );

            Castiel._canvas.height =
                Math.max(
                    1,
                    Math.floor(
                        rect.height * dpr
                    )
                );

            Castiel._ctx.setTransform(
                dpr,
                0,
                0,
                dpr,
                0,
                0
            );

            Castiel._width = rect.width;
            Castiel._height = rect.height;
        },

        width() {
            return Castiel._width;
        },

        height() {
            return Castiel._height;
        },

        fullscreen() {
            const element =
                document.documentElement;

            const promise =
                element.requestFullscreen?.();

            promise?.catch?.(
                error => Castiel._handleError(error)
            );

            return promise;
        },

        exitFullscreen() {
            if (document.fullscreenElement) {
                const promise =
                    document.exitFullscreen?.();

                promise?.catch?.(
                    error => Castiel._handleError(error)
                );

                return promise;
            }
        },

        isFullscreen() {
            return !!document.fullscreenElement;
        },

        setCursor(cursor = 'default') {
            if (Castiel._canvas) {
                Castiel._canvas.style.cursor =
                    String(cursor);
            }
        },

        /*
         * Input
         */

        _setupInput() {
            if (Castiel._inputReady) {
                return;
            }

            Castiel._inputReady = true;

            window.addEventListener(
                'keydown',
                event => {
                    if (!Castiel._keys[event.key]) {
                        Castiel._pressed[event.key] = true;
                    }

                    if (!Castiel._keys[event.code]) {
                        Castiel._pressed[event.code] = true;
                    }

                    Castiel._keys[event.key] = true;
                    Castiel._keys[event.code] = true;
                }
            );

            window.addEventListener(
                'keyup',
                event => {
                    Castiel._keys[event.key] = false;
                    Castiel._keys[event.code] = false;

                    Castiel._released[event.key] = true;
                    Castiel._released[event.code] = true;
                }
            );

            Castiel._canvas.addEventListener(
                'mousemove',
                event => {
                    const rect =
                        Castiel._canvas
                            .getBoundingClientRect();

                    Castiel._mouse.x =
                        event.clientX - rect.left;

                    Castiel._mouse.y =
                        event.clientY - rect.top;
                }
            );

            Castiel._canvas.addEventListener(
                'mousedown',
                event => {
                    Castiel._mouse.down = true;
                    Castiel._mouse.pressed = true;
                    Castiel._mouse.button =
                        event.button;
                }
            );

            Castiel._canvas.addEventListener(
                'mouseup',
                event => {
                    Castiel._mouse.down = false;
                    Castiel._mouse.released = true;
                    Castiel._mouse.button = -1;
                }
            );

            Castiel._canvas.addEventListener(
                'mouseleave',
                () => {
                    Castiel._mouse.x = -1;
                    Castiel._mouse.y = -1;
                }
            );

            window.addEventListener(
                'blur',
                () => {
                    Castiel._keys =
                        Object.create(null);

                    Castiel._pressed =
                        Object.create(null);

                    Castiel._released =
                        Object.create(null);

                    Castiel._mouse.down = false;
                    Castiel._mouse.pressed = false;
                    Castiel._mouse.released = false;
                    Castiel._mouse.button = -1;
                }
            );
        },

        key(key) {
            return !!Castiel._keys[key];
        },

        keyPressed(key) {
            return !!Castiel._pressed[key];
        },

        keyReleased(key) {
            return !!Castiel._released[key];
        },

        mouse() {
            return {
                x: Castiel._mouse.x,
                y: Castiel._mouse.y,
                down: Castiel._mouse.down,
                pressed: Castiel._mouse.pressed,
                released: Castiel._mouse.released,
                button: Castiel._mouse.button
            };
        },

        mousePressed(button = null) {
            if (button === null) {
                return Castiel._mouse.pressed;
            }

            return (
                Castiel._mouse.pressed &&
                Castiel._mouse.button === button
            );
        },

        /*
         * Objects
         */

        _createBaseObject(type) {
            return {
                type,

                visible: true,
                destroyed: false,

                color: 'white',
                rotation: 0,
                opacity: 1,
                tag: '',

                destroy() {
                    this.destroyed = true;
                },

                setPosition(x, y) {
                    this.x = x;
                    this.y = y;
                    return this;
                },

                setSize(width, height) {
                    this.width = width;
                    this.height = height;
                    return this;
                },

                setColor(color) {
                    this.color = color;
                    return this;
                },

                setOpacity(opacity) {
                    this.opacity =
                        Castiel.clamp(
                            Number(opacity) || 0,
                            0,
                            1
                        );

                    return this;
                },

                distanceTo(other) {
                    return Castiel.distance(
                        this.x,
                        this.y,
                        other.x,
                        other.y
                    );
                },

                angleTo(other) {
                    return Castiel.angle(
                        this.x,
                        this.y,
                        other.x,
                        other.y
                    );
                },

                lookAt(other) {
                    this.rotation =
                        this.angleTo(other);

                    return this;
                },

                bounds() {
                    return {
                        x: this.x,
                        y: this.y,
                        width: this.width,
                        height: this.height
                    };
                },

                isInsideScreen() {
                    return Castiel.rectCollide(
                        this,
                        {
                            x: 0,
                            y: 0,
                            width: Castiel.width(),
                            height: Castiel.height()
                        }
                    );
                }
            };
        },

        rect(
            x,
            y,
            width,
            height,
            color = 'white'
        ) {
            const object =
                Castiel._createBaseObject(
                    'rect'
                );

            object.x = x;
            object.y = y;
            object.width = width;
            object.height = height;
            object.color = color;

            object.draw = function() {
                if (
                    !this.visible ||
                    this.destroyed
                ) {
                    return;
                }

                Castiel.drawRect(
                    this.x,
                    this.y,
                    this.width,
                    this.height,
                    this.color,
                    this.rotation,
                    this.opacity
                );
            };

            object.touching = function(other) {
                return Castiel.collide(
                    this,
                    other
                );
            };

            object.moveTowards =
                function(
                    target,
                    speed,
                    dt = 1 / 60
                ) {
                    Castiel.moveTowards(
                        this,
                        target,
                        speed,
                        dt
                    );

                    return this;
                };

            Castiel._objects.push(object);

            return object;
        },

        circle(
            x,
            y,
            radius,
            color = 'white'
        ) {
            const object =
                Castiel._createBaseObject(
                    'circle'
                );

            object.x = x;
            object.y = y;
            object.radius = radius;
            object.width = radius * 2;
            object.height = radius * 2;
            object.color = color;

            object.draw = function() {
                if (
                    !this.visible ||
                    this.destroyed
                ) {
                    return;
                }

                Castiel.drawCircle(
                    this.x,
                    this.y,
                    this.radius,
                    this.color,
                    this.opacity
                );
            };

            object.bounds = function() {
                return {
                    x: this.x - this.radius,
                    y: this.y - this.radius,
                    width: this.radius * 2,
                    height: this.radius * 2
                };
            };

            object.touching = function(other) {
                return Castiel.collide(
                    this,
                    other
                );
            };

            object.moveTowards =
                function(
                    target,
                    speed,
                    dt = 1 / 60
                ) {
                    Castiel.moveTowards(
                        this,
                        target,
                        speed,
                        dt
                    );

                    return this;
                };

            Castiel._objects.push(object);

            return object;
        },

        group() {
            const items = [];

            return {
                add(object) {
                    if (!object) {
                        return object;
                    }

                    if (!items.includes(object)) {
                        items.push(object);
                    }

                    return object;
                },

                remove(object) {
                    const index =
                        items.indexOf(object);

                    if (index !== -1) {
                        items.splice(index, 1);
                    }
                },

                clear() {
                    items.forEach(
                        object =>
                            object.destroy?.()
                    );

                    items.length = 0;
                },

                each(callback) {
                    items.slice().forEach(
                        object => {
                            if (
                                object &&
                                !object.destroyed
                            ) {
                                callback(object);
                            }
                        }
                    );
                },

                get length() {
                    return items.filter(
                        object =>
                            object &&
                            !object.destroyed
                    ).length;
                },

                get all() {
                    return items.slice();
                }
            };
        },

        destroyAll() {
            Castiel._objects.forEach(
                object =>
                    object.destroy?.()
            );

            Castiel._objects.length = 0;
        },

        _updateObjects() {
            Castiel._objects =
                Castiel._objects.filter(
                    object =>
                        object &&
                        !object.destroyed
                );
        },

        /*
         * Movement
         */

        move(
            object,
            speed,
            dt = 1 / 60
        ) {
            let x = 0;
            let y = 0;

            if (
                Castiel.key('ArrowLeft') ||
                Castiel.key('a') ||
                Castiel.key('A') ||
                Castiel.key('KeyA')
            ) {
                x -= 1;
            }

            if (
                Castiel.key('ArrowRight') ||
                Castiel.key('d') ||
                Castiel.key('D') ||
                Castiel.key('KeyD')
            ) {
                x += 1;
            }

            if (
                Castiel.key('ArrowUp') ||
                Castiel.key('w') ||
                Castiel.key('W') ||
                Castiel.key('KeyW')
            ) {
                y -= 1;
            }

            if (
                Castiel.key('ArrowDown') ||
                Castiel.key('s') ||
                Castiel.key('S') ||
                Castiel.key('KeyS')
            ) {
                y += 1;
            }

            if (x === 0 && y === 0) {
                return;
            }

            const length =
                Math.sqrt(
                    x * x +
                    y * y
                );

            x /= length;
            y /= length;

            object.x +=
                x * speed * dt;

            object.y +=
                y * speed * dt;
        },

        moveTowards(
            object,
            target,
            speed,
            dt = 1 / 60
        ) {
            if (!object || !target) {
                return;
            }

            const dx =
                target.x - object.x;

            const dy =
                target.y - object.y;

            const distance =
                Math.sqrt(
                    dx * dx +
                    dy * dy
                );

            if (
                distance <= 0.0001
            ) {
                return;
            }

            const amount =
                Math.min(
                    speed * dt,
                    distance
                );

            object.x +=
                (dx / distance) *
                amount;

            object.y +=
                (dy / distance) *
                amount;
        },

        /*
         * Timing
         */

        every(seconds, callback) {
            seconds =
                Math.max(
                    0.001,
                    Number(seconds) || 0
                );

            if (typeof callback !== 'function') {
                return {
                    stop() {}
                };
            }

            const timer = {
                time: seconds,
                interval: seconds,
                callback,
                active: true,
                repeating: true
            };

            Castiel._timers.push(timer);

            return {
                stop() {
                    timer.active = false;
                },

                restart() {
                    timer.time = timer.interval;
                    timer.active = true;
                }
            };
        },

        after(seconds, callback) {
            seconds =
                Math.max(
                    0,
                    Number(seconds) || 0
                );

            if (typeof callback !== 'function') {
                return {
                    stop() {}
                };
            }

            const timer = {
                time: seconds,
                interval: 0,
                callback,
                active: true,
                repeating: false
            };

            Castiel._timers.push(timer);

            return {
                stop() {
                    timer.active = false;
                }
            };
        },

        _updateTimers(dt) {
            Castiel._timers =
                Castiel._timers.filter(
                    timer =>
                        timer.active
                );

            for (
                const timer
                of Castiel._timers.slice()
            ) {
                if (!timer.active) {
                    continue;
                }

                timer.time -= dt;

                if (timer.time > 0) {
                    continue;
                }

                try {
                    timer.callback();
                }
                catch (error) {
                    Castiel._handleError(error);
                }

                if (timer.repeating) {
                    while (timer.time <= 0) {
                        timer.time +=
                            timer.interval;
                    }
                }
                else {
                    timer.active = false;
                }
            }

            Castiel._timers =
                Castiel._timers.filter(
                    timer =>
                        timer.active
                );
        },

        /*
         * Math
         */

        clamp(value, min, max) {
            return Math.max(
                min,
                Math.min(max, value)
            );
        },

        lerp(a, b, t) {
            return a +
                (b - a) *
                Castiel.clamp(t, 0, 1);
        },

        distance(
            x1,
            y1,
            x2,
            y2
        ) {
            const dx =
                x2 - x1;

            const dy =
                y2 - y1;

            return Math.sqrt(
                dx * dx +
                dy * dy
            );
        },

        angle(
            x1,
            y1,
            x2,
            y2
        ) {
            return Math.atan2(
                y2 - y1,
                x2 - x1
            ) * 180 / Math.PI;
        },

        random(min, max) {
            return Math.random() *
                (max - min) +
                min;
        },

        randomInt(min, max) {
            return Math.floor(
                Castiel.random(
                    min,
                    max + 1
                )
            );
        },

        randomChoice(array) {
            if (
                !Array.isArray(array) ||
                array.length === 0
            ) {
                return undefined;
            }

            return array[
                Castiel.randomInt(
                    0,
                    array.length - 1
                )
            ];
        },

        /*
         * Drawing
         */

        _beginObjectDraw(opacity = 1) {
            Castiel._ctx.save();
            Castiel._ctx.globalAlpha =
                Castiel.clamp(
                    opacity,
                    0,
                    1
                );

            Castiel._applyCamera();
        },

        _applyCamera() {
            let shakeX = 0;
            let shakeY = 0;

            if (
                Castiel._screenShake.time > 0
            ) {
                shakeX =
                    (Math.random() * 2 - 1) *
                    Castiel._screenShake.strength;

                shakeY =
                    (Math.random() * 2 - 1) *
                    Castiel._screenShake.strength;
            }

            Castiel._ctx.translate(
                -Castiel._camera.x +
                shakeX,
                -Castiel._camera.y +
                shakeY
            );

            Castiel._ctx.scale(
                Castiel._camera.zoom,
                Castiel._camera.zoom
            );
        },

        _updateCamera(dt) {
            const camera =
                Castiel._camera;

            if (
                !camera.target ||
                camera.target.destroyed
            ) {
                return;
            }

            const targetX =
                camera.target.x -
                Castiel.width() /
                2 /
                camera.zoom;

            const targetY =
                camera.target.y -
                Castiel.height() /
                2 /
                camera.zoom;

            if (
                camera.followSpeed <= 0
            ) {
                camera.x = targetX;
                camera.y = targetY;
                return;
            }

            camera.x =
                Castiel.lerp(
                    camera.x,
                    targetX,
                    Castiel.clamp(
                        camera.followSpeed * dt,
                        0,
                        1
                    )
                );

            camera.y =
                Castiel.lerp(
                    camera.y,
                    targetY,
                    Castiel.clamp(
                        camera.followSpeed * dt,
                        0,
                        1
                    )
                );
        },

        _updateShake(dt) {
            if (
                Castiel._screenShake.time <= 0
            ) {
                Castiel._screenShake.time = 0;
                Castiel._screenShake.strength = 0;
                return;
            }

            Castiel._screenShake.time -= dt;

            if (
                Castiel._screenShake.time <= 0
            ) {
                Castiel._screenShake.time = 0;
                Castiel._screenShake.strength = 0;
            }
        },

        clear(color = '#1e1e1e') {
            if (!Castiel._ctx) {
                return;
            }

            Castiel._ctx.save();

            Castiel._ctx.setTransform(
                window.devicePixelRatio || 1,
                0,
                0,
                window.devicePixelRatio || 1,
                0,
                0
            );

            Castiel._ctx.fillStyle = color;

            Castiel._ctx.fillRect(
                0,
                0,
                Castiel._width,
                Castiel._height
            );

            Castiel._ctx.restore();
        },

        drawRect(
            x,
            y,
            width,
            height,
            color = 'white',
            rotation = 0,
            opacity = 1
        ) {
            if (!Castiel._ctx) {
                return;
            }

            Castiel._beginObjectDraw(
                opacity
            );

            Castiel._ctx.translate(
                x + width / 2,
                y + height / 2
            );

            Castiel._ctx.rotate(
                rotation * Math.PI / 180
            );

            Castiel._ctx.fillStyle = color;

            Castiel._ctx.fillRect(
                -width / 2,
                -height / 2,
                width,
                height
            );

            Castiel._ctx.restore();
        },

        drawRoundedRect(
            x,
            y,
            width,
            height,
            radius = 8,
            color = 'white',
            opacity = 1
        ) {
            if (!Castiel._ctx) {
                return;
            }

            radius =
                Math.min(
                    radius,
                    width / 2,
                    height / 2
                );

            Castiel._beginObjectDraw(
                opacity
            );

            Castiel._ctx.fillStyle = color;

            Castiel._ctx.beginPath();

            Castiel._ctx.roundRect(
                x,
                y,
                width,
                height,
                radius
            );

            Castiel._ctx.fill();

            Castiel._ctx.restore();
        },

        drawCircle(
            x,
            y,
            radius,
            color = 'white',
            opacity = 1
        ) {
            if (!Castiel._ctx) {
                return;
            }

            Castiel._beginObjectDraw(
                opacity
            );

            Castiel._ctx.beginPath();

            Castiel._ctx.arc(
                x,
                y,
                radius,
                0,
                Math.PI * 2
            );

            Castiel._ctx.fillStyle = color;
            Castiel._ctx.fill();

            Castiel._ctx.restore();
        },

        drawLine(
            x1,
            y1,
            x2,
            y2,
            color = 'white',
            width = 1,
            opacity = 1
        ) {
            if (!Castiel._ctx) {
                return;
            }

            Castiel._beginObjectDraw(
                opacity
            );

            Castiel._ctx.strokeStyle = color;
            Castiel._ctx.lineWidth = width;

            Castiel._ctx.beginPath();

            Castiel._ctx.moveTo(
                x1,
                y1
            );

            Castiel._ctx.lineTo(
                x2,
                y2
            );

            Castiel._ctx.stroke();

            Castiel._ctx.restore();
        },

        drawOutline(
            x,
            y,
            width,
            height,
            color = 'white',
            lineWidth = 2,
            opacity = 1
        ) {
            if (!Castiel._ctx) {
                return;
            }

            Castiel._beginObjectDraw(
                opacity
            );

            Castiel._ctx.strokeStyle = color;
            Castiel._ctx.lineWidth = lineWidth;

            Castiel._ctx.strokeRect(
                x,
                y,
                width,
                height
            );

            Castiel._ctx.restore();
        },

        text(
            text,
            x,
            y,
            size = 20,
            color = 'white',
            align = 'left'
        ) {
            if (!Castiel._ctx) {
                return;
            }

            Castiel._beginObjectDraw();

            Castiel._ctx.fillStyle = color;

            Castiel._ctx.font =
                `${size}px Consolas`;

            Castiel._ctx.textAlign =
                align;

            Castiel._ctx.textBaseline =
                'alphabetic';

            Castiel._ctx.fillText(
                String(text),
                x,
                y
            );

            Castiel._ctx.restore();
        },

        /*
         * Collision
         */

        rectCollide(a, b) {
            if (!a || !b) {
                return false;
            }

            return (
                a.x < b.x + b.width &&
                a.x + a.width > b.x &&
                a.y < b.y + b.height &&
                a.y + a.height > b.y
            );
        },

        circleCircleCollide(a, b) {
            return (
                Castiel.distance(
                    a.x,
                    a.y,
                    b.x,
                    b.y
                ) <
                a.radius +
                b.radius
            );
        },

        circleRectCollide(circle, rect) {
            const closestX =
                Castiel.clamp(
                    circle.x,
                    rect.x,
                    rect.x + rect.width
                );

            const closestY =
                Castiel.clamp(
                    circle.y,
                    rect.y,
                    rect.y + rect.height
                );

            return (
                Castiel.distance(
                    circle.x,
                    circle.y,
                    closestX,
                    closestY
                ) <= circle.radius
            );
        },

        collide(a, b) {
            if (!a || !b) {
                return false;
            }

            if (
                a.type === 'circle' &&
                b.type === 'circle'
            ) {
                return Castiel.circleCircleCollide(
                    a,
                    b
                );
            }

            if (
                a.type === 'circle' &&
                b.type === 'rect'
            ) {
                return Castiel.circleRectCollide(
                    a,
                    b
                );
            }

            if (
                a.type === 'rect' &&
                b.type === 'circle'
            ) {
                return Castiel.circleRectCollide(
                    b,
                    a
                );
            }

            return Castiel.rectCollide(
                a,
                b
            );
        },

        pointInRect(
            x,
            y,
            rect
        ) {
            return (
                x >= rect.x &&
                x <= rect.x + rect.width &&
                y >= rect.y &&
                y <= rect.y + rect.height
            );
        },

        pointInCircle(
            x,
            y,
            circle
        ) {
            return (
                Castiel.distance(
                    x,
                    y,
                    circle.x,
                    circle.y
                ) <= circle.radius
            );
        },

        /*
         * Images
         */

        image(src) {
            const image = new Image();

            image.src = src;

            return image;
        },

        async loadImage(src) {
            return new Promise(
                (resolve, reject) => {
                    const image =
                        new Image();

                    image.onload =
                        () => resolve(image);

                    image.onerror =
                        () => reject(
                            new Error(
                                'Could not load ' +
                                src
                            )
                        );

                    image.src = src;
                }
            );
        },

        drawImage(
            image,
            x,
            y,
            width,
            height,
            opacity = 1,
            rotation = 0
        ) {
            if (
                !Castiel._ctx ||
                !image
            ) {
                return;
            }

            Castiel._beginObjectDraw(
                opacity
            );

            if (
                width === undefined ||
                height === undefined
            ) {
                width = image.width;
                height = image.height;
            }

            Castiel._ctx.translate(
                x + width / 2,
                y + height / 2
            );

            Castiel._ctx.rotate(
                rotation * Math.PI / 180
            );

            Castiel._ctx.drawImage(
                image,
                -width / 2,
                -height / 2,
                width,
                height
            );

            Castiel._ctx.restore();
        },

        /*
         * Audio
         */

        sound(src) {
            const audio =
                new Audio(src);

            audio.preload = 'auto';

            return {
                audio,

                get volume() {
                    return audio.volume;
                },

                set volume(value) {
                    audio.volume =
                        Castiel.clamp(
                            Number(value) || 0,
                            0,
                            1
                        );
                },

                get loop() {
                    return audio.loop;
                },

                set loop(value) {
                    audio.loop = !!value;
                },

                play(volume = audio.volume || 1) {
                    audio.volume =
                        Castiel.clamp(
                            Number(volume) || 0,
                            0,
                            1
                        );

                    audio.currentTime = 0;

                    const result =
                        audio.play();

                    result?.catch?.(
                        () => {}
                    );

                    return result;
                },

                stop() {
                    audio.pause();
                    audio.currentTime = 0;
                },

                pause() {
                    audio.pause();
                },

                resume() {
                    const result =
                        audio.play();

                    result?.catch?.(
                        () => {}
                    );

                    return result;
                }
            };
        },

        /*
         * Host files
         */

        write(path, content) {
            try {
                if (!host) {
                    Castiel.error(
                        'Castiel host is unavailable.'
                    );

                    return false;
                }

                host.CreateFile(
                    String(path),
                    String(content)
                );

                return true;
            }
            catch (error) {
                Castiel._handleError(error);
                return false;
            }
        },

        read(path) {
            try {
                if (!host) {
                    Castiel.error(
                        'Castiel host is unavailable.'
                    );

                    return '';
                }

                return host.ReadFile(
                    String(path)
                ) ?? '';
            }
            catch (error) {
                Castiel._handleError(error);
                return '';
            }
        },

        /*
         * Logging
         */

        log(message) {
            const text =
                String(message);

            console.log(
                '[Castiel]',
                text
            );

            try {
                host?.CastielSpeak(text);
            }
            catch (_) {}
        },

        error(message) {
            const text =
                String(message);

            console.error(
                '[Castiel]',
                text
            );

            try {
                host?.CastielSpeak(
                    '[ERROR] ' +
                    text
                );
            }
            catch (_) {}
        },

        _handleError(error) {
            Castiel.error(
                error?.stack ||
                error?.message ||
                String(error)
            );
        }
    };

    window.Castiel = Castiel;

    window.addEventListener(
        'load',
        () => {
            Castiel.start();
        }
    );
})();";
    }
}