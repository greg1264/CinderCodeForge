# Screen Kiosk
tags: screen, kiosk, svogi, irenderer, ientity, ientitycomponent, imaterial, csimpleuimenucomponent, sresourcenameserializer, ctypedesc, escreenkiosksource, schematyc::ctypedesc, escreenkioskdisplay, escreenkioskuse, sscreenkioskfinishedsignal, cb2af1fe
about: Screen Kiosk
status: built and working
---
```cpp
// ScreenKiosk.h
// Screen Kiosk: plays a video (MPEG-1 .mpg, through Menu Video) on this
// entity's mesh, so the mesh works as a screen in the world: a kiosk, a
// monitor, a TV, a billboard.
//
// Put it on an entity that has a mesh (Static Mesh component), set Video File
// and leave Auto Play on. In game the video replaces the Diffuse texture of
// the mesh's material.
//
// - The material is copied for this one entity; the shared material file and
//   every other object using it are left alone. Leaving game mode (or Stop)
//   puts the mesh's own material back.
// - The screen's material needs a Diffuse texture (any picture): the video
//   takes its place. A material with no Diffuse texture gets a warning in the
//   log instead of a video.
// - Material with sub-materials (frame + glass): Sub Material picks which one
//   is the screen, counted from 0 as listed in the Material Editor.
// - Sound is the video's own sound track. Sound Range fades it with distance
//   from the camera; 0 plays it at the same volume everywhere.
// - Nothing plays while editing; only in game mode / the launcher.
//
// Signal into this entity's graph: Video Finished (a video with Loop off
// reached its end). From C++: SetOnFinished.
//
// See MenuVideo.h for the ffmpeg line that makes a playable .mpg.
//
// Source = Menu: shows a Simple UI Menu on the mesh instead of a video.
// - Put a Simple UI Menu component on the SAME entity and pick its Layout
//   File and Atlas File there. Its current page is drawn on the mesh.
// - A flat mesh (a plane) is the screen: its thin side is the screen's
//   normal. Wrong way up or on the back? Menu Turn / Menu Back Side.
// - Aim the crosshair at the screen, within Use Range: the button under it
//   lights up like a mouse hover. The aim point is the screen point the
//   player's Screen Raycast last cast from (the middle of the view until
//   the first cast), so an off-centre crosshair works too.
// - The player's raycast signal (Raycast Name, key in Keys; the same one
//   doors listen to) then does Use Action: click the button, open the menu
//   full screen, or both (button = click, anywhere else = full screen).
//   Or use the Use Screen / Click Screen / Open Full Screen nodes.
// - Button clicks arrive as Menu Button Clicked in this entity's graph, and
//   every Simple UI Menu node works on it, same as a full-screen menu.
//
// Hologram (Source = Menu):
// - Hide Screen Mesh: the plane isn't drawn, so the menu hangs in the air
//   where the plane is. Size, position, turn, aiming and clicking all still
//   come from the mesh (its box and transform, not its drawing), so it stays
//   clickable; keep the mesh physicalized if the player's raycast should hit it.
// - Hologram Beam: a beam in volumetric fog from Emitter Offset (a point in
//   the entity's own space, e.g. a projector box on the floor under the
//   menu) up to the menu, in Menu Light Color, Beam Brightness bright. The
//   cone is sized to just cover the menu and fades out where it reaches it.
//   "The menu" = what the current page actually draws (its panel, buttons,
//   text; Simple UI Menu GetWorldScreenDrawnBounds), not the whole plane, so
//   it follows the layout whatever the plane's shape; the whole plane only
//   when nothing is drawn.
//   Fog only (it lights nothing else), so it needs volumetric fog in the
//   level (e_VolumetricFog 1 + some fog density).
//
// Fake Beam (projector and hologram, on by default): a glowing see-through
// cone made in code with the engine's own light-beam shader (TemplBeamProc:
// additive, soft where it meets walls/floor and at its glancing edges, slow
// drifting noise). It shows with NO fog. Hologram: a fan from Emitter
// Offset up to the bottom edge of what the menu draws, in Menu Light Color,
// so the menu rises out of it and nothing sits in front of it. Projector: the
// projector's cone to where the picture lands, tinted with the video's
// colour. Fake Beam Brightness sets how strong it is. The look (colour at
// each end, edge softness, noise) is in Assets/materials/screenkiosk/
// kiosk_beam.mtl - edit it in the Material Editor; every kiosk follows it.
// - Maps are not drawn on the screen and Fields can't be typed in there;
//   both work once it is opened full screen.
// - The menu is drawn just in front of the mesh (Menu Offset), so the mesh's
//   own material is the screen's background where the layout is see-through.
// - Text on the screen needs the engine change described in UISurface.h.
//
// Screen Light: the screen lights the room in front of it, in game only.
// - A projector light sits just in front of the middle of the screen and
//   shines out of its face (the same face the menu is drawn on; Menu Back
//   Side turns it round too). Video: its colour follows the picture (the
//   average of each new frame, smoothed by Light Smoothing). Menu: Menu
//   Light Color.
// - Light Bounce (SVOGI): the light is marked Dynamic for Total
//   Illumination, so SVOGI bounces it off walls and floor with the live
//   colour. SVOGI takes the 8 nearest such lights, only within
//   e_svoTI_PointLightsMaxDistance (20 m) of the camera in GI mode 0.
// - Light Shadows: SVOGI reads a projector's bounce through its shadow map,
//   so leave it on for the bounce; off is cheaper (direct light only, the
//   bounce may be weaker or gone).
// - The screen needs a mesh (a plane works best). Nothing is lit while
//   editing.
//
// Display (Source = Video): where the video goes.
// - Screen: on the mesh, as above.
// - Projector: no screen. The video is thrown like a cinema projector from
//   the entity's position along the entity's forward (+Y) onto whatever is
//   in front: walls, floor, people. No mesh needed; the mesh, if any, keeps
//   its own material.
// - Both: on the mesh AND thrown out of the screen's face (the Screen Light
//   is replaced by the projector).
// - Projector Angle (cone width) and Projector Range (metres) size it;
//   Projector Brightness sets how bright the picture is. Light Bounce and
//   Light Shadows work as for the Screen Light. The projected video keeps its
//   shape (black bars = no light).
// - Even Brightness (on): a light normally fades fast with distance (the
//   engine's falloff is 1 / (1 + distance / bulb size)^2 with a 0.1 m bulb,
//   so a wall 9 m away got about 1/80 of it). The kiosk measures how far the
//   surface in front is (a ray along the projector every 0.2 s) and sets the
//   light's bulb size to that distance, so the picture is about as bright
//   wherever it lands and there is no blinding spot at the lens. Off: the
//   engine's normal falloff.
// - Outdoors in daylight it has to beat the sun: try Projector Brightness
//   20-50. In a dark room 3-10.
// - Beam Brightness: the visible beam in volumetric fog is its own light
//   (fog-only: it lights the fog and nothing else; the engine's main
//   lighting skips DLF_VOLUMETRIC_FOG_ONLY lights), so the beam can be made
//   strong without blowing out the picture on the wall. Same picture
//   colours, cone, range, shadows. 0 = no beam. Needs volumetric fog in the
//   level (e_VolumetricFog 1 + some fog density).
// - Needs the engine change Engine_ColorProjector1 (renderer + shaders).
//   Without it the log says "TiledShading: Unsupported texture format" and
//   no projector light shows.
// - Fog, glass/transparent surfaces and the SVOGI bounce get a plain cone of
//   light for now, not the picture.
//
// Source = Camera: a live picture from another entity, like a security camera
// or a picture-in-picture screen.
// - Camera Entity: name of the entity the picture is seen from. It looks
//   along that entity's forward (+Y, the green arrow in Sandbox); place and
//   turn it like any entity (an empty entity or a camera prop works).
// - Camera Width / Height: picture size in pixels (1280 x 720 = HD,
//   1920 x 1080 = full HD). Bigger = sharper and costs more.
// - Camera FPS: new pictures per second. 0 = every frame. 15-30 is plenty for
//   a monitor and halves (or better) the cost.
// - Camera FOV (degrees, up and down) and Camera Far (metres) set the lens.
// - Look: drawn the way the engine draws water reflections: lit, sky and fog,
//   but no shadows, GI or post effects. Needs the engine change
//   Engine_CameraTexture1 (IRenderer CameraTexture_*).
// - The screen needs a Diffuse texture (and Emittance for Screen Glow), same
//   as video. The Screen Light uses Menu Light Color.
// - A screen its own camera can see shows black on itself.
#pragma once

#include <CryEntitySystem/IEntity.h>
#include <CryEntitySystem/IEntityComponent.h>
#include <CrySchematyc/CoreAPI.h>
#include <CrySchematyc/Utils/SharedString.h>
#include <Cry3DEngine/IMaterial.h>

#include <algorithm>
#include <functional>
#include <vector>

#include <CrySchematyc/ResourceTypes.h>

#include "MenuVideo.h"
#include "NamedSignals.h"
#include "TuningRestore.h"
#include "UISurface.h"

class CSimpleUIMenuComponent;

// File picker for Video File (same way Simple UI Menu does its .xml pickers).
namespace ScreenKioskFiles
{
inline Serialization::ResourceFilePath VideoPath(string& value) { return Serialization::ResourceFilePath(value, "MPEG-1 video (mpg)|*.mpg"); }
}

namespace Schematyc
{
typedef SerializationUtils::SResourceNameSerializer<&ScreenKioskFiles::VideoPath> KioskVideoFileName;

inline void ReflectType(CTypeDesc<KioskVideoFileName>& desc)
{
	desc.SetGUID("{NEW-GUID}"_cry_guid);
	desc.SetLabel("Video File");
	desc.SetDescription("MPEG-1 video (.mpg)");
}
}

namespace ScreenKiosk
{
//! The screen point (viewport pixels, negative = the middle) players aim
//! with. Screen Raycast sets it on every cast; C++ may set it too.
void SetAimScreenPoint(float screenX, float screenY);
void GetAimScreenPoint(float& screenX, float& screenY);
}

enum class EScreenKioskSource
{
	Video,
	Menu,
	Camera
};

inline void ReflectType(Schematyc::CTypeDesc<EScreenKioskSource>& desc)
{
	desc.SetGUID("{NEW-GUID}"_cry_guid);
	desc.SetLabel("Screen Kiosk Source");
	desc.AddConstant(EScreenKioskSource::Video, "Video", "Video");
	desc.AddConstant(EScreenKioskSource::Menu, "Menu", "Menu");
	desc.AddConstant(EScreenKioskSource::Camera, "Camera", "Camera");
}

enum class EScreenKioskDisplay
{
	Screen,
	Projector,
	Both
};

inline void ReflectType(Schematyc::CTypeDesc<EScreenKioskDisplay>& desc)
{
	desc.SetGUID("{NEW-GUID}"_cry_guid);
	desc.SetLabel("Screen Kiosk Display");
	desc.AddConstant(EScreenKioskDisplay::Screen, "Screen", "Screen (On The Mesh)");
	desc.AddConstant(EScreenKioskDisplay::Projector, "Projector", "Projector (Onto Walls)");
	desc.AddConstant(EScreenKioskDisplay::Both, "Both", "Both");
}

enum class EScreenKioskUse
{
	ClickOrFullScreen,
	Click,
	FullScreen,
	Nothing
};

inline void ReflectType(Schematyc::CTypeDesc<EScreenKioskUse>& desc)
{
	desc.SetGUID("{NEW-GUID}"_cry_guid);
	desc.SetLabel("Screen Kiosk Use Action");
	desc.AddConstant(EScreenKioskUse::ClickOrFullScreen, "ClickOrFullScreen", "Click Button, Else Full Screen");
	desc.AddConstant(EScreenKioskUse::Click, "Click", "Click Button");
	desc.AddConstant(EScreenKioskUse::FullScreen, "FullScreen", "Open Full Screen");
	desc.AddConstant(EScreenKioskUse::Nothing, "Nothing", "Nothing (Nodes Only)");
}

//! A video with Loop off reached its end.
struct SScreenKioskFinishedSignal
{
	static void ReflectType(Schematyc::CTypeDesc<SScreenKioskFinishedSignal>& desc)
	{
		desc.SetGUID("{NEW-GUID}"_cry_guid);
		desc.SetLabel("Video Finished");
		desc.SetDescription("The video reached its end (only with Loop off). It stays on its last frame; Play starts it again");
	}
};

class CScreenKioskComponent final : public IEntityComponent, public INamedSignalListener
{
public:
	virtual ~CScreenKioskComponent();

	static void ReflectType(Schematyc::CTypeDesc<CScreenKioskComponent>& desc)
	{
		desc.SetGUID("{NEW-GUID}"_cry_guid);
		desc.SetEditorCategory("Game/UI");
		desc.SetLabel("Screen Kiosk");
		desc.SetDescription("Shows a video or a Simple UI Menu on this entity's mesh, so the mesh works as a screen in the world");

		desc.AddMember(&CScreenKioskComponent::m_source, 'srce', "Source", "Source",
			"Video: plays Video File. Menu: shows the Simple UI Menu component on this same entity. "
			"Camera: a live picture seen from Camera Entity (security camera)", EScreenKioskSource::Video);
		desc.AddMember(&CScreenKioskComponent::m_videoFile, 'file', "VideoFile", "Video File",
			"MPEG-1 .mpg. MenuVideo.h has the ffmpeg line that makes one", Schematyc::KioskVideoFileName());
		desc.AddMember(&CScreenKioskComponent::m_autoPlay, 'auto', "AutoPlay", "Auto Play",
			"Start playing when the game starts. Off: wait for the Play node", true);
		desc.AddMember(&CScreenKioskComponent::m_loop, 'loop', "Loop", "Loop",
			"Start again when the video ends. Off: stay on the last frame and send Video Finished", true);
		desc.AddMember(&CScreenKioskComponent::m_volume, 'volm', "Volume", "Volume",
			"Sound volume, 0 to 1. 0 = no sound", 1.0f);
		desc.AddMember(&CScreenKioskComponent::m_soundRange, 'srng', "SoundRange", "Sound Range",
			"Metres from the screen where the sound has faded to nothing. 0 = same volume everywhere", 15.0f);
		desc.AddMember(&CScreenKioskComponent::m_subMaterial, 'subm', "SubMaterial", "Sub Material",
			"Only when the mesh's material has sub-materials: which one is the screen, counted from 0 as listed in the Material Editor", 0);
		desc.AddMember(&CScreenKioskComponent::m_screenGlow, 'glow', "ScreenGlow", "Screen Glow",
			"Video: the picture also goes in the material's Emittance slot, so the screen shines in a dark room. "
			"The material needs a texture in Emittance (any picture) and an Emissive Intensity above 0 (try 2-10)", true);
		desc.AddMember(&CScreenKioskComponent::m_display, 'disp', "Display", "Display",
			"Video: Screen = on the mesh. Projector = thrown from the entity along its forward (+Y) onto walls, no mesh needed. "
			"Both = on the mesh and thrown out of the screen's face. Projector needs the engine colour projector change", EScreenKioskDisplay::Screen);
		desc.AddMember(&CScreenKioskComponent::m_projectorAngle, 'pang', "ProjectorAngle", "Projector Angle",
			"Projector / Both: width of the projected picture's cone in degrees, 5 to 170", 40.0f);
		desc.AddMember(&CScreenKioskComponent::m_projectorRange, 'prng', "ProjectorRange", "Projector Range",
			"Projector / Both: metres the projected picture reaches", 15.0f);
		desc.AddMember(&CScreenKioskComponent::m_projectorBrightness, 'pbri', "ProjectorBrightness", "Projector Brightness",
			"Projector / Both: how bright the projected picture is. Dark room 3-10, daylight 20-50. 0 = off", 10.0f);
		desc.AddMember(&CScreenKioskComponent::m_beamBrightness, 'pbea', "BeamBrightness", "Beam Brightness",
			"Projector / Both, and the menu's Hologram Beam: brightness of the beam in volumetric fog, separate from the picture on surfaces. "
			"Needs volumetric fog in the level. 0 = no beam", 10.0f);
		desc.AddMember(&CScreenKioskComponent::m_fakeBeam, 'fbem', "FakeBeam", "Fake Beam",
			"Projector / Both and the Hologram Beam: a glowing see-through cone that shows without fog "
			"(engine light-beam shader, materials/screenkiosk/kiosk_beam.mtl)", true);
		desc.AddMember(&CScreenKioskComponent::m_fakeBeamBrightness, 'fbbr', "FakeBeamBrightness", "Fake Beam Brightness",
			"How strong the fake beam glows. 0 = off", 0.02f);
		desc.AddMember(&CScreenKioskComponent::m_projectorEven, 'pevn', "ProjectorEvenBrightness", "Even Brightness",
			"Projector / Both: the picture is about as bright wherever it lands (the light's distance falloff is flattened "
			"to the distance of the surface in front). Off: normal falloff, much dimmer further away", true);
		desc.AddMember(&CScreenKioskComponent::m_useAction, 'usea', "UseAction", "Menu Use Action",
			"Menu: what the player's raycast (and the Use Screen node) does while aiming at the screen", EScreenKioskUse::ClickOrFullScreen);
		desc.AddMember(&CScreenKioskComponent::m_useRange, 'user', "UseRange", "Menu Use Range",
			"Menu: metres from the camera within which aiming at the screen counts. A third-person camera sits behind the player, so allow for that", 6.0f);
		desc.AddMember(&CScreenKioskComponent::m_raycastName, 'rnam', "RaycastName", "Raycast Name",
			"Menu: name the player's Send Signal By Name uses for the raycast; empty = don't listen", Schematyc::CSharedString("raycast"));
		desc.AddMember(&CScreenKioskComponent::m_keys, 'keys', "Keys", "Keys",
			"Menu: keys (Text 2 of the raycast) that use the screen, e.g. use; empty = any", Schematyc::CSharedString("use"));
		desc.AddMember(&CScreenKioskComponent::m_menuTurn, 'mtrn', "MenuTurn", "Menu Turn",
			"Menu: quarter turns clockwise, 0 to 3, when the menu is sideways or upside down on the mesh", 0);
		desc.AddMember(&CScreenKioskComponent::m_menuBackSide, 'mbck', "MenuBackSide", "Menu Back Side",
			"Menu: draw on the other face of the mesh", false);
		desc.AddMember(&CScreenKioskComponent::m_menuOffset, 'moff', "MenuOffset", "Menu Offset",
			"Menu: metres in front of the mesh the menu is drawn, so it doesn't flicker against it", 0.005f);
		desc.AddMember(&CScreenKioskComponent::m_hideScreenMesh, 'hmsh', "HideScreenMesh", "Hide Screen Mesh",
			"Menu: the screen mesh isn't drawn, so the menu floats in the air where it is (a hologram). "
			"Size, position and clicking still come from the mesh", false);
		desc.AddMember(&CScreenKioskComponent::m_hologramBeam, 'hbem', "HologramBeam", "Hologram Beam",
			"Menu: a beam in volumetric fog from Emitter Offset up to the menu, in Menu Light Color, Beam Brightness bright. "
			"Needs volumetric fog in the level", false);
		desc.AddMember(&CScreenKioskComponent::m_emitterOffset, 'hemo', "EmitterOffset", "Emitter Offset",
			"Menu: where the hologram beam starts, in metres in the entity's own space (0,0,0 = the entity's origin)", Vec3(ZERO));
		desc.AddMember(&CScreenKioskComponent::m_screenLight, 'lite', "ScreenLight", "Screen Light",
			"The screen lights the room in front of it with the colour it shows (game only)", true);
		desc.AddMember(&CScreenKioskComponent::m_lightBrightness, 'lbri', "LightBrightness", "Light Brightness",
			"How bright the screen's light is. 0 = no light", 3.0f);
		desc.AddMember(&CScreenKioskComponent::m_lightRange, 'lrng', "LightRange", "Light Range",
			"Metres the screen's light reaches", 6.0f);
		desc.AddMember(&CScreenKioskComponent::m_lightAngle, 'lang', "LightAngle", "Light Angle",
			"Width of the light's cone in degrees, 10 to 170 (SVOGI only bounces projectors narrower than 180)", 140.0f);
		desc.AddMember(&CScreenKioskComponent::m_lightDistance, 'ldst', "LightDistance", "Light Distance",
			"Metres in front of the screen's face the light sits", 0.1f);
		desc.AddMember(&CScreenKioskComponent::m_lightSmoothing, 'lsmo', "LightSmoothing", "Light Smoothing",
			"Seconds the light takes to follow a colour change, so a busy video doesn't flicker. 0 = at once", 0.25f);
		desc.AddMember(&CScreenKioskComponent::m_menuLightColor, 'lmcl', "MenuLightColor", "Menu Light Color",
			"Source Menu or Camera: the colour the screen's light has", ColorF(0.6f, 0.7f, 1.0f, 1.0f));
		desc.AddMember(&CScreenKioskComponent::m_lightBounce, 'lgi', "LightBounce", "Light Bounce (SVOGI)",
			"The light is used by Total Illumination (SVOGI, Dynamic): it bounces off walls and floor with the live colour", true);
		desc.AddMember(&CScreenKioskComponent::m_lightShadows, 'lsha', "LightShadows", "Light Shadows",
			"The light casts shadows. SVOGI reads the bounce through the shadow map; off is cheaper", true);
		desc.AddMember(&CScreenKioskComponent::m_cameraEntity, 'cent', "CameraEntity", "Camera Entity",
			"Camera: name of the entity the picture is seen from; it looks along that entity's forward (+Y)", Schematyc::CSharedString(""));
		desc.AddMember(&CScreenKioskComponent::m_cameraWidth, 'cwid', "CameraWidth", "Camera Width",
			"Camera: picture width in pixels, 16 to 4096 (1280 = HD, 1920 = full HD)", 1280);
		desc.AddMember(&CScreenKioskComponent::m_cameraHeight, 'chei', "CameraHeight", "Camera Height",
			"Camera: picture height in pixels, 16 to 4096 (720 = HD, 1080 = full HD)", 720);
		desc.AddMember(&CScreenKioskComponent::m_cameraFps, 'cfps', "CameraFPS", "Camera FPS",
			"Camera: new pictures per second. 0 = every frame. 15-30 is plenty for a monitor and costs less", 30.0f);
		desc.AddMember(&CScreenKioskComponent::m_cameraFov, 'cfov', "CameraFOV", "Camera FOV",
			"Camera: field of view in degrees (up and down), 5 to 170", 60.0f);
		desc.AddMember(&CScreenKioskComponent::m_cameraFar, 'cfar', "CameraFar", "Camera Far",
			"Camera: metres the camera sees", 500.0f);
	}

	static void Register(Schematyc::IEnvRegistrar& registrar);

	// IEntityComponent
	virtual void Initialize() override;
	virtual Cry::Entity::EventFlags GetEventMask() const override;
	virtual void ProcessEvent(const SEntityEvent& event) override;
	virtual void OnShutDown() override;
	// ~IEntityComponent

	// INamedSignalListener
	virtual void OnSignalByName(const char* szName, const SNamedSignalReceived& payload, EntityId target) override;
	// ~INamedSignalListener

	// Schematyc nodes
	//! Opens Video File if it is not open yet, and plays. False when the file can't be opened.
	bool Play();
	//! Holds the current frame.
	void Pause();
	//! Closes the video and puts the mesh's own material back.
	void Stop();
	//! Back to the first frame and playing.
	bool Restart();
	//! Changes Video File and opens it (playing when Auto Play is on, else on its first frame).
	//! Back to the Properties value when game mode ends.
	bool SetVideo(const Schematyc::CSharedString& path);
	bool IsPlaying() const;
	void SetVolume(float volume);

	// Menu nodes (Source = Menu)
	//! Does Use Action. False when the player is not aiming at the screen, or nothing happened.
	bool UseScreen();
	//! Clicks the button being aimed at. False when not aiming at a button.
	bool ClickScreen();
	//! Opens the menu as a normal full-screen menu (wherever the player is).
	bool OpenFullScreen();
	//! The player is aiming at the screen, within Menu Use Range.
	bool IsAimedAt() const               { return m_aimedAt; }
	//! Name of the button being aimed at; empty when none.
	Schematyc::CSharedString GetAimedButton() const;
	//! Video or Menu. Back to the Source property when game mode ends.
	void SetSource(EScreenKioskSource v);
	EScreenKioskSource GetSource() const { return m_source; }
	//! The Simple UI Menu on this entity that the screen shows; nullptr when none.
	CSimpleUIMenuComponent* GetMenu() const;

	// Set / Get for the rest of the properties, for C++ use. A Set lasts until
	// game mode ends.
	Schematyc::CSharedString GetVideo() const { return Schematyc::CSharedString(m_videoFile.value.c_str()); }
	float GetVolume() const              { return m_volume; }
	void SetAutoPlay(bool v)             { m_tuning.Remember(m_autoPlay); m_autoPlay = v; }
	bool GetAutoPlay() const             { return m_autoPlay; }
	void SetLoop(bool v);
	bool GetLoop() const                 { return m_loop; }
	void SetSoundRange(float v)          { m_tuning.Remember(m_soundRange); m_soundRange = std::max(0.0f, v); }
	float GetSoundRange() const          { return m_soundRange; }
	void SetSubMaterial(int v);
	int GetSubMaterial() const           { return m_subMaterial; }
	void SetUseAction(EScreenKioskUse v) { m_tuning.Remember(m_useAction); m_useAction = v; }
	EScreenKioskUse GetUseAction() const { return m_useAction; }
	void SetUseRange(float v)            { m_tuning.Remember(m_useRange); m_useRange = std::max(0.0f, v); }
	float GetUseRange() const            { return m_useRange; }
	void SetRaycastName(const Schematyc::CSharedString& v);
	Schematyc::CSharedString GetRaycastName() const { return m_raycastName; }
	void SetKeys(const Schematyc::CSharedString& v);
	Schematyc::CSharedString GetKeys() const        { return m_keys; }
	void SetMenuTurn(int v)              { m_tuning.Remember(m_menuTurn); m_menuTurn = v; }
	int GetMenuTurn() const              { return m_menuTurn; }
	void SetMenuBackSide(bool v)         { m_tuning.Remember(m_menuBackSide); m_menuBackSide = v; }
	bool GetMenuBackSide() const         { return m_menuBackSide; }
	void SetMenuOffset(float v)          { m_tuning.Remember(m_menuOffset); m_menuOffset = v; }
	float GetMenuOffset() const          { return m_menuOffset; }

	// Hologram (menu). A Set lasts until game mode ends.
	void SetHideScreenMesh(bool v)       { m_tuning.Remember(m_hideScreenMesh); m_hideScreenMesh = v; }
	bool GetHideScreenMesh() const       { return m_hideScreenMesh; }
	void SetHologramBeam(bool v)         { m_tuning.Remember(m_hologramBeam); m_hologramBeam = v; }
	bool GetHologramBeam() const         { return m_hologramBeam; }
	void SetEmitterOffset(const Vec3& v);
	Vec3 GetEmitterOffset() const        { return m_emitterOffset; }
	//! Where the menu is drawn right now: its surface, and that surface's
	//! corner, edges and normal in the world. False when there is no mesh.
	bool GetMenuSurface(UISurface::SSurface& surface, Vec3& topLeft, Vec3& across, Vec3& down, Vec3& normal) const;

	//! Video: the picture also goes in the material's Emittance slot. Lasts
	//! until game mode ends.
	void SetScreenGlow(bool v);
	bool GetScreenGlow() const           { return m_screenGlow; }

	// Display (video only). A Set lasts until game mode ends.
	//! Screen, Projector or Both.
	void SetDisplay(EScreenKioskDisplay v);
	EScreenKioskDisplay GetDisplay() const { return m_display; }
	void SetProjectorAngle(float v);
	float GetProjectorAngle() const      { return m_projectorAngle; }
	void SetProjectorRange(float v);
	float GetProjectorRange() const      { return m_projectorRange; }
	void SetProjectorBrightness(float v) { m_tuning.Remember(m_projectorBrightness); m_projectorBrightness = std::max(0.0f, v); }
	float GetProjectorBrightness() const { return m_projectorBrightness; }
	void SetBeamBrightness(float v)      { m_tuning.Remember(m_beamBrightness); m_beamBrightness = std::max(0.0f, v); }
	void SetFakeBeam(bool v)             { m_tuning.Remember(m_fakeBeam); m_fakeBeam = v; }
	bool GetFakeBeam() const             { return m_fakeBeam; }
	void SetFakeBeamBrightness(float v)  { m_tuning.Remember(m_fakeBeamBrightness); m_fakeBeamBrightness = std::max(0.0f, v); }
	float GetFakeBeamBrightness() const  { return m_fakeBeamBrightness; }
	float GetBeamBrightness() const      { return m_beamBrightness; }
	void SetProjectorEvenBrightness(bool v) { m_tuning.Remember(m_projectorEven); m_projectorEven = v; }
	bool GetProjectorEvenBrightness() const { return m_projectorEven; }
	//! Metres from the projector to the surface it lands on (last measured);
	//! negative before the first measurement or when nothing is in range.
	float GetProjectorThrowDistance() const { return m_throwDistance; }
	//! True while the video is (to be) thrown by the projector light.
	bool UsesProjector() const           { return m_source == EScreenKioskSource::Video && m_display != EScreenKioskDisplay::Screen; }

	// Screen Light. A Set lasts until game mode ends.
	//! Turns the screen's light on or off.
	void SetScreenLight(bool v);
	bool GetScreenLight() const          { return m_screenLight; }
	void SetLightBrightness(float v)     { m_tuning.Remember(m_lightBrightness); m_lightBrightness = std::max(0.0f, v); }
	float GetLightBrightness() const     { return m_lightBrightness; }
	void SetLightRange(float v);
	float GetLightRange() const          { return m_lightRange; }
	void SetLightAngle(float v);
	float GetLightAngle() const          { return m_lightAngle; }
	void SetLightDistance(float v);
	float GetLightDistance() const       { return m_lightDistance; }
	void SetLightSmoothing(float v)      { m_tuning.Remember(m_lightSmoothing); m_lightSmoothing = std::max(0.0f, v); }
	float GetLightSmoothing() const      { return m_lightSmoothing; }
	void SetMenuLightColor(const ColorF& v);
	ColorF GetMenuLightColor() const     { return m_menuLightColor; }
	//! Node form of SetMenuLightColor: 0-1, or 0-255 when any value is over 1.
	void SetMenuLightColorRGB(float red, float green, float blue);
	void SetLightBounce(bool v);
	bool GetLightBounce() const          { return m_lightBounce; }
	void SetLightShadows(bool v);
	bool GetLightShadows() const         { return m_lightShadows; }
	//! The colour the light has right now, before Light Brightness; black when there is no light.
	ColorF GetLightColor() const         { return m_lightOn ? m_lightColor : ColorF(0.0f, 0.0f, 0.0f, 1.0f); }

	// Camera (Source = Camera). A Set lasts until game mode ends.
	//! Changes Camera Entity (by name). False when no entity has that name.
	bool SetCameraEntity(const Schematyc::CSharedString& name);
	Schematyc::CSharedString GetCameraEntity() const { return m_cameraEntity; }
	void SetCameraFps(float v)           { m_tuning.Remember(m_cameraFps); m_cameraFps = std::max(0.0f, v); }
	float GetCameraFps() const           { return m_cameraFps; }
	void SetCameraFov(float v)           { m_tuning.Remember(m_cameraFov); m_cameraFov = v; }
	float GetCameraFov() const           { return m_cameraFov; }
	void SetCameraFar(float v)           { m_tuning.Remember(m_cameraFar); m_cameraFar = v; }
	float GetCameraFar() const           { return m_cameraFar; }
	//! The camera picture's texture id (EF_GetTextureByID); 0 before the
	//! first camera update. Linear HDR: fine on a lit / glowing material;
	//! a 2D UI needs it converted to screen colours.
	int GetCameraTextureId() const       { return m_cameraTextureId; }

	//! Called when the Video Finished signal is sent; an empty function removes it.
	void SetOnFinished(std::function<void(CScreenKioskComponent&)> callback) { m_onFinished = std::move(callback); }

	EScreenKioskSource m_source = EScreenKioskSource::Video;
	//! Picked with a file dialog; the path is m_videoFile.value.
	Schematyc::KioskVideoFileName m_videoFile;
	bool  m_autoPlay = true;
	bool  m_loop = true;
	float m_volume = 1.0f;
	float m_soundRange = 15.0f;
	int   m_subMaterial = 0;
	EScreenKioskUse m_useAction = EScreenKioskUse::ClickOrFullScreen;
	float m_useRange = 6.0f;
	Schematyc::CSharedString m_raycastName = "raycast";
	Schematyc::CSharedString m_keys = "use";
	int   m_menuTurn = 0;
	bool  m_menuBackSide = false;
	float m_menuOffset = 0.005f;
	bool  m_hideScreenMesh = false;
	bool  m_hologramBeam = false;
	Vec3  m_emitterOffset = Vec3(ZERO);
	bool  m_screenLight = true;
	bool  m_screenGlow = true;
	EScreenKioskDisplay m_display = EScreenKioskDisplay::Screen;
	float m_projectorAngle = 40.0f;
	float m_projectorRange = 15.0f;
	float m_projectorBrightness = 10.0f;
	float m_beamBrightness = 10.0f;
	bool  m_fakeBeam = true;
	float m_fakeBeamBrightness = 0.02f;
	bool  m_projectorEven = true;
	float m_lightBrightness = 3.0f;
	float m_lightRange = 6.0f;
	float m_lightAngle = 140.0f;
	float m_lightDistance = 0.1f;
	float m_lightSmoothing = 0.25f;
	ColorF m_menuLightColor = ColorF(0.6f, 0.7f, 1.0f, 1.0f);
	bool  m_lightBounce = true;
	bool  m_lightShadows = true;
	Schematyc::CSharedString m_cameraEntity = "";
	int   m_cameraWidth = 1280;
	int   m_cameraHeight = 720;
	float m_cameraFps = 30.0f;
	float m_cameraFov = 60.0f;
	float m_cameraFar = 500.0f;

private:
	void Begin();
	void End();
	bool OpenVideo(bool play);
	void UpdateSound();
	void ApplyTexture();
	bool EnsureScreenMaterial();
	void RestoreMaterial();
	int  FindMeshSlot() const;
	void UpdateMenuScreen();
	bool FindPointer(const UISurface::SSurface& surface, const Vec3& topLeft, const Vec3& across, const Vec3& down,
		const Vec3& normal, float& pointerX, float& pointerY) const;
	//! Works the pointer out again right now (the raycast that asks was cast
	//! this instant) and hands it to the menu.
	bool RefreshPointer();
	void ReleaseMenuScreen();
	//! Hide Screen Mesh: takes the mesh slot's render flag off (on = true) or
	//! puts it back. Only ever touches the slot it hid.
	void SetMeshHidden(bool on);
	//! Hologram Beam: the fog-only beam from Emitter Offset to the menu.
	void UpdateHologramBeam(float frameTime);
	void ReleaseHologramBeam();

	//! Fake Beam: a cone mesh made here (two rings of points joined up, in the
	//! beam's own space: X = along the beam from the emitter) with a copy of
	//! kiosk_beam.mtl, in its own entity slot. Owner = who uses it (projector
	//! or hologram); a Release only frees its own owner's beam.
	enum EFakeBeamOwner { eFakeBeam_None = 0, eFakeBeam_Projector = 1, eFakeBeam_Hologram = 2 };
	bool UpdateFakeBeam(EFakeBeamOwner owner, const Matrix34& localTM, const std::vector<Vec3>& nearRing,
		const std::vector<Vec3>& farRing, float length, const ColorF& colour);
	void ReleaseFakeBeam(EFakeBeamOwner owner);
	bool EnsureFakeMaterial();
	//! Screen Light: follows what the screen shows; made, moved and removed as needed.
	void UpdateScreenLight(float frameTime);
	//! Average colour of the newest video frame, linear (not sRGB). False
	//! before the first frame.
	bool AverageVideoColor(ColorF& color) const;
	//! Where the light goes, in the entity's own space. False without a mesh.
	bool FindLightLocalTM(Matrix34& localTM) const;
	//! Display = Projector: at the entity's origin, shining along its +Y.
	void FindProjectorLocalTM(Matrix34& localTM) const;
	//! Even Brightness: measures the throw distance now and then and eases the
	//! bulb size towards it.
	void UpdateThrowDistance(float frameTime, const Matrix34& localTM);
	//! Brightness the loaded light should have right now (screen light or projector).
	float CurrentBrightness() const;
	//! Bulb size for the light: the eased throw distance with Even Brightness, else the engine default.
	float CurrentBulbSize() const;
	//! The fog-only beam light (projector modes, Beam Brightness > 0): an
	//! extra light slot next to the component's own one. Made after the main
	//! light (same picture, cone, range), freed with it.
	bool CreateBeam(const Matrix34& localTM);
	void ReleaseBeam();
	bool CreateLight(const Matrix34& localTM);
	void ReleaseLight();
	//! Camera: makes the camera texture (again when the size changed) and asks
	//! the renderer for a picture at Camera FPS.
	void UpdateCameraFeed(float frameTime);
	void ReleaseCameraTexture();

	CMenuVideo m_video;
	bool m_started = false;

	// The copy of the mesh's material that shows the video, the slot it is on,
	// and what that slot had before (often nothing: the mesh's own material).
	_smart_ptr<IMaterial> m_pScreenMaterial;
	_smart_ptr<IMaterial> m_pSlotMaterialBefore;
	int m_meshSlot = -1;
	int m_appliedTextureId = -1;
	float m_appliedVolume = -1.0f;

	bool m_warnedNoMesh = false;
	bool m_warnedNoDiffuse = false;
	bool m_warnedNoGlow = false;
	bool m_warnedSubMaterial = false;

	std::function<void(CScreenKioskComponent&)> m_onFinished;

	// Properties values before a Set changed them, put back when game mode ends.
	CTuningRestore m_tuning;
	string m_authoredVideoFile;
	bool m_videoFileChanged = false;
	EScreenKioskSource m_authoredSource = EScreenKioskSource::Video;
	bool m_sourceChanged = false;
	Schematyc::CSharedString m_authoredRaycastName;
	bool m_raycastNameChanged = false;
	Schematyc::CSharedString m_authoredKeys;
	bool m_keysChanged = false;
	Schematyc::CSharedString m_authoredCameraEntity;
	bool m_cameraEntityChanged = false;

	// Camera runtime state
	int      m_cameraTextureId = 0;       // renderer camera texture (0 = none)
	int      m_cameraTexWidth = 0;
	int      m_cameraTexHeight = 0;
	float    m_cameraTimer = 0.0f;        // seconds until the next picture
	EntityId m_cameraEntityId = INVALID_ENTITYID;
	string   m_cameraEntityLookedUp;      // name m_cameraEntityId was found for
	bool     m_warnedNoCamera = false;
	bool     m_warnedCameraTexture = false;
	bool     m_cameraLogged = false;

	// Menu screen
	bool m_aimedAt = false;
	bool m_menuScreenSet = false;
	bool m_warnedNoMenu = false;

	// Screen Light
	bool   m_lightOn = false;         // the light is loaded in this component's slot
	bool   m_lightDirty = true;       // a setting changed: load it again
	bool   m_lightLogged = false;
	bool   m_lightSlotUsed = false;  // this component asked the entity for its slot
	bool   m_warnedLightTexture = false;
	int    m_lightImageId = -1;       // projector picture texture the loaded light uses (-1 = the soft spot)
	bool   m_lightIsProjector = false; // the loaded light throws the video
	float  m_defaultBulbSize = 0.1f;   // SRenderLight's own bulb size (read when a light is made)
	float  m_throwDistance = -1.0f;    // last measured metres to the surface in front (projector)
	float  m_throwTimer = 0.0f;        // seconds until the next measurement
	float  m_bulbSize = -1.0f;         // eased bulb size for Even Brightness (-1 = not started)
	int    m_beamSlot = -1;            // entity slot of the fog-only beam light (-1 = none)
	bool   m_beamLogged = false;
	Matrix34 m_lightLocalTM = Matrix34(IDENTITY);
	ColorF m_lightColor = ColorF(0.0f, 0.0f, 0.0f, 1.0f);   // shown colour, before brightness
	ColorF m_videoAverage = ColorF(0.0f, 0.0f, 0.0f, 1.0f);
	int    m_videoAverageFrame = -1;
	ColorF m_authoredMenuLightColor = ColorF(0.6f, 0.7f, 1.0f, 1.0f);
	bool   m_menuLightColorChanged = false;
	Vec3   m_authoredEmitterOffset = Vec3(ZERO);
	bool   m_emitterOffsetChanged = false;

	// Hologram runtime state
	int      m_hiddenMeshSlot = -1;          // slot whose render flag Hide Screen Mesh took off
	bool     m_hiddenMeshWasDrawn = false;   // it had the render flag before (so it gets it back)
	int      m_holoSlot = -1;                // entity slot of the hologram beam light
	ColorF   m_holoColor = ColorF(0.0f, 0.0f, 0.0f, 1.0f);   // eased beam colour (fades in/out)
	Matrix34 m_holoLocalTM = Matrix34(IDENTITY);
	float    m_holoAngle = 0.0f;             // full cone the loaded beam has
	float    m_holoRange = 0.0f;
	bool     m_holoLogged = false;

	// Fake beam runtime state
	int               m_fakeSlot = -1;
	EFakeBeamOwner    m_fakeOwner = eFakeBeam_None;
	_smart_ptr<IMaterial> m_pFakeMtl;
	std::vector<Vec3> m_fakeFarBuilt;          // far ring the current mesh was built from
	Matrix34          m_fakeLocalTM = Matrix34(IDENTITY);
	float             m_fakeLengthApplied = -1.0f;
	ColorF            m_fakeColourApplied = ColorF(-1.0f, -1.0f, -1.0f, 1.0f);
	float             m_fakeBrightnessApplied = -1.0f;
	bool              m_warnedFakeParams = false;
	bool              m_warnedFakeBeam = false;
	bool              m_fakeLogged = false;
	ColorF            m_projectorTint = ColorF(1.0f, 1.0f, 1.0f, 1.0f);   // eased video colour for the projector's fake beam
	ColorF            m_projectorTintTarget = ColorF(1.0f, 1.0f, 1.0f, 1.0f);
	int               m_projectorTintFrame = -1;
};
```

