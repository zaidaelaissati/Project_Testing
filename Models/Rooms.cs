// ==========================
// Models/Rooms.cs
// ==========================
using System;
using System.Collections.Generic;


namespace Testing_project.Models
{
    public enum MoveResult { Moved, Blocked, Locked, Dead, Win }
    public enum FightResult { NoMonsterHere, NeedWeapon, AlreadyDefeated, Victory }


    /// <summary>
    /// The world manager. Knows all rooms and where the player is.
    /// Decides if the player can move, whether restrictions apply, and handles fight.
    /// </summary>
    public class Rooms
    {
        public Room Current { get; private set; }
        public IReadOnlyDictionary<string, Room> All { get; }


        public Rooms(Room start, IDictionary<string, Room> all)
        {
            Current = start;
            All = new Dictionary<string, Room>(all, StringComparer.OrdinalIgnoreCase);
        }


        /// <summary>
        /// Try to go in a direction. Uses hasItem("key") to check simple requirements.
        /// Important rule: leaving the monster room while the monster lives causes death.
        /// </summary>
        public (MoveResult result, string message) Go(Direction direction, Func<string, bool> hasItem)
        {
            // Rule: if leaving a monster room while monster is alive -> death
            if (Current.HasMonster && Current.MonsterAlive)
            {
                return (MoveResult.Dead, "You try to flee while the monster is alive… and it gets you. Game over.");
            }


            if (!Current.TryGetExit(direction, out var next) || next == null)
            {
                return (MoveResult.Blocked, "You cannot go that way.");
            }


            // Check lock (e.g., the northern goal room that needs a key)
            if (next.IsLocked)
            {
                var needed = next.RequiredItemId ?? string.Empty;
                if (needed == string.Empty || !hasItem(needed))
                {
                    return (MoveResult.Locked, needed == string.Empty
                    ? "The way forward is locked."
                    : $"The way is locked. You need: {needed}.");
                }
            }


            // Perform the move
            Current = next;


            // Check entering effects
            if (Current.IsDeadly)
                return (MoveResult.Dead, "You step in and instantly realize your mistake… You are dead.");


            if (Current.IsWinRoom)
                return (MoveResult.Win, "The door opens. Light floods in. You win!");


            return (MoveResult.Moved, $"You enter: {Current.Name}.");
        }

