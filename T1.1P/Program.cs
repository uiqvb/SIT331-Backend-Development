using System;

namespace MoonRobotPoc
{
    enum Direction
    {
        North,
        East,
        South,
        West
    }

    class Map
    {
        private int _size; // private property

        public Map(int size) //constructor method
        {
            if (size < 2 || size > 100)
            {
                throw new ArgumentOutOfRangeException("size", "Map size must be between 2 and 100.");
            }

            _size = size; // parameter "size" fills "_size" property of class "Map"
        }

        public int GetSize() //method that when called returns PRIVATE property. Getter method
        {
            return _size;
        }

        public bool IsWithinBounds(int x, int y)
        {
            if (x < 0 || x >= _size)
            {
                return false;
            }

            if (y < 0 || y >= _size)
            {
                return false;
            }

            return true;
        }
    }

    class Robot
    {
        private bool _is_placed;
        private int _x;
        private int _y;
        private Direction _facing;

        public Robot()
        {
            _is_placed = false;
            _x = 0;
            _y = 0;
            _facing = Direction.North;
        }

        public bool GetIsPlaced()
        {
            return _is_placed;
        }

        public void Place(int x, int y, Direction direction)
        {
            _x = x;
            _y = y;
            _facing = direction;
            _is_placed = true;

            Console.WriteLine("Robot placed at (" + _x + "," + _y + ") facing " + FormatDirection(_facing) + ".");
        }

        public void Left()
        {
            if (!_is_placed)
            {
                Console.WriteLine("Ignored: Robot not placed yet.");
                return; // guard stops method here
            }
            if (_facing == Direction.North)
            {
                _facing = Direction.West;
            }
            else if (_facing == Direction.West)
            {
                _facing = Direction.South;
            }
            else if (_facing == Direction.South)
            {
                _facing = Direction.East;
            }
            else if (_facing == Direction.East)
            {
                _facing = Direction.North;
            }

            Console.WriteLine("Turned LEFT. Now facing " + FormatDirection(_facing) + ".");
        }

        public void Right()
        {
            if (!_is_placed)
            {
                Console.WriteLine("Ignored: Robot not placed yet.");
                return; // guard stops method here
            }
            if (_facing == Direction.North)
            {
                _facing = Direction.East;
            }
            else if (_facing == Direction.East)
            {
                _facing = Direction.South;
            }
            else if (_facing == Direction.South)
            {
                _facing = Direction.West;
            }
            else if (_facing == Direction.West)
            {
                _facing = Direction.North;
            }

            Console.WriteLine("Turned RIGHT. Now facing " + FormatDirection(_facing) + ".");
        }

        public void Move(Map map)
        {
            int next_x = _x;
            int next_y = _y;

            if (!_is_placed)
            {
                Console.WriteLine("Ignored: Robot not placed yet.");
                return;
            }

            if (_facing == Direction.North)
            {
                next_y = _y + 1;
            }
            else if (_facing == Direction.South)
            {
                next_y = _y - 1;
            }
            else if (_facing == Direction.East)
            {
                next_x = _x + 1;
            }
            else if (_facing == Direction.West)
            {
                next_x = _x - 1;
            }

            if (map.IsWithinBounds(next_x, next_y) == false)
            {
                Console.WriteLine("Invalid move blocked: (" + next_x + "," + next_y + ") is outside the map.");
                Console.WriteLine("Robot remains at (" + _x + "," + _y + ") facing " + FormatDirection(_facing) + ".");
                return;
            }

            _x = next_x;
            _y = next_y;

            Console.WriteLine("Moved to (" + _x + "," + _y + ") facing " + FormatDirection(_facing) + ".");
        }

