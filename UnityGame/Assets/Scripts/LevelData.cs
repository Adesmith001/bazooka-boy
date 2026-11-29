using System;
using UnityEngine;

namespace BlastPuzzle
{
    [Serializable] public class LevelCollection { public LevelData[] levels; }
    [Serializable] public class CampaignData
    {
        public string name;
        public int targetLevels,chapterCount,levelsPerChapter,checkpointLevels;
        public bool offline,advertisements,paidContent;
    }
    [Serializable] public class LevelData
    {
        public string name,hint,id,family;
        public int shots,chapter;
        public Vector2 player;
        public RectData[] terrain,slabs;
        public BlockData[] blocks;
        public Vector2[] enemies,barrels;
        public RockData[] boulders;
        public ShotData[] solutions;
        public Vector2[] authoringTargets;
    }
    [Serializable] public class RectData { public float x,y,width,height; }
    [Serializable] public class BlockData : RectData { public string material; }
    [Serializable] public class RockData { public float x,y,radius; }
    [Serializable] public class ShotData { public float angle,wait; }
}
