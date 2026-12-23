using DotAndGame.Shared;

namespace GameAndDot.Server.UnitTests;

[TestClass]
public class GameStateTests
{
    private static Player NewPlayer(string id, string name) =>
        new Player { Id = id, Name = name };

    private static GamePoint NewPoint(Player owner) =>
        new GamePoint { X = 0.5f, Y = 0.5f, PlayerId = owner.Id, Color = owner.Color };

  

    [TestMethod]
    public void AddPlayer_FirstPlayer_GetsFirstColor()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");

        state.AddPlayer(alex);

        Assert.AreEqual("#E74C3C", alex.Color);
    }

    [TestMethod]
    public void AddPlayer_TwoPlayers_GetDifferentColors()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        var maria = NewPlayer("2", "Maria");

        state.AddPlayer(alex);
        state.AddPlayer(maria);

        Assert.AreNotEqual(alex.Color, maria.Color);
    }

    [TestMethod]
    public void AddPlayer_PaletteExhausted_ReturnsNullAndDoesNotAddPlayer()
    {
        var state = new GameState();
        for (int i = 1; i <= 6; i++)
        {
            state.AddPlayer(NewPlayer(i.ToString(), $"Player{i}"));
        }

        var seventh = NewPlayer("7", "Seventh");
        var result = state.AddPlayer(seventh);

        Assert.IsNull(result);
        Assert.AreEqual(6, state.GetPlayers().Count);
        Assert.AreEqual(string.Empty, seventh.Color);
    }

    [TestMethod]
    public void AddPlayer_ColorOfLeftPlayer_IsGivenToNextPlayer()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        var maria = NewPlayer("2", "Maria");
        state.AddPlayer(alex);
        state.AddPlayer(maria);
        state.RemovePlayer(alex.Id);

        var ivan = NewPlayer("3", "Ivan");
        state.AddPlayer(ivan);

        Assert.AreEqual("#E74C3C", ivan.Color);
        Assert.AreNotEqual(maria.Color, ivan.Color);
    }

 

    [TestMethod]
    public void AddPoint_DoesNotChangePlayerColor()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        state.AddPlayer(alex);
        string colorBefore = alex.Color;

        state.AddPoint(NewPoint(alex));
        state.AddPoint(NewPoint(alex));

        var stored = state.GetPlayers().First(p => p.Id == "1");
        Assert.AreEqual(colorBefore, stored.Color);
    }

    [TestMethod]
    public void AddPoint_PointBelongsToPlayerWhoPlacedIt()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        state.AddPlayer(alex);

        state.AddPoint(NewPoint(alex));

        var point = state.GetPoints().Single();
        Assert.AreEqual(alex.Id, point.PlayerId);
        Assert.AreEqual(alex.Color, point.Color);
    }

    [TestMethod]
    public void RemovePlayer_PointsOfLeftPlayerRemain()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        var maria = NewPlayer("2", "Maria");
        state.AddPlayer(alex);
        state.AddPlayer(maria);
        state.AddPoint(NewPoint(alex));

        state.RemovePlayer(alex.Id);

        var point = state.GetPoints().Single();
        Assert.AreEqual(alex.Id, point.PlayerId);
        Assert.AreEqual("#E74C3C", point.Color);
        Assert.AreEqual(1, state.GetPlayers().Count);
    }

    [TestMethod]
    public void RemovePlayer_WhileOthersConnected_KeepsAllPoints()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        var maria = NewPlayer("2", "Maria");
        var ivan = NewPlayer("3", "Ivan");
        state.AddPlayer(alex);
        state.AddPlayer(maria);
        state.AddPlayer(ivan);
        state.AddPoint(NewPoint(alex));
        state.AddPoint(NewPoint(maria));
        state.AddPoint(NewPoint(ivan));

        state.RemovePlayer(alex.Id);

        Assert.AreEqual(3, state.GetPoints().Count);
    }

    [TestMethod]
    public void RemovePlayer_LastPlayerLeaves_ClearsPoints()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        var maria = NewPlayer("2", "Maria");
        state.AddPlayer(alex);
        state.AddPlayer(maria);
        state.AddPoint(NewPoint(alex));
        state.AddPoint(NewPoint(maria));

        state.RemovePlayer(alex.Id);
        state.RemovePlayer(maria.Id);

        Assert.AreEqual(0, state.GetPoints().Count);
        Assert.AreEqual(0, state.GetPlayers().Count);
    }

    [TestMethod]
    public void RemovePlayer_UnknownId_ChangesNothing()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        state.AddPlayer(alex);
        state.AddPoint(NewPoint(alex));

        state.RemovePlayer("no-such-id");

        Assert.AreEqual(1, state.GetPlayers().Count);
        Assert.AreEqual(1, state.GetPoints().Count);
    }

    [TestMethod]
    public void AddPlayer_AfterEveryoneLeft_StartsEmptySession()
    {
        var state = new GameState();
        var alex = NewPlayer("1", "Alex");
        state.AddPlayer(alex);
        state.AddPoint(NewPoint(alex));
        state.RemovePlayer(alex.Id);

        var ivan = NewPlayer("3", "Ivan");
        state.AddPlayer(ivan);

        Assert.AreEqual(0, state.GetPoints().Count);
        Assert.AreEqual(1, state.GetPlayers().Count);
        Assert.AreEqual("#E74C3C", ivan.Color);   
    }

 

}