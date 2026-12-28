# Colours: 0 to 1 or 0 to 255
tags: color, colorf, colorb, rgb, rgba, 255, bright, white, tint, alpha, hex color
about: ColorF against ColorB, and accepting both in a property.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
const ColorF warm(1.0f, 0.7f, 0.3f, 1.0f);              // 0 to 1, for materials and lights
const ColorB red(255, 0, 0, 255);                       // 0 to 255, for DrawLine and friends

ColorF FromAny(float r, float g, float b, float a)       // people type 60 and mean 60 of 255
{
	if (r > 1.0f || g > 1.0f || b > 1.0f || a > 1.0f) return ColorF(r / 255.0f, g / 255.0f, b / 255.0f, a / 255.0f);
	return ColorF(r, g, b, a);
}
```

- `ColorF(255, 0, 0)` isn't red but 255 times too bright. On screen it is clamped to full red, and a light burns everything white.
- `ColorB(1.0f, 0.5f, 0.2f)` turns into nearly black when the values are cut to whole numbers.
- Alpha 0 is the classic for "it draws nothing".
- A colour property is a ColorF member; Sandbox shows a colour picker for it.
