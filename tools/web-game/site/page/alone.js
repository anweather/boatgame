// The speed test that stands alone: one button, Begin, then sixty seconds that walk and sail by themselves and one line to copy. No room, no server, no other page.
import './files.js';
import { Says } from './says.js';
import { lacks, Lacks, measures } from './fast.js';

const $ = (id) => document.getElementById(id), says = (line) => ($('first-line').textContent = line);
let opened;
const ready = new Promise((r) => (opened = r));
window.walkSite = { begins: (api) => opened(api), company() {} };
document.body.classList.add('fast');

async function goes() {
  $('go').disabled = true;
  $('go').textContent = Says.loading;
  try {
    await measures(await ready);
  } catch (e) {
    console.error(e);
    says(Says.speedFailed);
    $('go').hidden = true;
  }
}

if (lacks()) says(Lacks);
else {
  says(Says.speedAlone);
  $('go').textContent = Says.speedStart;
  $('go').hidden = false;
  $('go').addEventListener('click', goes);
  import('./main.js').catch((e) => {
    console.error(e);
    says(Says.speedNotLoaded);
    $('go').hidden = true;
  });
}
