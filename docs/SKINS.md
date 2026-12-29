# Making a Fedia Morge skin

A skin changes the whole look of Fedia Morge, not just its colors. It sets the background, which can be a gradient
with glows, a picture, a line grid or animated particles. It also sets the shapes, the fonts, and where things sit:
the navigation can be at the top, on the left or at the bottom, the cover can be on either side, and the player
buttons can sit under the cover or along the bottom like in AIMP.

A skin is a folder with one `skin.json` file, plus any pictures and fonts it uses. You don't need to write any
code.

## Built-in skins

| Id | Name | Style |
| --- | --- | --- |
| `classic` | Classic | Windows Mica, your accent color and your light/dark theme, a few soft drifting lights |
| `neon` | Neon Grid | Techno: cyan/magenta neon grid, sharp edges, rising pixels, cover on the right, AIMP-style bottom bar |
| `sakura` | Sakura | Soft pink and lavender, rounded shapes, falling petals, a spinning record |
| `forest` | Forest | Deep green with sunlight, drifting leaves, navigation at the bottom |
| `cosmos` | Cosmos | Nebula glows, twinkling stars and shooting stars, a spinning planet-disc |
| `aurora` | Aurora | Northern lights drifting over a starry arctic sky |
| `gothic` | Gothic Cathedral | Crimson stained glass at midnight, candle embers, bats in the vaults, serif type |
| `retrowave` | Retrowave Sunset | A neon sun behind a pink grid, sparkles, a spinning record |
| `cyberpunk` | Night City | Acid yellow, cyan and magenta neon in the rain, square edges |
| `matrix` | Digital Rain | Green code rain on black, monospaced type |
| `inferno` | Inferno | A fire glowing below, embers and sparks flying up |
| `ocean` | Deep Ocean | Light fading into the deep, rising bubbles, glowing plankton |
| `winter` | Winter Frost | A light theme of ice blue with snowflakes and sparkles |
| `fireflies` | Firefly Night | A summer meadow at night with wandering fireflies |
| `autumn` | Autumn Leaves | Red and gold leaves blowing past in the wind |
| `storm` | Thunderstorm | Heavy slanted rain and distant lightning |
| `halloween` | Pumpkin Night | A full moon, a pumpkin glow, flapping bats and will-o'-the-wisps |
| `royal` | Royal Velvet | Purple velvet, glittering gold gems and gold dust |
| `steampunk` | Brass & Steam | Brass, puffs of steam and sparks, a turning gear-like cover |
| `coffee` | Coffee House | Espresso browns, warm lamp bokeh and curling steam |
| `candy` | Candy Pop | A light pastel theme with floating hearts and sparkles |
| `desert` | Desert Dunes | A light sand theme with heat shimmer and wind-blown dust |
| `zen` | Zen Garden | A light rice-paper theme with slow ripples and cherry petals |

You can't delete or overwrite the built-in skins. You can copy them with **Create my own**.

## Quick start

1. Open **Settings → Skins** and choose the skin you want to start from.
2. Click **Create my own** and give it a name. Fedia Morge copies the skin into your skins folder, selects the copy
   and opens its folder.
3. Open `skin.json` in any text editor, change it and save. Fedia Morge watches the folder, so your changes appear
   immediately.

Your skins are kept in `%APPDATA%\FediaMorge\Skins`, one folder per skin:

```text
%APPDATA%\FediaMorge\Skins\
└── my-skin\
    ├── skin.json
    ├── background.jpg          (optional)
    └── fonts\Orbitron.ttf      (optional)
```

### Sharing a skin

To share a skin, zip its folder and rename the file to `.fmskin`; a plain `.zip` works too. The receiver installs it
with **Settings → Skins → Install skin…**, which also accepts a loose `skin.json`. Installing a skin with the same id
as one already installed replaces it.

## skin.json

The file is JSON. Comments (`//`) and trailing commas are allowed, and names are not case-sensitive. Every section is
optional. Anything you leave out keeps the Classic look.

```jsonc
{
  "id": "my-skin",                 // required: lower-case letters, digits and "-", at most 48 characters
  "name": "My Skin",               // required: shown in the gallery
  "author": "Your name",
  "version": "1.0",
  "description": "One sentence for the gallery tooltip.",
  "baseTheme": "Dark",             // "Light", "Dark" or "System" (follows the theme setting)

  "colors": { ... },
  "background": { ... },
  "shape": { ... },
  "fonts": { ... },
  "layout": { ... },
  "effects": [ ... ]
}
```

Colors are written as `#RRGGBB` or `#AARRGGBB`, where `AA` is the opacity: `00` is invisible and `FF` is solid.
For example, `#B80A0E1E` is a dark blue at about 72 % opacity, so the background shows through it.

### colors

| Key | Paints |
| --- | --- |
| `accent` | Buttons, sliders, switches, selection and highlights. If you leave it out, the Windows accent color is used. |
| `accentText` | Accent-colored text and icons. Defaults to `accent`. |
| `onAccent` | Text and icons on accent-filled buttons, such as the play button. |
| `surface` | Cards and panels. Use some transparency so the background shows through. |
| `surfaceBorder` | The outline of cards and panels. |
| `layer` | The large content area behind the viewers and the player. |
| `textSecondary` | Secondary text: artists, details, captions. |

### background

