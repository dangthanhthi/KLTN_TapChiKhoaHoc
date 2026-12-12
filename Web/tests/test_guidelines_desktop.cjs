const assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path'), http = require('node:http');
const {chromium} = require('../node_modules/playwright');
const root = path.resolve(__dirname,'..'), output = path.resolve(root,'../output');
const server = http.createServer((req,res) => {
  const file=path.resolve(root,'.'+decodeURIComponent(new URL(req.url,'http://localhost').pathname));
  if(!file.startsWith(root+path.sep)) return res.writeHead(403).end();
  fs.readFile(file,(err,data)=>{if(err)return res.writeHead(404).end();
    res.setHeader('Content-Type',{'.html':'text/html','.js':'application/javascript','.css':'text/css','.svg':'image/svg+xml'}[path.extname(file)]||'application/octet-stream');res.end(data);});
});
let passed=0,browser; const check=(condition,name)=>{assert.ok(condition,name);passed++;console.log('PASS '+name);};
(async()=>{
  await new Promise(r=>server.listen(0,'127.0.0.1',r));
  const base='http://127.0.0.1:'+server.address().port;
  browser=await chromium.launch({channel:'msedge',headless:true});
  const page=await browser.newPage({viewport:{width:1366,height:1000}}),errors=[],missing=[];
  page.on('pageerror',e=>errors.push(e.message));
  page.on('response',r=>{if(r.url().startsWith(base)&&!r.url().includes('/api/')&&r.status()>=400)missing.push(r.url());});
  // These are static guide tests; API outages must not block access to the guide.
  await page.route('**/api/**',r=>r.abort());
  await page.goto(base+'/guidelines.html#templates');
  check(await page.locator('#tab-templates').isVisible()&&await page.locator('#btn-templates').getAttribute('aria-selected')==='true','Direct template links select the correct panel');
  check(await page.locator('.template-table a[download]').count()===3,'Only the three supplied templates have download actions');
  check((await page.locator('.template-code').allTextContents()).sort().join(',')==='BM-01,BM-02,BM-03','Form codes are consecutive across author and reviewer responsibilities');
  check((await page.locator('#tab-review').textContent()).includes('BM-02') && !(await page.locator('.guidelines-content').textContent()).includes('BM-04'),'Reviewer instructions consistently use BM-02');
  check(await page.locator('a[href*="BM02_Ban_Cam_Doan"]').count()===0,'No separate consent template is offered');
  const downloadEvent=page.waitForEvent('download');await page.getByRole('link',{name:'Tải Word BM-03 phiếu phản hồi nhận xét phản biện',exact:true}).click();
  const download=await downloadEvent;check(download.suggestedFilename()==='BM03_Phieu_Phan_Hoi_Nhan_Xet_Phan_Bien.docx'&&!(await download.failure()),'BM-03 downloads the intended file');
  const downloads=await page.locator('.template-table a[download]').evaluateAll(es=>es.map(e=>e.href));
  for(const url of downloads){const response=await page.request.get(url);const body=await response.body();check(response.status()===200&&body[0]===0x50&&body[1]===0x4b,'Template file is an accessible DOCX: '+path.basename(new URL(url).pathname));}
  await page.getByRole('tab',{name:/Hướng dẫn nộp bài/}).click();
  check(new URL(page.url()).hash==='#submission'&&await page.locator('#tab-submission .wf-step-card').count()===6,'Author guide keeps six stages and its existing hash route');
  check(await page.locator('#pane-diag-image').isVisible(),'Publication diagram is displayed fullview out in the open');
  check(await page.locator('#tab-submission .guide-actions a').first().getAttribute('href')==='submit-paper.html','Primary action opens the actual submission page');
  check(await page.locator('#tab-submission').innerText().then(t=>t.includes('Đồng tác giả')&&!/Turnitin|03 - 05|20 - 30|CrossRef DOI/.test(t)),'Author instructions describe actual permissions and generic similarity tools');
  await page.keyboard.press('ArrowDown');
  check(await page.locator('#btn-review').evaluate(e=>document.activeElement===e&&e.getAttribute('aria-selected')==='true'),'Keyboard arrows activate and focus the next guide');
  await page.keyboard.press('End');
  check(await page.locator('#btn-templates').evaluate(e=>document.activeElement===e),'End selects the last guide');
  await page.goBack();check(await page.locator('#tab-review').isVisible(),'Browser Back restores the preceding guide');
  await page.locator('#btn-review').click();
  check(await page.locator('#tab-review').textContent().then(t=>t.includes('Hệ thống không tự chấp nhận hoặc từ chối bài theo số phiếu')),'Reviewer guide states that the editor makes the final decision');
  await page.locator('#tab-review details').filter({hasText:'Xem sơ đồ xử lý bất đồng'}).locator('summary').click();
  const opener=page.locator('[data-diagram="3"]');await opener.click();
  await page.waitForFunction(()=>document.getElementById('diagram-modal-img').complete&&document.getElementById('diagram-modal-img').naturalWidth>0);
  check(await page.locator('#diagram-lightbox').evaluate(e=>e.open),'Diagram opens in a native accessible dialog');
  await page.locator('#diagram-zoom-in').click();
  check(await page.locator('#diagram-scale').innerText()==='125%','Diagram zoom enlarges the content');
  await page.locator('#diagram-fit').click();check(await page.locator('#diagram-scale').innerText()==='100%','Fit restores the diagram to the viewport');
  await page.screenshot({path:path.join(output,'guidelines-diagram-dialog-20261011.png')});
  await page.keyboard.press('Escape');
  check(await page.locator('#diagram-lightbox').evaluate(e=>!e.open)&&await opener.evaluate(e=>document.activeElement===e),'Escape closes the diagram and restores focus');
  for(const width of [1024,1366,1920]){
    await page.setViewportSize({width,height:1000});
    for(const tab of ['submission','review','format','templates']){
      await page.locator('#btn-'+tab).click();
      const geometry=await page.evaluate(()=>{const nav=document.querySelector('.guidelines-sidebar').getBoundingClientRect(),main=document.querySelector('.guidelines-content').getBoundingClientRect();return{extent:document.documentElement.scrollWidth,viewport:innerWidth,separate:nav.right<main.left,buttons:[...document.querySelectorAll('.tab-pane.active .guide-actions a,.tab-pane.active .btn-download')].map(e=>({height:e.getBoundingClientRect().height,nowrap:getComputedStyle(e).whiteSpace}))};});
      check(geometry.extent<=width+1&&geometry.separate&&geometry.buttons.every(b=>b.nowrap==='nowrap'&&b.height<=50),`${tab} desktop layout keeps sidebar and readable actions at ${width}px`);
      if(width===1366){await page.locator('.guidelines-container').scrollIntoViewIfNeeded();await page.screenshot({path:path.join(output,`guidelines-${tab}-desktop-20261011.png`)});}
    }
  }
  await page.goto(base+'/guidelines.html#unknown');check(await page.locator('#tab-submission').isVisible(),'Unknown hash safely falls back to the submission guide');
  check(await page.locator('.guidelines-content ul').count()===0,'Guide uses numbered sections and paragraphs without bullet points');
  for(const file of ['guide-publication','guide-review','guide-disagreement']){
    await page.goto(base+'/assets/images/'+file+'.svg');
    check(await page.evaluate(()=>[...document.querySelectorAll('text')].every(e=>{const b=e.getBBox();return b.x>=0&&b.x+b.width<=1000;})),'SVG text fits diagram: '+file);
  }
  check(missing.length===0,'Guide stylesheet, script, diagrams and templates have no missing local resources');
  check(errors.length===0,'Guide and diagram actions have no JavaScript errors');
  console.log(JSON.stringify({passed}));
})().catch(e=>{console.error(e);process.exitCode=1;}).finally(async()=>{if(browser)await browser.close();server.close();});
