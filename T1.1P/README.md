# MoonRobotPoc – Documentation

---

## Class: `Map`

**Purpose:**  
Represents the square map (N × N) and provides boundary checking for robot movement.

### Attributes (Fields)
- `_size` *(int)*  
  Stores the size of the map. The map is `_size` by `_size`.

### Properties / Getters
- `GetSize()` → *(int)*  
  Returns the size of the map.

### Methods
- **Constructor:** `Map(int size)`  
  - **Input:** `size`  
  - **Description:** Validates that `size` is between 2 and 100 and assigns it to `_size`.  
  - **Throws:** `ArgumentOutOfRangeException` if the size is outside the allowed range.

- **`IsWithinBounds(int x, int y)`** → *(bool)*  
  - **Inputs:** `x`, `y`  
  - **Description:** Checks whether the coordinate `(x, y)` lies within the map.  
  - **Returns:**  
    - `true` if `0 ≤ x < _size` and `0 ≤ y < _size`  
    - `false` otherwise

---

## Class: `Robot`

**Purpose:**  
Represents the robot’s position and facing direction. Handles all robot actions (`PLACE`, `LEFT`, `RIGHT`, `MOVE`) and prints the result of each action.

### Attributes (Fields)
- `_is_placed` *(bool)*  
  Indicates whether the robot has been placed on the map.

- `_x` *(int)*  
  Current X-coordinate of the robot.

- `_y` *(int)*  
  Current Y-coordinate of the robot.

- `_facing` *(Direction)*  
  Current direction the robot is facing.

### Properties / Getters
- `GetIsPlaced()` → *(bool)*  
  Returns whether the robot has been placed.

### Methods
- **Constructor:** `Robot()`  
  - **Description:** Initializes the robot as not placed, at `(0,0)`, facing `North`.

- **`Place(int x, int y, Direction direction)`**  
  - **Inputs:** `x`, `y`, `direction`  
  - **Description:** Places the robot at the given coordinates and facing direction.  
  - **Output:** Prints the placement result.

- **`Left()`**  
  - **Description:** Rotates the robot 90° to the left (counter-clockwise).  
  - **Output:** Prints the new facing direction.

- **`Right()`**  
  - **Description:** Rotates the robot 90° to the right (clockwise).  
  - **Output:** Prints the new facing direction.

- **`Move(Map map)`**  
  - **Input:** `map`  
  - **Description:** Attempts to move the robot one unit forward based on its current direction.  
    - If the move would take the robot outside the map, the move is blocked.  
    - If valid, the robot’s position is updated.  
  - **Output:**  
    - Prints a blocked message if the move is invalid.  
    - Prints the new position if the move succeeds.

- **`FormatDirection(Direction d)`** *(private)*  
  - **Input:** `d`  
  - **Description:** Converts a direction enum into an uppercase string for display.  
  - **Returns:** `"NORTH"`, `"EAST"`, `"SOUTH"`, or `"WEST"`.

---

## Helper Methods (in `Program`)

### `PromptMap()`
**Signature:** `static Map PromptMap()`

**Purpose:**  
Prompts the user for a valid map size and returns a corresponding `Map` object.

**Process:**
- Reads user input from the console.
- Converts input to an integer.
- Ensures the value is between 2 and 100.
- Re-prompts the user until a valid size is entered.

**Returns:**  
A valid `Map` instance.

---

### `HandlePlace(string input, Robot robot, Map map)`
**Signature:** `static void HandlePlace(string input, Robot robot, Map map)`

**Purpose:**  
Parses and validates the `PLACE` command and places the robot if all checks pass.

**Inputs:**
- `input` – Raw command string (`"PLACE X,Y,D"`).  
- `robot` – The robot instance to place.  
- `map` – The map used for boundary validation.

**Process:**
- Validates command format.
- Parses X and Y coordinates.
- Parses direction using `TryParseDirection`.
- Checks that coordinates are within the map.
- Calls `robot.Place(...)` if valid.

---

### `TryParseDirection(string s, out Direction direction)`
**Signature:** `static bool TryParseDirection(string s, out Direction direction)`

**Purpose:**  
Safely converts a direction string into a `Direction` enum value.

**Inputs:**
- `s` – Direction text from user input.
- `direction` – Output enum value.

**Process:**
- Normalizes input by trimming and converting to uppercase.
- Matches against valid directions.

**Returns:**
- `true` if the direction is valid.
- `false` if invalid (defaults direction to `North`).

---
