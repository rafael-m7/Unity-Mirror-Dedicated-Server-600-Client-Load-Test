using System;
using System.Collections;
using System.Diagnostics;
using Unity.Netcode;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class ServerMetricsMonitor : NetworkBehaviour
{
    [SerializeField] private float monitorIntervalSeconds = 1.0f;

    private Coroutine monitorCoroutine;
    private long lastWallTimeTicks;
    private TimeSpan lastCpuTime;
    private int fixedUpdateCount;
    private float timer;
    private float currentTickRate;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            InitializeMetrics();
            monitorCoroutine = StartCoroutine(MonitorServerMetricsRoutine());
        }
    }

    public override void OnNetworkDespawn()
    {
        if (monitorCoroutine != null)
        {
            StopCoroutine(monitorCoroutine);
            monitorCoroutine = null;
        }
    }

    private void FixedUpdate()
    {
        if (IsServer)
        {
            fixedUpdateCount++;
        }
    }

    private void InitializeMetrics()
    {
        lastWallTimeTicks = Stopwatch.GetTimestamp();
        lastCpuTime = Process.GetCurrentProcess().TotalProcessorTime;
        fixedUpdateCount = 0;
        timer = 0f;
        currentTickRate = 0f;
    }

    private IEnumerator MonitorServerMetricsRoutine()
    {
        var wait = new WaitForSeconds(monitorIntervalSeconds);

        while (true)
        {
            yield return wait;

            if (NetworkManager.Singleton == null || !IsServer)
                continue;

            timer += monitorIntervalSeconds;

            if (timer > 0f)
            {
                currentTickRate = fixedUpdateCount / timer;
            }
            fixedUpdateCount = 0;
            timer = 0f;

            Process currentProcess = Process.GetCurrentProcess();
            long ramBytes = currentProcess.WorkingSet64;
            float ramMB = ramBytes / (1024f * 1024f);

            long currentWallTimeTicks = Stopwatch.GetTimestamp();
            TimeSpan currentCpuTime = currentProcess.TotalProcessorTime;

            double elapsedWallMs = (currentWallTimeTicks - lastWallTimeTicks) * 1000.0 / Stopwatch.Frequency;
            double elapsedCpuMs = (currentCpuTime - lastCpuTime).TotalMilliseconds;

            double cpuPercent = 0f;
            if (elapsedWallMs > 0)
            {
                cpuPercent = (elapsedCpuMs / (elapsedWallMs * Environment.ProcessorCount)) * 100.0;
            }


            lastWallTimeTicks = currentWallTimeTicks;
            lastCpuTime = currentCpuTime;

            Debug.Log($"[Server Metrics] Tick Rate: {currentTickRate:F1} Hz | RAM: {ramMB:F1} MB | CPU: {cpuPercent:F1}%");
        }
    }
}