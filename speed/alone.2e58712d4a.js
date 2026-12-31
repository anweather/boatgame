import './files.700c72fda7.js';
import { lacks, Lacks, measures } from './fast.f65b82ad27.js';

const $ = (id) => document.getElementById(id), says = (line) => ($('first-line').textContent = line);
let opened;
const ready = new Promise((r) => (opened = r));
window.walkSite = { begins: (api) => opened(api), company() {} };
document.body.classList.add('fast');

async function goes() {
  $('go').disabled = true;
  $('go').textContent = 'Coming\u2026';
  try {
    await measures(await ready);
  } catch (e) {
    console.error(e);
    says('That did not work. Load the page again.');
    $('go').hidden = true;
  }
}

if (lacks()) says(Lacks);
else {
  says('It walks and sails by itself for a minute, then shows one line to copy. Keep the phone awake and this page in front.');
  $('go').textContent = 'Begin';
  $('go').hidden = false;
  $('go').addEventListener('click', goes);
  import('./main.25e9619405.js').catch((e) => {
    console.error(e);
    says('The test did not come. Look at your line, and load the page again.');
    $('go').hidden = true;
  });
}
