using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Modding;
using UnityEngine;

public class FrameCapture : Mod
{
    private bool isCapturing = false;
    private List<string> captureData = new List<string>();
    private string capturesDir;
    private string currentCsvPath;

    public override void Initialize()
    {
        ModHooks.HeroUpdateHook += OnHeroUpdate;
        Log("FrameCapture initialized");

        // Set up Captures directory
        capturesDir = Path.Combine(Environment.CurrentDirectory, "Captures");
        if (!Directory.Exists(capturesDir))
        {
            Directory.CreateDirectory(capturesDir);
            Log("Created Captures directory at " + capturesDir);
        }
    }

    private void OnHeroUpdate()
    {
        // Toggle capture with F9
        if (Input.GetKeyDown(KeyCode.F9))
        {
            isCapturing = !isCapturing;
            Log("Capture " + (isCapturing ? "started" : "stopped"));

            if (isCapturing)
            {
                // Start new capture session, generate new file name
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                currentCsvPath = Path.Combine(capturesDir, $"capture_{timestamp}.csv");
                captureData.Clear();
            }
            else
            {
                SaveData();
            }
        }

        if (!isCapturing) return;

        var hero = HeroController.instance;
        if (hero == null) return;

        // Get player position
        var playerPos = hero.transform.position;

        // Get player action
        string playerAction = GetPlayerAction(hero);

        // Get player direction
        string playerDirection = GetPlayerDirection();

        // Get current enemy position (example: first found enemy)
        var enemy = FindCurrentEnemy();
        var enemyPos = enemy != null ? enemy.transform.position : Vector3.zero;

        string row = $"{Time.time:F3},{playerAction},{playerDirection},{playerPos.x:F2},{playerPos.y:F2},{enemyPos.x:F2},{enemyPos.y:F2}";
        captureData.Add(row);
    }

    private void SaveData()
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("Time,PlayerAction,PlayerDirection,PlayerX,PlayerY,EnemyX,EnemyY");
            foreach (var row in captureData)
            {
                sb.AppendLine(row);
            }
            File.WriteAllText(currentCsvPath, sb.ToString());
            captureData.Clear();
            Log("Data saved to " + currentCsvPath);
        }
        catch (Exception ex)
        {
            Log("Error saving CSV: " + ex);
        }
    }

    private string GetPlayerAction(HeroController hero)
    {
        if (hero.cState.attacking) return "Attacking";
        if (hero.cState.dashing) return "Dashing";
        if (!hero.cState.onGround && hero.cState.jumping) return "Jumping";
        float moveInput = Input.GetAxisRaw("Horizontal");
        if (hero.cState.onGround && Mathf.Abs(moveInput) > 0.1f) return "Moving";
        return "Idle";
    }

    private string GetPlayerDirection()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput < -0.1f) return "Left";
        if (moveInput > 0.1f) return "Right";
        return "None";
    }

    private GameObject FindCurrentEnemy()
    {
        try
        {
            // Find all active HealthManager components (used by most enemies/bosses)
            var healthManagers = GameObject.FindObjectsOfType<HealthManager>();
            if (healthManagers.Length == 0) return null;

            // Find the closest enemy to the player
            var hero = HeroController.instance;
            Vector3 heroPos = hero != null ? hero.transform.position : Vector3.zero;
            HealthManager closest = null;
            float minDist = float.MaxValue;

            foreach (var hm in healthManagers)
            {
                float dist = Vector3.Distance(heroPos, hm.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    closest = hm;
                }
            }
            return closest != null ? closest.gameObject : null;
        }
        catch
        {
            return null;
        }
    }
}