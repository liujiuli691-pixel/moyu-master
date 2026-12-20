'use strict';
const http=require('node:http');
const {WebSocketServer,WebSocket}=require('ws');
const channels=new Map(), hits=new Map();
const capacity=64, grace=30000;
const publicBind=process.env.MOYU_CONTAINER==='yes';
const app=http.createServer((req,res)=>{
 if(req.method==='GET'&&['/healthz','/'].includes(req.url)){
  res.writeHead(200,{'content-type':'application/json','cache-control':'no-store'});
  return res.end('{"service":"moyu-rooms","protocol":1}');
 }
 res.writeHead(404);res.end();
});
const hub=new WebSocketServer({noServer:true,maxPayload:4096,perMessageDeflate:false});
app.on('upgrade',(req,socket,head)=>{
 if(req.url!=='/rooms/v1'||req.headers.origin||hub.clients.size>=300)return socket.destroy();
 const source=String(req.headers['x-original-forwarded-for']||req.socket.remoteAddress).split(',')[0].trim().slice(0,64);
 const count=(hits.get(source)||0)+1;
 if(count>80||hits.size>=3000)return socket.destroy();
 hits.set(source,count);
 hub.handleUpgrade(req,socket,head,ws=>hub.emit('connection',ws));
});
function stop(ws,why){
 if(ws&&ws.readyState===WebSocket.OPEN)ws.close(4000,why);
}
function send(ws,data){
 if(!ws||ws.readyState!==WebSocket.OPEN)return;
 if(ws.bufferedAmount>65536)return stop(ws,'SLOW');
 ws.send(data,{binary:Buffer.isBuffer(data)},err=>{if(err)ws.terminate()});
}
function guests(channel,fn){
 for(const m of channel.people.values())if(m!==channel.owner)fn(m);
}
function drop(c,m){
 if(!c.people.has(m.id))return;
 if(m===c.owner){
  channels.delete(c.key);
  guests(c,q=>stop(q.ws,'GONE'));c.people.clear();
 }else{
  c.people.delete(m.id);send(c.owner.ws,'LEFT '+m.id);
 }
 stop(m.ws,'BYE');
}
hub.on('connection',ws=>{
 let c,m,quota=160,window=Date.now(),intro=setTimeout(()=>stop(ws,'TIMEOUT'),7000);
 ws.alive=true;
 ws.on('pong',()=>{ws.alive=true});
 ws.on('error',()=>{});
 ws.on('close',()=>{
  clearTimeout(intro);
  if(m&&m.ws===ws){m.ws=null;m.until=Date.now()+grace;}
 });
 ws.on('message',(data,binary)=>{
  if(ws.readyState!==WebSocket.OPEN)return;
  ws.alive=true;
  if(Date.now()-window>10000){quota=160;window=Date.now();}
  if(--quota<0)return stop(ws,'LIMIT');
  if(!m){
   const parts=!binary&&/^(OPEN|JOIN|RESUME) ([a-f0-9]{40}) ([a-zA-Z0-9_-]{16}) ([a-zA-Z0-9_-]{32})$/.exec(data.toString());
   if(!parts)return stop(ws,'FORMAT');
   const [,op,key,id,token]=parts;
   let group=channels.get(key);
   if(op==='OPEN'){
    if(group)return stop(ws,'TAKEN');
    if(channels.size>=capacity)return stop(ws,'BUSY');
    group={key,people:new Map()};channels.set(key,group);
   }else if(!group)return stop(ws,'GONE');
   if(op==='RESUME'){
    const old=group.people.get(id);
    if(!old||old.token!==token)return stop(ws,'GONE');
    m=old;const prev=m.ws;m.ws=ws;if(prev)prev.terminate();
   }else{
    if(group.people.has(id))return stop(ws,'TAKEN');
    if(group.people.size>=4)return stop(ws,'FULL');
    if(op==='JOIN'&&!group.owner.ws)return stop(ws,'WAIT');
    m={id,token,ws};group.people.set(id,m);if(op==='OPEN')group.owner=m;
   }
   c=group;clearTimeout(intro);send(ws,'READY '+c.owner.id);
   if(op==='RESUME'){
    if(m===c.owner)guests(c,q=>send(q.ws,'HOSTBACK'));
    else send(c.owner.ws,'RETURN '+id);
   }
   return;
  }
  if(m.ws!==ws||!c.people.has(m.id))return stop(ws,'GONE');
  if(!binary){
   if(data.toString()==='LEAVE')return drop(c,m);
   if(data.toString()==='PING')return send(ws,'PONG');
   return stop(ws,'FORMAT');
  }
  if(data.length<64||data.length>4032||data.length%16)return stop(ws,'SIZE');
  // Only the host can broadcast. Guests can send opaque packets only to the host.
  const frame=Buffer.concat([Buffer.from(m.id),data]);
  if(m===c.owner)guests(c,q=>send(q.ws,frame));
  else send(c.owner.ws,frame);
 });
});
setInterval(()=>{
 for(const c of channels.values())for(const m of c.people.values()){
  if(!m.ws&&m.until<Date.now())drop(c,m);
 }
},1000).unref();
setInterval(()=>{
 for(const ws of hub.clients){
  if(!ws.alive){ws.terminate();continue;}
  ws.alive=false;if(ws.readyState===WebSocket.OPEN)ws.ping();
 }
},9000).unref();
setInterval(()=>hits.clear(),60000).unref();
app.listen(Number(process.env.PORT||8080),publicBind?'0.0.0.0':'127.0.0.1',()=>{
 console.log('moyu-rooms listening '+app.address().port);
});
