import { describe, it, expect } from 'vitest';
import { randomWalk } from './geo.util';

describe('randomWalk', () => {
  it('returns the same coordinate when rng yields 0.5 (no delta)', () => {
    const { latitude, longitude } = randomWalk(40.0, -74.0, 0.02, () => 0.5);
    expect(latitude).toBe(40.0);
    expect(longitude).toBe(-74.0);
  });

  it('offsets by -step/2 when rng yields 0', () => {
    const { latitude, longitude } = randomWalk(40.0, -74.0, 0.02, () => 0);
    expect(latitude).toBeCloseTo(39.99, 5);
    expect(longitude).toBeCloseTo(-74.01, 5);
  });

  it('offsets by +step/2 when rng yields 1', () => {
    const { latitude, longitude } = randomWalk(40.0, -74.0, 0.02, () => 1);
    expect(latitude).toBeCloseTo(40.01, 5);
    expect(longitude).toBeCloseTo(-73.99, 5);
  });

  it('keeps the latitude within [-89, 89]', () => {
    for (let i = 0; i < 500; i++) {
      const { latitude } = randomWalk(89, 0, 0.5, Math.random);
      expect(latitude).toBeLessThanOrEqual(89);
      expect(latitude).toBeGreaterThanOrEqual(-89);
    }
  });

  it('keeps the longitude within [-179, 179]', () => {
    for (let i = 0; i < 500; i++) {
      const { longitude } = randomWalk(0, 179, 0.5, Math.random);
      expect(longitude).toBeLessThanOrEqual(179);
      expect(longitude).toBeGreaterThanOrEqual(-179);
    }
  });
});
