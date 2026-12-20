// Open only in an isolated copy of site/index.html with this file loaded after bay.js.
(async()=>{
 const check=(v,s)=>{if(!v)throw Error(s);}, sleep=n=>new Promise(r=>setTimeout(r,n)), click=a=>{const b=document.querySelector(a);check(b,a);b.click()};
 try{
  const url=document.querySelector('.actions a').href;
  check(url.endsWith('/releases/latest/download/MoyuMaster-Windows-x64.zip'),'download URL');
  click('.support');await sleep(300);
  const img=document.querySelector('#pop img');
  check(img&&img.naturalWidth===828&&img.naturalHeight===1124,'donation image');
  click('#pop .close');location.hash='plaza';await sleep(150);
  check(document.querySelectorAll('#items .card').length===16,'plaza');
  click('.fav');check(document.querySelector('.fav').getAttribute('aria-pressed')==='true','favorite');
  click('.poster');click('[data-do="apply"]');click('[data-do="sample"]');
  const zoom=document.querySelector('#zoom');zoom.value=62;zoom.dispatchEvent(new Event('input'));
  check(document.querySelector('#pct').textContent==='62%','slider');
  click('#reel');check(document.querySelector('.hint').textContent.includes('再等等'),'too soon');
  await sleep(2400);click('#preview');
  check(document.querySelector('#result').textContent.includes('1 / 2400'),'catch');
  click('#reel');await sleep(9000);check(document.querySelector('.hint').textContent==='鱼溜走啦','missed');
  click('#pop .close');location.hash='studio';await sleep(150);
  const title=document.querySelector('#title');title.value='试试装扮';title.dispatchEvent(new Event('input'));
  click('[data-do="save"]');check(document.querySelector('[data-do="draft"]'),'draft');
  check(JSON.parse(localStorage.getItem('tide-preview-03')).drafts[0].name==='试试装扮','stored');
  click('[data-do="del"]');check(!document.querySelector('[data-do="draft"]'),'delete');
  document.body.textContent='PASS-WEB-INTERACTIONS';
 }catch(e){document.body.textContent='FAIL-WEB-INTERACTIONS '+e.message}
})();