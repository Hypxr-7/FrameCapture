# FrameCapture

A Hollow Knight mod that can be used to capture in game data for use in machine learning projects.

As of now, the mod captures the following data:
- Player position
- Player direction (eg. None, Left, Right)
- Player state (eg. Idle, Walking, Jumping, Attacking)
- Enemy position (only single enemy for now which is assumed to be the boss)

# Setup
1. Install Modding API (eg. Scarab)
2. Download the latest release from the releases tab
3. Place the extraced folder in your `Mods` folder

# Usage
1. Start a new game or load a save file
2. Press F9 to start capturing data and F9 again to stop capturing data
3. Captured data will be saved in `Hollow Knight/Captures` folder as a CSV file