| Key | Meaning |
| --- | --- |
| `kind` | `Mica` or `Acrylic` (the translucent Windows materials), or `Solid`, `Gradient` or `Image` (painted by the skin). |
| `gradientStops` | The colors of the gradient, or the single color for `Solid`. Also drawn under an `Image`. |
| `gradientAngle` | The gradient's direction in degrees: `0` runs left to right, `90` top to bottom. |
| `glows` | Up to 6 soft spots of light: `{ "color", "centerX", "centerY", "radius" }`. `centerX` and `centerY` run from `0` to `1` across the window; a `radius` of `0.5` is half the window. |
| `gridColor` | Draws a fine line grid in this color. Leave it out for no grid. |
| `gridSpacing` | The distance between grid lines in pixels. |
| `image` | A picture in the skin folder, for example `"background.jpg"`. PNG, JPEG, BMP, GIF and WebP all work. |
| `imageOpacity` | The picture's opacity, from `0` to `1`. Lower it to keep text readable. |

### shape

| Key | Meaning |
| --- | --- |
| `cornerRadius` | The corner radius of cards, panels and the cover art in pixels, from `0` to `40`. |
| `controlCornerRadius` | The corner radius of buttons, boxes and lists in pixels. Use `0` for sharp, techno-style controls. |
| `buttonShape` | The player buttons: `Round`, `Square` or `Soft` (a rounded square). |

### fonts

`text`, `heading` (headings and the title of the playing track) and `numbers` (times and durations).

To use a font installed on Windows, give its family name, such as `"Bahnschrift"`, `"Candara"` or
`"Palatino Linotype"`. To ship a font with the skin, put the file in the skin folder and write the path, then `#`,
then the family name: `"fonts/Orbitron.ttf#Orbitron"`. Only include fonts whose license allows redistribution.

### layout

| Key | Values |
| --- | --- |
| `navigation` | `Top` (a toolbar), `Left` (a vertical rail) or `Bottom` (a toolbar along the bottom edge). |
| `coverSide` | `Left` or `Right`: the side of the music player where the cover and track details go. |
| `transport` | `UnderCover` (seek bar and buttons under the cover) or `BottomBar` (one full-width bar along the bottom). |
| `coverShape` | `Rounded`, `Square` or `Circle` (a record with a spindle hole). |
| `spinCover` | `true` turns the cover slowly while music plays, like a record. Best with `Circle`. |

### effects

Up to 3 animated layers drawn over the background, in order:

```jsonc
{
  "kind": "Particles",
  "shape": "Petal",           // see the tables below
  "motion": "Fall",           // see the tables below
  "colors": [ "#E0FFC1DA", "#C0FFFFFF" ],   // each particle picks one
  "count": 34,                // at most 200
  "minSize": 6,
  "maxSize": 13,              // pixels, up to 600; for Line this is the streak length
  "speed": 0.8,               // 1 = calm, up to 5
  "opacity": 0.85             // the whole layer, 0 to 1
}
```

| Shape | Looks like |
| --- | --- |
| `Circle` | Round dots: stars, snow, dust, sparks |
| `Square` | Small squares: neon pixels |
| `Petal` | Long ovals that turn while they move: petals, leaves |
| `Line` | Thin streaks fading at the tail: shooting stars, rain, code rain |
| `Star` | Four-pointed sparkles |
| `Heart` | Hearts |
| `Snowflake` | Six-armed snowflakes |
| `Bat` | Bat silhouettes that beat their wings (use opaque colors) |
| `Ring` | Hollow bubbles with a highlight |
| `Glow` | Soft light fading at the edge: fireflies and embers when small, bokeh, fog or aurora curtains when big |
| `Diamond` | Narrow gems |

| Motion | Moves like |
| --- | --- |
| `Rise` | Drifts upwards, swaying |
| `Fall` | Drifts downwards, swaying and turning |
| `Twinkle` | Stays in place and fades in and out |
| `Streak` | Shoots diagonally across the window now and then |
| `Wander` | Roams from point to point, glowing brighter and dimmer (bats don't glow) |
| `Rain` | Falls fast and straight, slightly slanted |
| `Float` | Drifts very slowly, growing, shrinking and breathing |
| `Wind` | Blows across from left to right, tumbling |
| `Ember` | Rises with a flicker and burns out on the way up |

When **Animation effects** is turned off in Windows (Settings → Accessibility → Visual effects), the effects are not
shown.

## A complete example

```jsonc
{
  "id": "midnight-ocean",
  "name": "Midnight Ocean",
  "author": "You",
  "version": "1.0",
  "description": "Deep blue water with rising bubbles.",
  "baseTheme": "Dark",
  "colors": {
    "accent": "#3FA9F5",
    "onAccent": "#001526",
    "surface": "#B0061A2E",
    "surfaceBorder": "#403FA9F5",
    "layer": "#60051424",
    "textSecondary": "#8DB6D6"
  },
  "background": {
    "kind": "Gradient",
    "gradientAngle": 90,
    "gradientStops": [ "#03101F", "#062642", "#020A14" ],
    "glows": [ { "color": "#403FA9F5", "centerX": 0.5, "centerY": 0, "radius": 0.7 } ]
  },
  "shape": { "cornerRadius": 14, "controlCornerRadius": 6, "buttonShape": "Round" },
  "layout": { "navigation": "Left", "coverSide": "Left", "transport": "BottomBar", "coverShape": "Circle", "spinCover": true },
  "effects": [
    {
      "kind": "Particles", "shape": "Circle", "motion": "Rise",
      "colors": [ "#803FA9F5", "#60FFFFFF" ],
      "count": 40, "minSize": 3, "maxSize": 9, "speed": 0.7, "opacity": 0.7
    }
  ]
}
```

The built-in skins are good references. Their files are in
[`src/FediaMorge.Skins/BuiltIn`](../src/FediaMorge.Skins/BuiltIn).

## When something is wrong

If a `skin.json` can't be read, Fedia Morge leaves that skin out of the gallery. The gallery then shows a message
with the folder and the problem, for example an invalid color and the key it belongs to, or a JSON syntax error
with its line. Fix the file and save: the gallery updates by itself. If the selected skin disappears, Fedia Morge
switches back to Classic.
