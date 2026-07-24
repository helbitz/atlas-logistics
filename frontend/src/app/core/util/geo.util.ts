/**
 * Pure geo helper: nudge a coordinate by a random amount within +/- step/2 degrees.
 * Kept free of Angular/runtime dependencies so it is trivially unit-testable.
 *
 * @param rng injectable RNG (defaults to Math.random) for deterministic tests.
 */
export function randomWalk(
  lat: number,
  lng: number,
  step = 0.02,
  rng: () => number = Math.random
): { latitude: number; longitude: number } {
  const dLat = (rng() - 0.5) * step;
  const dLng = (rng() - 0.5) * step;
  return {
    latitude: Math.max(-89, Math.min(89, lat + dLat)),
    longitude: Math.max(-179, Math.min(179, lng + dLng)),
  };
}
