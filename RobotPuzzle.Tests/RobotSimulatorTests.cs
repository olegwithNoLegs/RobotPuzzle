using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace RobotPuzzle.Tests
{
    public class RobotSimulatorTests
    {
        [Fact]
        public void PlaceRobot_ValidCommand_PlacesRobotCorrectly()
        {
            var sim = new RobotSimulator(5, 5);
            sim.Place(2, 3, "NORTH");
            var state = sim.Report();
            Assert.Equal((2, 3, "NORTH"), state);
        }

        [Fact]
        public void PlaceRobot_InvalidDirection_ThrowsException()
        {
            var sim = new RobotSimulator(5, 5);
            Assert.Throws<ArgumentException>(() => sim.Place(2, 3, "UP"));
        }

        [Fact]
        public void MoveRobot_North_UpdatesPosition()
        {
            var sim = new RobotSimulator(5, 5);
            sim.Place(2, 2, "NORTH");
            sim.Move();
            var state = sim.Report();
            Assert.Equal((2, 3, "NORTH"), state);
        }

        [Fact]
        public void MoveRobot_OutOfBounds_DoesNotMove()
        {
            var sim = new RobotSimulator(5, 5);
            sim.Place(1, 1, "WEST");
            sim.Move();
            var state = sim.Report();
            Assert.Equal((1, 1, "WEST"), state);
        }

        [Fact]
        public void LeftCommand_ChangesDirectionCorrectly()
        {
            var sim = new RobotSimulator(5, 5);
            sim.Place(2, 2, "NORTH");
            sim.Left();
            var state = sim.Report();
            Assert.Equal((2, 2, "WEST"), state);
        }

        [Fact]
        public void RightCommand_ChangesDirectionCorrectly()
        {
            var sim = new RobotSimulator(5, 5);
            sim.Place(2, 2, "NORTH");
            sim.Right();
            var state = sim.Report();
            Assert.Equal((2, 2, "EAST"), state);
        }
    }
}
