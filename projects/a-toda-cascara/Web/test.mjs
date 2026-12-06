// Run offline with node test.mjs. Tests the exact physics embedded in index.html.
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import vm from 'node:vm';

const html = readFileSync(new URL('./index.html', import.meta.url), 'utf8');
const source = html.match(/<script id="physics">([\s\S]*?)<\/script>/)[1];
const {advance, autoStep, newRun, heightAt, DT} = vm.runInNewContext(
  source + '\n({advance, autoStep, newRun, heightAt, DT})'
);

assert.equal(heightAt(27), 1.5);
assert.equal(heightAt(28), -Infinity);
assert.equal(heightAt(30), 1.5);
const egg = newRun();
advance(egg, 0, false, false);
assert.equal(egg.steps, 0);
advance(egg, 1, true, false);
assert.equal(egg.vx, 50 * DT);
for(let i=0; i<20; i++) advance(egg, 1, true, false);
assert.equal(egg.vx, 14);
advance(egg, 1, false, true);
const first = egg.vy;
advance(egg, 1, false, true);
assert.ok(egg.vy < first, 'No double jump');
for(let i=0; i<10; i++) advance(egg, 1, false, false);
assert.equal(egg.vx, 8);

const walk = newRun(), roll = newRun(), miss = newRun();
for(let i=0; i<400; i++) {
  autoStep(walk, false);
  autoStep(roll, true);
  advance(miss, 1, true, false);
}
assert.equal(miss.status, 'fell');
assert.equal(walk.status, 'finished');
assert.equal(roll.status, 'finished');
assert.ok(roll.steps < walk.steps);
console.log('Passed. Run:', walk.steps * DT, 's. Roll:', roll.steps * DT, 's.');
