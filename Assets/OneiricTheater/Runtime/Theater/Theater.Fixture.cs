
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal static List<Fixture> availableFixtures = new List<Fixture>();
        internal TheaterResult SetFixturesInternal(params string[] keys) {
            foreach (var key in keys) {
                var fixture = availableFixtures.Find(f => f.name == key);
                if (fixture == null) {
                    return new TheaterResult(TheaterResultCode.FixtureNotFound);
                }
                fixture.gameObject.SetActive(true);
            }
            foreach (var fixture in availableFixtures) {
                if (Array.IndexOf(keys, fixture.name) < 0) {
                    fixture.gameObject.SetActive(false);
                }
            }
            return new TheaterResult(TheaterResultCode.Success);
        }
        /// <summary>
        /// Set a single fixture active, disable all others.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        internal TheaterResult SetFixtureInternal(string key) {
            var fixture = availableFixtures.Find(f => f.name == key);
            if (fixture == null) {
                return new TheaterResult(TheaterResultCode.FixtureNotFound);
            }
            foreach (var f in availableFixtures) {
                f.gameObject.SetActive(f == fixture);
            }
            return new TheaterResult(TheaterResultCode.Success);
        }
        internal void SetupFixture() {
            availableFixtures = GetComponentsInChildren<Fixture>(true).ToList();
        }
    }
}