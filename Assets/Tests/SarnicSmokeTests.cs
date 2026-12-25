using System;
using System.Collections;
using NUnit.Framework;
using Sarnic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class SarnicSmokeTests
{
    GameManager gm;
    Scene fixture, previous;

    IEnumerator LoadGame()
    {
        Time.timeScale = 1f;
        previous = SceneManager.GetActiveScene();
        fixture = SceneManager.CreateScene("Sarnıç Geçici Oynanış Provası");
        SceneManager.SetActiveScene(fixture);
        var camera = new GameObject("Prova Kamerası").AddComponent<CameraFollow>();
        camera.transform.position = new Vector3(0, 0, -10);
        var root = new GameObject("Prova Oynanışı");
        root.SetActive(false);
        gm = root.AddComponent<GameManager>();
        gm.cameraFollow = camera;
        root.SetActive(true);
        yield return null;
        yield return null;
        Assert.IsNotNull(gm, "GameManager yok");
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Time.timeScale = 1f;
        if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        if (fixture.IsValid() && fixture.isLoaded) yield return SceneManager.UnloadSceneAsync(fixture);
    }

    IEnumerator WaitFor(Func<bool> cond, float timeout, string what)
    {
        float t = 0f;
        while (!cond() && t < timeout) { t += Time.unscaledDeltaTime; yield return null; }
        Assert.IsTrue(cond(), "Zaman asimi: " + what + " (durum: " + gm.State + ")");
    }

    IEnumerator Jump(Vector3 target)
    {
        Assert.IsTrue(gm.player.TryMoveTowards(target), "Ziplanamadi: " + target);
        yield return WaitFor(() => !gm.player.IsJumping, 3f, "zipla bitti");
        yield return null;
    }

    Tile Safe(int r) => gm.builder.Rows[r][gm.CurrentLevel.rows[r].safeIndex];
    Tile Wrong(int r) { foreach (var t in gm.builder.Rows[r]) if (!t.IsSafe && !t.IsSunk) return t; return null; }

    [UnityTest]
    public IEnumerator RoutePreviewThenFullLevelThenNextLevel()
    {
        yield return LoadGame();
        Assert.AreEqual(GameState.Preview, gm.State);
        Assert.Greater(gm.builder.SpawnPoints.Count, 0, "yaratik noktasi yok");
        yield return WaitFor(() => gm.State == GameState.Playing, 40f, "rota gosterimi bitti");
        Assert.Greater(gm.darkness.Darkness, 0.9f, "isiklar sonmedi");
        for (int r = 0; r < gm.builder.Rows.Count; r++)
        {
            yield return Jump(Safe(r).transform.position);
            Assert.AreEqual(r, gm.player.CurrentRow);
            Assert.AreEqual(0, gm.Mistakes);
        }
        yield return Jump(gm.builder.Exit.LandingPosition);
        Assert.AreEqual(GameState.LevelComplete, gm.State);
        yield return WaitFor(() => gm.LevelNumber == 2, 10f, "2. bolum");
        Assert.AreEqual(GameState.Preview, gm.State);
        Assert.AreEqual(4, gm.CurrentLevel.rows.Count);
    }

    [UnityTest]
    public IEnumerator TwoMistakesKillAndLayoutIsKept()
    {
        yield return LoadGame();
        int seed = gm.CurrentLevel.seed;
        yield return WaitFor(() => gm.State == GameState.Playing, 40f, "rota gosterimi bitti");
        yield return Jump(Wrong(0).transform.position);
        Assert.AreEqual(1, gm.Mistakes);
        yield return WaitFor(() => gm.State == GameState.Playing && !gm.player.IsJumping, 5f, "ilk hatadan donus");
        Assert.AreEqual(-1, gm.player.CurrentRow, "geri ziplamadi");
        yield return Jump(Safe(0).transform.position);
        bool died = false; DeathType type = DeathType.Water;
        Action<DeathType> onDied = d => { died = true; type = d; };
        GameEvents.PlayerDied += onDied;
        yield return Jump(Wrong(1).transform.position);
        GameEvents.PlayerDied -= onDied;
        Assert.IsTrue(died);
        Assert.AreEqual(DeathType.Monster, type);
        yield return WaitFor(() => gm.Attempt == 2 && gm.State == GameState.Playing, 10f, "yeniden baslama");
        Assert.AreEqual(seed, gm.CurrentLevel.seed, "dizilim degisti");
        Assert.AreEqual(0, gm.Mistakes);
        foreach (var row in gm.builder.Rows) foreach (var t in row) Assert.IsFalse(t.IsSunk, "tuslar geri gelmedi");
    }

    [UnityTest]
    public IEnumerator WaterKills()
    {
        yield return LoadGame();
        yield return WaitFor(() => gm.State == GameState.Playing, 40f, "rota gosterimi bitti");
        gm.water.ResetWater(0.99f, 1f);
        yield return WaitFor(() => gm.State == GameState.Dead, 3f, "sudan olum");
    }
}