        private string FormatDirection(Direction d)
        {
            if (d == Direction.North)
            {
                return "NORTH";
            }
            else if (d == Direction.East)
            {
                return "EAST";
            }
            else if (d == Direction.South)
            {
                return "SOUTH";
            }
            else if (d == Direction.West)
            {
                return "WEST";
            }

            return "NORTH";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Moon Robot POC (SIT331 Task 1.1P)");
            Console.WriteLine("Commands:");
            Console.WriteLine("  PLACE X,Y,D   (D = NORTH|EAST|SOUTH|WEST)");
            Console.WriteLine("  LEFT");
            Console.WriteLine("  RIGHT");
            Console.WriteLine("  MOVE");
            Console.WriteLine("  EXIT");
            Console.WriteLine("");

            Map map = PromptMap();

            Console.WriteLine("Map initialized: " + map.GetSize() + " x " + map.GetSize());
            Console.WriteLine("Robot will ignore commands until a valid PLACE is issued.");
            Console.WriteLine("");

            Robot robot = new Robot();

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    break;
                }

                input = input.Trim();

                if (input.Length == 0)
                {
                    continue;
                }

                string command = input.ToUpper();

                if (command == "EXIT")
                {
                    Console.WriteLine("Exiting...");
                    break;
                }

                if (command == "PLACE" || command.StartsWith("PLACE "))
                {
                    HandlePlace(input, robot, map);
                    continue;
                }
                
                if (command == "LEFT")
                {
                    robot.Left();   
                }
                else if (command == "RIGHT")
                {
                    robot.Right();  
                }
                else if (command == "MOVE")
                {
                    robot.Move(map); 
                }
                else
                {
                    Console.WriteLine("Unknown command. Use PLACE, LEFT, RIGHT, MOVE, or EXIT.");
                }
            }
        }

        static Map PromptMap()
        {
            while (true)
            {
                Console.Write("Enter map size N (square N x N, 2..100): ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine("No input detected. Defaulting to 5.");
                    return new Map(5);
                }

                input = input.Trim();

                int n;

                try
                {
                    n = Convert.ToInt32(input);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please input an integer (example: 5). Press Enter to try again.");
                    Console.ReadLine();
                    continue;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("That number is too large/small. Press Enter to try again.");
                    Console.ReadLine();
                    continue;
                }

                if (n < 2 || n > 100)
                {
                    Console.WriteLine("Please input an appropriate integer between 2 and 100. Press Enter to try again.");
                    Console.ReadLine();
                }
                else
                {
                    return new Map(n);
                }
            }
        }

        static void HandlePlace(string input, Robot robot, Map map)
        {

            int space_index = input.IndexOf(' ');

            if (space_index == -1)
            {
                Console.WriteLine("Invalid PLACE format. Use: PLACE X,Y,D");
                return;
            }

            string args = input.Substring(space_index + 1);
            args = args.Trim();

            if (args.Length == 0)
            {
                Console.WriteLine("Invalid PLACE format. Use: PLACE X,Y,D");
                return;
            }

            string[] fields = args.Split(',');

            if (fields.Length != 3)
            {
                Console.WriteLine("Invalid PLACE format. Use: PLACE X,Y,D");
                return;
            }

            string x_text = fields[0].Trim();
            string y_text = fields[1].Trim();
            string d_text = fields[2].Trim();

            int x;
            int y;

            try
            {
                x = Convert.ToInt32(x_text);
                y = Convert.ToInt32(y_text);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid PLACE coordinates. X and Y must be integers.");
                return;
            }
            catch (OverflowException)
            {
                Console.WriteLine("Invalid PLACE coordinates. X and Y are out of range.");
                return;
            }


            Direction dir;
            bool dir_ok = TryParseDirection(d_text, out dir);

            if (dir_ok == false)
            {
                Console.WriteLine("Invalid direction. Use: NORTH, EAST, SOUTH, or WEST.");
                return;
            }

            if (map.IsWithinBounds(x, y) == false)
            {
                Console.WriteLine("Invalid PLACE blocked: (" + x + "," + y + ") is outside the map.");
                return;
            }

            robot.Place(x, y, dir);
        }

        static bool TryParseDirection(string s, out Direction direction)
        {
            string t = s.Trim().ToUpper();

            if (t == "NORTH")
            {
                direction = Direction.North;
                return true;
            }
            else if (t == "EAST")
            {
                direction = Direction.East;
                return true;
            }
            else if (t == "SOUTH")
            {
                direction = Direction.South;
                return true;
            }
            else if (t == "WEST")
            {
                direction = Direction.West;
                return true;
            }

            direction = Direction.North;
            return false;
        }
    }
}