```cpp
// ScreenKiosk.cpp
// Screen Kiosk: see ScreenKiosk.h.
#include "StdAfx.h"
#include "ScreenKiosk.h"

#include "EntityType.h"
#include "SimpleUIMenu.h"

#include <CryCore/StaticInstanceList.h>
#include <CryPhysics/physinterface.h>
#include <Cry3DEngine/I3DEngine.h>
#include <Cry3DEngine/IStatObj.h>
#include <Cry3DEngine/IIndexedMesh.h>
#include <CryRenderer/IRenderer.h>
#include <CryRenderer/IShader.h>
#include <CryRenderer/ITexture.h>
#include <CrySchematyc/IObject.h>
#include <CryEntitySystem/IEntitySystem.h>
#include <CrySystem/ISystem.h>

#include <cmath>
// For UpdateGIModeEntitySlotFlags, the call the stock lights use to mark a
// light slot for Total Illumination (SVOGI).
#include <DefaultComponents/Lights/ILightComponent.h>

namespace Cry
{
namespace DefaultComponents
{
// The same unqualified call ProjectorLightComponent.cpp makes from this
// namespace, so it finds the same function wherever CryCommon declares it.
inline void ScreenKioskUpdateGIModeSlotFlags(uint8 giMode, uint32& slotFlags)
{
	UpdateGIModeEntitySlotFlags(giMode, slotFlags);
}
}
}

namespace ScreenKiosk
{
namespace
{
float g_aimScreenX = -1.0f;
float g_aimScreenY = -1.0f;
}

void SetAimScreenPoint(float screenX, float screenY)
{
	g_aimScreenX = screenX;
	g_aimScreenY = screenY;
}

void GetAimScreenPoint(float& screenX, float& screenY)
{
	screenX = g_aimScreenX;
	screenY = g_aimScreenY;
}
}

namespace ScreenKioskDetail
{
bool InGame()
{
	return gEnv != nullptr && gEnv->IsGameOrSimulation();
}

// The projector picture the stock Projector Light uses when none is set:
// a soft round spot.
const char* const kLightImage = "%ENGINE%/EngineAssets/Textures/lights/softedge.dds";

bool MatricesClose(const Matrix34& a, const Matrix34& b)
{
	for (int column = 0; column < 4; ++column)
	{
		if ((a.GetColumn(column) - b.GetColumn(column)).GetLengthSquared() > 1e-8f)
		{
			return false;
		}
	}
	return true;
}

//! Video bytes are sRGB; light colours are linear.
float ByteToLinear(uint8 value)
{
	static float s_table[256];
	static bool s_ready = false;
	if (!s_ready)
	{
		for (int i = 0; i < 256; ++i)
		{
			s_table[i] = std::pow(static_cast<float>(i) / 255.0f, 2.2f);
		}
		s_ready = true;
	}
	return s_table[value];
}

// Fake beam material (the engine's TemplBeamProc light-beam shader), shipped in Assets.
const char* const kFakeBeamMaterial = "materials/screenkiosk/kiosk_beam";

//! Points around a four-cornered outline, perSide on each edge, in corner order.
void RectPerimeter(const Vec3 corners[4], int perSide, std::vector<Vec3>& out)
{
	out.clear();
	for (int edge = 0; edge < 4; ++edge)
	{
		const Vec3& from = corners[edge];
		const Vec3& to = corners[(edge + 1) % 4];
		for (int i = 0; i < perSide; ++i)
		{
			out.push_back(from + (to - from) * (static_cast<float>(i) / static_cast<float>(perSide)));
		}
	}
}

//! The emitter end: the far ring shrunk onto the beam's axis at x = 0, so the
//! cone keeps the far end's shape.
void ShrinkRing(const std::vector<Vec3>& farRing, float radius, std::vector<Vec3>& nearRing)
{
	float largest = 0.0f;
	for (const Vec3& p : farRing)
	{
		largest = std::max(largest, sqrtf(p.y * p.y + p.z * p.z));
	}
	const float scale = radius / std::max(largest, 0.0001f);
	nearRing.clear();
	for (const Vec3& p : farRing)
	{
		nearRing.push_back(Vec3(0.0f, p.y * scale, p.z * scale));
	}
}

bool RingsMoved(const std::vector<Vec3>& a, const std::vector<Vec3>& b, float tolerance)
{
	if (a.size() != b.size())
	{
		return true;
	}
	for (size_t i = 0; i < a.size(); ++i)
	{
		if ((a[i] - b[i]).GetLengthSquared() > tolerance * tolerance)
		{
			return true;
		}
	}
	return false;
}

//! A cone between two rings (same point count, beam space: X along the beam).
//! Normals point out from the beam's axis (smooth like a round cone, the
//! light-beam shader fades the glancing edges with them); the shader reads its
//! normal from the tangent frame, so tangents are filled too. No physics.
IStatObj* BuildBeamMesh(const std::vector<Vec3>& nearRing, const std::vector<Vec3>& farRing)
{
	const int ringCount = static_cast<int>(farRing.size());
	if (gEnv == nullptr || gEnv->p3DEngine == nullptr || ringCount < 3 || static_cast<int>(nearRing.size()) != ringCount)
	{
		return nullptr;
	}
	IStatObj* pStatObj = gEnv->p3DEngine->CreateStatObj();
	if (pStatObj == nullptr)
	{
		return nullptr;
	}
	IIndexedMesh* pIndexedMesh = pStatObj->GetIndexedMesh(true);
	CMesh* pMesh = pIndexedMesh != nullptr ? pIndexedMesh->GetMesh() : nullptr;
	if (pMesh == nullptr)
	{
		return nullptr;
	}

	const int vertexCount = ringCount * 2;
	const int indexCount = ringCount * 6;
	pMesh->SetVertexCount(vertexCount);
	pMesh->SetTexCoordsAndTangentsCount(vertexCount);
	pMesh->SetIndexCount(indexCount);

	AABB box(AABB::RESET);
	for (int i = 0; i < ringCount; ++i)
	{
		Vec3 outward(0.0f, farRing[i].y, farRing[i].z);
		outward.NormalizeSafe(Vec3(0.0f, 0.0f, 1.0f));
		const Vec3 tangent(1.0f, 0.0f, 0.0f);
		const Vec3 bitangent = outward.Cross(tangent);   // tangent x bitangent = outward
		const float u = static_cast<float>(i) / static_cast<float>(ringCount);
		for (int end = 0; end < 2; ++end)
		{
			const int v = i * 2 + end;
			const Vec3& position = end == 0 ? nearRing[i] : farRing[i];
			pMesh->m_pPositions[v] = position;
			pMesh->m_pNorms[v] = SMeshNormal(outward);
			pMesh->m_pTexCoord[v] = SMeshTexCoord(u, static_cast<float>(end));
			pMesh->m_pTangents[v] = SMeshTangents(tangent, bitangent, outward);
			box.Add(position);
		}
	}
	for (int i = 0; i < ringCount; ++i)
	{
		const int next = (i + 1) % ringCount;
		const vtx_idx n0 = static_cast<vtx_idx>(i * 2), f0 = static_cast<vtx_idx>(i * 2 + 1);
		const vtx_idx n1 = static_cast<vtx_idx>(next * 2), f1 = static_cast<vtx_idx>(next * 2 + 1);
		vtx_idx* pIndex = pMesh->m_pIndices + i * 6;
		pIndex[0] = n0; pIndex[1] = f0; pIndex[2] = f1;
		pIndex[3] = n0; pIndex[4] = f1; pIndex[5] = n1;
	}

	pMesh->m_subsets.clear();
	SMeshSubset subset;
	subset.nFirstIndexId = 0;
	subset.nNumIndices = indexCount;
	subset.nFirstVertId = 0;
	subset.nNumVerts = vertexCount;
	subset.nMatID = 0;
	subset.nPhysicalizeType = PHYS_GEOM_TYPE_NONE;
	subset.vCenter = box.GetCenter();
	subset.fRadius = box.GetRadius();
	pMesh->m_subsets.push_back(subset);
	pMesh->m_bbox = box;
	pIndexedMesh->SetBBox(box);

	pStatObj->Invalidate(false);   // builds the render mesh from the indexed mesh
	return pStatObj;
}

bool SetBeamParam(IRenderShaderResources* pResources, const char* szName, float value)
{
	UParamVal paramValue;
	paramValue.m_Float = value;
	return SShaderParam::SetParam(szName, &pResources->GetParameters(), paramValue);
}
}

//////////////////////////////////////////////////////////////////////////
// Lifetime

CScreenKioskComponent::~CScreenKioskComponent()
{
	NamedSignals::RemoveListener(this);
	RestoreMaterial();
	m_video.Close();
}

void CScreenKioskComponent::Initialize()
{
	// Also runs when a property is edited. Nothing plays while editing; the
	// video opens when the game starts (Begin). Adding twice is ignored.
	NamedSignals::AddListener(this);
	// A property edited during play loads the screen light again.
	m_lightDirty = true;
}

void CScreenKioskComponent::OnShutDown()
{
	NamedSignals::RemoveListener(this);
	ReleaseLight();
	ReleaseHologramBeam();
	SetMeshHidden(false);
	ReleaseMenuScreen();
	RestoreMaterial();
	ReleaseCameraTexture();
	m_video.Close();
}

Cry::Entity::EventFlags CScreenKioskComponent::GetEventMask() const
{
	return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset | Cry::Entity::EEvent::GameplayStarted;
}

void CScreenKioskComponent::ProcessEvent(const SEntityEvent& event)
{
	CRY_PROFILE_FUNCTION(PROFILE_GAME);
	if (event.event == Cry::Entity::EEvent::Reset)
	{
		if (event.nParam[0] == 1)
		{
			// Entering game mode. The graph's Start signal can arrive before
			// this Reset; a video its Play node already opened is kept.
			Begin();
		}
		else
		{
			End();
		}
		return;
	}
	if (event.event == Cry::Entity::EEvent::GameplayStarted)
	{
		// The launcher has no Reset event; in Sandbox this comes after it and does nothing.
		Begin();
		return;
	}
	if (event.event != Cry::Entity::EEvent::Update || !ScreenKioskDetail::InGame())
	{
		return;
	}
	Begin();
	if (m_source != EScreenKioskSource::Camera && m_cameraTextureId > 0)
	{
		// Source changed away from Camera: the mesh gets its own material back first.
		RestoreMaterial();
		ReleaseCameraTexture();
	}
	if (m_source == EScreenKioskSource::Camera)
	{
		if (m_video.IsOpen())
		{
			RestoreMaterial();
			m_video.Close();
		}
		SetMeshHidden(false);
		ReleaseHologramBeam();
		ReleaseMenuScreen();
		UpdateCameraFeed(event.fParam[0]);
		ApplyTexture();
		UpdateScreenLight(event.fParam[0]);
		return;
	}
	if (m_source == EScreenKioskSource::Menu)
	{
		if (m_video.IsOpen())
		{
			RestoreMaterial();
			m_video.Close();
		}
		UpdateMenuScreen();
		SetMeshHidden(m_hideScreenMesh);
		UpdateScreenLight(event.fParam[0]);
		UpdateHologramBeam(event.fParam[0]);
		return;
	}
	SetMeshHidden(false);
	ReleaseHologramBeam();
	ReleaseMenuScreen();
	if (!m_video.IsOpen())
	{
		UpdateScreenLight(event.fParam[0]);   // fades out and goes
		return;
	}

	UpdateSound();
	m_video.SetProjectorPicture(UsesProjector());
	m_video.Update(event.fParam[0]);
	if (m_display == EScreenKioskDisplay::Projector)
	{
		// No screen: the mesh (if any) keeps its own material.
		if (m_pScreenMaterial != nullptr)
		{
			RestoreMaterial();
		}
	}
	else
	{
		ApplyTexture();
	}
	UpdateScreenLight(event.fParam[0]);

	if (m_video.ConsumeEnded())
	{
		if (Schematyc::IObject* pObject = m_pEntity->GetSchematycObject())
		{
			pObject->ProcessSignal(SScreenKioskFinishedSignal(), GetGUID());
		}
		if (m_onFinished)
		{
			m_onFinished(*this);
		}
	}
}

void CScreenKioskComponent::Begin()
{
	if (m_started)
	{
		return;
	}
	m_started = true;
	m_warnedNoMesh = false;
	m_warnedNoDiffuse = false;
	m_warnedNoGlow = false;
	m_warnedSubMaterial = false;
	m_warnedNoMenu = false;
	m_warnedNoCamera = false;
	m_warnedCameraTexture = false;
	m_cameraLogged = false;
	m_cameraTimer = 0.0f;
	if (m_source == EScreenKioskSource::Video && m_autoPlay && !m_video.IsOpen() && !m_videoFile.value.empty())
	{
		OpenVideo(true);
	}
}

void CScreenKioskComponent::End()
{
	ReleaseLight();
	ReleaseHologramBeam();
	ReleaseFakeBeam(eFakeBeam_None);
	m_pFakeMtl = nullptr;   // next game picks up kiosk_beam.mtl edits
	m_fakeLogged = false;
	m_warnedFakeBeam = false;
	m_projectorTintFrame = -1;
	SetMeshHidden(false);   // the mesh is drawn again while editing
	m_holoColor = ColorF(0.0f, 0.0f, 0.0f, 1.0f);
	m_holoLogged = false;
	m_lightColor = ColorF(0.0f, 0.0f, 0.0f, 1.0f);
	m_videoAverageFrame = -1;
	m_lightLogged = false;
	m_warnedLightTexture = false;
	// The mesh gets its own material back before the video's texture goes.
	ReleaseMenuScreen();
	RestoreMaterial();
	ReleaseCameraTexture();
	m_video.Close();
	m_started = false;

	// Settings a Set changed go back to their Properties values.
	m_tuning.Restore();
	if (m_videoFileChanged)
	{
		m_videoFile.value = m_authoredVideoFile;
		m_videoFileChanged = false;
	}
	if (m_sourceChanged)
	{
		m_source = m_authoredSource;
		m_sourceChanged = false;
	}
	if (m_raycastNameChanged)
	{
		m_raycastName = m_authoredRaycastName;
		m_raycastNameChanged = false;
	}
	if (m_keysChanged)
	{
		m_keys = m_authoredKeys;
		m_keysChanged = false;
	}
	if (m_cameraEntityChanged)
	{
		m_cameraEntity = m_authoredCameraEntity;
		m_cameraEntityChanged = false;
	}
	m_cameraEntityId = INVALID_ENTITYID;
	m_cameraEntityLookedUp.clear();
	if (m_menuLightColorChanged)
	{
		m_menuLightColor = m_authoredMenuLightColor;
		m_menuLightColorChanged = false;
	}
	if (m_emitterOffsetChanged)
	{
		m_emitterOffset = m_authoredEmitterOffset;
		m_emitterOffsetChanged = false;
	}
	m_lightDirty = true;
}

void CScreenKioskComponent::SetEmitterOffset(const Vec3& v)
{
	if (!m_emitterOffsetChanged)
	{
		m_authoredEmitterOffset = m_emitterOffset;
		m_emitterOffsetChanged = true;
	}
	m_emitterOffset = v;
}

void CScreenKioskComponent::SetMeshHidden(bool on)
{
	const int wanted = (on && m_pEntity != nullptr) ? FindMeshSlot() : -1;
	if (wanted == m_hiddenMeshSlot)
	{
		return;
	}
	// Put back the slot hidden before, as it was.
	if (m_hiddenMeshSlot >= 0 && m_pEntity != nullptr && m_pEntity->IsSlotValid(m_hiddenMeshSlot) && m_hiddenMeshWasDrawn)
	{
		m_pEntity->SetSlotFlags(m_hiddenMeshSlot, m_pEntity->GetSlotFlags(m_hiddenMeshSlot) | ENTITY_SLOT_RENDER);
	}
	m_hiddenMeshSlot = -1;
	m_hiddenMeshWasDrawn = false;
	if (wanted >= 0)
	{
		// Only drawing stops: the slot's box and transform (the menu's size and
		// place, aiming) and its physics stay.
		const uint32 flags = m_pEntity->GetSlotFlags(wanted);
		m_hiddenMeshWasDrawn = (flags & ENTITY_SLOT_RENDER) != 0;
		m_pEntity->SetSlotFlags(wanted, flags & ~ENTITY_SLOT_RENDER);
		m_hiddenMeshSlot = wanted;
	}
}

void CScreenKioskComponent::ReleaseHologramBeam()
{
	ReleaseFakeBeam(eFakeBeam_Hologram);
	if (m_holoSlot >= 0 && m_pEntity != nullptr)
	{
		m_pEntity->FreeSlot(m_holoSlot);
	}
	m_holoSlot = -1;
	m_holoAngle = 0.0f;
	m_holoRange = 0.0f;
}

bool CScreenKioskComponent::EnsureFakeMaterial()
{
	if (m_pFakeMtl)
	{
		return true;
	}
	IMaterialManager* pManager = (gEnv != nullptr && gEnv->p3DEngine != nullptr) ? gEnv->p3DEngine->GetMaterialManager() : nullptr;
	IMaterial* pSource = pManager != nullptr ? pManager->LoadMaterial(ScreenKioskDetail::kFakeBeamMaterial, false) : nullptr;
	if (pSource == nullptr)
	{
		if (!m_warnedFakeBeam)
		{
			m_warnedFakeBeam = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': no fake beam, its material '%s.mtl' was not found (it comes in the zip under Assets)",
				m_pEntity->GetName(), ScreenKioskDetail::kFakeBeamMaterial);
		}
		return false;
	}
	// Each kiosk gets its own copy: length, colour and brightness are set per kiosk.
	m_pFakeMtl = pManager->CloneMaterial(pSource, -1);
	m_fakeLengthApplied = -1.0f;
	m_fakeColourApplied = ColorF(-1.0f, -1.0f, -1.0f, 1.0f);
	m_fakeBrightnessApplied = -1.0f;
	if (m_pFakeMtl)
	{
		const SShaderItem& item = m_pFakeMtl->GetShaderItem();
		if ((item.m_pShader == nullptr || stricmp(item.m_pShader->GetName(), "TemplBeamProc") != 0) && !m_warnedFakeBeam)
		{
			m_warnedFakeBeam = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': the fake beam material doesn't use the TemplBeamProc shader (shader '%s'); the beam may look wrong",
				m_pEntity->GetName(), item.m_pShader != nullptr ? item.m_pShader->GetName() : "none");
		}
	}
	return m_pFakeMtl != nullptr;
}

bool CScreenKioskComponent::UpdateFakeBeam(EFakeBeamOwner owner, const Matrix34& localTM, const std::vector<Vec3>& nearRing,
	const std::vector<Vec3>& farRing, float length, const ColorF& colour)
{
	if (m_fakeOwner != eFakeBeam_None && m_fakeOwner != owner)
	{
		ReleaseFakeBeam(m_fakeOwner);
	}
	if (!m_fakeBeam || m_fakeBeamBrightness <= 0.0f || farRing.size() < 3 || nearRing.size() != farRing.size() || length < 0.05f)
	{
		ReleaseFakeBeam(owner);
		return false;
	}
	if (m_pEntity == nullptr || !EnsureFakeMaterial())
	{
		return false;
	}

	// New mesh when the shape changed (the menu or the landing spot moved).
	if (m_fakeSlot < 0 || ScreenKioskDetail::RingsMoved(farRing, m_fakeFarBuilt, 0.02f))
	{
		IStatObj* pStatObj = ScreenKioskDetail::BuildBeamMesh(nearRing, farRing);
		const int slot = pStatObj != nullptr ? m_pEntity->SetStatObj(pStatObj, m_fakeSlot, false) : -1;   // -1 = a new slot
		if (slot < 0)
		{
			if (!m_warnedFakeBeam)
			{
				m_warnedFakeBeam = true;
				CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Screen Kiosk] '%s': could not make the fake beam mesh", m_pEntity->GetName());
			}
			return false;
		}
		m_fakeSlot = slot;
		m_fakeOwner = owner;
		m_fakeFarBuilt = farRing;
		m_pEntity->SetSlotMaterial(m_fakeSlot, m_pFakeMtl);
		m_pEntity->SetSlotFlags(m_fakeSlot, m_pEntity->GetSlotFlags(m_fakeSlot) | ENTITY_SLOT_RENDER);
		m_pEntity->SetSlotLocalTM(m_fakeSlot, localTM);
		m_fakeLocalTM = localTM;
		if (!m_fakeLogged)
		{
			m_fakeLogged = true;
			CryLog("[Screen Kiosk] '%s': fake beam on (slot %d, %s), %.1f m long, brightness %.2f",
				m_pEntity->GetName(), m_fakeSlot, owner == eFakeBeam_Hologram ? "hologram" : "projector", length, m_fakeBeamBrightness);
		}
	}
	else if (!ScreenKioskDetail::MatricesClose(localTM, m_fakeLocalTM))
	{
		m_pEntity->SetSlotLocalTM(m_fakeSlot, localTM);
		m_fakeLocalTM = localTM;
	}

	// The shader's own stretch is cancelled (OrigLength = BeamLength = the real
	// length, radii 1 in the .mtl) so the mesh keeps its size and the colour
	// runs Start -> End along it. Brightness goes into the diffuse colour
	// (colour x Fake Beam Brightness) - the path seen working - with the
	// shader's ColorMultiplier (FinalMultiplier) held at 1.
	SShaderItem& item = m_pFakeMtl->GetShaderItem();
	IRenderShaderResources* pResources = item.m_pShaderResources;
	if (pResources != nullptr && item.m_pShader != nullptr)
	{
		bool changed = false;
		bool paramsOk = true;
		if (fabsf(length - m_fakeLengthApplied) > 0.001f)
		{
			paramsOk &= ScreenKioskDetail::SetBeamParam(pResources, "BeamLength", length);
			paramsOk &= ScreenKioskDetail::SetBeamParam(pResources, "OrigLength", length);
			m_fakeLengthApplied = length;
			changed = true;
		}
		if (m_fakeBrightnessApplied != 1.0f)
		{
			paramsOk &= ScreenKioskDetail::SetBeamParam(pResources, "FinalMultiplier", 1.0f);
			m_fakeBrightnessApplied = 1.0f;
			changed = true;
		}
		if (!paramsOk && !m_warnedFakeParams)
		{
			m_warnedFakeParams = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': the fake beam material is missing BeamLength / OrigLength / FinalMultiplier in its public params; the beam may be stretched or too bright",
				m_pEntity->GetName());
		}
		const float brightness = std::max(m_fakeBeamBrightness, 0.0f);
		const ColorF shown(colour.r * brightness, colour.g * brightness, colour.b * brightness, 1.0f);
		if (fabsf(shown.r - m_fakeColourApplied.r) + fabsf(shown.g - m_fakeColourApplied.g) + fabsf(shown.b - m_fakeColourApplied.b) > 0.0005f)
		{
			pResources->SetColorValue(EFTT_DIFFUSE, shown);
			m_fakeColourApplied = shown;
			changed = true;
		}
		if (changed)
		{
			pResources->UpdateConstants(item.m_pShader);
		}
	}
	return true;
}

void CScreenKioskComponent::ReleaseFakeBeam(EFakeBeamOwner owner)
{
	if (m_fakeSlot >= 0 && (owner == eFakeBeam_None || owner == m_fakeOwner))
	{
		if (m_pEntity != nullptr)
		{
			m_pEntity->FreeSlot(m_fakeSlot);
		}
		m_fakeSlot = -1;
		m_fakeOwner = eFakeBeam_None;
		m_fakeFarBuilt.clear();
	}
}

void CScreenKioskComponent::UpdateHologramBeam(float frameTime)
{
	const bool fogWanted = m_beamBrightness > 0.0f;
	const bool fakeWanted = m_fakeBeam && m_fakeBeamBrightness > 0.0f;
	const bool wanted = m_hologramBeam && (fogWanted || fakeWanted) && m_source == EScreenKioskSource::Menu && m_menuScreenSet;

	// Fade in to Menu Light Color, fade out to nothing.
	const ColorF target = wanted ? m_menuLightColor : ColorF(0.0f, 0.0f, 0.0f, 1.0f);
	const float follow = m_lightSmoothing > 0.0f ? std::min(1.0f, std::max(frameTime, 0.0f) / m_lightSmoothing) : 1.0f;
	m_holoColor.r += (target.r - m_holoColor.r) * follow;
	m_holoColor.g += (target.g - m_holoColor.g) * follow;
	m_holoColor.b += (target.b - m_holoColor.b) * follow;
	m_holoColor.a = 1.0f;
	const bool anyBeam = m_holoSlot >= 0 || m_fakeOwner == eFakeBeam_Hologram;
	if (!wanted && (!anyBeam || m_holoColor.r + m_holoColor.g + m_holoColor.b < 0.002f))
	{
		ReleaseHologramBeam();
		return;
	}

	// From the emitter to the middle of the menu.
	UISurface::SSurface surface;
	Vec3 topLeft, across, down, normal;
	if (m_pEntity == nullptr || gEnv == nullptr || gEnv->pRenderer == nullptr || !GetMenuSurface(surface, topLeft, across, down, normal))
	{
		ReleaseHologramBeam();
		return;
	}
	const Matrix34& entityTM = m_pEntity->GetWorldTM();
	const Vec3 emitter = entityTM.TransformPoint(m_emitterOffset);

	// Aim at what the menu actually draws on the current page (its panel,
	// buttons, text), not the whole plane: the drawn part's shape follows
	// the plane's proportions, so it is measured, not assumed.
	Vec3 targetTopLeft = topLeft, targetAcross = across, targetDown = down;
	if (CSimpleUIMenuComponent* pMenu = GetMenu())
	{
		float left, top, right, bottom;
		if (pMenu->GetWorldScreenDrawnBounds(left, top, right, bottom))
		{
			targetTopLeft = surface.pixelToWorld.TransformPoint(Vec3(left, top, 0.0f));
			targetAcross = surface.pixelToWorld.TransformPoint(Vec3(right, top, 0.0f)) - targetTopLeft;
			targetDown = surface.pixelToWorld.TransformPoint(Vec3(left, bottom, 0.0f)) - targetTopLeft;
		}
	}
	const Vec3 centre = targetTopLeft + targetAcross * 0.5f + targetDown * 0.5f;
	Vec3 direction = centre - emitter;
	const float distance = direction.GetLength();
	if (distance < 0.05f)
	{
		ReleaseHologramBeam();   // emitter on the menu: nothing to throw
		return;
	}
	direction /= distance;

	// The cone just covers the menu (half its diagonal as seen from the
	// emitter) and the fog beam fades out where it reaches it.
	const float halfDiagonal = 0.5f * sqrtf(targetAcross.GetLengthSquared() + targetDown.GetLengthSquared());
	const float angle = std::min(std::max(2.0f * RAD2DEG(atan2f(halfDiagonal, distance)), 5.0f), 170.0f);
	const float range = distance * 1.02f;

	// Lights (and the fake beam's mesh) run along X; Z = up (or the menu's up when the beam is near vertical).
	Vec3 up = fabsf(direction.z) < 0.95f ? Vec3(0.0f, 0.0f, 1.0f) : (-down).GetNormalizedSafe(Vec3(0.0f, 1.0f, 0.0f));
	up -= direction * up.Dot(direction);
	up.NormalizeSafe(Vec3(1.0f, 0.0f, 0.0f));
	const Vec3 side = up.Cross(direction);
	const Matrix34 beamWorld = Matrix34::CreateFromVectors(direction, side, up, emitter);
	const Matrix34 localTM = entityTM.GetInverted() * beamWorld;

	// Fog beam (needs volumetric fog).
	if (!fogWanted)
	{
		if (m_holoSlot >= 0)
		{
			m_pEntity->FreeSlot(m_holoSlot);
			m_holoSlot = -1;
			m_holoAngle = 0.0f;
			m_holoRange = 0.0f;
		}
	}
	else if (m_holoSlot < 0 || fabsf(angle - m_holoAngle) > 0.5f || fabsf(range - m_holoRange) > 0.05f)
	{
		// Fog only, like the projector's beam: the main lighting skips it.
		SRenderLight light;
		light.SetPosition(ZERO);
		light.m_Flags = DLF_DEFERRED_LIGHT | DLF_PROJECT | DLF_THIS_AREA_ONLY | DLF_VOLUMETRIC_FOG | DLF_VOLUMETRIC_FOG_ONLY;
		light.m_fLightFrustumAngle = angle * 0.5f;
		light.SetLightColor(m_holoColor * m_beamBrightness);
		light.m_fAttenuationBulbSize = distance;   // about as bright all the way up
		light.SetSpecularMult(0.0f);
		light.m_fHDRDynamic = 0.f;
		light.SetRadius(range, light.m_fAttenuationBulbSize);
		light.m_pLightImage = gEnv->pRenderer->EF_LoadTexture(ScreenKioskDetail::kLightImage, 0);   // round soft spot
		if (light.m_pLightImage != nullptr && light.m_pLightImage->IsTextureLoaded())
		{
			const int slot = m_pEntity->LoadLight(m_holoSlot, &light);   // -1 = the next free slot
			if (slot >= 0)
			{
				m_holoSlot = slot;
				uint32 slotFlags = m_pEntity->GetSlotFlags(m_holoSlot);
				Cry::DefaultComponents::ScreenKioskUpdateGIModeSlotFlags(static_cast<uint8>(IRenderNode::eGM_None), slotFlags);
				m_pEntity->SetSlotFlags(m_holoSlot, slotFlags);
				m_pEntity->SetSlotLocalTM(m_holoSlot, localTM);
				m_holoLocalTM = localTM;
				m_holoAngle = angle;
				m_holoRange = range;
				if (!m_holoLogged)
				{
					m_holoLogged = true;
					CryLog("[Screen Kiosk] '%s': hologram fog beam on (slot %d), %.1f m from the emitter, cone %.0f deg, brightness %.1f (shows only with volumetric fog)",
						m_pEntity->GetName(), m_holoSlot, distance, angle, m_beamBrightness);
				}
			}
			else if (!m_holoLogged)
			{
				m_holoLogged = true;
				CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Screen Kiosk] '%s': could not make the hologram beam light", m_pEntity->GetName());
			}
		}
	}
	else if (!ScreenKioskDetail::MatricesClose(localTM, m_holoLocalTM))
	{
		m_pEntity->SetSlotLocalTM(m_holoSlot, localTM);
		m_holoLocalTM = localTM;
	}
	if (m_holoSlot >= 0)
	{
		if (IRenderNode* pNode = m_pEntity->GetSlotRenderNode(m_holoSlot))
		{
			if (pNode->GetRenderNodeType() == eERType_Light)
			{
				static_cast<ILightSource*>(pNode)->GetLightProperties().SetLightColor(m_holoColor * m_beamBrightness);
			}
		}
	}

	// Fake beam (no fog needed): a fan from the emitter up to the BOTTOM EDGE
	// of what the menu draws, so the menu rises out of it. A pyramid to all
	// four corners sat between the viewer and the menu and washed over it.
	// The fan has a little thickness so it isn't a flat sheet seen edge-on.
	if (fakeWanted)
	{
		const Vec3 bottomLeft = targetTopLeft + targetDown;
		const Vec3 bottomRight = bottomLeft + targetAcross;
		const Vec3 bottomCentre = (bottomLeft + bottomRight) * 0.5f;
		Vec3 fanDirection = bottomCentre - emitter;
		const float fanDistance = fanDirection.GetLength();
		if (fanDistance < 0.05f)
		{
			ReleaseFakeBeam(eFakeBeam_Hologram);   // emitter on the bottom edge: no room for a fan
		}
		else
		{
			fanDirection /= fanDistance;
			Vec3 fanUp = fabsf(fanDirection.z) < 0.95f ? Vec3(0.0f, 0.0f, 1.0f) : (-down).GetNormalizedSafe(Vec3(0.0f, 1.0f, 0.0f));
			fanUp -= fanDirection * fanUp.Dot(fanDirection);
			fanUp.NormalizeSafe(Vec3(1.0f, 0.0f, 0.0f));
			const Vec3 fanSide = fanUp.Cross(fanDirection);
			const Matrix34 fanWorld = Matrix34::CreateFromVectors(fanDirection, fanSide, fanUp, emitter);
			const Matrix34 fanLocalTM = entityTM.GetInverted() * fanWorld;
			const Matrix34 toFan = fanWorld.GetInverted();

			const float halfThickness = std::min(std::max(0.05f * targetAcross.GetLength(), 0.02f), 0.25f);
			const Vec3 thick = normal.GetNormalizedSafe(Vec3(0.0f, 1.0f, 0.0f)) * halfThickness;
			const Vec3 corners[4] = {
				toFan.TransformPoint(bottomLeft - thick),
				toFan.TransformPoint(bottomRight - thick),
				toFan.TransformPoint(bottomRight + thick),
				toFan.TransformPoint(bottomLeft + thick) };
			std::vector<Vec3> farRing, nearRing;
			ScreenKioskDetail::RectPerimeter(corners, 6, farRing);
			ScreenKioskDetail::ShrinkRing(farRing, 0.03f, nearRing);
			float length = 0.0f;
			for (const Vec3& p : farRing)
			{
				length = std::max(length, p.x);
			}
			UpdateFakeBeam(eFakeBeam_Hologram, fanLocalTM, nearRing, farRing, length, m_holoColor);
		}
	}
	else
	{
		ReleaseFakeBeam(eFakeBeam_Hologram);
	}
}

//////////////////////////////////////////////////////////////////////////
// Nodes

bool CScreenKioskComponent::OpenVideo(bool play)
{
	// The screen material stays on the mesh; ApplyTexture points it at the
	// new video's texture as soon as that has its first frame.
	m_appliedVolume = -1.0f;
	if (m_videoFile.value.empty() || m_source != EScreenKioskSource::Video)
	{
		m_video.Close();
		return false;
	}
	if (!m_video.Open(m_videoFile.value.c_str(), m_loop, true, m_volume, "Video"))
	{
		CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
			"[Screen Kiosk] '%s': could not open video '%s'", m_pEntity->GetName(), m_videoFile.value.c_str());
		return false;
	}
	UpdateSound();
	if (play)
	{
		m_video.Play();
	}
	return true;
}

bool CScreenKioskComponent::Play()
{
	if (!m_video.IsOpen())
	{
		return OpenVideo(true);
	}
	m_video.Play();
	return m_video.IsPlaying();
}

void CScreenKioskComponent::Pause()
{
	m_video.Pause();
}

void CScreenKioskComponent::Stop()
{
	RestoreMaterial();
	m_video.Close();
}

bool CScreenKioskComponent::Restart()
{
	if (!m_video.IsOpen())
	{
		return OpenVideo(true);
	}
	m_video.Restart();
	return m_video.IsPlaying();
}

bool CScreenKioskComponent::SetVideo(const Schematyc::CSharedString& path)
{
	if (!m_videoFileChanged)
	{
		m_authoredVideoFile = m_videoFile.value;
		m_videoFileChanged = true;
	}
	m_videoFile.value = path.c_str();
	if (m_videoFile.value.empty())
	{
		Stop();
		return false;
	}
	return OpenVideo(m_autoPlay);
}

bool CScreenKioskComponent::IsPlaying() const
{
	return m_video.IsPlaying();
}

void CScreenKioskComponent::SetVolume(float volume)
{
	m_tuning.Remember(m_volume);
	m_volume = std::min(std::max(volume, 0.0f), 1.0f);
	UpdateSound();
}

void CScreenKioskComponent::SetLoop(bool v)
{
	m_tuning.Remember(m_loop);
	m_loop = v;
	m_video.SetLoop(v);
}

void CScreenKioskComponent::SetSubMaterial(int v)
{
	m_tuning.Remember(m_subMaterial);
	m_subMaterial = std::max(0, v);
	m_warnedSubMaterial = false;
	m_warnedNoDiffuse = false;
	// A fresh copy of the material next frame, with the video on the new part.
	RestoreMaterial();
}

//////////////////////////////////////////////////////////////////////////
// Sound

void CScreenKioskComponent::UpdateSound()
{
	if (!m_video.IsOpen())
	{
		return;
	}
	float volume = std::min(std::max(m_volume, 0.0f), 1.0f);
	if (m_soundRange > 0.0f && volume > 0.0f && gEnv != nullptr && gEnv->pSystem != nullptr)
	{
		// Distance from the camera to the nearest point of the screen.
		const Vec3 camera = gEnv->pSystem->GetViewCamera().GetPosition();
		// The mesh's own box in the world. Not the entity's bounds: the screen
		// light's slot would stretch those out to Light Range.
		AABB box(AABB::RESET);
		const int meshSlot = FindMeshSlot();
		SEntitySlotInfo meshInfo;
		if (meshSlot >= 0 && m_pEntity->GetSlotInfo(meshSlot, meshInfo) && meshInfo.pStatObj != nullptr)
		{
			const Matrix34 slotTM = m_pEntity->GetSlotWorldTM(meshSlot);
			const AABB local = meshInfo.pStatObj->GetAABB();
			for (int corner = 0; corner < 8; ++corner)
			{
				box.Add(slotTM.TransformPoint(Vec3(
					(corner & 1) ? local.max.x : local.min.x,
					(corner & 2) ? local.max.y : local.min.y,
					(corner & 4) ? local.max.z : local.min.z)));
			}
		}
		Vec3 nearest = m_pEntity->GetWorldPos();
		if (!box.IsReset())
		{
			nearest.x = std::min(std::max(camera.x, box.min.x), box.max.x);
			nearest.y = std::min(std::max(camera.y, box.min.y), box.max.y);
			nearest.z = std::min(std::max(camera.z, box.min.z), box.max.z);
		}
		const float distance = (camera - nearest).GetLength();
		volume *= std::min(std::max(1.0f - distance / m_soundRange, 0.0f), 1.0f);
	}
	if (fabsf(volume - m_appliedVolume) > 0.005f)
	{
		m_appliedVolume = volume;
		m_video.SetVolume(volume);
	}
}

//////////////////////////////////////////////////////////////////////////
// Menu screen (Source = Menu)

CSimpleUIMenuComponent* CScreenKioskComponent::GetMenu() const
{
	return m_pEntity != nullptr ? m_pEntity->GetComponent<CSimpleUIMenuComponent>() : nullptr;
}

void CScreenKioskComponent::SetSource(EScreenKioskSource v)
{
	if (!m_sourceChanged)
	{
		m_authoredSource = m_source;
		m_sourceChanged = true;
	}
	m_source = v;
	// The update swaps what the screen shows; a video starts again by Auto Play.
	if (m_source == EScreenKioskSource::Video && m_started && m_autoPlay && !m_video.IsOpen())
	{
		OpenVideo(true);
	}
}

void CScreenKioskComponent::SetRaycastName(const Schematyc::CSharedString& v)
{
	if (!m_raycastNameChanged)
	{
		m_authoredRaycastName = m_raycastName;
		m_raycastNameChanged = true;
	}
	m_raycastName = v;
}

void CScreenKioskComponent::SetKeys(const Schematyc::CSharedString& v)
{
	if (!m_keysChanged)
	{
		m_authoredKeys = m_keys;
		m_keysChanged = true;
	}
	m_keys = v;
}

bool CScreenKioskComponent::GetMenuSurface(UISurface::SSurface& surface, Vec3& topLeft, Vec3& across, Vec3& down, Vec3& normal) const
{
	const int slot = FindMeshSlot();
	SEntitySlotInfo info;
	if (slot < 0 || !m_pEntity->GetSlotInfo(slot, info) || info.pStatObj == nullptr)
	{
		return false;
	}

	// The mesh's own box: its thinnest side is the screen's normal. Seen
	// from the front, right x up always points away from the viewer's eye
	// line the same way, whichever side is thin.
	const AABB box = info.pStatObj->GetAABB();
	const Vec3 size = box.GetSize();
	Vec3 right, up, out;
	float width, height, thickness;
	if (size.z <= size.x && size.z <= size.y)
	{
		// Lying flat (a plane on the ground): top of the screen is +Y.
		right = Vec3(1.0f, 0.0f, 0.0f); up = Vec3(0.0f, 1.0f, 0.0f); out = Vec3(0.0f, 0.0f, 1.0f);
		width = size.x; height = size.y; thickness = size.z;
	}
	else if (size.y <= size.x)
	{
		// Standing, facing -Y.
		right = Vec3(1.0f, 0.0f, 0.0f); up = Vec3(0.0f, 0.0f, 1.0f); out = Vec3(0.0f, -1.0f, 0.0f);
		width = size.x; height = size.z; thickness = size.y;
	}
	else
	{
		// Standing, facing +X.
		right = Vec3(0.0f, 1.0f, 0.0f); up = Vec3(0.0f, 0.0f, 1.0f); out = Vec3(1.0f, 0.0f, 0.0f);
		width = size.y; height = size.z; thickness = size.x;
	}
	if (m_menuBackSide)
	{
		right = -right;
		out = -out;
	}
	for (int turn = ((m_menuTurn % 4) + 4) % 4; turn > 0; --turn)
	{
		// A quarter turn clockwise, as the viewer sees it.
		const Vec3 oldRight = right;
		right = -up;
		up = oldRight;
		std::swap(width, height);
	}
	if (width < 0.001f || height < 0.001f)
	{
		return false;
	}

	const Matrix34 slotTM = m_pEntity->GetSlotWorldTM(slot);
	const Vec3 localTopLeft = box.GetCenter() - right * (width * 0.5f) + up * (height * 0.5f) + out * (thickness * 0.5f);
	across = slotTM.TransformVector(right * width);
	down = slotTM.TransformVector(up * -height);
	normal = slotTM.TransformVector(out);
	const float acrossLength = across.GetLength();
	const float downLength = down.GetLength();
	if (acrossLength < 0.0001f || downLength < 0.0001f || normal.GetLengthSquared() < 1e-12f)
	{
		return false;
	}
	normal.Normalize();
	topLeft = slotTM.TransformPoint(localTopLeft) + normal * m_menuOffset;

	// 1080 pixels tall whatever the mesh's size, so text stays sharp; the
	// width follows the mesh's shape. The menu scales its layout to this the
	// same way it scales to a real screen.
	const float kPixelsTall = 1080.0f;
	surface.height = kPixelsTall;
	surface.width = kPixelsTall * acrossLength / downLength;
	const float metresPerPixel = downLength / kPixelsTall;
	surface.pixelToWorld = Matrix34::CreateFromVectors(
		across / surface.width, down / surface.height, normal * metresPerPixel, topLeft);
	return true;
}

void CScreenKioskComponent::UpdateMenuScreen()
{
	m_aimedAt = false;
	CSimpleUIMenuComponent* pMenu = GetMenu();
	if (pMenu == nullptr)
	{
		if (!m_warnedNoMenu)
		{
			m_warnedNoMenu = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': Source is Menu, but this entity has no Simple UI Menu component to show", m_pEntity->GetName());
		}
		return;
	}

	UISurface::SSurface surface;
	Vec3 topLeft, across, down, normal;
	if (!GetMenuSurface(surface, topLeft, across, down, normal))
	{
		if (!m_warnedNoMesh)
		{
			m_warnedNoMesh = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': no mesh on this entity to show the menu on (add a Static Mesh component, e.g. a plane)", m_pEntity->GetName());
		}
		ReleaseMenuScreen();
		return;
	}
	if (!m_menuScreenSet)
	{
		m_menuScreenSet = true;
		CryLog("[Screen Kiosk] '%s': menu '%s' on the mesh, %.2f x %.2f m (%.0f x %.0f pixels)", m_pEntity->GetName(),
			pMenu->GetLayoutFile().c_str(), across.GetLength(), down.GetLength(), surface.width, surface.height);
	}
	pMenu->SetWorldScreen(&surface);

	// Pointer: where the player's aim (the crosshair) meets the screen.
	float pointerX = 0.0f, pointerY = 0.0f;
	m_aimedAt = !pMenu->IsMenuOpen() && FindPointer(surface, topLeft, across, down, normal, pointerX, pointerY);
	pMenu->SetWorldPointer(m_aimedAt, pointerX, pointerY);
}

bool CScreenKioskComponent::FindPointer(const UISurface::SSurface& surface, const Vec3& topLeft, const Vec3& across,
	const Vec3& down, const Vec3& normal, float& pointerX, float& pointerY) const
{
	if (gEnv == nullptr || gEnv->pSystem == nullptr || gEnv->pRenderer == nullptr)
	{
		return false;
	}
	const float viewportWidth = static_cast<float>(gEnv->pRenderer->GetOverlayWidth());
	const float viewportHeight = static_cast<float>(gEnv->pRenderer->GetOverlayHeight());
	if (viewportWidth <= 0.0f || viewportHeight <= 0.0f)
	{
		return false;
	}

	// The same ray Screen Raycast builds (GetScreenRay), through the screen
	// point it last cast from.
	float screenX = -1.0f, screenY = -1.0f;
	ScreenKiosk::GetAimScreenPoint(screenX, screenY);
	const float pixelX = screenX < 0.0f ? viewportWidth * 0.5f : screenX;
	const float pixelY = screenY < 0.0f ? viewportHeight * 0.5f : screenY;
	const CCamera& camera = gEnv->pSystem->GetViewCamera();
	const float normalizedX = (pixelX / viewportWidth) * 2.0f - 1.0f;
	const float normalizedY = 1.0f - (pixelY / viewportHeight) * 2.0f;
	const float tanHalfFov = tanf(camera.GetFov() * 0.5f);
	const Matrix34& cameraMatrix = camera.GetMatrix();
	const Vec3 eye = cameraMatrix.GetTranslation();
	Vec3 look = cameraMatrix.GetColumn1()
		+ cameraMatrix.GetColumn0() * (normalizedX * tanHalfFov * camera.GetProjRatio())
		+ cameraMatrix.GetColumn2() * (normalizedY * tanHalfFov);
	look.NormalizeSafe(cameraMatrix.GetColumn1());

	const float facing = look.Dot(normal);
	if (facing >= -0.001f)
	{
		return false;   // looking at its back, or along it
	}
	const float distance = (topLeft - eye).Dot(normal) / facing;
	if (distance <= 0.0f || (m_useRange > 0.0f && distance > m_useRange))
	{
		return false;
	}
	const Vec3 onPlane = eye + look * distance - topLeft;
	const float u = onPlane.Dot(across) / across.GetLengthSquared();
	const float v = onPlane.Dot(down) / down.GetLengthSquared();
	if (u < 0.0f || u > 1.0f || v < 0.0f || v > 1.0f)
	{
		return false;
	}
	pointerX = u * surface.width;
	pointerY = v * surface.height;
	return true;
}

bool CScreenKioskComponent::RefreshPointer()
{
	m_aimedAt = false;
	CSimpleUIMenuComponent* pMenu = GetMenu();
	UISurface::SSurface surface;
	Vec3 topLeft, across, down, normal;
	if (pMenu == nullptr || pMenu->IsMenuOpen() || !GetMenuSurface(surface, topLeft, across, down, normal))
	{
		return false;
	}
	float pointerX = 0.0f, pointerY = 0.0f;
	m_aimedAt = FindPointer(surface, topLeft, across, down, normal, pointerX, pointerY);
	pMenu->SetWorldScreen(&surface);
	m_menuScreenSet = true;
	pMenu->SetWorldPointer(m_aimedAt, pointerX, pointerY);
	return m_aimedAt;
}

void CScreenKioskComponent::ReleaseMenuScreen()
{
	m_aimedAt = false;
	if (!m_menuScreenSet)
	{
		return;
	}
	m_menuScreenSet = false;
	if (CSimpleUIMenuComponent* pMenu = GetMenu())
	{
		pMenu->SetWorldScreen(nullptr);
	}
}

bool CScreenKioskComponent::UseScreen()
{
	CSimpleUIMenuComponent* pMenu = GetMenu();
	if (m_source != EScreenKioskSource::Menu || pMenu == nullptr || pMenu->IsMenuOpen() || !RefreshPointer())
	{
		return false;
	}
	const string button = pMenu->GetWorldPointerButton();
	bool clicked = false;
	bool opened = false;
	switch (m_useAction)
	{
	case EScreenKioskUse::Click:
		clicked = pMenu->ClickWorldPointer();
		break;
	case EScreenKioskUse::FullScreen:
		opened = pMenu->ShowMenu();
		break;
	case EScreenKioskUse::ClickOrFullScreen:
		clicked = pMenu->ClickWorldPointer();
		opened = !clicked && pMenu->ShowMenu();
		break;
	case EScreenKioskUse::Nothing:
		break;
	}
	CryLog("[Screen Kiosk] '%s': used, aiming at %s%s%s -> %s", m_pEntity->GetName(),
		button.empty() ? "no button" : "button '", button.c_str(), button.empty() ? "" : "'",
		clicked ? "clicked" : (opened ? "opened full screen" : "nothing"));
	return clicked || opened;
}

bool CScreenKioskComponent::ClickScreen()
{
	CSimpleUIMenuComponent* pMenu = GetMenu();
	return m_source == EScreenKioskSource::Menu && pMenu != nullptr && RefreshPointer() && pMenu->ClickWorldPointer();
}

bool CScreenKioskComponent::OpenFullScreen()
{
	CSimpleUIMenuComponent* pMenu = GetMenu();
	return m_source == EScreenKioskSource::Menu && pMenu != nullptr && pMenu->ShowMenu();
}

Schematyc::CSharedString CScreenKioskComponent::GetAimedButton() const
{
	const CSimpleUIMenuComponent* pMenu = GetMenu();
	if (m_source != EScreenKioskSource::Menu || pMenu == nullptr || !m_aimedAt)
	{
		return Schematyc::CSharedString();
	}
	return Schematyc::CSharedString(pMenu->GetWorldPointerButton().c_str());
}

void CScreenKioskComponent::OnSignalByName(const char* szName, const SNamedSignalReceived& payload, EntityId target)
{
	// The player's raycast, the one doors listen to. What it hit does not
	// matter here (the mesh needs no physics): aiming at the screen does.
	if (m_source != EScreenKioskSource::Menu || !ScreenKioskDetail::InGame() || m_raycastName.empty() ||
		!NamedSignals::NameInList(m_raycastName.c_str(), szName))
	{
		return;
	}
	if (!m_keys.empty() && !EntityTypes::ListsMatch(m_keys.c_str(), payload.m_text2.c_str()))
	{
		return;
	}
	UseScreen();
}

//////////////////////////////////////////////////////////////////////////
// Screen material

int CScreenKioskComponent::FindMeshSlot() const
{
	const int count = m_pEntity->GetSlotCount();
	for (int slot = 0; slot < count; ++slot)
	{
		SEntitySlotInfo info;
		if (slot != m_fakeSlot && m_pEntity->GetSlotInfo(slot, info) && info.pStatObj != nullptr)   // the fake beam has a mesh too
		{
			return slot;
		}
	}
	return -1;
}

bool CScreenKioskComponent::EnsureScreenMaterial()
{
	if (gEnv == nullptr || gEnv->p3DEngine == nullptr)
	{
		return false;
	}

	// The slot the copy was made for must still hold a mesh.
	SEntitySlotInfo info;
	if (m_meshSlot >= 0 && !(m_pEntity->GetSlotInfo(m_meshSlot, info) && info.pStatObj != nullptr))
	{
		RestoreMaterial();
	}
	if (m_meshSlot < 0)
	{
		m_meshSlot = FindMeshSlot();
		if (m_meshSlot < 0 || !m_pEntity->GetSlotInfo(m_meshSlot, info) || info.pStatObj == nullptr)
		{
			m_meshSlot = -1;
			if (!m_warnedNoMesh)
			{
				m_warnedNoMesh = true;
				CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
					"[Screen Kiosk] '%s': no mesh on this entity to show the video on (add a Static Mesh component)", m_pEntity->GetName());
			}
			return false;
		}
	}

	IMaterial* pSlotMaterial = m_pEntity->GetSlotMaterial(m_meshSlot);
	if (m_pScreenMaterial != nullptr && pSlotMaterial == m_pScreenMaterial.get())
	{
		return true;
	}

	// First time, or something else put a material on the slot since (the
	// mesh was reloaded): copy what is there now.
	m_pScreenMaterial = nullptr;
	m_appliedTextureId = -1;

	IMaterial* pBase = pSlotMaterial;
	if (pBase == nullptr)
	{
		pBase = m_pEntity->GetMaterial();
	}
	if (pBase == nullptr)
	{
		pBase = info.pStatObj->GetMaterial();
	}
	IMaterialManager* pManager = gEnv->p3DEngine->GetMaterialManager();
	if (pBase == nullptr || pManager == nullptr)
	{
		return false;
	}

	m_pSlotMaterialBefore = pSlotMaterial;
	m_pScreenMaterial = pManager->CloneMaterial(pBase);
	if (m_pScreenMaterial == nullptr)
	{
		m_pSlotMaterialBefore = nullptr;
		return false;
	}
	m_pEntity->SetSlotMaterial(m_meshSlot, m_pScreenMaterial);
	return true;
}

void CScreenKioskComponent::RestoreMaterial()
{
	if (m_pScreenMaterial != nullptr && m_meshSlot >= 0 && m_pEntity != nullptr &&
		m_pEntity->GetSlotMaterial(m_meshSlot) == m_pScreenMaterial.get())
	{
		m_pEntity->SetSlotMaterial(m_meshSlot, m_pSlotMaterialBefore);
	}
	// The copy holds its own count on the video's texture and lets go of it
	// when the engine deletes the copy.
	m_pScreenMaterial = nullptr;
	m_pSlotMaterialBefore = nullptr;
	m_meshSlot = -1;
	m_appliedTextureId = -1;
}

void CScreenKioskComponent::ApplyTexture()
{
	const bool camera = m_source == EScreenKioskSource::Camera;
	const int textureId = camera ? m_cameraTextureId : m_video.GetTextureId();
	if (textureId <= 0 || gEnv == nullptr || gEnv->pRenderer == nullptr)
	{
		return;   // no frame decoded yet / no camera texture yet
	}
	if (!EnsureScreenMaterial() || textureId == m_appliedTextureId)
	{
		return;
	}

	// The part of the material that is the screen.
	IMaterial* pTarget = m_pScreenMaterial;
	const int subCount = m_pScreenMaterial->GetSubMtlCount();
	if (subCount > 0)
	{
		int index = m_subMaterial;
		if (index < 0 || index >= subCount)
		{
			if (!m_warnedSubMaterial)
			{
				m_warnedSubMaterial = true;
				CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
					"[Screen Kiosk] '%s': Sub Material %d, but material '%s' has %d (0 to %d); using 0",
					m_pEntity->GetName(), m_subMaterial, m_pScreenMaterial->GetName(), subCount, subCount - 1);
			}
			index = 0;
		}
		pTarget = m_pScreenMaterial->GetSubMtl(index);
	}

	// IMaterial::SetTexture swaps the texture inside the existing Diffuse
	// entry; with no entry there it would crash.
	IRenderShaderResources* pResources = pTarget != nullptr ? pTarget->GetShaderItem().m_pShaderResources : nullptr;
	if (pResources == nullptr || pResources->GetTexture(EFTT_DIFFUSE) == nullptr)
	{
		if (!m_warnedNoDiffuse)
		{
			m_warnedNoDiffuse = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': material '%s' has no Diffuse texture for the video / camera picture to replace. "
				"Give it one in the Material Editor (any picture)%s",
				m_pEntity->GetName(), m_pScreenMaterial->GetName(),
				subCount > 0 ? ", or point Sub Material at the part that is the screen" : "");
		}
		return;
	}

	ITexture* pTexture = gEnv->pRenderer->EF_GetTextureByID(textureId);
	if (pTexture == nullptr)
	{
		return;
	}
	// Screen Glow: Illum's glow is Emissive colour x intensity x the Emittance
	// texture, so the video in Emittance makes the screen shine with the
	// picture. Same rule as Diffuse: only swap into an entry that exists.
	const bool hasEmittance = pResources->GetTexture(EFTT_EMITTANCE) != nullptr;

	// SetTexture releases the texture it replaces but does not count the new
	// one, and the material releases it again when it is deleted. So it is
	// counted here, once per swap and per slot (never per frame).
	pTexture->AddRef();
	pTarget->SetTexture(textureId, EFTT_DIFFUSE);
	m_appliedTextureId = textureId;

	const char* szGlow = "";
	if (m_screenGlow)
	{
		if (hasEmittance)
		{
			pTexture->AddRef();
			pTarget->SetTexture(textureId, EFTT_EMITTANCE);
			szGlow = ", glowing (Emittance)";
		}
		else if (!m_warnedNoGlow)
		{
			m_warnedNoGlow = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': Screen Glow is on but material '%s' has no Emittance texture. "
				"In the Material Editor put any picture in Emittance and set Emissive Intensity above 0 (try 2-10)",
				m_pEntity->GetName(), pTarget->GetName());
		}
	}

	string part;
	if (subCount > 0)
	{
		part.Format(", sub-material '%s'", pTarget->GetName());
	}
	if (camera)
	{
		CryLog("[Screen Kiosk] '%s': camera '%s' (%dx%d, %.0f fps) on material '%s'%s%s", m_pEntity->GetName(), m_cameraEntity.c_str(),
			m_cameraTexWidth, m_cameraTexHeight, m_cameraFps, m_pScreenMaterial->GetName(), part.c_str(), szGlow);
	}
	else
	{
		CryLog("[Screen Kiosk] '%s': video '%s' (%dx%d) on material '%s'%s%s", m_pEntity->GetName(), m_videoFile.value.c_str(),
			m_video.GetWidth(), m_video.GetHeight(), m_pScreenMaterial->GetName(), part.c_str(), szGlow);
	}
}

//////////////////////////////////////////////////////////////////////////
// Screen Light

void CScreenKioskComponent::SetScreenGlow(bool v)
{
	m_tuning.Remember(m_screenGlow);
	if (v == m_screenGlow)
	{
		return;
	}
	m_screenGlow = v;
	// Turning it off has to put the material's own Emittance back, so the
	// copy is dropped; the next update makes a fresh one with the new setting.
	if (m_pScreenMaterial != nullptr && (m_source == EScreenKioskSource::Video || m_source == EScreenKioskSource::Camera))
	{
		RestoreMaterial();
	}
}

void CScreenKioskComponent::SetDisplay(EScreenKioskDisplay v)
{
	m_tuning.Remember(m_display);
	if (v == m_display)
	{
		return;
	}
	m_display = v;
	m_lightDirty = true;   // screen light <-> projector
}

void CScreenKioskComponent::SetProjectorAngle(float v)
{
	m_tuning.Remember(m_projectorAngle);
	m_projectorAngle = std::min(std::max(v, 5.0f), 170.0f);
	m_lightDirty = true;
}

void CScreenKioskComponent::SetProjectorRange(float v)
{
	m_tuning.Remember(m_projectorRange);
	m_projectorRange = std::max(0.1f, v);
	m_lightDirty = true;
}

void CScreenKioskComponent::SetScreenLight(bool v)
{
	m_tuning.Remember(m_screenLight);
	m_screenLight = v;
}

void CScreenKioskComponent::SetLightRange(float v)
{
	m_tuning.Remember(m_lightRange);
	m_lightRange = std::max(0.1f, v);
	m_lightDirty = true;
}

void CScreenKioskComponent::SetLightAngle(float v)
{
	m_tuning.Remember(m_lightAngle);
	m_lightAngle = std::min(std::max(v, 10.0f), 170.0f);
	m_lightDirty = true;
}

void CScreenKioskComponent::SetLightDistance(float v)
{
	m_tuning.Remember(m_lightDistance);
	m_lightDistance = v;   // the light moves on the next update
}

void CScreenKioskComponent::SetMenuLightColor(const ColorF& v)
{
	if (!m_menuLightColorChanged)
	{
		m_authoredMenuLightColor = m_menuLightColor;
		m_menuLightColorChanged = true;
	}
	m_menuLightColor = ColorF(std::max(0.0f, v.r), std::max(0.0f, v.g), std::max(0.0f, v.b), 1.0f);
}

void CScreenKioskComponent::SetMenuLightColorRGB(float red, float green, float blue)
{
	// 0-1, or 0-255 when any value is over 1 (like Set Menu Glow Color).
	const float scale = (red > 1.0f || green > 1.0f || blue > 1.0f) ? 1.0f / 255.0f : 1.0f;
	SetMenuLightColor(ColorF(red * scale, green * scale, blue * scale, 1.0f));
}

void CScreenKioskComponent::SetLightBounce(bool v)
{
	m_tuning.Remember(m_lightBounce);
	m_lightBounce = v;
	m_lightDirty = true;
}

void CScreenKioskComponent::SetLightShadows(bool v)
{
	m_tuning.Remember(m_lightShadows);
	m_lightShadows = v;
	m_lightDirty = true;
}

bool CScreenKioskComponent::AverageVideoColor(ColorF& color) const
{
	const uint8* pPixels = m_video.GetPixels();
	const int width = m_video.GetWidth();
	const int height = m_video.GetHeight();
	if (pPixels == nullptr || width <= 0 || height <= 0)
	{
		return false;
	}
	// A 16 x 16 grid of samples, each in the middle of its cell: plenty for
	// an average and costs nothing.
	const int kSteps = 16;
	float red = 0.0f, green = 0.0f, blue = 0.0f;
	for (int sy = 0; sy < kSteps; ++sy)
	{
		const int y = std::min(height - 1, ((2 * sy + 1) * height) / (2 * kSteps));
		for (int sx = 0; sx < kSteps; ++sx)
		{
			const int x = std::min(width - 1, ((2 * sx + 1) * width) / (2 * kSteps));
			const uint8* pPixel = pPixels + (static_cast<size_t>(y) * width + x) * 4;
			red += ScreenKioskDetail::ByteToLinear(pPixel[0]);
			green += ScreenKioskDetail::ByteToLinear(pPixel[1]);
			blue += ScreenKioskDetail::ByteToLinear(pPixel[2]);
		}
	}
	const float count = static_cast<float>(kSteps * kSteps);
	color = ColorF(red / count, green / count, blue / count, 1.0f);
	return true;
}

bool CScreenKioskComponent::FindLightLocalTM(Matrix34& localTM) const
{
	UISurface::SSurface surface;
	Vec3 topLeft, across, down, normal;
	if (!GetMenuSurface(surface, topLeft, across, down, normal))
	{
		return false;
	}
	// Lights shine along their X axis (the stock lights turn their slot for
	// that), so X = out of the screen, Z = the screen's up.
	const Vec3 position = topLeft + across * 0.5f + down * 0.5f + normal * m_lightDistance;
	Vec3 up = -down;
	up -= normal * up.Dot(normal);
	up.NormalizeSafe(Vec3(0.0f, 0.0f, 1.0f));
	if (fabsf(up.Dot(normal)) > 0.99f)
	{
		return false;
	}
	const Vec3 side = up.Cross(normal);
	const Matrix34 world = Matrix34::CreateFromVectors(normal, side, up, position);
	localTM = m_pEntity->GetWorldTM().GetInverted() * world;
	return true;
}

void CScreenKioskComponent::FindProjectorLocalTM(Matrix34& localTM) const
{
	// Lights shine along their X axis: X = the entity's forward (+Y), Z = up.
	localTM = Matrix34::CreateFromVectors(Vec3(0.0f, 1.0f, 0.0f), Vec3(-1.0f, 0.0f, 0.0f), Vec3(0.0f, 0.0f, 1.0f), Vec3(ZERO));
}

bool CScreenKioskComponent::CreateLight(const Matrix34& localTM)
{
	if (gEnv == nullptr || gEnv->pRenderer == nullptr)
	{
		return false;
	}

	// Projector / Both: the light throws the video picture instead of a soft spot.
	const bool projector = UsesProjector();

	// Built like the stock Projector Light (ProjectorLightComponent.cpp).
	SRenderLight light;
	light.SetPosition(ZERO);
	// Projector: the fog beam is its own fog-only light (Beam Brightness), so this one stays out of the fog.
	light.m_Flags = DLF_DEFERRED_LIGHT | DLF_PROJECT | DLF_THIS_AREA_ONLY | (projector ? 0 : DLF_VOLUMETRIC_FOG);
	// Half the cone, as the engine counts it (SVOGI doubles it back).
	light.m_fLightFrustumAngle = projector
		? std::min(std::max(m_projectorAngle, 5.0f), 170.0f) * 0.5f
		: std::min(std::max(m_lightAngle, 10.0f), 170.0f) * 0.5f;
	light.SetLightColor(m_lightColor * CurrentBrightness());
	// The engine's own bulb size; Even Brightness swaps in the throw distance.
	m_defaultBulbSize = light.m_fAttenuationBulbSize;
	if (projector)
	{
		light.m_fAttenuationBulbSize = CurrentBulbSize();
	}
	light.SetSpecularMult(1.0f);
	light.m_fHDRDynamic = 0.f;
	const float range = std::max(0.1f, projector ? m_projectorRange : m_lightRange);
	light.SetRadius(range, light.m_fAttenuationBulbSize);
	if (m_lightShadows)
	{
		light.m_Flags |= DLF_CASTSHADOW_MAPS;
		light.SetShadowBiasParams(1.0f, 1.0f);
		light.m_fShadowUpdateMinRadius = range;
		light.m_nShadowUpdateRatio = std::max<uint16>(1, static_cast<uint16>(1 << DL_SHADOW_UPDATE_SHIFT));   // update every frame
	}
	int imageId = -1;
	if (projector)
	{
		// The video's square projector picture (MenuVideo). EF_GetTextureByID
		// doesn't count it; EF_LoadTexture does, and the light lets go of its
		// picture like one that was loaded, so it is counted here once.
		imageId = m_video.GetProjectorTextureId();
		ITexture* pPicture = imageId > 0 ? gEnv->pRenderer->EF_GetTextureByID(imageId) : nullptr;
		if (pPicture == nullptr)
		{
			return false;   // no frame yet; tried again next update
		}
		pPicture->AddRef();
		light.m_pLightImage = pPicture;
	}
	else
	{
		light.m_pLightImage = gEnv->pRenderer->EF_LoadTexture(ScreenKioskDetail::kLightImage, 0);
		if (light.m_pLightImage == nullptr || !light.m_pLightImage->IsTextureLoaded())
		{
			if (!m_warnedLightTexture)
			{
				m_warnedLightTexture = true;
				CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
					"[Screen Kiosk] '%s': no screen light, its picture '%s' did not load", m_pEntity->GetName(), ScreenKioskDetail::kLightImage);
			}
			return false;
		}
	}

	m_pEntity->UpdateLightClipBounds(light);
	ReleaseBeam();   // made again right after, from the new main light's settings
	m_lightSlotUsed = true;
	m_pEntity->LoadLight(GetOrMakeEntitySlotId(), &light);
	const int slot = GetEntitySlotId();
	m_pEntity->SetSlotLocalTM(slot, localTM);
	m_lightLocalTM = localTM;

	uint32 slotFlags = m_pEntity->GetSlotFlags(slot);
	Cry::DefaultComponents::ScreenKioskUpdateGIModeSlotFlags(
		static_cast<uint8>(m_lightBounce ? IRenderNode::eGM_DynamicVoxelization : IRenderNode::eGM_None), slotFlags);
	m_pEntity->SetSlotFlags(slot, slotFlags);

	m_lightOn = true;
	m_lightDirty = false;
	m_lightImageId = imageId;
	if (!m_lightLogged || projector != m_lightIsProjector)
	{
		m_lightLogged = true;
		CryLog("[Screen Kiosk] '%s': %s on, range %.1f m, cone %.0f deg, SVOGI bounce %s, shadows %s",
			m_pEntity->GetName(),
			projector ? (m_display == EScreenKioskDisplay::Projector ? "video projector (from the entity, +Y)" : "video projector (from the screen)") : "screen light",
			range, light.m_fLightFrustumAngle * 2.0f, m_lightBounce ? "on" : "off", m_lightShadows ? "on" : "off");
	}
	m_lightIsProjector = projector;
	return true;
}

bool CScreenKioskComponent::CreateBeam(const Matrix34& localTM)
{
	ReleaseBeam();
	if (gEnv == nullptr || gEnv->pRenderer == nullptr || !UsesProjector() || m_beamBrightness <= 0.0f)
	{
		return false;
	}
	const int imageId = m_video.GetProjectorTextureId();
	ITexture* pPicture = imageId > 0 ? gEnv->pRenderer->EF_GetTextureByID(imageId) : nullptr;
	if (pPicture == nullptr)
	{
		return false;
	}

	// The same projector as the main light, but fog only: the volumetric fog
	// takes every DLF_VOLUMETRIC_FOG light (VolumetricFog.cpp) and the main
	// lighting skips DLF_VOLUMETRIC_FOG_ONLY ones (TiledLightVolumes.cpp).
	SRenderLight light;
	light.SetPosition(ZERO);
	light.m_Flags = DLF_DEFERRED_LIGHT | DLF_PROJECT | DLF_THIS_AREA_ONLY | DLF_VOLUMETRIC_FOG | DLF_VOLUMETRIC_FOG_ONLY;
	light.m_fLightFrustumAngle = std::min(std::max(m_projectorAngle, 5.0f), 170.0f) * 0.5f;
	light.SetLightColor(m_lightColor * m_beamBrightness);
	light.m_fAttenuationBulbSize = CurrentBulbSize();
	light.SetSpecularMult(0.0f);
	light.m_fHDRDynamic = 0.f;
	const float range = std::max(0.1f, m_projectorRange);
	light.SetRadius(range, light.m_fAttenuationBulbSize);
	if (m_lightShadows)
	{
		// Shadows in the beam: people and objects cut dark shafts through it.
		light.m_Flags |= DLF_CASTSHADOW_MAPS;
		light.SetShadowBiasParams(1.0f, 1.0f);
		light.m_fShadowUpdateMinRadius = range;
		light.m_nShadowUpdateRatio = std::max<uint16>(1, static_cast<uint16>(1 << DL_SHADOW_UPDATE_SHIFT));
	}
	pPicture->AddRef();   // counted like the main light's picture
	light.m_pLightImage = pPicture;

	// -1 = the entity picks a free slot and returns it.
	const int slot = m_pEntity->LoadLight(-1, &light);
	if (slot < 0)
	{
		if (!m_beamLogged)
		{
			m_beamLogged = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Screen Kiosk] '%s': could not make the fog beam light", m_pEntity->GetName());
		}
		return false;
	}
	m_beamSlot = slot;
	m_pEntity->SetSlotLocalTM(m_beamSlot, localTM);

	// No SVOGI bounce from the beam (the main light does that).
	uint32 slotFlags = m_pEntity->GetSlotFlags(m_beamSlot);
	Cry::DefaultComponents::ScreenKioskUpdateGIModeSlotFlags(static_cast<uint8>(IRenderNode::eGM_None), slotFlags);
	m_pEntity->SetSlotFlags(m_beamSlot, slotFlags);

	if (!m_beamLogged)
	{
		m_beamLogged = true;
		CryLog("[Screen Kiosk] '%s': fog beam on (slot %d), brightness %.1f, shadows %s (shows only with volumetric fog)",
			m_pEntity->GetName(), m_beamSlot, m_beamBrightness, m_lightShadows ? "on" : "off");
	}
	return true;
}

void CScreenKioskComponent::ReleaseBeam()
{
	if (m_beamSlot >= 0 && m_pEntity != nullptr)
	{
		m_pEntity->FreeSlot(m_beamSlot);
	}
	m_beamSlot = -1;
}

void CScreenKioskComponent::ReleaseLight()
{
	ReleaseBeam();
	ReleaseFakeBeam(eFakeBeam_Projector);
	if (m_lightSlotUsed && m_pEntity != nullptr)
	{
		FreeEntitySlot();
	}
	m_lightSlotUsed = false;
	m_lightOn = false;
	m_lightDirty = true;
	m_lightImageId = -1;
	m_throwDistance = -1.0f;
	m_throwTimer = 0.0f;
	m_bulbSize = -1.0f;
}

float CScreenKioskComponent::CurrentBrightness() const
{
	return UsesProjector() ? m_projectorBrightness : m_lightBrightness;
}

float CScreenKioskComponent::CurrentBulbSize() const
{
	if (UsesProjector() && m_projectorEven && m_bulbSize > 0.0f)
	{
		return m_bulbSize;
	}
	return m_defaultBulbSize;
}

void CScreenKioskComponent::UpdateThrowDistance(float frameTime, const Matrix34& localTM)
{
	const float range = std::max(0.1f, m_projectorRange);
	m_throwTimer -= std::max(frameTime, 0.0f);
	if (m_throwTimer <= 0.0f && gEnv != nullptr && gEnv->pPhysicalWorld != nullptr)
	{
		m_throwTimer = 0.2f;
		// Along the light (its X axis) from where it sits. Walls, floors,
		// terrain and loose objects; people walking through don't count.
		const Matrix34 worldTM = m_pEntity->GetWorldTM() * localTM;
		const Vec3 origin = worldTM.GetTranslation();
		const Vec3 direction = worldTM.GetColumn0().GetNormalizedSafe(Vec3(0.0f, 1.0f, 0.0f));
		IPhysicalEntity* skipList[1];
		int skipCount = 0;
		if (IPhysicalEntity* pOwn = m_pEntity->GetPhysics())
		{
			skipList[skipCount++] = pOwn;
		}
		ray_hit hit;
		const int hitCount = gEnv->pPhysicalWorld->RayWorldIntersection(origin, direction * range,
			ent_static | ent_terrain | ent_rigid | ent_sleeping_rigid, rwi_stop_at_pierceable,
			&hit, 1, skipCount > 0 ? skipList : nullptr, skipCount);
		const float previous = m_throwDistance;
		m_throwDistance = hitCount > 0 ? hit.dist : -1.0f;
		// Log when the picture first lands, or lands somewhere clearly different.
		if ((previous < 0.0f) != (m_throwDistance < 0.0f) || (previous > 0.0f && m_throwDistance > 0.0f && fabsf(previous - m_throwDistance) > 1.0f))
		{
			if (m_throwDistance > 0.0f)
			{
				CryLog("[Screen Kiosk] '%s': projector picture lands %.1f m away (Even Brightness)", m_pEntity->GetName(), m_throwDistance);
			}
			else
			{
				CryLog("[Screen Kiosk] '%s': projector hits nothing within %.1f m", m_pEntity->GetName(), range);
			}
		}
	}

	// Nothing in front: half the range, so the cone still looks like a projector beam.
	const float target = m_throwDistance > 0.0f ? std::min(std::max(m_throwDistance, 0.1f), range) : range * 0.5f;
	if (m_bulbSize <= 0.0f)
	{
		m_bulbSize = target;
	}
	else
	{
		const float follow = m_lightSmoothing > 0.0f ? std::min(1.0f, std::max(frameTime, 0.0f) / m_lightSmoothing) : 1.0f;
		m_bulbSize += (target - m_bulbSize) * follow;
	}
}

void CScreenKioskComponent::UpdateScreenLight(float frameTime)
{
	// Projector / Both: the light is the projector, whatever Screen Light says.
	const bool projector = UsesProjector();
	if ((!m_screenLight && !projector) || CurrentBrightness() <= 0.0f)
	{
		ReleaseLight();
		return;
	}

	// The colour of what the screen shows right now.
	ColorF target(0.0f, 0.0f, 0.0f, 1.0f);
	bool showing = false;
	if (m_source == EScreenKioskSource::Menu)
	{
		showing = m_menuScreenSet;
		target = m_menuLightColor;
	}
	else if (m_source == EScreenKioskSource::Camera)
	{
		// The picture is on the GPU only; reading it back would stall, so the light uses Menu Light Color.
		showing = m_cameraTextureId > 0 && m_appliedTextureId == m_cameraTextureId;
		target = m_menuLightColor;
	}
	else if (projector)
	{
		// The picture carries the colour; the light itself is white.
		showing = m_video.IsOpen() && m_video.GetProjectorTextureId() > 0;
		target = ColorF(1.0f, 1.0f, 1.0f, 1.0f);
	}
	else if (m_video.IsOpen() && m_appliedTextureId > 0)
	{
		// Only a newly decoded frame changes the average.
		const int frame = m_video.GetFrameNumber();
		if (frame != m_videoAverageFrame)
		{
			ColorF average;
			if (AverageVideoColor(average))
			{
				m_videoAverage = average;
				m_videoAverageFrame = frame;
			}
		}
		showing = m_videoAverageFrame >= 0;
		target = m_videoAverage;
	}
	if (!showing)
	{
		if (!m_lightOn)
		{
			return;
		}
		target = ColorF(0.0f, 0.0f, 0.0f, 1.0f);   // fade out, then go
	}

	const float step = std::max(frameTime, 0.0f);
	const float follow = m_lightSmoothing > 0.0f ? std::min(1.0f, step / m_lightSmoothing) : 1.0f;
	m_lightColor.r += (target.r - m_lightColor.r) * follow;
	m_lightColor.g += (target.g - m_lightColor.g) * follow;
	m_lightColor.b += (target.b - m_lightColor.b) * follow;
	m_lightColor.a = 1.0f;
	if (!showing && m_lightColor.r + m_lightColor.g + m_lightColor.b < 0.002f)
	{
		ReleaseLight();
		return;
	}

	Matrix34 localTM;
	if (projector && m_display == EScreenKioskDisplay::Projector)
	{
		FindProjectorLocalTM(localTM);   // no mesh needed
	}
	else if (!FindLightLocalTM(localTM))
	{
		ReleaseLight();   // no mesh: the screen's own warning says so
		return;
	}
	if (projector && (m_projectorEven || m_fakeBeam))
	{
		UpdateThrowDistance(frameTime, localTM);   // Even Brightness and the fake beam's length
	}
	// A different picture (new video size) or screen light <-> projector: load it again.
	if (m_lightOn && (projector != m_lightIsProjector || (projector && m_video.GetProjectorTextureId() != m_lightImageId)))
	{
		m_lightDirty = true;
	}
	if (!m_lightOn || m_lightDirty)
	{
		if (!CreateLight(localTM))
		{
			return;
		}
	}
	else if (!ScreenKioskDetail::MatricesClose(localTM, m_lightLocalTM))
	{
		// The mesh moved inside the entity (its component's transform).
		m_pEntity->SetSlotLocalTM(GetEntitySlotId(), localTM);
		if (m_beamSlot >= 0)
		{
			m_pEntity->SetSlotLocalTM(m_beamSlot, localTM);
		}
		m_lightLocalTM = localTM;
	}

	// The fog beam: its own light next to the main one.
	if (!projector || m_beamBrightness <= 0.0f)
	{
		ReleaseBeam();
	}
	else if (m_beamSlot < 0)
	{
		CreateBeam(localTM);
	}
	if (m_beamSlot >= 0)
	{
		if (IRenderNode* pBeamNode = m_pEntity->GetSlotRenderNode(m_beamSlot))
		{
			if (pBeamNode->GetRenderNodeType() == eERType_Light)
			{
				SRenderLight& beam = static_cast<ILightSource*>(pBeamNode)->GetLightProperties();
				beam.SetLightColor(m_lightColor * m_beamBrightness);
				beam.m_fAttenuationBulbSize = CurrentBulbSize();
			}
		}
	}

	// Fake beam (no fog needed): the projector's cone to where the picture
	// lands, tinted with the video's colour (hue kept, brightness evened out).
	if (projector && m_fakeBeam && m_fakeBeamBrightness > 0.0f)
	{
		const int frame = m_video.GetFrameNumber();
		if (frame != m_projectorTintFrame)
		{
			ColorF average;
			if (AverageVideoColor(average))
			{
				m_projectorTintFrame = frame;
				const float peak = std::max(average.r, std::max(average.g, average.b));
				if (peak > 0.02f)   // a black frame keeps the last colour
				{
					m_projectorTintTarget = ColorF(average.r / peak, average.g / peak, average.b / peak, 1.0f);
				}
			}
		}
		const float tintFollow = m_lightSmoothing > 0.0f ? std::min(1.0f, std::max(frameTime, 0.0f) / m_lightSmoothing) : 1.0f;
		m_projectorTint.r += (m_projectorTintTarget.r - m_projectorTint.r) * tintFollow;
		m_projectorTint.g += (m_projectorTintTarget.g - m_projectorTint.g) * tintFollow;
		m_projectorTint.b += (m_projectorTintTarget.b - m_projectorTint.b) * tintFollow;

		const float range = std::max(0.1f, m_projectorRange);
		const float length = m_throwDistance > 0.0f ? std::min(m_throwDistance, range) : range;
		const float halfSize = length * tanf(DEG2RAD(std::min(std::max(m_projectorAngle, 5.0f), 170.0f) * 0.5f));
		// The picture keeps the video's shape: its width runs along the light's Y, its height along Z.
		float halfY = halfSize, halfZ = halfSize;
		const int videoWidth = m_video.GetWidth(), videoHeight = m_video.GetHeight();
		if (videoWidth > 0 && videoHeight > 0)
		{
			if (videoWidth >= videoHeight)
			{
				halfZ = halfSize * static_cast<float>(videoHeight) / static_cast<float>(videoWidth);
			}
			else
			{
				halfY = halfSize * static_cast<float>(videoWidth) / static_cast<float>(videoHeight);
			}
		}
		const Vec3 corners[4] = {
			Vec3(length, halfY, halfZ), Vec3(length, -halfY, halfZ), Vec3(length, -halfY, -halfZ), Vec3(length, halfY, -halfZ) };
		std::vector<Vec3> farRing, nearRing;
		ScreenKioskDetail::RectPerimeter(corners, 6, farRing);
		ScreenKioskDetail::ShrinkRing(farRing, 0.03f, nearRing);
		const float fade = std::max(m_lightColor.r, std::max(m_lightColor.g, m_lightColor.b));   // fades with the light
		UpdateFakeBeam(eFakeBeam_Projector, m_lightLocalTM, nearRing, farRing, length,
			ColorF(m_projectorTint.r * fade, m_projectorTint.g * fade, m_projectorTint.b * fade, 1.0f));
	}
	else
	{
		ReleaseFakeBeam(eFakeBeam_Projector);
	}

	// The colour goes straight into the light every frame: the deferred
	// lighting and SVOGI's light list both read it from there.
	if (IRenderNode* pNode = m_pEntity->GetSlotRenderNode(GetEntitySlotId()))
	{
		if (pNode->GetRenderNodeType() == eERType_Light)
		{
			SRenderLight& properties = static_cast<ILightSource*>(pNode)->GetLightProperties();
			properties.SetLightColor(m_lightColor * CurrentBrightness());
			if (projector)
			{
				// Read every frame like the colour, so Even Brightness follows the throw distance.
				properties.m_fAttenuationBulbSize = CurrentBulbSize();
			}
		}
	}
}

//////////////////////////////////////////////////////////////////////////
// Registration

//////////////////////////////////////////////////////////////////////////
// Camera (Source = Camera)

bool CScreenKioskComponent::SetCameraEntity(const Schematyc::CSharedString& name)
{
	if (!m_cameraEntityChanged)
	{
		m_authoredCameraEntity = m_cameraEntity;
		m_cameraEntityChanged = true;
	}
	m_cameraEntity = name;
	m_cameraEntityId = INVALID_ENTITYID;
	m_cameraEntityLookedUp.clear();
	m_warnedNoCamera = false;
	m_cameraTimer = 0.0f;   // new picture at once
	return !name.empty() && gEnv != nullptr && gEnv->pEntitySystem != nullptr &&
		gEnv->pEntitySystem->FindEntityByName(name.c_str()) != nullptr;
}

void CScreenKioskComponent::ReleaseCameraTexture()
{
	if (m_cameraTextureId > 0 && gEnv != nullptr && gEnv->pRenderer != nullptr)
	{
		gEnv->pRenderer->CameraTexture_Release(m_cameraTextureId);
	}
	if (m_appliedTextureId == m_cameraTextureId)
	{
		m_appliedTextureId = -1;
	}
	m_cameraTextureId = 0;
	m_cameraTexWidth = 0;
	m_cameraTexHeight = 0;
}

void CScreenKioskComponent::UpdateCameraFeed(float frameTime)
{
	IRenderer* pRenderer = gEnv != nullptr ? gEnv->pRenderer : nullptr;
	if (pRenderer == nullptr || gEnv->pEntitySystem == nullptr)
	{
		return;
	}

	// The texture, made again when the size changed.
	const int width = crymath::clamp(m_cameraWidth, 16, 4096);
	const int height = crymath::clamp(m_cameraHeight, 16, 4096);
	if (m_cameraTextureId > 0 && (width != m_cameraTexWidth || height != m_cameraTexHeight))
	{
		RestoreMaterial();   // the next ApplyTexture puts the new one on
		ReleaseCameraTexture();
	}
	if (m_cameraTextureId <= 0)
	{
		if (m_warnedCameraTexture)
		{
			return;   // failed once this game: don't try every frame
		}
		m_cameraTextureId = pRenderer->CameraTexture_Create(m_pEntity->GetName(), width, height);
		if (m_cameraTextureId <= 0)
		{
			m_cameraTextureId = 0;
			m_warnedCameraTexture = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': the renderer could not make a %d x %d camera picture (needs Engine_CameraTexture1 and r_GraphicsPipeline 3)",
				m_pEntity->GetName(), width, height);
			return;
		}
		m_cameraTexWidth = width;
		m_cameraTexHeight = height;
		m_cameraTimer = 0.0f;
	}

	// The entity the picture is seen from (looked up again when the name changes or it is gone).
	IEntity* pCameraEntity = m_cameraEntityId != INVALID_ENTITYID ? gEnv->pEntitySystem->GetEntity(m_cameraEntityId) : nullptr;
	if (pCameraEntity == nullptr || m_cameraEntityLookedUp != m_cameraEntity.c_str())
	{
		m_cameraEntityLookedUp = m_cameraEntity.c_str();
		pCameraEntity = m_cameraEntity.empty() ? nullptr : gEnv->pEntitySystem->FindEntityByName(m_cameraEntity.c_str());
		m_cameraEntityId = pCameraEntity != nullptr ? pCameraEntity->GetId() : INVALID_ENTITYID;
	}
	if (pCameraEntity == nullptr)
	{
		if (!m_warnedNoCamera)
		{
			m_warnedNoCamera = true;
			CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
				"[Screen Kiosk] '%s': Camera Entity '%s' not found - give it the name of the entity to see from",
				m_pEntity->GetName(), m_cameraEntity.c_str());
		}
		return;
	}
	m_warnedNoCamera = false;

	// Camera FPS: a new picture only when its time has come (0 = every frame).
	if (m_cameraFps > 0.0f)
	{
		m_cameraTimer -= std::max(frameTime, 0.0f);
		if (m_cameraTimer > 0.0f)
		{
			return;
		}
		const float interval = 1.0f / m_cameraFps;
		m_cameraTimer = std::max(m_cameraTimer + interval, 0.0f);
	}

	// Position and turn only (no scale); the camera looks along +Y.
	const Matrix34 cameraTM(Matrix33(pCameraEntity->GetWorldRotation()), pCameraEntity->GetWorldPos());
	const float fov = DEG2RAD(crymath::clamp(m_cameraFov, 5.0f, 170.0f));
	const float nearPlane = 0.1f;
	const float farPlane = std::max(m_cameraFar, nearPlane + 1.0f);

	CCamera camera;
	camera.SetMatrix(cameraTM);
	camera.SetFrustum(width, height, fov, nearPlane, farPlane);
	pRenderer->CameraTexture_Request(m_cameraTextureId, camera);

	if (!m_cameraLogged)
	{
		m_cameraLogged = true;
		CryLog("[Screen Kiosk] '%s': camera picture from '%s', %d x %d, %.0f fps (0 = every frame), FOV %.0f, far %.0f m",
			m_pEntity->GetName(), pCameraEntity->GetName(), width, height, m_cameraFps, RAD2DEG(fov), farPlane);
	}
}

void CScreenKioskComponent::Register(Schematyc::IEnvRegistrar& registrar)
{
	Schematyc::CEnvRegistrationScope entityScope = registrar.Scope(IEntity::GetEntityScopeGUID());
	Schematyc::CEnvRegistrationScope componentScope =
		entityScope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CScreenKioskComponent));

	componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SScreenKioskFinishedSignal));

	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetCameraEntity,
			"{NEW-GUID}"_cry_guid, "Set Camera Entity");
		pFunction->SetDescription("Source Camera: switches the screen to the picture seen from the entity with this name. "
			"Found is false when no entity has that name. Back to the Camera Entity property when game mode ends");
		pFunction->BindInput(1, 'name', "Name");
		pFunction->BindOutput(0, 'ok', "Found");
		componentScope.Register(pFunction);
	}

	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::Play,
			"{NEW-GUID}"_cry_guid, "Play");
		pFunction->SetDescription("Opens Video File if it is not open yet, and plays. Playing is false when the file can't be opened");
		pFunction->BindOutput(0, 'play', "Playing");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::Pause,
			"{NEW-GUID}"_cry_guid, "Pause");
		pFunction->SetDescription("Holds the current frame; Play carries on from it");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::Stop,
			"{NEW-GUID}"_cry_guid, "Stop");
		pFunction->SetDescription("Closes the video and puts the mesh's own material back");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::Restart,
			"{NEW-GUID}"_cry_guid, "Restart");
		pFunction->SetDescription("Back to the first frame and playing");
		pFunction->BindOutput(0, 'play', "Playing");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetVideo,
			"{NEW-GUID}"_cry_guid, "Set Video");
		pFunction->SetDescription("Changes Video File and opens it (playing when Auto Play is on). Back to the Video File property when game mode ends");
		pFunction->BindInput(1, 'path', "Path");
		pFunction->BindOutput(0, 'ok', "Opened");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::IsPlaying,
			"{NEW-GUID}"_cry_guid, "Is Playing");
		pFunction->SetDescription("True while the video is playing");
		pFunction->BindOutput(0, 'play', "Playing");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetVolume,
			"{NEW-GUID}"_cry_guid, "Set Volume");
		pFunction->SetDescription("Sound volume, 0 to 1. Back to the Volume property when game mode ends");
		pFunction->BindInput(1, 'volm', "Volume");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::UseScreen,
			"{NEW-GUID}"_cry_guid, "Use Screen");
		pFunction->SetDescription("Menu: does Menu Use Action, as the player's raycast does. Done is false when the player is not aiming at the screen or nothing happened");
		pFunction->BindOutput(0, 'done', "Done");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::ClickScreen,
			"{NEW-GUID}"_cry_guid, "Click Screen");
		pFunction->SetDescription("Menu: clicks the button the player is aiming at (Menu Button Clicked fires). Clicked is false when not aiming at a button");
		pFunction->BindOutput(0, 'clik', "Clicked");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::OpenFullScreen,
			"{NEW-GUID}"_cry_guid, "Open Full Screen");
		pFunction->SetDescription("Menu: opens the screen's menu as a normal full-screen menu, on the page it shows");
		pFunction->BindOutput(0, 'open', "Opened");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::IsAimedAt,
			"{NEW-GUID}"_cry_guid, "Is Aimed At");
		pFunction->SetDescription("Menu: the player is aiming the middle of the view at the screen, within Menu Use Range");
		pFunction->BindOutput(0, 'aim', "Aimed At");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::GetAimedButton,
			"{NEW-GUID}"_cry_guid, "Get Aimed Button");
		pFunction->SetDescription("Menu: name of the button the player is aiming at; empty when none");
		pFunction->BindOutput(0, 'name', "Button Name");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetSource,
			"{NEW-GUID}"_cry_guid, "Set Source");
		pFunction->SetDescription("Video or Menu. Back to the Source property when game mode ends");
		pFunction->BindInput(1, 'srce', "Source");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetScreenGlow,
			"{NEW-GUID}"_cry_guid, "Set Screen Glow");
		pFunction->SetDescription("Video: the picture also lights up the screen through the material's Emittance slot. Back to the Screen Glow property when game mode ends");
		pFunction->BindInput(1, 'on', "On");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetDisplay,
			"{NEW-GUID}"_cry_guid, "Set Display");
		pFunction->SetDescription("Video: Screen (on the mesh), Projector (thrown onto walls from the entity) or Both. Back to the Display property when game mode ends");
		pFunction->BindInput(1, 'disp', "Display");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetFakeBeam,
			"{NEW-GUID}"_cry_guid, "Set Fake Beam");
		pFunction->SetDescription("Projector / Hologram: turn the no-fog glowing beam on or off. Back to the Fake Beam property when game mode ends");
		pFunction->BindInput(1, 'fbem', "On");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetFakeBeamBrightness,
			"{NEW-GUID}"_cry_guid, "Set Fake Beam Brightness");
		pFunction->SetDescription("How strong the no-fog glowing beam is, 0 = off. Back to the Fake Beam Brightness property when game mode ends");
		pFunction->BindInput(1, 'fbbr', "Brightness");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetHideScreenMesh,
			"{NEW-GUID}"_cry_guid, "Set Hide Screen Mesh");
		pFunction->SetDescription("Menu: hide the screen mesh so the menu floats in the air (still clickable). Back to the Hide Screen Mesh property when game mode ends");
		pFunction->BindInput(1, 'hmsh', "Hide");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetHologramBeam,
			"{NEW-GUID}"_cry_guid, "Set Hologram Beam");
		pFunction->SetDescription("Menu: turn the fog beam from Emitter Offset to the menu on or off. Back to the Hologram Beam property when game mode ends");
		pFunction->BindInput(1, 'hbem', "On");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetBeamBrightness,
			"{NEW-GUID}"_cry_guid, "Set Beam Brightness");
		pFunction->SetDescription("Projector / Both: brightness of the beam in volumetric fog, 0 = no beam. Back to the Beam Brightness property when game mode ends");
		pFunction->BindInput(1, 'pbea', "Brightness");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetProjectorBrightness,
			"{NEW-GUID}"_cry_guid, "Set Projector Brightness");
		pFunction->SetDescription("Projector / Both: how bright the projected picture is, 0 = off. Back to the Projector Brightness property when game mode ends");
		pFunction->BindInput(1, 'pbri', "Brightness");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetScreenLight,
			"{NEW-GUID}"_cry_guid, "Set Screen Light");
		pFunction->SetDescription("Turns the screen's light on or off. Back to the Screen Light property when game mode ends");
		pFunction->BindInput(1, 'on', "On");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetLightBrightness,
			"{NEW-GUID}"_cry_guid, "Set Light Brightness");
		pFunction->SetDescription("How bright the screen's light is, 0 = none. Back to the Light Brightness property when game mode ends");
		pFunction->BindInput(1, 'lbri', "Brightness");
		componentScope.Register(pFunction);
	}
	{
		auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CScreenKioskComponent::SetMenuLightColorRGB,
			"{NEW-GUID}"_cry_guid, "Set Menu Light Color");
		pFunction->SetDescription("Source Menu: the colour of the screen's light, 0-1 or 0-255. Back to the Menu Light Color property when game mode ends");
		pFunction->BindInput(1, 'red', "Red");
		pFunction->BindInput(2, 'grn', "Green");
		pFunction->BindInput(3, 'blu', "Blue");
		componentScope.Register(pFunction);
	}
}

namespace ScreenKioskDetail
{
void RegisterScreenKiosk(Schematyc::IEnvRegistrar& registrar)
{
	CScreenKioskComponent::Register(registrar);
}
}

CRY_STATIC_AUTO_REGISTER_FUNCTION(&ScreenKioskDetail::RegisterScreenKiosk)
```

## History
- 2026-12-04 built and working: Screen Kiosk
