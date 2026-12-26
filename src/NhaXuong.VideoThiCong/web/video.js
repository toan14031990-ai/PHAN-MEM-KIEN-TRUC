(()=>{/**
 * @license
 * Copyright 2010-2026 Three.js Authors
 * SPDX-License-Identifier: MIT
 */var Ku=0,Wc=1,$u=2;var ls=1,Ju=2,nr=3,Yi=0,rn=1,Sn=2,cs=0,ir=1,Xc=2,qc=3,Yc=4,Qu=5;var hs=100,ju=101,td=102,ed=103,nd=104,id=200,sd=201,rd=202,ad=203,Zc=204,Kc=205,od=206,ld=207,cd=208,hd=209,ud=210,dd=211,fd=212,pd=213,md=214,ho=0,uo=1,fo=2,Os=3,po=4,mo=5,go=6,_o=7,$c=0,gd=1,_d=2,zn=0,Jc=1,Qc=2,jc=3,th=4,eh=5,nh=6,ih=7;var sh=300,Pi=301,Zi=302,ea=303,na=304,Bs=1e3,ii=1001,xo=1002,Ge=1003,qo=1004;var rh=1005;var vn=1006,xd=1007;var us=1008;var bn=1009,ah=1010,oh=1011,sr=1012,Yo=1013,$n=1014,un=1015,Dn=1016,Zo=1017,Ko=1018,ds=1020,lh=35902,ch=35899,hh=1021,uh=1022,Jn=1023,ai=1026,hi=1027,$o=1028,Jo=1029,Ki=1030,Qo=1031;var jo=1033,ia=33776,sa=33777,ra=33778,aa=33779,tl=35840,el=35841,nl=35842,il=35843,sl=36196,rl=37492,al=37496,ol=37488,ll=37489,oa=37490,cl=37491,hl=37808,ul=37809,dl=37810,fl=37811,pl=37812,ml=37813,gl=37814,_l=37815,xl=37816,vl=37817,yl=37818,Ml=37819,Sl=37820,bl=37821,Tl=36492,wl=36494,Al=36495,El=36283,Cl=36284,la=36285,Rl=36286;var Cr=2300,vo=2301,oo=2302,Nc=2303,Uc=2400,Fc=2401,Oc=2402;var vd=3200,dh=3201;var Il=0,yd=1,Li="",qe="srgb",Rr="srgb-linear",Ir="linear",Le="srgb";var lo=7680;var Md=519,Sd=512,bd=513,Td=514,fh=515,wd=516,Ad=517,ph=518,mh=519,Ed=35044;var gh="300 es",On=2e3,zs=2001;function hp(n){for(let t=n.length-1;t>=0;--t)if(n[t]>=65535)return!0;return!1}var up={Int8Array,Uint8Array,Uint8ClampedArray,Int16Array,Uint16Array,Int32Array,Uint32Array,Float32Array,Float64Array};typeof Float16Array<"u"&&(up.Float16Array=Float16Array);function dp(n){return ArrayBuffer.isView(n)&&!(n instanceof DataView)}function ks(n){return document.createElementNS("http://www.w3.org/1999/xhtml",n)}function Cd(){let n=ks("canvas");return n.style.display="block",n}var pu={},Gs=null;function _h(...n){let t="THREE."+n.shift();Gs?Gs("log",t,...n):console.log(t,...n)}function Rd(n){let t=n[0];if(typeof t=="string"&&t.startsWith("TSL:")){let e=n[1];e&&e.isStackTrace?n[0]+=" "+e.getLocation():n[1]='Stack trace not available. Enable "THREE.Node.captureStackTrace" to capture stack traces.'}return n}function Jt(...n){n=Rd(n);let t="THREE."+n.shift();if(Gs)Gs("warn",t,...n);else{let e=n[0];e&&e.isStackTrace?console.warn(e.getError(t)):console.warn(t,...n)}}function Kt(...n){n=Rd(n);let t="THREE."+n.shift();if(Gs)Gs("error",t,...n);else{let e=n[0];e&&e.isStackTrace?console.error(e.getError(t)):console.error(t,...n)}}function si(...n){let t=n.join(" ");t in pu||(pu[t]=!0,Jt(...n))}function Id(n,t,e){return new Promise(function(i,s){function r(){switch(n.clientWaitSync(t,n.SYNC_FLUSH_COMMANDS_BIT,0)){case n.WAIT_FAILED:s();break;case n.TIMEOUT_EXPIRED:setTimeout(r,e);break;default:i()}}setTimeout(r,e)})}var Pd={[ho]:ho,[fo]:go,[po]:po,[Os]:mo,[uo]:uo,[go]:fo,[_o]:_o,[mo]:Os},oi=class{addEventListener(t,e){this._listeners===void 0&&(this._listeners={});let i=this._listeners;i[t]===void 0&&(i[t]=[]),i[t].indexOf(e)===-1&&i[t].push(e)}hasEventListener(t,e){let i=this._listeners;return i===void 0?!1:i[t]!==void 0&&i[t].indexOf(e)!==-1}removeEventListener(t,e){let i=this._listeners;if(i===void 0)return;let s=i[t];if(s!==void 0){let r=s.indexOf(e);r!==-1&&s.splice(r,1)}}dispatchEvent(t){let e=this._listeners;if(e===void 0)return;let i=e[t.type];if(i!==void 0){t.target=this;let s=i.slice(0);for(let r=0,a=s.length;r<a;r++)s[r].call(this,t);t.target=null}}},fn=["00","01","02","03","04","05","06","07","08","09","0a","0b","0c","0d","0e","0f","10","11","12","13","14","15","16","17","18","19","1a","1b","1c","1d","1e","1f","20","21","22","23","24","25","26","27","28","29","2a","2b","2c","2d","2e","2f","30","31","32","33","34","35","36","37","38","39","3a","3b","3c","3d","3e","3f","40","41","42","43","44","45","46","47","48","49","4a","4b","4c","4d","4e","4f","50","51","52","53","54","55","56","57","58","59","5a","5b","5c","5d","5e","5f","60","61","62","63","64","65","66","67","68","69","6a","6b","6c","6d","6e","6f","70","71","72","73","74","75","76","77","78","79","7a","7b","7c","7d","7e","7f","80","81","82","83","84","85","86","87","88","89","8a","8b","8c","8d","8e","8f","90","91","92","93","94","95","96","97","98","99","9a","9b","9c","9d","9e","9f","a0","a1","a2","a3","a4","a5","a6","a7","a8","a9","aa","ab","ac","ad","ae","af","b0","b1","b2","b3","b4","b5","b6","b7","b8","b9","ba","bb","bc","bd","be","bf","c0","c1","c2","c3","c4","c5","c6","c7","c8","c9","ca","cb","cc","cd","ce","cf","d0","d1","d2","d3","d4","d5","d6","d7","d8","d9","da","db","dc","dd","de","df","e0","e1","e2","e3","e4","e5","e6","e7","e8","e9","ea","eb","ec","ed","ee","ef","f0","f1","f2","f3","f4","f5","f6","f7","f8","f9","fa","fb","fc","fd","fe","ff"];var oc=Math.PI/180,yo=180/Math.PI;function rr(){let n=Math.random()*4294967295|0,t=Math.random()*4294967295|0,e=Math.random()*4294967295|0,i=Math.random()*4294967295|0;return(fn[n&255]+fn[n>>8&255]+fn[n>>16&255]+fn[n>>24&255]+"-"+fn[t&255]+fn[t>>8&255]+"-"+fn[t>>16&15|64]+fn[t>>24&255]+"-"+fn[e&63|128]+fn[e>>8&255]+"-"+fn[e>>16&255]+fn[e>>24&255]+fn[i&255]+fn[i>>8&255]+fn[i>>16&255]+fn[i>>24&255]).toLowerCase()}function fe(n,t,e){return Math.max(t,Math.min(e,n))}function fp(n,t){return(n%t+t)%t}function lc(n,t,e){return(1-e)*n+e*t}function Pl(n){return Math.pow(2,Math.floor(Math.log2(n)))}function xh(n){switch(n.constructor){case Uint32Array:return 4294967295;case Uint16Array:return 65535;case Uint8Array:case Uint8ClampedArray:return 255;case Int32Array:return 2147483647;case Int16Array:return 32767;case Int8Array:return 127;default:return}}function pp(n,t){if(t.constructor===Float32Array||typeof Float16Array<"u"&&t.constructor===Float16Array)return n;let e=xh(t);if(e===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.max(n/e,-1)}function mp(n,t){if(t.constructor===Float32Array||typeof Float16Array<"u"&&t.constructor===Float16Array)return n;let e=xh(t);if(e===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.round(n*e)}var ft=class{static{this.prototype.isVector2=!0}constructor(t=0,e=0){this.x=t,this.y=e}get width(){return this.x}set width(t){this.x=t}get height(){return this.y}set height(t){this.y=t}set(t,e){return this.x=t,this.y=e,this}setScalar(t){return this.x=t,this.y=t,this}setX(t){return this.x=t,this}setY(t){return this.y=t,this}setComponent(t,e){switch(t){case 0:this.x=e;break;case 1:this.y=e;break;default:throw new Error("THREE.Vector2: index is out of range: "+t)}return this}getComponent(t){switch(t){case 0:return this.x;case 1:return this.y;default:throw new Error("THREE.Vector2: index is out of range: "+t)}}clone(){return new this.constructor(this.x,this.y)}copy(t){return this.x=t.x,this.y=t.y,this}add(t){return this.x+=t.x,this.y+=t.y,this}addScalar(t){return this.x+=t,this.y+=t,this}addVectors(t,e){return this.x=t.x+e.x,this.y=t.y+e.y,this}addScaledVector(t,e){return this.x+=t.x*e,this.y+=t.y*e,this}sub(t){return this.x-=t.x,this.y-=t.y,this}subScalar(t){return this.x-=t,this.y-=t,this}subVectors(t,e){return this.x=t.x-e.x,this.y=t.y-e.y,this}multiply(t){return this.x*=t.x,this.y*=t.y,this}multiplyScalar(t){return this.x*=t,this.y*=t,this}divide(t){return this.x/=t.x,this.y/=t.y,this}divideScalar(t){return this.multiplyScalar(1/t)}applyMatrix3(t){let e=this.x,i=this.y,s=t.elements;return this.x=s[0]*e+s[3]*i+s[6],this.y=s[1]*e+s[4]*i+s[7],this}min(t){return this.x=Math.min(this.x,t.x),this.y=Math.min(this.y,t.y),this}max(t){return this.x=Math.max(this.x,t.x),this.y=Math.max(this.y,t.y),this}clamp(t,e){return this.x=fe(this.x,t.x,e.x),this.y=fe(this.y,t.y,e.y),this}clampScalar(t,e){return this.x=fe(this.x,t,e),this.y=fe(this.y,t,e),this}clampLength(t,e){let i=this.length();return this.divideScalar(i||1).multiplyScalar(fe(i,t,e))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this}negate(){return this.x=-this.x,this.y=-this.y,this}dot(t){return this.x*t.x+this.y*t.y}cross(t){return this.x*t.y-this.y*t.x}lengthSq(){return this.x*this.x+this.y*this.y}length(){return Math.sqrt(this.x*this.x+this.y*this.y)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)}normalize(){return this.divideScalar(this.length()||1)}angle(){return Math.atan2(-this.y,-this.x)+Math.PI}angleTo(t){let e=Math.sqrt(this.lengthSq()*t.lengthSq());if(e===0)return Math.PI/2;let i=this.dot(t)/e;return Math.acos(fe(i,-1,1))}distanceTo(t){return Math.sqrt(this.distanceToSquared(t))}distanceToSquared(t){let e=this.x-t.x,i=this.y-t.y;return e*e+i*i}manhattanDistanceTo(t){return Math.abs(this.x-t.x)+Math.abs(this.y-t.y)}setLength(t){return this.normalize().multiplyScalar(t)}lerp(t,e){return this.x+=(t.x-this.x)*e,this.y+=(t.y-this.y)*e,this}lerpVectors(t,e,i){return this.x=t.x+(e.x-t.x)*i,this.y=t.y+(e.y-t.y)*i,this}equals(t){return t.x===this.x&&t.y===this.y}fromArray(t,e=0){return this.x=t[e],this.y=t[e+1],this}toArray(t=[],e=0){return t[e]=this.x,t[e+1]=this.y,t}fromBufferAttribute(t,e){return this.x=t.getX(e),this.y=t.getY(e),this}rotateAround(t,e){let i=Math.cos(e),s=Math.sin(e),r=this.x-t.x,a=this.y-t.y;return this.x=r*i-a*s+t.x,this.y=r*s+a*i+t.y,this}random(){return this.x=Math.random(),this.y=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y}},Bn=class{constructor(t=0,e=0,i=0,s=1){this.isQuaternion=!0,this._x=t,this._y=e,this._z=i,this._w=s}static slerpFlat(t,e,i,s,r,a,o){let l=i[s+0],c=i[s+1],h=i[s+2],d=i[s+3],u=r[a+0],p=r[a+1],g=r[a+2],v=r[a+3];if(d!==v||l!==u||c!==p||h!==g){let m=l*u+c*p+h*g+d*v;m<0&&(u=-u,p=-p,g=-g,v=-v,m=-m);let _=1-o;if(m<.9995){let b=Math.acos(m),C=Math.sin(b);_=Math.sin(_*b)/C,o=Math.sin(o*b)/C,l=l*_+u*o,c=c*_+p*o,h=h*_+g*o,d=d*_+v*o}else{l=l*_+u*o,c=c*_+p*o,h=h*_+g*o,d=d*_+v*o;let b=1/Math.sqrt(l*l+c*c+h*h+d*d);l*=b,c*=b,h*=b,d*=b}}t[e]=l,t[e+1]=c,t[e+2]=h,t[e+3]=d}static multiplyQuaternionsFlat(t,e,i,s,r,a){let o=i[s],l=i[s+1],c=i[s+2],h=i[s+3],d=r[a],u=r[a+1],p=r[a+2],g=r[a+3];return t[e]=o*g+h*d+l*p-c*u,t[e+1]=l*g+h*u+c*d-o*p,t[e+2]=c*g+h*p+o*u-l*d,t[e+3]=h*g-o*d-l*u-c*p,t}get x(){return this._x}set x(t){this._x=t,this._onChangeCallback()}get y(){return this._y}set y(t){this._y=t,this._onChangeCallback()}get z(){return this._z}set z(t){this._z=t,this._onChangeCallback()}get w(){return this._w}set w(t){this._w=t,this._onChangeCallback()}set(t,e,i,s){return this._x=t,this._y=e,this._z=i,this._w=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._w)}copy(t){return this._x=t.x,this._y=t.y,this._z=t.z,this._w=t.w,this._onChangeCallback(),this}setFromEuler(t,e=!0){let i=t._x,s=t._y,r=t._z,a=t._order,o=Math.cos,l=Math.sin,c=o(i/2),h=o(s/2),d=o(r/2),u=l(i/2),p=l(s/2),g=l(r/2);switch(a){case"XYZ":this._x=u*h*d+c*p*g,this._y=c*p*d-u*h*g,this._z=c*h*g+u*p*d,this._w=c*h*d-u*p*g;break;case"YXZ":this._x=u*h*d+c*p*g,this._y=c*p*d-u*h*g,this._z=c*h*g-u*p*d,this._w=c*h*d+u*p*g;break;case"ZXY":this._x=u*h*d-c*p*g,this._y=c*p*d+u*h*g,this._z=c*h*g+u*p*d,this._w=c*h*d-u*p*g;break;case"ZYX":this._x=u*h*d-c*p*g,this._y=c*p*d+u*h*g,this._z=c*h*g-u*p*d,this._w=c*h*d+u*p*g;break;case"YZX":this._x=u*h*d+c*p*g,this._y=c*p*d+u*h*g,this._z=c*h*g-u*p*d,this._w=c*h*d-u*p*g;break;case"XZY":this._x=u*h*d-c*p*g,this._y=c*p*d-u*h*g,this._z=c*h*g+u*p*d,this._w=c*h*d+u*p*g;break;default:Jt("Quaternion: .setFromEuler() encountered an unknown order: "+a)}return e===!0&&this._onChangeCallback(),this}setFromAxisAngle(t,e){let i=e/2,s=Math.sin(i);return this._x=t.x*s,this._y=t.y*s,this._z=t.z*s,this._w=Math.cos(i),this._onChangeCallback(),this}setFromRotationMatrix(t){let e=t.elements,i=e[0],s=e[4],r=e[8],a=e[1],o=e[5],l=e[9],c=e[2],h=e[6],d=e[10],u=i+o+d;if(u>0){let p=.5/Math.sqrt(u+1);this._w=.25/p,this._x=(h-l)*p,this._y=(r-c)*p,this._z=(a-s)*p}else if(i>o&&i>d){let p=2*Math.sqrt(1+i-o-d);this._w=(h-l)/p,this._x=.25*p,this._y=(s+a)/p,this._z=(r+c)/p}else if(o>d){let p=2*Math.sqrt(1+o-i-d);this._w=(r-c)/p,this._x=(s+a)/p,this._y=.25*p,this._z=(l+h)/p}else{let p=2*Math.sqrt(1+d-i-o);this._w=(a-s)/p,this._x=(r+c)/p,this._y=(l+h)/p,this._z=.25*p}return this._onChangeCallback(),this}setFromUnitVectors(t,e){let i=t.dot(e)+1;return i<1e-8?(i=0,Math.abs(t.x)>Math.abs(t.z)?(this._x=-t.y,this._y=t.x,this._z=0,this._w=i):(this._x=0,this._y=-t.z,this._z=t.y,this._w=i)):(this._x=t.y*e.z-t.z*e.y,this._y=t.z*e.x-t.x*e.z,this._z=t.x*e.y-t.y*e.x,this._w=i),this.normalize()}angleTo(t){return 2*Math.acos(Math.abs(fe(this.dot(t),-1,1)))}rotateTowards(t,e){let i=this.angleTo(t);if(i===0)return this;let s=Math.min(1,e/i);return this.slerp(t,s),this}identity(){return this.set(0,0,0,1)}invert(){return this.conjugate()}conjugate(){return this._x*=-1,this._y*=-1,this._z*=-1,this._onChangeCallback(),this}dot(t){return this._x*t._x+this._y*t._y+this._z*t._z+this._w*t._w}lengthSq(){return this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w}length(){return Math.sqrt(this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w)}normalize(){let t=this.length();return t===0?(this._x=0,this._y=0,this._z=0,this._w=1):(t=1/t,this._x=this._x*t,this._y=this._y*t,this._z=this._z*t,this._w=this._w*t),this._onChangeCallback(),this}multiply(t){return this.multiplyQuaternions(this,t)}premultiply(t){return this.multiplyQuaternions(t,this)}multiplyQuaternions(t,e){let i=t._x,s=t._y,r=t._z,a=t._w,o=e._x,l=e._y,c=e._z,h=e._w;return this._x=i*h+a*o+s*c-r*l,this._y=s*h+a*l+r*o-i*c,this._z=r*h+a*c+i*l-s*o,this._w=a*h-i*o-s*l-r*c,this._onChangeCallback(),this}slerp(t,e){let i=t._x,s=t._y,r=t._z,a=t._w,o=this.dot(t);o<0&&(i=-i,s=-s,r=-r,a=-a,o=-o);let l=1-e;if(o<.9995){let c=Math.acos(o),h=Math.sin(c);l=Math.sin(l*c)/h,e=Math.sin(e*c)/h,this._x=this._x*l+i*e,this._y=this._y*l+s*e,this._z=this._z*l+r*e,this._w=this._w*l+a*e,this._onChangeCallback()}else this._x=this._x*l+i*e,this._y=this._y*l+s*e,this._z=this._z*l+r*e,this._w=this._w*l+a*e,this.normalize();return this}slerpQuaternions(t,e,i){return this.copy(t).slerp(e,i)}random(){let t=2*Math.PI*Math.random(),e=2*Math.PI*Math.random(),i=Math.random(),s=Math.sqrt(1-i),r=Math.sqrt(i);return this.set(s*Math.sin(t),s*Math.cos(t),r*Math.sin(e),r*Math.cos(e))}equals(t){return t._x===this._x&&t._y===this._y&&t._z===this._z&&t._w===this._w}fromArray(t,e=0){return this._x=t[e],this._y=t[e+1],this._z=t[e+2],this._w=t[e+3],this._onChangeCallback(),this}toArray(t=[],e=0){return t[e]=this._x,t[e+1]=this._y,t[e+2]=this._z,t[e+3]=this._w,t}fromBufferAttribute(t,e){return this._x=t.getX(e),this._y=t.getY(e),this._z=t.getZ(e),this._w=t.getW(e),this._onChangeCallback(),this}toJSON(){return this.toArray()}_onChange(t){return this._onChangeCallback=t,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._w}},U=class{static{this.prototype.isVector3=!0}constructor(t=0,e=0,i=0){this.x=t,this.y=e,this.z=i}set(t,e,i){return i===void 0&&(i=this.z),this.x=t,this.y=e,this.z=i,this}setScalar(t){return this.x=t,this.y=t,this.z=t,this}setX(t){return this.x=t,this}setY(t){return this.y=t,this}setZ(t){return this.z=t,this}setComponent(t,e){switch(t){case 0:this.x=e;break;case 1:this.y=e;break;case 2:this.z=e;break;default:throw new Error("THREE.Vector3: index is out of range: "+t)}return this}getComponent(t){switch(t){case 0:return this.x;case 1:return this.y;case 2:return this.z;default:throw new Error("THREE.Vector3: index is out of range: "+t)}}clone(){return new this.constructor(this.x,this.y,this.z)}copy(t){return this.x=t.x,this.y=t.y,this.z=t.z,this}add(t){return this.x+=t.x,this.y+=t.y,this.z+=t.z,this}addScalar(t){return this.x+=t,this.y+=t,this.z+=t,this}addVectors(t,e){return this.x=t.x+e.x,this.y=t.y+e.y,this.z=t.z+e.z,this}addScaledVector(t,e){return this.x+=t.x*e,this.y+=t.y*e,this.z+=t.z*e,this}sub(t){return this.x-=t.x,this.y-=t.y,this.z-=t.z,this}subScalar(t){return this.x-=t,this.y-=t,this.z-=t,this}subVectors(t,e){return this.x=t.x-e.x,this.y=t.y-e.y,this.z=t.z-e.z,this}multiply(t){return this.x*=t.x,this.y*=t.y,this.z*=t.z,this}multiplyScalar(t){return this.x*=t,this.y*=t,this.z*=t,this}multiplyVectors(t,e){return this.x=t.x*e.x,this.y=t.y*e.y,this.z=t.z*e.z,this}applyEuler(t){return this.applyQuaternion(mu.setFromEuler(t))}applyAxisAngle(t,e){return this.applyQuaternion(mu.setFromAxisAngle(t,e))}applyMatrix3(t){let e=this.x,i=this.y,s=this.z,r=t.elements;return this.x=r[0]*e+r[3]*i+r[6]*s,this.y=r[1]*e+r[4]*i+r[7]*s,this.z=r[2]*e+r[5]*i+r[8]*s,this}applyNormalMatrix(t){return this.applyMatrix3(t).normalize()}applyMatrix4(t){let e=this.x,i=this.y,s=this.z,r=t.elements,a=1/(r[3]*e+r[7]*i+r[11]*s+r[15]);return this.x=(r[0]*e+r[4]*i+r[8]*s+r[12])*a,this.y=(r[1]*e+r[5]*i+r[9]*s+r[13])*a,this.z=(r[2]*e+r[6]*i+r[10]*s+r[14])*a,this}applyQuaternion(t){let e=this.x,i=this.y,s=this.z,r=t.x,a=t.y,o=t.z,l=t.w,c=2*(a*s-o*i),h=2*(o*e-r*s),d=2*(r*i-a*e);return this.x=e+l*c+a*d-o*h,this.y=i+l*h+o*c-r*d,this.z=s+l*d+r*h-a*c,this}project(t){return this.applyMatrix4(t.matrixWorldInverse).applyMatrix4(t.projectionMatrix)}unproject(t){return this.applyMatrix4(t.projectionMatrixInverse).applyMatrix4(t.matrixWorld)}transformDirection(t){let e=this.x,i=this.y,s=this.z,r=t.elements;return this.x=r[0]*e+r[4]*i+r[8]*s,this.y=r[1]*e+r[5]*i+r[9]*s,this.z=r[2]*e+r[6]*i+r[10]*s,this.normalize()}divide(t){return this.x/=t.x,this.y/=t.y,this.z/=t.z,this}divideScalar(t){return this.multiplyScalar(1/t)}min(t){return this.x=Math.min(this.x,t.x),this.y=Math.min(this.y,t.y),this.z=Math.min(this.z,t.z),this}max(t){return this.x=Math.max(this.x,t.x),this.y=Math.max(this.y,t.y),this.z=Math.max(this.z,t.z),this}clamp(t,e){return this.x=fe(this.x,t.x,e.x),this.y=fe(this.y,t.y,e.y),this.z=fe(this.z,t.z,e.z),this}clampScalar(t,e){return this.x=fe(this.x,t,e),this.y=fe(this.y,t,e),this.z=fe(this.z,t,e),this}clampLength(t,e){let i=this.length();return this.divideScalar(i||1).multiplyScalar(fe(i,t,e))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this}dot(t){return this.x*t.x+this.y*t.y+this.z*t.z}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)}normalize(){return this.divideScalar(this.length()||1)}setLength(t){return this.normalize().multiplyScalar(t)}lerp(t,e){return this.x+=(t.x-this.x)*e,this.y+=(t.y-this.y)*e,this.z+=(t.z-this.z)*e,this}lerpVectors(t,e,i){return this.x=t.x+(e.x-t.x)*i,this.y=t.y+(e.y-t.y)*i,this.z=t.z+(e.z-t.z)*i,this}cross(t){return this.crossVectors(this,t)}crossVectors(t,e){let i=t.x,s=t.y,r=t.z,a=e.x,o=e.y,l=e.z;return this.x=s*l-r*o,this.y=r*a-i*l,this.z=i*o-s*a,this}projectOnVector(t){let e=t.lengthSq();if(e===0)return this.set(0,0,0);let i=t.dot(this)/e;return this.copy(t).multiplyScalar(i)}projectOnPlane(t){return cc.copy(this).projectOnVector(t),this.sub(cc)}reflect(t){return this.sub(cc.copy(t).multiplyScalar(2*this.dot(t)))}angleTo(t){let e=Math.sqrt(this.lengthSq()*t.lengthSq());if(e===0)return Math.PI/2;let i=this.dot(t)/e;return Math.acos(fe(i,-1,1))}distanceTo(t){return Math.sqrt(this.distanceToSquared(t))}distanceToSquared(t){let e=this.x-t.x,i=this.y-t.y,s=this.z-t.z;return e*e+i*i+s*s}manhattanDistanceTo(t){return Math.abs(this.x-t.x)+Math.abs(this.y-t.y)+Math.abs(this.z-t.z)}setFromSpherical(t){return this.setFromSphericalCoords(t.radius,t.phi,t.theta)}setFromSphericalCoords(t,e,i){let s=Math.sin(e)*t;return this.x=s*Math.sin(i),this.y=Math.cos(e)*t,this.z=s*Math.cos(i),this}setFromCylindrical(t){return this.setFromCylindricalCoords(t.radius,t.theta,t.y)}setFromCylindricalCoords(t,e,i){return this.x=t*Math.sin(e),this.y=i,this.z=t*Math.cos(e),this}setFromMatrixPosition(t){let e=t.elements;return this.x=e[12],this.y=e[13],this.z=e[14],this}setFromMatrixScale(t){let e=this.setFromMatrixColumn(t,0).length(),i=this.setFromMatrixColumn(t,1).length(),s=this.setFromMatrixColumn(t,2).length();return this.x=e,this.y=i,this.z=s,this}setFromMatrixColumn(t,e){return this.fromArray(t.elements,e*4)}setFromMatrix3Column(t,e){return this.fromArray(t.elements,e*3)}setFromEuler(t){return this.x=t._x,this.y=t._y,this.z=t._z,this}setFromColor(t){return this.x=t.r,this.y=t.g,this.z=t.b,this}equals(t){return t.x===this.x&&t.y===this.y&&t.z===this.z}fromArray(t,e=0){return this.x=t[e],this.y=t[e+1],this.z=t[e+2],this}toArray(t=[],e=0){return t[e]=this.x,t[e+1]=this.y,t[e+2]=this.z,t}fromBufferAttribute(t,e){return this.x=t.getX(e),this.y=t.getY(e),this.z=t.getZ(e),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this}randomDirection(){let t=Math.random()*Math.PI*2,e=Math.random()*2-1,i=Math.sqrt(1-e*e);return this.x=i*Math.cos(t),this.y=e,this.z=i*Math.sin(t),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z}},cc=new U,mu=new Bn,re=class{static{this.prototype.isMatrix3=!0}constructor(t,e,i,s,r,a,o,l,c){this.elements=[1,0,0,0,1,0,0,0,1],t!==void 0&&this.set(t,e,i,s,r,a,o,l,c)}set(t,e,i,s,r,a,o,l,c){let h=this.elements;return h[0]=t,h[1]=s,h[2]=o,h[3]=e,h[4]=r,h[5]=l,h[6]=i,h[7]=a,h[8]=c,this}identity(){return this.set(1,0,0,0,1,0,0,0,1),this}copy(t){let e=this.elements,i=t.elements;return e[0]=i[0],e[1]=i[1],e[2]=i[2],e[3]=i[3],e[4]=i[4],e[5]=i[5],e[6]=i[6],e[7]=i[7],e[8]=i[8],this}extractBasis(t,e,i){return t.setFromMatrix3Column(this,0),e.setFromMatrix3Column(this,1),i.setFromMatrix3Column(this,2),this}setFromMatrix4(t){let e=t.elements;return this.set(e[0],e[4],e[8],e[1],e[5],e[9],e[2],e[6],e[10]),this}multiply(t){return this.multiplyMatrices(this,t)}premultiply(t){return this.multiplyMatrices(t,this)}multiplyMatrices(t,e){let i=t.elements,s=e.elements,r=this.elements,a=i[0],o=i[3],l=i[6],c=i[1],h=i[4],d=i[7],u=i[2],p=i[5],g=i[8],v=s[0],m=s[3],_=s[6],b=s[1],C=s[4],T=s[7],A=s[2],S=s[5],x=s[8];return r[0]=a*v+o*b+l*A,r[3]=a*m+o*C+l*S,r[6]=a*_+o*T+l*x,r[1]=c*v+h*b+d*A,r[4]=c*m+h*C+d*S,r[7]=c*_+h*T+d*x,r[2]=u*v+p*b+g*A,r[5]=u*m+p*C+g*S,r[8]=u*_+p*T+g*x,this}multiplyScalar(t){let e=this.elements;return e[0]*=t,e[3]*=t,e[6]*=t,e[1]*=t,e[4]*=t,e[7]*=t,e[2]*=t,e[5]*=t,e[8]*=t,this}determinant(){let t=this.elements,e=t[0],i=t[1],s=t[2],r=t[3],a=t[4],o=t[5],l=t[6],c=t[7],h=t[8];return e*a*h-e*o*c-i*r*h+i*o*l+s*r*c-s*a*l}invert(){let t=this.elements,e=t[0],i=t[1],s=t[2],r=t[3],a=t[4],o=t[5],l=t[6],c=t[7],h=t[8],d=h*a-o*c,u=o*l-h*r,p=c*r-a*l,g=e*d+i*u+s*p;if(g===0)return this.set(0,0,0,0,0,0,0,0,0);let v=1/g;return t[0]=d*v,t[1]=(s*c-h*i)*v,t[2]=(o*i-s*a)*v,t[3]=u*v,t[4]=(h*e-s*l)*v,t[5]=(s*r-o*e)*v,t[6]=p*v,t[7]=(i*l-c*e)*v,t[8]=(a*e-i*r)*v,this}transpose(){let t,e=this.elements;return t=e[1],e[1]=e[3],e[3]=t,t=e[2],e[2]=e[6],e[6]=t,t=e[5],e[5]=e[7],e[7]=t,this}getNormalMatrix(t){return this.setFromMatrix4(t).invert().transpose()}transposeIntoArray(t){let e=this.elements;return t[0]=e[0],t[1]=e[3],t[2]=e[6],t[3]=e[1],t[4]=e[4],t[5]=e[7],t[6]=e[2],t[7]=e[5],t[8]=e[8],this}setUvTransform(t,e,i,s,r,a,o){let l=Math.cos(r),c=Math.sin(r);return this.set(i*l,i*c,-i*(l*a+c*o)+a+t,-s*c,s*l,-s*(-c*a+l*o)+o+e,0,0,1),this}scale(t,e){return si("Matrix3: .scale() is deprecated. Use .makeScale() instead."),this.premultiply(hc.makeScale(t,e)),this}rotate(t){return si("Matrix3: .rotate() is deprecated. Use .makeRotation() instead."),this.premultiply(hc.makeRotation(-t)),this}translate(t,e){return si("Matrix3: .translate() is deprecated. Use .makeTranslation() instead."),this.premultiply(hc.makeTranslation(t,e)),this}makeTranslation(t,e){return t.isVector2?this.set(1,0,t.x,0,1,t.y,0,0,1):this.set(1,0,t,0,1,e,0,0,1),this}makeRotation(t){let e=Math.cos(t),i=Math.sin(t);return this.set(e,-i,0,i,e,0,0,0,1),this}makeScale(t,e){return this.set(t,0,0,0,e,0,0,0,1),this}equals(t){let e=this.elements,i=t.elements;for(let s=0;s<9;s++)if(e[s]!==i[s])return!1;return!0}fromArray(t,e=0){for(let i=0;i<9;i++)this.elements[i]=t[i+e];return this}toArray(t=[],e=0){let i=this.elements;return t[e]=i[0],t[e+1]=i[1],t[e+2]=i[2],t[e+3]=i[3],t[e+4]=i[4],t[e+5]=i[5],t[e+6]=i[6],t[e+7]=i[7],t[e+8]=i[8],t}clone(){return new this.constructor().fromArray(this.elements)}},hc=new re,gu=new re().set(.4123908,.3575843,.1804808,.212639,.7151687,.0721923,.0193308,.1191948,.9505322),_u=new re().set(3.2409699,-1.5373832,-.4986108,-.9692436,1.8759675,.0415551,.0556301,-.203977,1.0569715);function gp(){let n={enabled:!0,workingColorSpace:Rr,spaces:{},convert:function(s,r,a){return this.enabled===!1||r===a||!r||!a||(this.spaces[r].transfer===Le&&(s.r=Ai(s.r),s.g=Ai(s.g),s.b=Ai(s.b)),this.spaces[r].primaries!==this.spaces[a].primaries&&(s.applyMatrix3(this.spaces[r].toXYZ),s.applyMatrix3(this.spaces[a].fromXYZ)),this.spaces[a].transfer===Le&&(s.r=Fs(s.r),s.g=Fs(s.g),s.b=Fs(s.b))),s},workingToColorSpace:function(s,r){return this.convert(s,this.workingColorSpace,r)},colorSpaceToWorking:function(s,r){return this.convert(s,r,this.workingColorSpace)},getPrimaries:function(s){return this.spaces[s].primaries},getTransfer:function(s){return s===Li?Ir:this.spaces[s].transfer},getToneMappingMode:function(s){return this.spaces[s].outputColorSpaceConfig.toneMappingMode||"standard"},getLuminanceCoefficients:function(s,r=this.workingColorSpace){return s.fromArray(this.spaces[r].luminanceCoefficients)},define:function(s){Object.assign(this.spaces,s)},_getMatrix:function(s,r,a){return s.copy(this.spaces[a].fromXYZ).multiply(this.spaces[r].toXYZ)},_getDrawingBufferColorSpace:function(s){return this.spaces[s].outputColorSpaceConfig.drawingBufferColorSpace},_getUnpackColorSpace:function(s=this.workingColorSpace){return this.spaces[s].workingColorSpaceConfig.unpackColorSpace}},t=[.64,.33,.3,.6,.15,.06],e=[.2126,.7152,.0722],i=[.3127,.329];return n.define({[Rr]:{primaries:t,whitePoint:i,transfer:Ir,toXYZ:gu,fromXYZ:_u,luminanceCoefficients:e,workingColorSpaceConfig:{unpackColorSpace:qe},outputColorSpaceConfig:{drawingBufferColorSpace:qe}},[qe]:{primaries:t,whitePoint:i,transfer:Le,toXYZ:gu,fromXYZ:_u,luminanceCoefficients:e,outputColorSpaceConfig:{drawingBufferColorSpace:qe}}}),n}var ye=gp();function Ai(n){return n<.04045?n*.0773993808:Math.pow(n*.9478672986+.0521327014,2.4)}function Fs(n){return n<.0031308?n*12.92:1.055*Math.pow(n,.41666)-.055}var Ms,Mo=class{static getDataURL(t,e="image/png"){if(/^data:/i.test(t.src)||typeof HTMLCanvasElement>"u")return t.src;let i;if(t instanceof HTMLCanvasElement)i=t;else{Ms===void 0&&(Ms=ks("canvas")),Ms.width=t.width,Ms.height=t.height;let s=Ms.getContext("2d");t instanceof ImageData?s.putImageData(t,0,0):s.drawImage(t,0,0,t.width,t.height),i=Ms}return i.toDataURL(e)}static sRGBToLinear(t){if(typeof HTMLImageElement<"u"&&t instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&t instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&t instanceof ImageBitmap){let e=ks("canvas");e.width=t.width,e.height=t.height;let i=e.getContext("2d");i.drawImage(t,0,0,t.width,t.height);let s=i.getImageData(0,0,t.width,t.height),r=s.data;for(let a=0;a<r.length;a++)r[a]=Ai(r[a]/255)*255;return i.putImageData(s,0,0),e}else if(t.data){let e=t.data.slice(0);for(let i=0;i<e.length;i++)e instanceof Uint8Array||e instanceof Uint8ClampedArray?e[i]=Math.floor(Ai(e[i]/255)*255):e[i]=Ai(e[i]);return{data:e,width:t.width,height:t.height}}else return Jt("ImageUtils.sRGBToLinear(): Unsupported image type. No color space conversion applied."),t}},_p=0,Vs=class{constructor(t=null){this.isTextureSource=!0,Object.defineProperty(this,"id",{value:_p++}),this.uuid=rr(),this.data=t,this.dataReady=!0,this.version=0}getSize(t){let e=this.data;return typeof HTMLVideoElement<"u"&&e instanceof HTMLVideoElement?t.set(e.videoWidth,e.videoHeight,0):typeof VideoFrame<"u"&&e instanceof VideoFrame?t.set(e.displayWidth,e.displayHeight,0):e!==null?t.set(e.width||0,e.height||0,e.depth||0):t.set(0,0,0),t}set needsUpdate(t){t===!0&&this.version++}toJSON(t){let e=t===void 0||typeof t=="string";if(!e&&t.images[this.uuid]!==void 0)return t.images[this.uuid];let i={uuid:this.uuid,url:""},s=this.data;if(s!==null){let r;if(Array.isArray(s)){r=[];for(let a=0,o=s.length;a<o;a++)s[a].isDataTexture?r.push(uc(s[a].image)):r.push(uc(s[a]))}else r=uc(s);i.url=r}return e||(t.images[this.uuid]=i),i}};function uc(n){return typeof HTMLImageElement<"u"&&n instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&n instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&n instanceof ImageBitmap?Mo.getDataURL(n):n.data?{data:Array.from(n.data),width:n.width,height:n.height,type:n.data.constructor.name}:(Jt("Texture: Unable to serialize Texture."),{})}var xp=0,dc=new U,yn=class n extends oi{constructor(t=n.DEFAULT_IMAGE,e=n.DEFAULT_MAPPING,i=ii,s=ii,r=vn,a=us,o=Jn,l=bn,c=n.DEFAULT_ANISOTROPY,h=Li){super(),this.isTexture=!0,Object.defineProperty(this,"id",{value:xp++}),this.uuid=rr(),this.name="",this.source=new Vs(t),this.mipmaps=[],this.mapping=e,this.channel=0,this.wrapS=i,this.wrapT=s,this.magFilter=r,this.minFilter=a,this.anisotropy=c,this.format=o,this.internalFormat=null,this.type=l,this.offset=new ft(0,0),this.repeat=new ft(1,1),this.center=new ft(0,0),this.rotation=0,this.matrixAutoUpdate=!0,this.matrix=new re,this.generateMipmaps=!0,this.mipmapsAutoUpdate=!0,this.premultiplyAlpha=!1,this.flipY=!0,this.unpackAlignment=4,this.colorSpace=h,this.userData={},this.updateRanges=[],this.version=0,this.onUpdate=null,this.renderTarget=null,this.isRenderTargetTexture=!1,this.isArrayTexture=!!(t&&t.depth&&t.depth>1),this.pmremVersion=0,this.isPMREMTexture=!1,this.normalized=!1}get width(){return this.source.getSize(dc).x}get height(){return this.source.getSize(dc).y}get depth(){return this.source.getSize(dc).z}get image(){return this.source.data}set image(t){this.source.data=t}updateMatrix(){this.matrix.setUvTransform(this.offset.x,this.offset.y,this.repeat.x,this.repeat.y,this.rotation,this.center.x,this.center.y)}addUpdateRange(t,e){this.updateRanges.push({start:t,count:e})}clearUpdateRanges(){this.updateRanges.length=0}clone(){return new this.constructor().copy(this)}copy(t){return this.name=t.name,this.source=t.source,this.mipmaps=t.mipmaps.slice(0),this.mapping=t.mapping,this.channel=t.channel,this.wrapS=t.wrapS,this.wrapT=t.wrapT,this.magFilter=t.magFilter,this.minFilter=t.minFilter,this.anisotropy=t.anisotropy,this.format=t.format,this.internalFormat=t.internalFormat,this.type=t.type,this.normalized=t.normalized,this.offset.copy(t.offset),this.repeat.copy(t.repeat),this.center.copy(t.center),this.rotation=t.rotation,this.matrixAutoUpdate=t.matrixAutoUpdate,this.matrix.copy(t.matrix),this.generateMipmaps=t.generateMipmaps,this.mipmapsAutoUpdate=t.mipmapsAutoUpdate,this.premultiplyAlpha=t.premultiplyAlpha,this.flipY=t.flipY,this.unpackAlignment=t.unpackAlignment,this.colorSpace=t.colorSpace,this.renderTarget=t.renderTarget,this.isRenderTargetTexture=t.isRenderTargetTexture,this.isPMREMTexture=t.isPMREMTexture,this.isArrayTexture=t.isArrayTexture,this.userData=JSON.parse(JSON.stringify(t.userData)),this.needsUpdate=!0,this}setValues(t){for(let e in t){let i=t[e];if(i===void 0){Jt(`Texture.setValues(): parameter '${e}' has value of undefined.`);continue}let s=this[e];if(s===void 0){Jt(`Texture.setValues(): property '${e}' does not exist.`);continue}s&&i&&s.isVector2&&i.isVector2||s&&i&&s.isVector3&&i.isVector3||s&&i&&s.isMatrix3&&i.isMatrix3?s.copy(i):this[e]=i}}toJSON(t){let e=t===void 0||typeof t=="string";if(!e&&t.textures[this.uuid]!==void 0)return t.textures[this.uuid];let i={metadata:{version:4.7,type:"Texture",generator:"Texture.toJSON"},uuid:this.uuid,name:this.name,image:this.source.toJSON(t).uuid,mapping:this.mapping,channel:this.channel,repeat:[this.repeat.x,this.repeat.y],offset:[this.offset.x,this.offset.y],center:[this.center.x,this.center.y],rotation:this.rotation,wrap:[this.wrapS,this.wrapT],format:this.format,internalFormat:this.internalFormat,type:this.type,normalized:this.normalized,colorSpace:this.colorSpace,minFilter:this.minFilter,magFilter:this.magFilter,anisotropy:this.anisotropy,flipY:this.flipY,generateMipmaps:this.generateMipmaps,mipmapsAutoUpdate:this.mipmapsAutoUpdate,premultiplyAlpha:this.premultiplyAlpha,unpackAlignment:this.unpackAlignment};return Object.keys(this.userData).length>0&&(i.userData=this.userData),e||(t.textures[this.uuid]=i),i}dispose(){this.dispatchEvent({type:"dispose"})}transformUv(t){if(this.mapping!==sh)return t;if(t.applyMatrix3(this.matrix),t.x<0||t.x>1)switch(this.wrapS){case Bs:t.x=t.x-Math.floor(t.x);break;case ii:t.x=t.x<0?0:1;break;case xo:Math.abs(Math.floor(t.x)%2)===1?t.x=Math.ceil(t.x)-t.x:t.x=t.x-Math.floor(t.x);break}if(t.y<0||t.y>1)switch(this.wrapT){case Bs:t.y=t.y-Math.floor(t.y);break;case ii:t.y=t.y<0?0:1;break;case xo:Math.abs(Math.floor(t.y)%2)===1?t.y=Math.ceil(t.y)-t.y:t.y=t.y-Math.floor(t.y);break}return this.flipY&&(t.y=1-t.y),t}set needsUpdate(t){t===!0&&(this.version++,this.source.needsUpdate=!0)}set needsPMREMUpdate(t){t===!0&&this.pmremVersion++}};yn.DEFAULT_IMAGE=null;yn.DEFAULT_MAPPING=sh;yn.DEFAULT_ANISOTROPY=1;var De=class{static{this.prototype.isVector4=!0}constructor(t=0,e=0,i=0,s=1){this.x=t,this.y=e,this.z=i,this.w=s}get width(){return this.z}set width(t){this.z=t}get height(){return this.w}set height(t){this.w=t}set(t,e,i,s){return this.x=t,this.y=e,this.z=i,this.w=s,this}setScalar(t){return this.x=t,this.y=t,this.z=t,this.w=t,this}setX(t){return this.x=t,this}setY(t){return this.y=t,this}setZ(t){return this.z=t,this}setW(t){return this.w=t,this}setComponent(t,e){switch(t){case 0:this.x=e;break;case 1:this.y=e;break;case 2:this.z=e;break;case 3:this.w=e;break;default:throw new Error("THREE.Vector4: index is out of range: "+t)}return this}getComponent(t){switch(t){case 0:return this.x;case 1:return this.y;case 2:return this.z;case 3:return this.w;default:throw new Error("THREE.Vector4: index is out of range: "+t)}}clone(){return new this.constructor(this.x,this.y,this.z,this.w)}copy(t){return this.x=t.x,this.y=t.y,this.z=t.z,this.w=t.w!==void 0?t.w:1,this}add(t){return this.x+=t.x,this.y+=t.y,this.z+=t.z,this.w+=t.w,this}addScalar(t){return this.x+=t,this.y+=t,this.z+=t,this.w+=t,this}addVectors(t,e){return this.x=t.x+e.x,this.y=t.y+e.y,this.z=t.z+e.z,this.w=t.w+e.w,this}addScaledVector(t,e){return this.x+=t.x*e,this.y+=t.y*e,this.z+=t.z*e,this.w+=t.w*e,this}sub(t){return this.x-=t.x,this.y-=t.y,this.z-=t.z,this.w-=t.w,this}subScalar(t){return this.x-=t,this.y-=t,this.z-=t,this.w-=t,this}subVectors(t,e){return this.x=t.x-e.x,this.y=t.y-e.y,this.z=t.z-e.z,this.w=t.w-e.w,this}multiply(t){return this.x*=t.x,this.y*=t.y,this.z*=t.z,this.w*=t.w,this}multiplyScalar(t){return this.x*=t,this.y*=t,this.z*=t,this.w*=t,this}applyMatrix4(t){let e=this.x,i=this.y,s=this.z,r=this.w,a=t.elements;return this.x=a[0]*e+a[4]*i+a[8]*s+a[12]*r,this.y=a[1]*e+a[5]*i+a[9]*s+a[13]*r,this.z=a[2]*e+a[6]*i+a[10]*s+a[14]*r,this.w=a[3]*e+a[7]*i+a[11]*s+a[15]*r,this}divide(t){return this.x/=t.x,this.y/=t.y,this.z/=t.z,this.w/=t.w,this}divideScalar(t){return this.multiplyScalar(1/t)}setAxisAngleFromQuaternion(t){let e=fe(t.w,-1,1);this.w=2*Math.acos(e);let i=Math.sqrt(1-e*e);return i<1e-4?(this.x=1,this.y=0,this.z=0):(this.x=t.x/i,this.y=t.y/i,this.z=t.z/i),this}setAxisAngleFromRotationMatrix(t){let e,i,s,r,l=t.elements,c=l[0],h=l[4],d=l[8],u=l[1],p=l[5],g=l[9],v=l[2],m=l[6],_=l[10];if(Math.abs(h-u)<.01&&Math.abs(d-v)<.01&&Math.abs(g-m)<.01){if(Math.abs(h+u)<.1&&Math.abs(d+v)<.1&&Math.abs(g+m)<.1&&Math.abs(c+p+_-3)<.1)return this.set(1,0,0,0),this;e=Math.PI;let C=(c+1)/2,T=(p+1)/2,A=(_+1)/2,S=(h+u)/4,x=(d+v)/4,w=(g+m)/4;return C>T&&C>A?C<.01?(i=0,s=.707106781,r=.707106781):(i=Math.sqrt(C),s=S/i,r=x/i):T>A?T<.01?(i=.707106781,s=0,r=.707106781):(s=Math.sqrt(T),i=S/s,r=w/s):A<.01?(i=.707106781,s=.707106781,r=0):(r=Math.sqrt(A),i=x/r,s=w/r),this.set(i,s,r,e),this}let b=Math.sqrt((m-g)*(m-g)+(d-v)*(d-v)+(u-h)*(u-h));return Math.abs(b)<.001&&(b=1),this.x=(m-g)/b,this.y=(d-v)/b,this.z=(u-h)/b,this.w=Math.acos((c+p+_-1)/2),this}setFromMatrixPosition(t){let e=t.elements;return this.x=e[12],this.y=e[13],this.z=e[14],this.w=e[15],this}min(t){return this.x=Math.min(this.x,t.x),this.y=Math.min(this.y,t.y),this.z=Math.min(this.z,t.z),this.w=Math.min(this.w,t.w),this}max(t){return this.x=Math.max(this.x,t.x),this.y=Math.max(this.y,t.y),this.z=Math.max(this.z,t.z),this.w=Math.max(this.w,t.w),this}clamp(t,e){return this.x=fe(this.x,t.x,e.x),this.y=fe(this.y,t.y,e.y),this.z=fe(this.z,t.z,e.z),this.w=fe(this.w,t.w,e.w),this}clampScalar(t,e){return this.x=fe(this.x,t,e),this.y=fe(this.y,t,e),this.z=fe(this.z,t,e),this.w=fe(this.w,t,e),this}clampLength(t,e){let i=this.length();return this.divideScalar(i||1).multiplyScalar(fe(i,t,e))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this.w=Math.floor(this.w),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this.w=Math.ceil(this.w),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this.w=Math.round(this.w),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this.w=Math.trunc(this.w),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this.w=-this.w,this}dot(t){return this.x*t.x+this.y*t.y+this.z*t.z+this.w*t.w}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)+Math.abs(this.w)}normalize(){return this.divideScalar(this.length()||1)}setLength(t){return this.normalize().multiplyScalar(t)}lerp(t,e){return this.x+=(t.x-this.x)*e,this.y+=(t.y-this.y)*e,this.z+=(t.z-this.z)*e,this.w+=(t.w-this.w)*e,this}lerpVectors(t,e,i){return this.x=t.x+(e.x-t.x)*i,this.y=t.y+(e.y-t.y)*i,this.z=t.z+(e.z-t.z)*i,this.w=t.w+(e.w-t.w)*i,this}equals(t){return t.x===this.x&&t.y===this.y&&t.z===this.z&&t.w===this.w}fromArray(t,e=0){return this.x=t[e],this.y=t[e+1],this.z=t[e+2],this.w=t[e+3],this}toArray(t=[],e=0){return t[e]=this.x,t[e+1]=this.y,t[e+2]=this.z,t[e+3]=this.w,t}fromBufferAttribute(t,e){return this.x=t.getX(e),this.y=t.getY(e),this.z=t.getZ(e),this.w=t.getW(e),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this.w=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z,yield this.w}},So=class extends oi{constructor(t=1,e=1,i={}){super(),i=Object.assign({generateMipmaps:!1,internalFormat:null,minFilter:vn,depthBuffer:!0,stencilBuffer:!1,resolveColorBuffer:!0,resolveDepthBuffer:!0,resolveStencilBuffer:!0,storeMultisampledColorBuffer:!0,storeMultisampledDepthBuffer:!0,storeMultisampledStencilBuffer:!0,depthTexture:null,samples:0,count:1,depth:1,multiview:!1,useArrayDepthTexture:!1},i),this.isRenderTarget=!0,this.width=t,this.height=e,this.depth=i.depth,this.scissor=new De(0,0,t,e),this.scissorTest=!1,this.viewport=new De(0,0,t,e),this.textures=[];let s=i.count;for(let r=0;r<s;r++)this.textures[r]=new yn({width:t,height:e,depth:i.depth}),this.textures[r].isRenderTargetTexture=!0,this.textures[r].renderTarget=this;this._setTextureOptions(i),this.depthBuffer=i.depthBuffer,this.stencilBuffer=i.stencilBuffer,this.resolveColorBuffer=i.resolveColorBuffer,this.resolveDepthBuffer=i.resolveDepthBuffer,this.resolveStencilBuffer=i.resolveStencilBuffer,this.storeMultisampledColorBuffer=i.storeMultisampledColorBuffer,this.storeMultisampledDepthBuffer=i.storeMultisampledDepthBuffer,this.storeMultisampledStencilBuffer=i.storeMultisampledStencilBuffer,this._depthTexture=null,this.depthTexture=i.depthTexture,this.samples=i.samples,this.multiview=i.multiview,this.useArrayDepthTexture=i.useArrayDepthTexture}_setTextureOptions(t={}){let e={minFilter:vn,generateMipmaps:!1,flipY:!1,internalFormat:null};t.mapping!==void 0&&(e.mapping=t.mapping),t.wrapS!==void 0&&(e.wrapS=t.wrapS),t.wrapT!==void 0&&(e.wrapT=t.wrapT),t.wrapR!==void 0&&(e.wrapR=t.wrapR),t.magFilter!==void 0&&(e.magFilter=t.magFilter),t.minFilter!==void 0&&(e.minFilter=t.minFilter),t.format!==void 0&&(e.format=t.format),t.type!==void 0&&(e.type=t.type),t.anisotropy!==void 0&&(e.anisotropy=t.anisotropy),t.colorSpace!==void 0&&(e.colorSpace=t.colorSpace),t.flipY!==void 0&&(e.flipY=t.flipY),t.generateMipmaps!==void 0&&(e.generateMipmaps=t.generateMipmaps),t.mipmapsAutoUpdate!==void 0&&(e.mipmapsAutoUpdate=t.mipmapsAutoUpdate),t.internalFormat!==void 0&&(e.internalFormat=t.internalFormat);for(let i=0;i<this.textures.length;i++)this.textures[i].setValues(e)}get texture(){return this.textures[0]}set texture(t){this.textures[0]=t}set depthTexture(t){this._depthTexture!==null&&this._depthTexture.renderTarget===this&&(this._depthTexture.renderTarget=null),t!==null&&t.renderTarget===null&&(t.renderTarget=this),this._depthTexture=t}get depthTexture(){return this._depthTexture}setSize(t,e,i=1){if(this.width!==t||this.height!==e||this.depth!==i){this.width=t,this.height=e,this.depth=i;for(let r=0,a=this.textures.length;r<a;r++){let o=this.textures[r],l=o.images?o.images[0]:o.image;l.width=t,l.height=e,l.depth=i,o.isData3DTexture!==!0&&(o.isArrayTexture=l.depth>1)}let s=this._depthTexture;this.textures.length===0&&s!==null&&s.renderTarget===this&&(s.image.width=t,s.image.height=e,s.image.depth=i),this.dispose()}this.viewport.set(0,0,t,e),this.scissor.set(0,0,t,e)}clone(){return new this.constructor().copy(this)}copy(t){this.width=t.width,this.height=t.height,this.depth=t.depth,this.scissor.copy(t.scissor),this.scissorTest=t.scissorTest,this.viewport.copy(t.viewport),this.textures.length=0;for(let e=0,i=t.textures.length;e<i;e++){this.textures[e]=t.textures[e].clone(),this.textures[e].isRenderTargetTexture=!0,this.textures[e].renderTarget=this;let s=Object.assign({},t.textures[e].image);this.textures[e].source=new Vs(s)}if(this.depthBuffer=t.depthBuffer,this.stencilBuffer=t.stencilBuffer,this.resolveColorBuffer=t.resolveColorBuffer,this.resolveDepthBuffer=t.resolveDepthBuffer,this.resolveStencilBuffer=t.resolveStencilBuffer,this.storeMultisampledColorBuffer=t.storeMultisampledColorBuffer,this.storeMultisampledDepthBuffer=t.storeMultisampledDepthBuffer,this.storeMultisampledStencilBuffer=t.storeMultisampledStencilBuffer,t.depthTexture!==null)if(t.depthTexture.renderTarget===t){let e=t.depthTexture.clone();e.renderTarget=null,this.depthTexture=e}else this.depthTexture=t.depthTexture;else this.depthTexture=null;return this.samples=t.samples,this.multiview=t.multiview,this.useArrayDepthTexture=t.useArrayDepthTexture,this}dispose(){this.dispatchEvent({type:"dispose"})}},hn=class extends So{constructor(t=1,e=1,i={}){super(t,e,i),this.isWebGLRenderTarget=!0}},Pr=class extends yn{constructor(t=null,e=1,i=1,s=1){super(null),this.isDataArrayTexture=!0,this.image={data:t,width:e,height:i,depth:s},this.magFilter=Ge,this.minFilter=Ge,this.wrapR=ii,this.generateMipmaps=!1,this.flipY=!1,this.unpackAlignment=1,this.layerUpdates=new Set}copy(t){return super.copy(t),this.wrapR=t.wrapR,this}addLayerUpdate(t){this.layerUpdates.add(t)}clearLayerUpdates(){this.layerUpdates.clear()}};var bo=class extends yn{constructor(t=null,e=1,i=1,s=1){super(null),this.isData3DTexture=!0,this.image={data:t,width:e,height:i,depth:s},this.magFilter=Ge,this.minFilter=Ge,this.wrapR=ii,this.generateMipmaps=!1,this.flipY=!1,this.unpackAlignment=1}copy(t){return super.copy(t),this.wrapR=t.wrapR,this}};var ge=class n{static{this.prototype.isMatrix4=!0}constructor(t,e,i,s,r,a,o,l,c,h,d,u,p,g,v,m){this.elements=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],t!==void 0&&this.set(t,e,i,s,r,a,o,l,c,h,d,u,p,g,v,m)}set(t,e,i,s,r,a,o,l,c,h,d,u,p,g,v,m){let _=this.elements;return _[0]=t,_[4]=e,_[8]=i,_[12]=s,_[1]=r,_[5]=a,_[9]=o,_[13]=l,_[2]=c,_[6]=h,_[10]=d,_[14]=u,_[3]=p,_[7]=g,_[11]=v,_[15]=m,this}identity(){return this.set(1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1),this}clone(){return new n().fromArray(this.elements)}copy(t){let e=this.elements,i=t.elements;return e[0]=i[0],e[1]=i[1],e[2]=i[2],e[3]=i[3],e[4]=i[4],e[5]=i[5],e[6]=i[6],e[7]=i[7],e[8]=i[8],e[9]=i[9],e[10]=i[10],e[11]=i[11],e[12]=i[12],e[13]=i[13],e[14]=i[14],e[15]=i[15],this}copyPosition(t){let e=this.elements,i=t.elements;return e[12]=i[12],e[13]=i[13],e[14]=i[14],this}setFromMatrix3(t){let e=t.elements;return this.set(e[0],e[3],e[6],0,e[1],e[4],e[7],0,e[2],e[5],e[8],0,0,0,0,1),this}extractBasis(t,e,i){return this.determinantAffine()===0?(t.set(1,0,0),e.set(0,1,0),i.set(0,0,1),this):(t.setFromMatrixColumn(this,0),e.setFromMatrixColumn(this,1),i.setFromMatrixColumn(this,2),this)}makeBasis(t,e,i){return this.set(t.x,e.x,i.x,0,t.y,e.y,i.y,0,t.z,e.z,i.z,0,0,0,0,1),this}extractRotation(t){if(t.determinantAffine()===0)return this.identity();let e=this.elements,i=t.elements,s=1/Ss.setFromMatrixColumn(t,0).length(),r=1/Ss.setFromMatrixColumn(t,1).length(),a=1/Ss.setFromMatrixColumn(t,2).length();return e[0]=i[0]*s,e[1]=i[1]*s,e[2]=i[2]*s,e[3]=0,e[4]=i[4]*r,e[5]=i[5]*r,e[6]=i[6]*r,e[7]=0,e[8]=i[8]*a,e[9]=i[9]*a,e[10]=i[10]*a,e[11]=0,e[12]=0,e[13]=0,e[14]=0,e[15]=1,this}makeRotationFromEuler(t){let e=this.elements,i=t.x,s=t.y,r=t.z,a=Math.cos(i),o=Math.sin(i),l=Math.cos(s),c=Math.sin(s),h=Math.cos(r),d=Math.sin(r);if(t.order==="XYZ"){let u=a*h,p=a*d,g=o*h,v=o*d;e[0]=l*h,e[4]=-l*d,e[8]=c,e[1]=p+g*c,e[5]=u-v*c,e[9]=-o*l,e[2]=v-u*c,e[6]=g+p*c,e[10]=a*l}else if(t.order==="YXZ"){let u=l*h,p=l*d,g=c*h,v=c*d;e[0]=u+v*o,e[4]=g*o-p,e[8]=a*c,e[1]=a*d,e[5]=a*h,e[9]=-o,e[2]=p*o-g,e[6]=v+u*o,e[10]=a*l}else if(t.order==="ZXY"){let u=l*h,p=l*d,g=c*h,v=c*d;e[0]=u-v*o,e[4]=-a*d,e[8]=g+p*o,e[1]=p+g*o,e[5]=a*h,e[9]=v-u*o,e[2]=-a*c,e[6]=o,e[10]=a*l}else if(t.order==="ZYX"){let u=a*h,p=a*d,g=o*h,v=o*d;e[0]=l*h,e[4]=g*c-p,e[8]=u*c+v,e[1]=l*d,e[5]=v*c+u,e[9]=p*c-g,e[2]=-c,e[6]=o*l,e[10]=a*l}else if(t.order==="YZX"){let u=a*l,p=a*c,g=o*l,v=o*c;e[0]=l*h,e[4]=v-u*d,e[8]=g*d+p,e[1]=d,e[5]=a*h,e[9]=-o*h,e[2]=-c*h,e[6]=p*d+g,e[10]=u-v*d}else if(t.order==="XZY"){let u=a*l,p=a*c,g=o*l,v=o*c;e[0]=l*h,e[4]=-d,e[8]=c*h,e[1]=u*d+v,e[5]=a*h,e[9]=p*d-g,e[2]=g*d-p,e[6]=o*h,e[10]=v*d+u}return e[3]=0,e[7]=0,e[11]=0,e[12]=0,e[13]=0,e[14]=0,e[15]=1,this}makeRotationFromQuaternion(t){return this.compose(vp,t,yp)}lookAt(t,e,i){let s=this.elements;return An.subVectors(t,e),An.lengthSq()===0&&(An.z=1),An.normalize(),Fi.crossVectors(i,An),Fi.lengthSq()===0&&(Math.abs(i.z)===1?An.x+=1e-4:An.z+=1e-4,An.normalize(),Fi.crossVectors(i,An)),Fi.normalize(),Da.crossVectors(An,Fi),s[0]=Fi.x,s[4]=Da.x,s[8]=An.x,s[1]=Fi.y,s[5]=Da.y,s[9]=An.y,s[2]=Fi.z,s[6]=Da.z,s[10]=An.z,this}multiply(t){return this.multiplyMatrices(this,t)}premultiply(t){return this.multiplyMatrices(t,this)}multiplyMatrices(t,e){let i=t.elements,s=e.elements,r=this.elements,a=i[0],o=i[4],l=i[8],c=i[12],h=i[1],d=i[5],u=i[9],p=i[13],g=i[2],v=i[6],m=i[10],_=i[14],b=i[3],C=i[7],T=i[11],A=i[15],S=s[0],x=s[4],w=s[8],N=s[12],P=s[1],B=s[5],V=s[9],F=s[13],W=s[2],q=s[6],nt=s[10],X=s[14],lt=s[3],Q=s[7],rt=s[11],bt=s[15];return r[0]=a*S+o*P+l*W+c*lt,r[4]=a*x+o*B+l*q+c*Q,r[8]=a*w+o*V+l*nt+c*rt,r[12]=a*N+o*F+l*X+c*bt,r[1]=h*S+d*P+u*W+p*lt,r[5]=h*x+d*B+u*q+p*Q,r[9]=h*w+d*V+u*nt+p*rt,r[13]=h*N+d*F+u*X+p*bt,r[2]=g*S+v*P+m*W+_*lt,r[6]=g*x+v*B+m*q+_*Q,r[10]=g*w+v*V+m*nt+_*rt,r[14]=g*N+v*F+m*X+_*bt,r[3]=b*S+C*P+T*W+A*lt,r[7]=b*x+C*B+T*q+A*Q,r[11]=b*w+C*V+T*nt+A*rt,r[15]=b*N+C*F+T*X+A*bt,this}multiplyScalar(t){let e=this.elements;return e[0]*=t,e[4]*=t,e[8]*=t,e[12]*=t,e[1]*=t,e[5]*=t,e[9]*=t,e[13]*=t,e[2]*=t,e[6]*=t,e[10]*=t,e[14]*=t,e[3]*=t,e[7]*=t,e[11]*=t,e[15]*=t,this}determinant(){let t=this.elements,e=t[0],i=t[4],s=t[8],r=t[12],a=t[1],o=t[5],l=t[9],c=t[13],h=t[2],d=t[6],u=t[10],p=t[14],g=t[3],v=t[7],m=t[11],_=t[15],b=l*p-c*u,C=o*p-c*d,T=o*u-l*d,A=a*p-c*h,S=a*u-l*h,x=a*d-o*h;return e*(v*b-m*C+_*T)-i*(g*b-m*A+_*S)+s*(g*C-v*A+_*x)-r*(g*T-v*S+m*x)}determinantAffine(){let t=this.elements,e=t[0],i=t[4],s=t[8],r=t[1],a=t[5],o=t[9],l=t[2],c=t[6],h=t[10];return e*(a*h-o*c)-i*(r*h-o*l)+s*(r*c-a*l)}transpose(){let t=this.elements,e;return e=t[1],t[1]=t[4],t[4]=e,e=t[2],t[2]=t[8],t[8]=e,e=t[6],t[6]=t[9],t[9]=e,e=t[3],t[3]=t[12],t[12]=e,e=t[7],t[7]=t[13],t[13]=e,e=t[11],t[11]=t[14],t[14]=e,this}setPosition(t,e,i){let s=this.elements;return t.isVector3?(s[12]=t.x,s[13]=t.y,s[14]=t.z):(s[12]=t,s[13]=e,s[14]=i),this}invert(){let t=this.elements,e=t[0],i=t[1],s=t[2],r=t[3],a=t[4],o=t[5],l=t[6],c=t[7],h=t[8],d=t[9],u=t[10],p=t[11],g=t[12],v=t[13],m=t[14],_=t[15],b=e*o-i*a,C=e*l-s*a,T=e*c-r*a,A=i*l-s*o,S=i*c-r*o,x=s*c-r*l,w=h*v-d*g,N=h*m-u*g,P=h*_-p*g,B=d*m-u*v,V=d*_-p*v,F=u*_-p*m,W=b*F-C*V+T*B+A*P-S*N+x*w;if(W===0)return this.set(0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0);let q=1/W;return t[0]=(o*F-l*V+c*B)*q,t[1]=(s*V-i*F-r*B)*q,t[2]=(v*x-m*S+_*A)*q,t[3]=(u*S-d*x-p*A)*q,t[4]=(l*P-a*F-c*N)*q,t[5]=(e*F-s*P+r*N)*q,t[6]=(m*T-g*x-_*C)*q,t[7]=(h*x-u*T+p*C)*q,t[8]=(a*V-o*P+c*w)*q,t[9]=(i*P-e*V-r*w)*q,t[10]=(g*S-v*T+_*b)*q,t[11]=(d*T-h*S-p*b)*q,t[12]=(o*N-a*B-l*w)*q,t[13]=(e*B-i*N+s*w)*q,t[14]=(v*C-g*A-m*b)*q,t[15]=(h*A-d*C+u*b)*q,this}scale(t){let e=this.elements,i=t.x,s=t.y,r=t.z;return e[0]*=i,e[4]*=s,e[8]*=r,e[1]*=i,e[5]*=s,e[9]*=r,e[2]*=i,e[6]*=s,e[10]*=r,e[3]*=i,e[7]*=s,e[11]*=r,this}getMaxScaleOnAxis(){let t=this.elements,e=t[0]*t[0]+t[1]*t[1]+t[2]*t[2],i=t[4]*t[4]+t[5]*t[5]+t[6]*t[6],s=t[8]*t[8]+t[9]*t[9]+t[10]*t[10];return Math.sqrt(Math.max(e,i,s))}makeTranslation(t,e,i){return t.isVector3?this.set(1,0,0,t.x,0,1,0,t.y,0,0,1,t.z,0,0,0,1):this.set(1,0,0,t,0,1,0,e,0,0,1,i,0,0,0,1),this}makeRotationX(t){let e=Math.cos(t),i=Math.sin(t);return this.set(1,0,0,0,0,e,-i,0,0,i,e,0,0,0,0,1),this}makeRotationY(t){let e=Math.cos(t),i=Math.sin(t);return this.set(e,0,i,0,0,1,0,0,-i,0,e,0,0,0,0,1),this}makeRotationZ(t){let e=Math.cos(t),i=Math.sin(t);return this.set(e,-i,0,0,i,e,0,0,0,0,1,0,0,0,0,1),this}makeRotationAxis(t,e){let i=Math.cos(e),s=Math.sin(e),r=1-i,a=t.x,o=t.y,l=t.z,c=r*a,h=r*o;return this.set(c*a+i,c*o-s*l,c*l+s*o,0,c*o+s*l,h*o+i,h*l-s*a,0,c*l-s*o,h*l+s*a,r*l*l+i,0,0,0,0,1),this}makeScale(t,e,i){return this.set(t,0,0,0,0,e,0,0,0,0,i,0,0,0,0,1),this}makeShear(t,e,i,s,r,a){return this.set(1,i,r,0,t,1,a,0,e,s,1,0,0,0,0,1),this}compose(t,e,i){let s=this.elements,r=e._x,a=e._y,o=e._z,l=e._w,c=r+r,h=a+a,d=o+o,u=r*c,p=r*h,g=r*d,v=a*h,m=a*d,_=o*d,b=l*c,C=l*h,T=l*d,A=i.x,S=i.y,x=i.z;return s[0]=(1-(v+_))*A,s[1]=(p+T)*A,s[2]=(g-C)*A,s[3]=0,s[4]=(p-T)*S,s[5]=(1-(u+_))*S,s[6]=(m+b)*S,s[7]=0,s[8]=(g+C)*x,s[9]=(m-b)*x,s[10]=(1-(u+v))*x,s[11]=0,s[12]=t.x,s[13]=t.y,s[14]=t.z,s[15]=1,this}decompose(t,e,i){let s=this.elements;t.x=s[12],t.y=s[13],t.z=s[14];let r=this.determinantAffine();if(r===0)return i.set(1,1,1),e.identity(),this;let a=Ss.set(s[0],s[1],s[2]).length(),o=Ss.set(s[4],s[5],s[6]).length(),l=Ss.set(s[8],s[9],s[10]).length();r<0&&(a=-a),Hn.copy(this);let c=1/a,h=1/o,d=1/l;return Hn.elements[0]*=c,Hn.elements[1]*=c,Hn.elements[2]*=c,Hn.elements[4]*=h,Hn.elements[5]*=h,Hn.elements[6]*=h,Hn.elements[8]*=d,Hn.elements[9]*=d,Hn.elements[10]*=d,e.setFromRotationMatrix(Hn),i.x=a,i.y=o,i.z=l,this}makePerspective(t,e,i,s,r,a,o=On,l=!1){let c=this.elements,h=2*r/(e-t),d=2*r/(i-s),u=(e+t)/(e-t),p=(i+s)/(i-s),g,v;if(l)g=r/(a-r),v=a*r/(a-r);else if(o===On)g=-(a+r)/(a-r),v=-2*a*r/(a-r);else if(o===zs)g=-a/(a-r),v=-a*r/(a-r);else throw new Error("THREE.Matrix4.makePerspective(): Invalid coordinate system: "+o);return c[0]=h,c[4]=0,c[8]=u,c[12]=0,c[1]=0,c[5]=d,c[9]=p,c[13]=0,c[2]=0,c[6]=0,c[10]=g,c[14]=v,c[3]=0,c[7]=0,c[11]=-1,c[15]=0,this}makeOrthographic(t,e,i,s,r,a,o=On,l=!1){let c=this.elements,h=2/(e-t),d=2/(i-s),u=-(e+t)/(e-t),p=-(i+s)/(i-s),g,v;if(l)g=1/(a-r),v=a/(a-r);else if(o===On)g=-2/(a-r),v=-(a+r)/(a-r);else if(o===zs)g=-1/(a-r),v=-r/(a-r);else throw new Error("THREE.Matrix4.makeOrthographic(): Invalid coordinate system: "+o);return c[0]=h,c[4]=0,c[8]=0,c[12]=u,c[1]=0,c[5]=d,c[9]=0,c[13]=p,c[2]=0,c[6]=0,c[10]=g,c[14]=v,c[3]=0,c[7]=0,c[11]=0,c[15]=1,this}equals(t){let e=this.elements,i=t.elements;for(let s=0;s<16;s++)if(e[s]!==i[s])return!1;return!0}fromArray(t,e=0){for(let i=0;i<16;i++)this.elements[i]=t[i+e];return this}toArray(t=[],e=0){let i=this.elements;return t[e]=i[0],t[e+1]=i[1],t[e+2]=i[2],t[e+3]=i[3],t[e+4]=i[4],t[e+5]=i[5],t[e+6]=i[6],t[e+7]=i[7],t[e+8]=i[8],t[e+9]=i[9],t[e+10]=i[10],t[e+11]=i[11],t[e+12]=i[12],t[e+13]=i[13],t[e+14]=i[14],t[e+15]=i[15],t}},Ss=new U,Hn=new ge,vp=new U(0,0,0),yp=new U(1,1,1),Fi=new U,Da=new U,An=new U,xu=new ge,vu=new Bn,Ei=class n{constructor(t=0,e=0,i=0,s=n.DEFAULT_ORDER){this.isEuler=!0,this._x=t,this._y=e,this._z=i,this._order=s}get x(){return this._x}set x(t){this._x=t,this._onChangeCallback()}get y(){return this._y}set y(t){this._y=t,this._onChangeCallback()}get z(){return this._z}set z(t){this._z=t,this._onChangeCallback()}get order(){return this._order}set order(t){this._order=t,this._onChangeCallback()}set(t,e,i,s=this._order){return this._x=t,this._y=e,this._z=i,this._order=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._order)}copy(t){return this._x=t._x,this._y=t._y,this._z=t._z,this._order=t._order,this._onChangeCallback(),this}setFromRotationMatrix(t,e=this._order,i=!0){let s=t.elements,r=s[0],a=s[4],o=s[8],l=s[1],c=s[5],h=s[9],d=s[2],u=s[6],p=s[10];switch(e){case"XYZ":this._y=Math.asin(fe(o,-1,1)),Math.abs(o)<.9999999?(this._x=Math.atan2(-h,p),this._z=Math.atan2(-a,r)):(this._x=Math.atan2(u,c),this._z=0);break;case"YXZ":this._x=Math.asin(-fe(h,-1,1)),Math.abs(h)<.9999999?(this._y=Math.atan2(o,p),this._z=Math.atan2(l,c)):(this._y=Math.atan2(-d,r),this._z=0);break;case"ZXY":this._x=Math.asin(fe(u,-1,1)),Math.abs(u)<.9999999?(this._y=Math.atan2(-d,p),this._z=Math.atan2(-a,c)):(this._y=0,this._z=Math.atan2(l,r));break;case"ZYX":this._y=Math.asin(-fe(d,-1,1)),Math.abs(d)<.9999999?(this._x=Math.atan2(u,p),this._z=Math.atan2(l,r)):(this._x=0,this._z=Math.atan2(-a,c));break;case"YZX":this._z=Math.asin(fe(l,-1,1)),Math.abs(l)<.9999999?(this._x=Math.atan2(-h,c),this._y=Math.atan2(-d,r)):(this._x=0,this._y=Math.atan2(o,p));break;case"XZY":this._z=Math.asin(-fe(a,-1,1)),Math.abs(a)<.9999999?(this._x=Math.atan2(u,c),this._y=Math.atan2(o,r)):(this._x=Math.atan2(-h,p),this._y=0);break;default:Jt("Euler: .setFromRotationMatrix() encountered an unknown order: "+e)}return this._order=e,i===!0&&this._onChangeCallback(),this}setFromQuaternion(t,e,i){return xu.makeRotationFromQuaternion(t),this.setFromRotationMatrix(xu,e,i)}setFromVector3(t,e=this._order){return this.set(t.x,t.y,t.z,e)}reorder(t){return vu.setFromEuler(this),this.setFromQuaternion(vu,t)}equals(t){return t._x===this._x&&t._y===this._y&&t._z===this._z&&t._order===this._order}fromArray(t){return this._x=t[0],this._y=t[1],this._z=t[2],t[3]!==void 0&&(this._order=t[3]),this._onChangeCallback(),this}toArray(t=[],e=0){return t[e]=this._x,t[e+1]=this._y,t[e+2]=this._z,t[e+3]=this._order,t}_onChange(t){return this._onChangeCallback=t,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._order}};Ei.DEFAULT_ORDER="XYZ";var Lr=class{constructor(){this.mask=1}set(t){this.mask=(1<<t|0)>>>0}enable(t){this.mask|=1<<t|0}enableAll(){this.mask=-1}toggle(t){this.mask^=1<<t|0}disable(t){this.mask&=~(1<<t|0)}disableAll(){this.mask=0}test(t){return(this.mask&t.mask)!==0}isEnabled(t){return(this.mask&(1<<t|0))!==0}},Mp=0,yu=new U,bs=new Bn,Mi=new ge,Na=new U,vr=new U,Sp=new U,bp=new Bn,Mu=new U(1,0,0),Su=new U(0,1,0),bu=new U(0,0,1),Tu={type:"added"},Tp={type:"removed"},Ts={type:"childadded",child:null},fc={type:"childremoved",child:null},pc=!0,mc=!0,Cn=class n extends oi{constructor(){super(),this.isObject3D=!0,Object.defineProperty(this,"id",{value:Mp++}),this.uuid=rr(),this.name="",this.type="Object3D",this.parent=null,this.children=[],this.up=n.DEFAULT_UP.clone();let t=new U,e=new Ei,i=new Bn,s=new U(1,1,1);function r(){i.setFromEuler(e,!1)}function a(){e.setFromQuaternion(i,void 0,!1)}e._onChange(r),i._onChange(a),Object.defineProperties(this,{position:{configurable:!0,enumerable:!0,value:t},rotation:{configurable:!0,enumerable:!0,value:e},quaternion:{configurable:!0,enumerable:!0,value:i},scale:{configurable:!0,enumerable:!0,value:s},modelViewMatrix:{value:new ge},normalMatrix:{value:new re}}),this.matrix=new ge,this.matrixWorld=new ge,this.matrixAutoUpdate=pc,this.matrixWorldAutoUpdate=mc,this.matrixWorldNeedsUpdate=!1,this.layers=new Lr,this.visible=!0,this.castShadow=!1,this.receiveShadow=!1,this.frustumCulled=!0,this.renderOrder=0,this.animations=[],this.customDepthMaterial=void 0,this.customDistanceMaterial=void 0,this.static=!1,this.userData={},this.pivot=null}onBeforeShadow(){}onAfterShadow(){}onBeforeRender(){}onAfterRender(){}applyMatrix4(t){this.matrixAutoUpdate&&this.updateMatrix(),this.matrix.premultiply(t),this.matrix.decompose(this.position,this.quaternion,this.scale),this.pivot!==null&&this.position.copy(this.pivot).applyMatrix4(this.matrix).sub(this.pivot)}applyQuaternion(t){return this.quaternion.premultiply(t),this}setRotationFromAxisAngle(t,e){this.quaternion.setFromAxisAngle(t,e)}setRotationFromEuler(t){this.quaternion.setFromEuler(t,!0)}setRotationFromMatrix(t){this.quaternion.setFromRotationMatrix(t)}setRotationFromQuaternion(t){this.quaternion.copy(t)}rotateOnAxis(t,e){return bs.setFromAxisAngle(t,e),this.quaternion.multiply(bs),this}rotateOnWorldAxis(t,e){return bs.setFromAxisAngle(t,e),this.quaternion.premultiply(bs),this}rotateX(t){return this.rotateOnAxis(Mu,t)}rotateY(t){return this.rotateOnAxis(Su,t)}rotateZ(t){return this.rotateOnAxis(bu,t)}translateOnAxis(t,e){return yu.copy(t).applyQuaternion(this.quaternion),this.position.add(yu.multiplyScalar(e)),this}translateX(t){return this.translateOnAxis(Mu,t)}translateY(t){return this.translateOnAxis(Su,t)}translateZ(t){return this.translateOnAxis(bu,t)}localToWorld(t){return this.updateWorldMatrix(!0,!1),t.applyMatrix4(this.matrixWorld)}worldToLocal(t){return this.updateWorldMatrix(!0,!1),t.applyMatrix4(Mi.copy(this.matrixWorld).invert())}lookAt(t,e,i){t.isVector3?Na.copy(t):Na.set(t,e,i);let s=this.parent;this.updateWorldMatrix(!0,!1),vr.setFromMatrixPosition(this.matrixWorld),this.isCamera||this.isLight?Mi.lookAt(vr,Na,this.up):Mi.lookAt(Na,vr,this.up),this.quaternion.setFromRotationMatrix(Mi),s&&(Mi.extractRotation(s.matrixWorld),bs.setFromRotationMatrix(Mi),this.quaternion.premultiply(bs.invert()))}add(t){if(arguments.length>1){for(let e=0;e<arguments.length;e++)this.add(arguments[e]);return this}return t===this?(Kt("Object3D.add: object can't be added as a child of itself.",t),this):(t&&t.isObject3D?(t.removeFromParent(),t.parent=this,this.children.push(t),t.dispatchEvent(Tu),Ts.child=t,this.dispatchEvent(Ts),Ts.child=null):Kt("Object3D.add: object not an instance of THREE.Object3D.",t),this)}remove(t){if(arguments.length>1){for(let i=0;i<arguments.length;i++)this.remove(arguments[i]);return this}let e=this.children.indexOf(t);return e!==-1&&(t.parent=null,this.children.splice(e,1),t.dispatchEvent(Tp),fc.child=t,this.dispatchEvent(fc),fc.child=null),this}removeFromParent(){let t=this.parent;return t!==null&&t.remove(this),this}clear(){return this.remove(...this.children)}attach(t){return this.updateWorldMatrix(!0,!1),Mi.copy(this.matrixWorld).invert(),t.parent!==null&&(t.parent.updateWorldMatrix(!0,!1),Mi.multiply(t.parent.matrixWorld)),t.applyMatrix4(Mi),t.removeFromParent(),t.parent=this,this.children.push(t),t.updateWorldMatrix(!1,!0),t.dispatchEvent(Tu),Ts.child=t,this.dispatchEvent(Ts),Ts.child=null,this}getObjectById(t){return this.getObjectByProperty("id",t)}getObjectByName(t){return this.getObjectByProperty("name",t)}getObjectByProperty(t,e){if(this[t]===e)return this;for(let i=0,s=this.children.length;i<s;i++){let a=this.children[i].getObjectByProperty(t,e);if(a!==void 0)return a}}getObjectsByProperty(t,e,i=[]){this[t]===e&&i.push(this);let s=this.children;for(let r=0,a=s.length;r<a;r++)s[r].getObjectsByProperty(t,e,i);return i}getWorldPosition(t){return this.updateWorldMatrix(!0,!1),t.setFromMatrixPosition(this.matrixWorld)}getWorldQuaternion(t){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose(vr,t,Sp),t}getWorldScale(t){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose(vr,bp,t),t}getWorldDirection(t){this.updateWorldMatrix(!0,!1);let e=this.matrixWorld.elements;return t.set(e[8],e[9],e[10]).normalize()}raycast(){}intersectsFrustum(){return!0}traverse(t){t(this);let e=this.children;for(let i=0,s=e.length;i<s;i++)e[i].traverse(t)}traverseVisible(t){if(this.visible===!1)return;t(this);let e=this.children;for(let i=0,s=e.length;i<s;i++)e[i].traverseVisible(t)}traverseAncestors(t){let e=this.parent;e!==null&&(t(e),e.traverseAncestors(t))}updateMatrix(){this.matrix.compose(this.position,this.quaternion,this.scale);let t=this.pivot;if(t!==null){let e=t.x,i=t.y,s=t.z,r=this.matrix.elements;r[12]+=e-r[0]*e-r[4]*i-r[8]*s,r[13]+=i-r[1]*e-r[5]*i-r[9]*s,r[14]+=s-r[2]*e-r[6]*i-r[10]*s}this.matrixWorldNeedsUpdate=!0}updateMatrixWorld(t){this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||t)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,t=!0);let e=this.children;for(let i=0,s=e.length;i<s;i++)e[i].updateMatrixWorld(t)}updateWorldMatrix(t,e,i=!1){let s=this.parent;if(t===!0&&s!==null&&s.updateWorldMatrix(!0,!1)===!0&&(i=!0),this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||i)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,i=!0),e===!0){let r=this.children;for(let a=0,o=r.length;a<o;a++)r[a].updateWorldMatrix(!1,!0,i)}return i}toJSON(t){let e=t===void 0||typeof t=="string",i={};e&&(t={geometries:{},materials:{},textures:{},images:{},shapes:{},skeletons:{},animations:{},nodes:{}},i.metadata={version:4.7,type:"Object",generator:"Object3D.toJSON"});let s={};s.uuid=this.uuid,s.type=this.type,s.name=this.name,s.castShadow=this.castShadow,s.receiveShadow=this.receiveShadow,s.visible=this.visible,s.frustumCulled=this.frustumCulled,s.renderOrder=this.renderOrder,s.static=this.static,s.matrixAutoUpdate=this.matrixAutoUpdate,s.matrixWorldAutoUpdate=this.matrixWorldAutoUpdate,Object.keys(this.userData).length>0&&(s.userData=this.userData),s.layers=this.layers.mask,s.matrix=this.matrix.toArray(),s.up=this.up.toArray(),this.pivot!==null&&(s.pivot=this.pivot.toArray()),this.morphTargetDictionary!==void 0&&(s.morphTargetDictionary=Object.assign({},this.morphTargetDictionary)),this.morphTargetInfluences!==void 0&&(s.morphTargetInfluences=this.morphTargetInfluences.slice()),this.isMesh&&(s.count=this.count),this.isInstancedMesh&&(s.type="InstancedMesh",s.instanceMatrix=this.instanceMatrix.toJSON(),this.instanceColor!==null&&(s.instanceColor=this.instanceColor.toJSON()),this.morphTexture!==null&&(s.morphTexture=this.morphTexture.toJSON(t))),this.isBatchedMesh&&(s.type="BatchedMesh",s.perObjectFrustumCulled=this.perObjectFrustumCulled,s.sortObjects=this.sortObjects,s.drawRanges=this._drawRanges,s.reservedRanges=this._reservedRanges,s.geometryInfo=this._geometryInfo.map(o=>({...o,boundingBox:o.boundingBox?o.boundingBox.toJSON():void 0,boundingSphere:o.boundingSphere?o.boundingSphere.toJSON():void 0})),s.instanceInfo=this._instanceInfo.map(o=>({...o})),s.availableInstanceIds=this._availableInstanceIds.slice(),s.availableGeometryIds=this._availableGeometryIds.slice(),s.nextIndexStart=this._nextIndexStart,s.nextVertexStart=this._nextVertexStart,s.geometryCount=this._geometryCount,s.maxInstanceCount=this._maxInstanceCount,s.maxVertexCount=this._maxVertexCount,s.maxIndexCount=this._maxIndexCount,s.geometryInitialized=this._geometryInitialized,s.matricesTexture=this._matricesTexture.toJSON(t),s.indirectTexture=this._indirectTexture.toJSON(t),this._colorsTexture!==null&&(s.colorsTexture=this._colorsTexture.toJSON(t)),this.boundingSphere!==null&&(s.boundingSphere=this.boundingSphere.toJSON()),this.boundingBox!==null&&(s.boundingBox=this.boundingBox.toJSON()));function r(o,l){return o[l.uuid]===void 0&&(o[l.uuid]=l.toJSON(t)),l.uuid}if(this.isScene)this.background&&(this.background.isColor?s.background=this.background.toJSON():this.background.isTexture&&(s.background=this.background.toJSON(t).uuid)),this.environment&&this.environment.isTexture&&this.environment.isRenderTargetTexture!==!0&&(s.environment=this.environment.toJSON(t).uuid);else if(this.isMesh||this.isLine||this.isPoints){s.geometry=r(t.geometries,this.geometry);let o=this.geometry.parameters;if(o!==void 0&&o.shapes!==void 0){let l=o.shapes;if(Array.isArray(l))for(let c=0,h=l.length;c<h;c++){let d=l[c];r(t.shapes,d)}else r(t.shapes,l)}}if(this.isSkinnedMesh&&(s.bindMode=this.bindMode,s.bindMatrix=this.bindMatrix.toArray(),this.skeleton!==void 0&&(r(t.skeletons,this.skeleton),s.skeleton=this.skeleton.uuid)),this.material!==void 0)if(Array.isArray(this.material)){let o=[];for(let l=0,c=this.material.length;l<c;l++)o.push(r(t.materials,this.material[l]));s.material=o}else s.material=r(t.materials,this.material);if(this.children.length>0){s.children=[];for(let o=0;o<this.children.length;o++)s.children.push(this.children[o].toJSON(t).object)}if(this.animations.length>0){s.animations=[];for(let o=0;o<this.animations.length;o++){let l=this.animations[o];s.animations.push(r(t.animations,l))}}if(e){let o=a(t.geometries),l=a(t.materials),c=a(t.textures),h=a(t.images),d=a(t.shapes),u=a(t.skeletons),p=a(t.animations),g=a(t.nodes);o.length>0&&(i.geometries=o),l.length>0&&(i.materials=l),c.length>0&&(i.textures=c),h.length>0&&(i.images=h),d.length>0&&(i.shapes=d),u.length>0&&(i.skeletons=u),p.length>0&&(i.animations=p),g.length>0&&(i.nodes=g)}return i.object=s,i;function a(o){let l=[];for(let c in o){let h=o[c];delete h.metadata,l.push(h)}return l}}clone(t){return new this.constructor().copy(this,t)}copy(t,e=!0){if(this.name=t.name,this.up.copy(t.up),this.position.copy(t.position),this.rotation.order=t.rotation.order,this.quaternion.copy(t.quaternion),this.scale.copy(t.scale),this.pivot=t.pivot!==null?t.pivot.clone():null,this.matrix.copy(t.matrix),this.matrixWorld.copy(t.matrixWorld),this.matrixAutoUpdate=t.matrixAutoUpdate,this.matrixWorldAutoUpdate=t.matrixWorldAutoUpdate,this.matrixWorldNeedsUpdate=t.matrixWorldNeedsUpdate,this.layers.mask=t.layers.mask,this.visible=t.visible,this.castShadow=t.castShadow,this.receiveShadow=t.receiveShadow,this.frustumCulled=t.frustumCulled,this.renderOrder=t.renderOrder,this.static=t.static,this.animations=t.animations.slice(),this.userData=JSON.parse(JSON.stringify(t.userData)),e===!0)for(let i=0;i<t.children.length;i++){let s=t.children[i];this.add(s.clone())}return this}dispose(){this.dispatchEvent({type:"dispose"})}static get DEFAULT_MATRIX_AUTO_UPDATE(){return si('Object3D: "DEFAULT_MATRIX_AUTO_UPDATE" has been deprecated. Set "matrixAutoUpdate" per object instead.'),pc}static set DEFAULT_MATRIX_AUTO_UPDATE(t){si('Object3D: "DEFAULT_MATRIX_AUTO_UPDATE" has been deprecated. Set "matrixAutoUpdate" per object instead.'),pc=t}static get DEFAULT_MATRIX_WORLD_AUTO_UPDATE(){return si('Object3D: "DEFAULT_MATRIX_WORLD_AUTO_UPDATE" has been deprecated. Set "matrixWorldAutoUpdate" per object instead.'),mc}static set DEFAULT_MATRIX_WORLD_AUTO_UPDATE(t){si('Object3D: "DEFAULT_MATRIX_WORLD_AUTO_UPDATE" has been deprecated. Set "matrixWorldAutoUpdate" per object instead.'),mc=t}};Cn.DEFAULT_UP=new U(0,1,0);var Ce=class extends Cn{constructor(){super(),this.isGroup=!0,this.type="Group"}},wp={type:"move"},Hs=class{constructor(){this._targetRay=null,this._grip=null,this._hand=null}getHandSpace(){return this._hand===null&&(this._hand=new Ce,this._hand.matrixAutoUpdate=!1,this._hand.visible=!1,this._hand.joints={},this._hand.inputState={pinching:!1}),this._hand}getTargetRaySpace(){return this._targetRay===null&&(this._targetRay=new Ce,this._targetRay.matrixAutoUpdate=!1,this._targetRay.visible=!1,this._targetRay.hasLinearVelocity=!1,this._targetRay.linearVelocity=new U,this._targetRay.hasAngularVelocity=!1,this._targetRay.angularVelocity=new U),this._targetRay}getGripSpace(){return this._grip===null&&(this._grip=new Ce,this._grip.matrixAutoUpdate=!1,this._grip.visible=!1,this._grip.hasLinearVelocity=!1,this._grip.linearVelocity=new U,this._grip.hasAngularVelocity=!1,this._grip.angularVelocity=new U,this._grip.eventsEnabled=!1),this._grip}dispatchEvent(t){return this._targetRay!==null&&this._targetRay.dispatchEvent(t),this._grip!==null&&this._grip.dispatchEvent(t),this._hand!==null&&this._hand.dispatchEvent(t),this}connect(t){if(t&&t.hand){let e=this._hand;if(e)for(let i of t.hand.values())this._getHandJoint(e,i)}return this.dispatchEvent({type:"connected",data:t}),this}disconnect(t){return this.dispatchEvent({type:"disconnected",data:t}),this._targetRay!==null&&(this._targetRay.visible=!1),this._grip!==null&&(this._grip.visible=!1),this._hand!==null&&(this._hand.visible=!1),this}update(t,e,i){let s=null,r=null,a=null,o=this._targetRay,l=this._grip,c=this._hand;if(t&&e.session.visibilityState!=="visible-blurred"){if(c&&t.hand){a=!0;for(let v of t.hand.values()){let m=e.getJointPose(v,i),_=this._getHandJoint(c,v);m!==null&&(_.matrix.fromArray(m.transform.matrix),_.matrix.decompose(_.position,_.quaternion,_.scale),_.matrixWorldNeedsUpdate=!0,_.jointRadius=m.radius),_.visible=m!==null}let h=c.joints["index-finger-tip"],d=c.joints["thumb-tip"],u=h.position.distanceTo(d.position),p=.02,g=.005;c.inputState.pinching&&u>p+g?(c.inputState.pinching=!1,this.dispatchEvent({type:"pinchend",handedness:t.handedness,target:this})):!c.inputState.pinching&&u<=p-g&&(c.inputState.pinching=!0,this.dispatchEvent({type:"pinchstart",handedness:t.handedness,target:this}))}else l!==null&&t.gripSpace&&(r=e.getPose(t.gripSpace,i),r!==null&&(l.matrix.fromArray(r.transform.matrix),l.matrix.decompose(l.position,l.quaternion,l.scale),l.matrixWorldNeedsUpdate=!0,r.linearVelocity?(l.hasLinearVelocity=!0,l.linearVelocity.copy(r.linearVelocity)):l.hasLinearVelocity=!1,r.angularVelocity?(l.hasAngularVelocity=!0,l.angularVelocity.copy(r.angularVelocity)):l.hasAngularVelocity=!1,l.eventsEnabled&&l.dispatchEvent({type:"gripUpdated",data:t,target:this})));o!==null&&(s=e.getPose(t.targetRaySpace,i),s===null&&r!==null&&(s=r),s!==null&&(o.matrix.fromArray(s.transform.matrix),o.matrix.decompose(o.position,o.quaternion,o.scale),o.matrixWorldNeedsUpdate=!0,s.linearVelocity?(o.hasLinearVelocity=!0,o.linearVelocity.copy(s.linearVelocity)):o.hasLinearVelocity=!1,s.angularVelocity?(o.hasAngularVelocity=!0,o.angularVelocity.copy(s.angularVelocity)):o.hasAngularVelocity=!1,this.dispatchEvent(wp)))}return o!==null&&(o.visible=s!==null),l!==null&&(l.visible=r!==null),c!==null&&(c.visible=a!==null),this}_getHandJoint(t,e){if(t.joints[e.jointName]===void 0){let i=new Ce;i.matrixAutoUpdate=!1,i.visible=!1,t.joints[e.jointName]=i,t.add(i)}return t.joints[e.jointName]}},Ld={aliceblue:15792383,antiquewhite:16444375,aqua:65535,aquamarine:8388564,azure:15794175,beige:16119260,bisque:16770244,black:0,blanchedalmond:16772045,blue:255,blueviolet:9055202,brown:10824234,burlywood:14596231,cadetblue:6266528,chartreuse:8388352,chocolate:13789470,coral:16744272,cornflowerblue:6591981,cornsilk:16775388,crimson:14423100,cyan:65535,darkblue:139,darkcyan:35723,darkgoldenrod:12092939,darkgray:11119017,darkgreen:25600,darkgrey:11119017,darkkhaki:12433259,darkmagenta:9109643,darkolivegreen:5597999,darkorange:16747520,darkorchid:10040012,darkred:9109504,darksalmon:15308410,darkseagreen:9419919,darkslateblue:4734347,darkslategray:3100495,darkslategrey:3100495,darkturquoise:52945,darkviolet:9699539,deeppink:16716947,deepskyblue:49151,dimgray:6908265,dimgrey:6908265,dodgerblue:2003199,firebrick:11674146,floralwhite:16775920,forestgreen:2263842,fuchsia:16711935,gainsboro:14474460,ghostwhite:16316671,gold:16766720,goldenrod:14329120,gray:8421504,green:32768,greenyellow:11403055,grey:8421504,honeydew:15794160,hotpink:16738740,indianred:13458524,indigo:4915330,ivory:16777200,khaki:15787660,lavender:15132410,lavenderblush:16773365,lawngreen:8190976,lemonchiffon:16775885,lightblue:11393254,lightcoral:15761536,lightcyan:14745599,lightgoldenrodyellow:16448210,lightgray:13882323,lightgreen:9498256,lightgrey:13882323,lightpink:16758465,lightsalmon:16752762,lightseagreen:2142890,lightskyblue:8900346,lightslategray:7833753,lightslategrey:7833753,lightsteelblue:11584734,lightyellow:16777184,lime:65280,limegreen:3329330,linen:16445670,magenta:16711935,maroon:8388608,mediumaquamarine:6737322,mediumblue:205,mediumorchid:12211667,mediumpurple:9662683,mediumseagreen:3978097,mediumslateblue:8087790,mediumspringgreen:64154,mediumturquoise:4772300,mediumvioletred:13047173,midnightblue:1644912,mintcream:16121850,mistyrose:16770273,moccasin:16770229,navajowhite:16768685,navy:128,oldlace:16643558,olive:8421376,olivedrab:7048739,orange:16753920,orangered:16729344,orchid:14315734,palegoldenrod:15657130,palegreen:10025880,paleturquoise:11529966,palevioletred:14381203,papayawhip:16773077,peachpuff:16767673,peru:13468991,pink:16761035,plum:14524637,powderblue:11591910,purple:8388736,rebeccapurple:6697881,red:16711680,rosybrown:12357519,royalblue:4286945,saddlebrown:9127187,salmon:16416882,sandybrown:16032864,seagreen:3050327,seashell:16774638,sienna:10506797,silver:12632256,skyblue:8900331,slateblue:6970061,slategray:7372944,slategrey:7372944,snow:16775930,springgreen:65407,steelblue:4620980,tan:13808780,teal:32896,thistle:14204888,tomato:16737095,turquoise:4251856,violet:15631086,wheat:16113331,white:16777215,whitesmoke:16119285,yellow:16776960,yellowgreen:10145074},Wn={h:0,s:0,l:0},ji={h:0,s:0,l:0};function gc(n,t,e){return e<0&&(e+=1),e>1&&(e-=1),e<1/6?n+(t-n)*6*e:e<1/2?t:e<2/3?n+(t-n)*6*(2/3-e):n}var ae=class{constructor(t,e,i){return this.isColor=!0,this.r=1,this.g=1,this.b=1,this.set(t,e,i)}set(t,e,i){if(e===void 0&&i===void 0){let s=t;s&&s.isColor?this.copy(s):typeof s=="number"?this.setHex(s):typeof s=="string"&&this.setStyle(s)}else this.setRGB(t,e,i);return this}setScalar(t){return this.r=t,this.g=t,this.b=t,this}setHex(t,e=qe){return t=Math.floor(t),this.r=(t>>16&255)/255,this.g=(t>>8&255)/255,this.b=(t&255)/255,ye.colorSpaceToWorking(this,e),this}setRGB(t,e,i,s=ye.workingColorSpace){return this.r=t,this.g=e,this.b=i,ye.colorSpaceToWorking(this,s),this}setHSL(t,e,i,s=ye.workingColorSpace){if(t=fp(t,1),e=fe(e,0,1),i=fe(i,0,1),e===0)this.r=this.g=this.b=i;else{let r=i<=.5?i*(1+e):i+e-i*e,a=2*i-r;this.r=gc(a,r,t+1/3),this.g=gc(a,r,t),this.b=gc(a,r,t-1/3)}return ye.colorSpaceToWorking(this,s),this}setStyle(t,e=qe){function i(r){r!==void 0&&parseFloat(r)<1&&Jt("Color: Alpha component of "+t+" will be ignored.")}let s;if(s=/^(\w+)\(([^\)]*)\)/.exec(t)){let r,a=s[1],o=s[2];switch(a){case"rgb":case"rgba":if(r=/^\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(o))return i(r[4]),this.setRGB(Math.min(255,parseInt(r[1],10))/255,Math.min(255,parseInt(r[2],10))/255,Math.min(255,parseInt(r[3],10))/255,e);if(r=/^\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(o))return i(r[4]),this.setRGB(Math.min(100,parseFloat(r[1]))/100,Math.min(100,parseFloat(r[2]))/100,Math.min(100,parseFloat(r[3]))/100,e);break;case"hsl":case"hsla":if(r=/^\s*([+-]?(?:\d+(?:\.\d+)?|\.\d+))\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(o))return i(r[4]),this.setHSL(parseFloat(r[1])/360,parseFloat(r[2])/100,parseFloat(r[3])/100,e);break;default:Jt("Color: Unknown color model "+t)}}else if(s=/^\#([A-Fa-f\d]+)$/.exec(t)){let r=s[1],a=r.length;if(a===3)return this.setRGB(parseInt(r.charAt(0),16)/15,parseInt(r.charAt(1),16)/15,parseInt(r.charAt(2),16)/15,e);if(a===6)return this.setHex(parseInt(r,16),e);Jt("Color: Invalid hex color "+t)}else if(t&&t.length>0)return this.setColorName(t,e);return this}setColorName(t,e=qe){let i=Ld[t.toLowerCase()];return i!==void 0?this.setHex(i,e):Jt("Color: Unknown color "+t),this}clone(){return new this.constructor(this.r,this.g,this.b)}copy(t){return this.r=t.r,this.g=t.g,this.b=t.b,this}copySRGBToLinear(t){return this.r=Ai(t.r),this.g=Ai(t.g),this.b=Ai(t.b),this}copyLinearToSRGB(t){return this.r=Fs(t.r),this.g=Fs(t.g),this.b=Fs(t.b),this}convertSRGBToLinear(){return this.copySRGBToLinear(this),this}convertLinearToSRGB(){return this.copyLinearToSRGB(this),this}getHex(t=qe){return ye.workingToColorSpace(pn.copy(this),t),Math.round(fe(pn.r*255,0,255))*65536+Math.round(fe(pn.g*255,0,255))*256+Math.round(fe(pn.b*255,0,255))}getHexString(t=qe){return("000000"+this.getHex(t).toString(16)).slice(-6)}getHSL(t,e=ye.workingColorSpace){ye.workingToColorSpace(pn.copy(this),e);let i=pn.r,s=pn.g,r=pn.b,a=Math.max(i,s,r),o=Math.min(i,s,r),l,c,h=(o+a)/2;if(o===a)l=0,c=0;else{let d=a-o;switch(c=h<=.5?d/(a+o):d/(2-a-o),a){case i:l=(s-r)/d+(s<r?6:0);break;case s:l=(r-i)/d+2;break;case r:l=(i-s)/d+4;break}l/=6}return t.h=l,t.s=c,t.l=h,t}getRGB(t,e=ye.workingColorSpace){return ye.workingToColorSpace(pn.copy(this),e),t.r=pn.r,t.g=pn.g,t.b=pn.b,t}getStyle(t=qe){ye.workingToColorSpace(pn.copy(this),t);let e=pn.r,i=pn.g,s=pn.b;return t!==qe?`color(${t} ${e.toFixed(3)} ${i.toFixed(3)} ${s.toFixed(3)})`:`rgb(${Math.round(e*255)},${Math.round(i*255)},${Math.round(s*255)})`}offsetHSL(t,e,i){return this.getHSL(Wn),this.setHSL(Wn.h+t,Wn.s+e,Wn.l+i)}add(t){return this.r+=t.r,this.g+=t.g,this.b+=t.b,this}addColors(t,e){return this.r=t.r+e.r,this.g=t.g+e.g,this.b=t.b+e.b,this}addScalar(t){return this.r+=t,this.g+=t,this.b+=t,this}sub(t){return this.r=Math.max(0,this.r-t.r),this.g=Math.max(0,this.g-t.g),this.b=Math.max(0,this.b-t.b),this}multiply(t){return this.r*=t.r,this.g*=t.g,this.b*=t.b,this}multiplyScalar(t){return this.r*=t,this.g*=t,this.b*=t,this}lerp(t,e){return this.r+=(t.r-this.r)*e,this.g+=(t.g-this.g)*e,this.b+=(t.b-this.b)*e,this}lerpColors(t,e,i){return this.r=t.r+(e.r-t.r)*i,this.g=t.g+(e.g-t.g)*i,this.b=t.b+(e.b-t.b)*i,this}lerpHSL(t,e){this.getHSL(Wn),t.getHSL(ji),Wn.s===0&&(Wn.h=ji.h),ji.s===0&&(ji.h=Wn.h);let i=lc(Wn.h,ji.h,e),s=lc(Wn.s,ji.s,e),r=lc(Wn.l,ji.l,e);return this.setHSL(i,s,r),this}setFromVector3(t){return this.r=t.x,this.g=t.y,this.b=t.z,this}applyMatrix3(t){let e=this.r,i=this.g,s=this.b,r=t.elements;return this.r=r[0]*e+r[3]*i+r[6]*s,this.g=r[1]*e+r[4]*i+r[7]*s,this.b=r[2]*e+r[5]*i+r[8]*s,this}equals(t){return t.r===this.r&&t.g===this.g&&t.b===this.b}fromArray(t,e=0){return this.r=t[e],this.g=t[e+1],this.b=t[e+2],this}toArray(t=[],e=0){return t[e]=this.r,t[e+1]=this.g,t[e+2]=this.b,t}fromBufferAttribute(t,e){return this.r=t.getX(e),this.g=t.getY(e),this.b=t.getZ(e),this}toJSON(){return this.getHex()}*[Symbol.iterator](){yield this.r,yield this.g,yield this.b}},pn=new ae;ae.NAMES=Ld;var Dr=class n{constructor(t,e=1,i=1e3){this.isFog=!0,this.name="",this.color=new ae(t),this.near=e,this.far=i}clone(){return new n(this.color,this.near,this.far)}toJSON(){return{type:"Fog",name:this.name,color:this.color.getHex(),near:this.near,far:this.far}}},Ci=class extends Cn{constructor(){super(),this.isScene=!0,this.type="Scene",this.background=null,this.environment=null,this.fog=null,this.backgroundBlurriness=0,this.backgroundIntensity=1,this.backgroundRotation=new Ei,this.environmentIntensity=1,this.environmentRotation=new Ei,this.overrideMaterial=null,typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}copy(t,e){return super.copy(t,e),this.background=t.background!==null?t.background.clone():null,this.environment=t.environment!==null?t.environment.clone():null,this.fog=t.fog!==null?t.fog.clone():null,this.backgroundBlurriness=t.backgroundBlurriness,this.backgroundIntensity=t.backgroundIntensity,this.backgroundRotation.copy(t.backgroundRotation),this.environmentIntensity=t.environmentIntensity,this.environmentRotation.copy(t.environmentRotation),this.overrideMaterial=t.overrideMaterial!==null?t.overrideMaterial.clone():null,this.matrixAutoUpdate=t.matrixAutoUpdate,this}toJSON(t){let e=super.toJSON(t);return this.fog!==null&&(e.object.fog=this.fog.toJSON()),e.object.backgroundBlurriness=this.backgroundBlurriness,e.object.backgroundIntensity=this.backgroundIntensity,e.object.backgroundRotation=this.backgroundRotation.toArray(),e.object.environmentIntensity=this.environmentIntensity,e.object.environmentRotation=this.environmentRotation.toArray(),e}},Xn=new U,Si=new U,_c=new U,bi=new U,ws=new U,As=new U,wu=new U,xc=new U,vc=new U,yc=new U,Mc=new De,Sc=new De,bc=new De,Nr=class n{constructor(t=new U,e=new U,i=new U){this.a=t,this.b=e,this.c=i}static getNormal(t,e,i,s){s.subVectors(i,e),Xn.subVectors(t,e),s.cross(Xn);let r=s.lengthSq();return r>0?s.multiplyScalar(1/Math.sqrt(r)):s.set(0,0,0)}static getBarycoord(t,e,i,s,r){Xn.subVectors(s,e),Si.subVectors(i,e),_c.subVectors(t,e);let a=Xn.dot(Xn),o=Xn.dot(Si),l=Xn.dot(_c),c=Si.dot(Si),h=Si.dot(_c),d=a*c-o*o;if(d===0)return r.set(0,0,0),null;let u=1/d,p=(c*l-o*h)*u,g=(a*h-o*l)*u;return r.set(1-p-g,g,p)}static containsPoint(t,e,i,s){return this.getBarycoord(t,e,i,s,bi)===null?!1:bi.x>=0&&bi.y>=0&&bi.x+bi.y<=1}static getInterpolation(t,e,i,s,r,a,o,l){return this.getBarycoord(t,e,i,s,bi)===null?(l.x=0,l.y=0,"z"in l&&(l.z=0),"w"in l&&(l.w=0),null):(l.setScalar(0),l.addScaledVector(r,bi.x),l.addScaledVector(a,bi.y),l.addScaledVector(o,bi.z),l)}static getInterpolatedAttribute(t,e,i,s,r,a){return Mc.setScalar(0),Sc.setScalar(0),bc.setScalar(0),Mc.fromBufferAttribute(t,e),Sc.fromBufferAttribute(t,i),bc.fromBufferAttribute(t,s),a.setScalar(0),a.addScaledVector(Mc,r.x),a.addScaledVector(Sc,r.y),a.addScaledVector(bc,r.z),a}static isFrontFacing(t,e,i,s){return Xn.subVectors(i,e),Si.subVectors(t,e),Xn.cross(Si).dot(s)<0}set(t,e,i){return this.a.copy(t),this.b.copy(e),this.c.copy(i),this}setFromPointsAndIndices(t,e,i,s){return this.a.copy(t[e]),this.b.copy(t[i]),this.c.copy(t[s]),this}setFromAttributeAndIndices(t,e,i,s){return this.a.fromBufferAttribute(t,e),this.b.fromBufferAttribute(t,i),this.c.fromBufferAttribute(t,s),this}clone(){return new this.constructor().copy(this)}copy(t){return this.a.copy(t.a),this.b.copy(t.b),this.c.copy(t.c),this}getArea(){return Xn.subVectors(this.c,this.b),Si.subVectors(this.a,this.b),Xn.cross(Si).length()*.5}getMidpoint(t){return t.addVectors(this.a,this.b).add(this.c).multiplyScalar(1/3)}getNormal(t){return n.getNormal(this.a,this.b,this.c,t)}getPlane(t){return t.setFromCoplanarPoints(this.a,this.b,this.c)}getBarycoord(t,e){return n.getBarycoord(t,this.a,this.b,this.c,e)}getInterpolation(t,e,i,s,r){return n.getInterpolation(t,this.a,this.b,this.c,e,i,s,r)}containsPoint(t){return n.containsPoint(t,this.a,this.b,this.c)}isFrontFacing(t){return n.isFrontFacing(this.a,this.b,this.c,t)}intersectsBox(t){return t.intersectsTriangle(this)}closestPointToPoint(t,e){let i=this.a,s=this.b,r=this.c,a,o;ws.subVectors(s,i),As.subVectors(r,i),xc.subVectors(t,i);let l=ws.dot(xc),c=As.dot(xc);if(l<=0&&c<=0)return e.copy(i);vc.subVectors(t,s);let h=ws.dot(vc),d=As.dot(vc);if(h>=0&&d<=h)return e.copy(s);let u=l*d-h*c;if(u<=0&&l>=0&&h<=0&&l-h>0)return a=l/(l-h),e.copy(i).addScaledVector(ws,a);yc.subVectors(t,r);let p=ws.dot(yc),g=As.dot(yc);if(g>=0&&p<=g)return e.copy(r);let v=p*c-l*g;if(v<=0&&c>=0&&g<=0)return o=c/(c-g),e.copy(i).addScaledVector(As,o);let m=h*g-p*d;if(m<=0&&d-h>=0&&p-g>=0)return wu.subVectors(r,s),o=(d-h)/(d-h+(p-g)),e.copy(s).addScaledVector(wu,o);let _=1/(m+v+u);return a=v*_,o=u*_,e.copy(i).addScaledVector(ws,a).addScaledVector(As,o)}equals(t){return t.a.equals(this.a)&&t.b.equals(this.b)&&t.c.equals(this.c)}},Rn=class{constructor(t=new U(1/0,1/0,1/0),e=new U(-1/0,-1/0,-1/0)){this.isBox3=!0,this.min=t,this.max=e}set(t,e){return this.min.copy(t),this.max.copy(e),this}setFromArray(t){this.makeEmpty();for(let e=0,i=t.length;e<i;e+=3)this.expandByPoint(qn.fromArray(t,e));return this}setFromBufferAttribute(t){this.makeEmpty();for(let e=0,i=t.count;e<i;e++)this.expandByPoint(qn.fromBufferAttribute(t,e));return this}setFromPoints(t){this.makeEmpty();for(let e=0,i=t.length;e<i;e++)this.expandByPoint(t[e]);return this}setFromCenterAndSize(t,e){let i=qn.copy(e).multiplyScalar(.5);return this.min.copy(t).sub(i),this.max.copy(t).add(i),this}setFromObject(t,e=!1){return this.makeEmpty(),this.expandByObject(t,e)}clone(){return new this.constructor().copy(this)}copy(t){return this.min.copy(t.min),this.max.copy(t.max),this}makeEmpty(){return this.min.x=this.min.y=this.min.z=1/0,this.max.x=this.max.y=this.max.z=-1/0,this}isEmpty(){return this.max.x<this.min.x||this.max.y<this.min.y||this.max.z<this.min.z}getCenter(t){return this.isEmpty()?t.set(0,0,0):t.addVectors(this.min,this.max).multiplyScalar(.5)}getSize(t){return this.isEmpty()?t.set(0,0,0):t.subVectors(this.max,this.min)}expandByPoint(t){return this.min.min(t),this.max.max(t),this}expandByVector(t){return this.min.sub(t),this.max.add(t),this}expandByScalar(t){return this.min.addScalar(-t),this.max.addScalar(t),this}expandByObject(t,e=!1){t.updateWorldMatrix(!1,!1);let i=t.geometry;if(i!==void 0){let r=i.getAttribute("position");if(e===!0&&r!==void 0&&t.isInstancedMesh!==!0&&t.isBatchedMesh!==!0)for(let a=0,o=r.count;a<o;a++)t.isMesh===!0?t.getVertexPosition(a,qn):qn.fromBufferAttribute(r,a),qn.applyMatrix4(t.matrixWorld),this.expandByPoint(qn);else t.boundingBox!==void 0?(t.boundingBox===null&&t.computeBoundingBox(),Ua.copy(t.boundingBox)):(i.boundingBox===null&&i.computeBoundingBox(),Ua.copy(i.boundingBox)),Ua.applyMatrix4(t.matrixWorld),this.union(Ua)}let s=t.children;for(let r=0,a=s.length;r<a;r++)this.expandByObject(s[r],e);return this}containsPoint(t){return t.x>=this.min.x&&t.x<=this.max.x&&t.y>=this.min.y&&t.y<=this.max.y&&t.z>=this.min.z&&t.z<=this.max.z}containsBox(t){return this.min.x<=t.min.x&&t.max.x<=this.max.x&&this.min.y<=t.min.y&&t.max.y<=this.max.y&&this.min.z<=t.min.z&&t.max.z<=this.max.z}getParameter(t,e){return e.set((t.x-this.min.x)/(this.max.x-this.min.x),(t.y-this.min.y)/(this.max.y-this.min.y),(t.z-this.min.z)/(this.max.z-this.min.z))}intersectsBox(t){return t.max.x>=this.min.x&&t.min.x<=this.max.x&&t.max.y>=this.min.y&&t.min.y<=this.max.y&&t.max.z>=this.min.z&&t.min.z<=this.max.z}intersectsSphere(t){return t.isEmpty()?!1:(this.clampPoint(t.center,qn),qn.distanceToSquared(t.center)<=t.radius*t.radius)}intersectsPlane(t){let e,i;return t.normal.x>0?(e=t.normal.x*this.min.x,i=t.normal.x*this.max.x):(e=t.normal.x*this.max.x,i=t.normal.x*this.min.x),t.normal.y>0?(e+=t.normal.y*this.min.y,i+=t.normal.y*this.max.y):(e+=t.normal.y*this.max.y,i+=t.normal.y*this.min.y),t.normal.z>0?(e+=t.normal.z*this.min.z,i+=t.normal.z*this.max.z):(e+=t.normal.z*this.max.z,i+=t.normal.z*this.min.z),e<=-t.constant&&i>=-t.constant}intersectsTriangle(t){if(this.isEmpty()||(this.getCenter(yr),Fa.subVectors(this.max,yr),Es.subVectors(t.a,yr),Cs.subVectors(t.b,yr),Rs.subVectors(t.c,yr),!Tc(Ap,Es,Cs,Rs,Fa)))return!1;Oi.subVectors(Cs,Es),Bi.subVectors(Rs,Cs),ts.subVectors(Es,Rs);let e=[0,-Oi.z,Oi.y,0,-Bi.z,Bi.y,0,-ts.z,ts.y,Oi.z,0,-Oi.x,Bi.z,0,-Bi.x,ts.z,0,-ts.x,-Oi.y,Oi.x,0,-Bi.y,Bi.x,0,-ts.y,ts.x,0];return Tc(e,Es,Cs,Rs,Fa)?(Oa.crossVectors(Oi,Bi),e=[Oa.x,Oa.y,Oa.z],Tc(e,Es,Cs,Rs,Fa)):!1}clampPoint(t,e){return e.copy(t).clamp(this.min,this.max)}distanceToPoint(t){return this.clampPoint(t,qn).distanceTo(t)}getBoundingSphere(t){return this.isEmpty()?t.makeEmpty():(this.getCenter(t.center),t.radius=this.getSize(qn).length()*.5),t}intersect(t){return this.min.max(t.min),this.max.min(t.max),this.isEmpty()&&this.makeEmpty(),this}union(t){return this.min.min(t.min),this.max.max(t.max),this}applyMatrix4(t){return this.isEmpty()?this:(Ti[0].set(this.min.x,this.min.y,this.min.z).applyMatrix4(t),Ti[1].set(this.min.x,this.min.y,this.max.z).applyMatrix4(t),Ti[2].set(this.min.x,this.max.y,this.min.z).applyMatrix4(t),Ti[3].set(this.min.x,this.max.y,this.max.z).applyMatrix4(t),Ti[4].set(this.max.x,this.min.y,this.min.z).applyMatrix4(t),Ti[5].set(this.max.x,this.min.y,this.max.z).applyMatrix4(t),Ti[6].set(this.max.x,this.max.y,this.min.z).applyMatrix4(t),Ti[7].set(this.max.x,this.max.y,this.max.z).applyMatrix4(t),this.setFromPoints(Ti),this)}translate(t){return this.min.add(t),this.max.add(t),this}equals(t){return t.min.equals(this.min)&&t.max.equals(this.max)}toJSON(){return{min:this.min.toArray(),max:this.max.toArray()}}fromJSON(t){return this.min.fromArray(t.min),this.max.fromArray(t.max),this}},Ti=[new U,new U,new U,new U,new U,new U,new U,new U],qn=new U,Ua=new Rn,Es=new U,Cs=new U,Rs=new U,Oi=new U,Bi=new U,ts=new U,yr=new U,Fa=new U,Oa=new U,es=new U,Ap=[1,0,0,0,1,0,0,0,1];function Tc(n,t,e,i,s){for(let r=0,a=n.length-3;r<=a;r+=3){es.fromArray(n,r);let o=s.x*Math.abs(es.x)+s.y*Math.abs(es.y)+s.z*Math.abs(es.z),l=t.dot(es),c=e.dot(es),h=i.dot(es);if(Math.max(-Math.max(l,c,h),Math.min(l,c,h))>o)return!1}return!0}var Ze=new U,Ba=new ft,Ep=0,Ke=class extends oi{constructor(t,e,i=!1){if(super(),Array.isArray(t))throw new TypeError("THREE.BufferAttribute: array should be a Typed Array.");this.isBufferAttribute=!0,Object.defineProperty(this,"id",{value:Ep++}),this.name="",this.array=t,this.itemSize=e,this.count=t!==void 0?t.length/e:0,this.normalized=i,this.usage=Ed,this.updateRanges=[],this.gpuType=un,this.version=0,this._normalizationScale=t!==void 0?xh(t):void 0}onUploadCallback(){}set needsUpdate(t){t===!0&&this.version++}setUsage(t){return this.usage=t,this}addUpdateRange(t,e){this.updateRanges.push({start:t,count:e})}clearUpdateRanges(){this.updateRanges.length=0}copy(t){return this.name=t.name,this.array=new t.array.constructor(t.array),this.itemSize=t.itemSize,this.count=t.count,this.normalized=t.normalized,this.usage=t.usage,this.gpuType=t.gpuType,this._normalizationScale=t._normalizationScale,this}copyAt(t,e,i){t*=this.itemSize,i*=e.itemSize;for(let s=0,r=this.itemSize;s<r;s++)this.array[t+s]=e.array[i+s];return this}copyArray(t){return this.array.set(t),this}applyMatrix3(t){if(this.itemSize===2)for(let e=0,i=this.count;e<i;e++)Ba.fromBufferAttribute(this,e),Ba.applyMatrix3(t),this.setXY(e,Ba.x,Ba.y);else if(this.itemSize===3)for(let e=0,i=this.count;e<i;e++)Ze.fromBufferAttribute(this,e),Ze.applyMatrix3(t),this.setXYZ(e,Ze.x,Ze.y,Ze.z);return this}applyMatrix4(t){for(let e=0,i=this.count;e<i;e++)Ze.fromBufferAttribute(this,e),Ze.applyMatrix4(t),this.setXYZ(e,Ze.x,Ze.y,Ze.z);return this}applyNormalMatrix(t){for(let e=0,i=this.count;e<i;e++)Ze.fromBufferAttribute(this,e),Ze.applyNormalMatrix(t),this.setXYZ(e,Ze.x,Ze.y,Ze.z);return this}transformDirection(t){for(let e=0,i=this.count;e<i;e++)Ze.fromBufferAttribute(this,e),Ze.transformDirection(t),this.setXYZ(e,Ze.x,Ze.y,Ze.z);return this}set(t,e=0){return this.array.set(t,e),this}getComponent(t,e){let i=this.array[t*this.itemSize+e];return this.normalized&&(i=this._denormalize(i)),i}setComponent(t,e,i){return this.normalized&&(i=this._normalize(i)),this.array[t*this.itemSize+e]=i,this}getX(t){let e=this.array[t*this.itemSize];return this.normalized&&(e=this._denormalize(e)),e}setX(t,e){return this.normalized&&(e=this._normalize(e)),this.array[t*this.itemSize]=e,this}getY(t){let e=this.array[t*this.itemSize+1];return this.normalized&&(e=this._denormalize(e)),e}setY(t,e){return this.normalized&&(e=this._normalize(e)),this.array[t*this.itemSize+1]=e,this}getZ(t){let e=this.array[t*this.itemSize+2];return this.normalized&&(e=this._denormalize(e)),e}setZ(t,e){return this.normalized&&(e=this._normalize(e)),this.array[t*this.itemSize+2]=e,this}getW(t){let e=this.array[t*this.itemSize+3];return this.normalized&&(e=this._denormalize(e)),e}setW(t,e){return this.normalized&&(e=this._normalize(e)),this.array[t*this.itemSize+3]=e,this}setXY(t,e,i){return t*=this.itemSize,this.normalized&&(e=this._normalize(e),i=this._normalize(i)),this.array[t+0]=e,this.array[t+1]=i,this}setXYZ(t,e,i,s){return t*=this.itemSize,this.normalized&&(e=this._normalize(e),i=this._normalize(i),s=this._normalize(s)),this.array[t+0]=e,this.array[t+1]=i,this.array[t+2]=s,this}setXYZW(t,e,i,s,r){return t*=this.itemSize,this.normalized&&(e=this._normalize(e),i=this._normalize(i),s=this._normalize(s),r=this._normalize(r)),this.array[t+0]=e,this.array[t+1]=i,this.array[t+2]=s,this.array[t+3]=r,this}onUpload(t){return this.onUploadCallback=t,this}clone(){return new this.constructor(this.array,this.itemSize).copy(this)}toJSON(){let t={itemSize:this.itemSize,type:this.array.constructor.name,array:Array.from(this.array),normalized:this.normalized};return t.name=this.name,t.usage=this.usage,t.gpuType=this.gpuType,t}dispose(){this.dispatchEvent({type:"dispose"})}_denormalize(t){let e=this._normalizationScale;return e!==void 0?Math.max(t/e,-1):pp(t,this.array)}_normalize(t){let e=this._normalizationScale;return e!==void 0?Math.round(t*e):mp(t,this.array)}};var Ws=class extends Ke{constructor(t,e,i){super(new Uint16Array(t),e,i)}};var Xs=class extends Ke{constructor(t,e,i){super(new Uint32Array(t),e,i)}};var pe=class extends Ke{constructor(t,e,i){super(new Float32Array(t),e,i)}},Cp=new Rn,Mr=new U,wc=new U,ki=class{constructor(t=new U,e=-1){this.isSphere=!0,this.center=t,this.radius=e}set(t,e){return this.center.copy(t),this.radius=e,this}setFromPoints(t,e){let i=this.center;e!==void 0?i.copy(e):Cp.setFromPoints(t).getCenter(i);let s=0;for(let r=0,a=t.length;r<a;r++)s=Math.max(s,i.distanceToSquared(t[r]));return this.radius=Math.sqrt(s),this}copy(t){return this.center.copy(t.center),this.radius=t.radius,this}isEmpty(){return this.radius<0}makeEmpty(){return this.center.set(0,0,0),this.radius=-1,this}containsPoint(t){return this.radius>=0&&t.distanceToSquared(this.center)<=this.radius*this.radius}distanceToPoint(t){return t.distanceTo(this.center)-this.radius}intersectsSphere(t){if(this.isEmpty()||t.isEmpty())return!1;let e=this.radius+t.radius;return t.center.distanceToSquared(this.center)<=e*e}intersectsBox(t){return t.intersectsSphere(this)}intersectsPlane(t){return Math.abs(t.distanceToPoint(this.center))<=this.radius}clampPoint(t,e){let i=this.center.distanceToSquared(t);return e.copy(t),i>this.radius*this.radius&&(e.sub(this.center).normalize(),e.multiplyScalar(this.radius).add(this.center)),e}getBoundingBox(t){return this.isEmpty()?(t.makeEmpty(),t):(t.set(this.center,this.center),t.expandByScalar(this.radius),t)}applyMatrix4(t){return this.center.applyMatrix4(t),this.radius=this.radius*t.getMaxScaleOnAxis(),this}translate(t){return this.center.add(t),this}expandByPoint(t){if(this.isEmpty())return this.center.copy(t),this.radius=0,this;Mr.subVectors(t,this.center);let e=Mr.lengthSq();if(e>this.radius*this.radius){let i=Math.sqrt(e),s=(i-this.radius)*.5;this.center.addScaledVector(Mr,s/i),this.radius+=s}return this}union(t){return t.isEmpty()?this:this.isEmpty()?(this.copy(t),this):(this.center.equals(t.center)===!0?this.radius=Math.max(this.radius,t.radius):(wc.subVectors(t.center,this.center).setLength(t.radius),this.expandByPoint(Mr.copy(t.center).add(wc)),this.expandByPoint(Mr.copy(t.center).sub(wc))),this)}equals(t){return t.center.equals(this.center)&&t.radius===this.radius}clone(){return new this.constructor().copy(this)}toJSON(){return{radius:this.radius,center:this.center.toArray()}}fromJSON(t){return this.radius=t.radius,this.center.fromArray(t.center),this}},Rp=0,Fn=new ge,Ac=new Cn,Is=new U,En=new Rn,Sr=new Rn,ei=new U,za=new U,ka=new U,Ye=class n extends oi{constructor(){super(),this.isBufferGeometry=!0,Object.defineProperty(this,"id",{value:Rp++}),this.uuid=rr(),this.name="",this.type="BufferGeometry",this.index=null,this.indirect=null,this.indirectOffset=0,this.attributes={},this.morphAttributes={},this.morphTargetsRelative=!1,this.groups=[],this.boundingBox=null,this.boundingSphere=null,this.drawRange={start:0,count:1/0},this.userData={},this._transformed=!1}getIndex(){return this.index}setIndex(t){return Array.isArray(t)?this.index=new(hp(t)?Xs:Ws)(t,1):this.index=t,this}setIndirect(t,e=0){return this.indirect=t,this.indirectOffset=e,this}getIndirect(){return this.indirect}getAttribute(t){return this.attributes[t]}setAttribute(t,e){return this.attributes[t]=e,this}deleteAttribute(t){return delete this.attributes[t],this}hasAttribute(t){return this.attributes[t]!==void 0}addGroup(t,e,i=0){this.groups.push({start:t,count:e,materialIndex:i})}clearGroups(){this.groups=[]}setDrawRange(t,e){this.drawRange.start=t,this.drawRange.count=e}applyMatrix4(t){let e=this.attributes.position;e!==void 0&&(e.applyMatrix4(t),e.needsUpdate=!0);let i=this.attributes.normal;if(i!==void 0){let r=new re().getNormalMatrix(t);i.applyNormalMatrix(r),i.needsUpdate=!0}let s=this.attributes.tangent;return s!==void 0&&(s.transformDirection(t),s.needsUpdate=!0),this.boundingBox!==null&&this.computeBoundingBox(),this.boundingSphere!==null&&this.computeBoundingSphere(),this._transformed=!0,this}applyQuaternion(t){return Fn.makeRotationFromQuaternion(t),this.applyMatrix4(Fn),this}rotateX(t){return Fn.makeRotationX(t),this.applyMatrix4(Fn),this}rotateY(t){return Fn.makeRotationY(t),this.applyMatrix4(Fn),this}rotateZ(t){return Fn.makeRotationZ(t),this.applyMatrix4(Fn),this}translate(t,e,i){return Fn.makeTranslation(t,e,i),this.applyMatrix4(Fn),this}scale(t,e,i){return Fn.makeScale(t,e,i),this.applyMatrix4(Fn),this}lookAt(t){return Ac.lookAt(t),Ac.updateMatrix(),this.applyMatrix4(Ac.matrix),this}center(){return this.computeBoundingBox(),this.boundingBox.getCenter(Is).negate(),this.translate(Is.x,Is.y,Is.z),this}setFromPoints(t){let e=this.getAttribute("position");if(e===void 0){let i=[];for(let s=0,r=t.length;s<r;s++){let a=t[s];i.push(a.x,a.y,a.z||0)}this.setAttribute("position",new pe(i,3))}else{let i=Math.min(t.length,e.count);for(let s=0;s<i;s++){let r=t[s];e.setXYZ(s,r.x,r.y,r.z||0)}t.length>e.count&&Jt("BufferGeometry: Buffer size too small for points data. Use .dispose() and create a new geometry."),e.needsUpdate=!0}return this}computeBoundingBox(){this.boundingBox===null&&(this.boundingBox=new Rn);let t=this.attributes.position,e=this.morphAttributes.position;if(t&&t.isGLBufferAttribute){Kt("BufferGeometry.computeBoundingBox(): GLBufferAttribute requires a manual bounding box.",this),this.boundingBox.set(new U(-1/0,-1/0,-1/0),new U(1/0,1/0,1/0));return}if(t!==void 0){if(this.boundingBox.setFromBufferAttribute(t),e)for(let i=0,s=e.length;i<s;i++){let r=e[i];En.setFromBufferAttribute(r),this.morphTargetsRelative?(za.addVectors(this.boundingBox.min,En.min),ka.addVectors(this.boundingBox.max,En.max),this.boundingBox.expandByPoint(za),this.boundingBox.expandByPoint(ka)):(this.boundingBox.expandByPoint(En.min),this.boundingBox.expandByPoint(En.max))}}else this.boundingBox.makeEmpty();(isNaN(this.boundingBox.min.x)||isNaN(this.boundingBox.min.y)||isNaN(this.boundingBox.min.z))&&Kt('BufferGeometry.computeBoundingBox(): Computed min/max have NaN values. The "position" attribute is likely to have NaN values.',this)}computeBoundingSphere(){this.boundingSphere===null&&(this.boundingSphere=new ki);let t=this.attributes.position,e=this.morphAttributes.position;if(t&&t.isGLBufferAttribute){Kt("BufferGeometry.computeBoundingSphere(): GLBufferAttribute requires a manual bounding sphere.",this),this.boundingSphere.set(new U,1/0);return}if(t){let i=this.boundingSphere.center;if(En.setFromBufferAttribute(t),e)for(let r=0,a=e.length;r<a;r++){let o=e[r];Sr.setFromBufferAttribute(o),this.morphTargetsRelative?(za.addVectors(En.min,Sr.min),ka.addVectors(En.max,Sr.max),En.expandByPoint(za),En.expandByPoint(ka)):(En.expandByPoint(Sr.min),En.expandByPoint(Sr.max))}En.getCenter(i);let s=0;for(let r=0,a=t.count;r<a;r++)ei.fromBufferAttribute(t,r),s=Math.max(s,i.distanceToSquared(ei));if(e)for(let r=0,a=e.length;r<a;r++){let o=e[r],l=this.morphTargetsRelative;for(let c=0,h=o.count;c<h;c++)ei.fromBufferAttribute(o,c),l&&(Is.fromBufferAttribute(t,c),ei.add(Is)),s=Math.max(s,i.distanceToSquared(ei))}this.boundingSphere.radius=Math.sqrt(s),isNaN(this.boundingSphere.radius)&&Kt('BufferGeometry.computeBoundingSphere(): Computed radius is NaN. The "position" attribute is likely to have NaN values.',this)}}computeTangents(){let t=this.index,e=this.attributes;if(t===null||e.position===void 0||e.normal===void 0||e.uv===void 0){Kt("BufferGeometry: .computeTangents() failed. Missing required attributes (index, position, normal or uv)");return}let i=e.position,s=e.normal,r=e.uv,a=this.getAttribute("tangent");(a===void 0||a.count!==i.count)&&(a=new Ke(new Float32Array(4*i.count),4),this.setAttribute("tangent",a));let o=[],l=[],c=new Uint8Array(i.count);for(let N=0;N<i.count;N++)o[N]=new U,l[N]=new U;let h=new U,d=new U,u=new U,p=new ft,g=new ft,v=new ft,m=new U,_=new U;function b(N,P,B){c[N]=c[P]=c[B]=1,h.fromBufferAttribute(i,N),d.fromBufferAttribute(i,P),u.fromBufferAttribute(i,B),p.fromBufferAttribute(r,N),g.fromBufferAttribute(r,P),v.fromBufferAttribute(r,B),d.sub(h),u.sub(h),g.sub(p),v.sub(p);let V=1/(g.x*v.y-v.x*g.y);isFinite(V)&&(m.copy(d).multiplyScalar(v.y).addScaledVector(u,-g.y).multiplyScalar(V),_.copy(u).multiplyScalar(g.x).addScaledVector(d,-v.x).multiplyScalar(V),o[N].add(m),o[P].add(m),o[B].add(m),l[N].add(_),l[P].add(_),l[B].add(_))}let C=this.groups;C.length===0&&(C=[{start:0,count:t.count}]);for(let N=0,P=C.length;N<P;++N){let B=C[N],V=B.start,F=B.count;for(let W=V,q=Math.min(t.count,V+F);W<q;W+=3)b(t.getX(W+0),t.getX(W+1),t.getX(W+2))}let T=new U,A=new U,S=new U,x=new U;function w(N){S.fromBufferAttribute(s,N),x.copy(S);let P=o[N];T.copy(P),T.sub(S.multiplyScalar(S.dot(P))).normalize(),T.lengthSq()===0&&(Math.abs(x.x)<.9?T.set(1,0,0):T.set(0,1,0),T.crossVectors(x,T).normalize()),A.crossVectors(x,P);let V=A.dot(l[N])<0?-1:1;a.setXYZW(N,T.x,T.y,T.z,V)}for(let N=0,P=i.count;N<P;++N)c[N]&&w(N);this._transformed=!0}computeVertexNormals(){let t=this.index,e=this.getAttribute("position");if(e!==void 0){let i=this.getAttribute("normal");if(i===void 0||i.count!==e.count)i=new Ke(new Float32Array(e.count*3),3),this.setAttribute("normal",i);else for(let u=0,p=i.count;u<p;u++)i.setXYZ(u,0,0,0);let s=new U,r=new U,a=new U,o=new U,l=new U,c=new U,h=new U,d=new U;if(t)for(let u=0,p=t.count;u<p;u+=3){let g=t.getX(u+0),v=t.getX(u+1),m=t.getX(u+2);s.fromBufferAttribute(e,g),r.fromBufferAttribute(e,v),a.fromBufferAttribute(e,m),h.subVectors(a,r),d.subVectors(s,r),h.cross(d),o.fromBufferAttribute(i,g),l.fromBufferAttribute(i,v),c.fromBufferAttribute(i,m),o.add(h),l.add(h),c.add(h),i.setXYZ(g,o.x,o.y,o.z),i.setXYZ(v,l.x,l.y,l.z),i.setXYZ(m,c.x,c.y,c.z)}else for(let u=0,p=e.count;u<p;u+=3)s.fromBufferAttribute(e,u+0),r.fromBufferAttribute(e,u+1),a.fromBufferAttribute(e,u+2),h.subVectors(a,r),d.subVectors(s,r),h.cross(d),i.setXYZ(u+0,h.x,h.y,h.z),i.setXYZ(u+1,h.x,h.y,h.z),i.setXYZ(u+2,h.x,h.y,h.z);this.normalizeNormals(),i.needsUpdate=!0}}normalizeNormals(){let t=this.attributes.normal;for(let e=0,i=t.count;e<i;e++)ei.fromBufferAttribute(t,e),ei.normalize(),t.setXYZ(e,ei.x,ei.y,ei.z)}toNonIndexed(){function t(o,l){let c=o.array,h=o.itemSize,d=o.normalized,u=new c.constructor(l.length*h),p=0,g=0;for(let v=0,m=l.length;v<m;v++){o.isInterleavedBufferAttribute?p=l[v]*o.data.stride+o.offset:p=l[v]*h;for(let _=0;_<h;_++)u[g++]=c[p++]}return new Ke(u,h,d)}if(this.index===null)return Jt("BufferGeometry.toNonIndexed(): BufferGeometry is already non-indexed."),this;let e=new n,i=this.index.array,s=this.attributes;for(let o in s){let l=s[o],c=t(l,i);e.setAttribute(o,c)}let r=this.morphAttributes;for(let o in r){let l=[],c=r[o];for(let h=0,d=c.length;h<d;h++){let u=c[h],p=t(u,i);l.push(p)}e.morphAttributes[o]=l}e.morphTargetsRelative=this.morphTargetsRelative;let a=this.groups;for(let o=0,l=a.length;o<l;o++){let c=a[o];e.addGroup(c.start,c.count,c.materialIndex)}return e}toJSON(){let t={metadata:{version:4.7,type:"BufferGeometry",generator:"BufferGeometry.toJSON"}};if(t.uuid=this.uuid,t.type=this.parameters!==void 0&&this._transformed===!0?"BufferGeometry":this.type,t.name=this.name,Object.keys(this.userData).length>0&&(t.userData=this.userData),this.parameters!==void 0&&this._transformed!==!0){let l=this.parameters;for(let c in l)l[c]!==void 0&&(t[c]=l[c]);return t}t.data={attributes:{}};let e=this.index;e!==null&&(t.data.index={type:e.array.constructor.name,array:Array.prototype.slice.call(e.array)});let i=this.attributes;for(let l in i){let c=i[l];t.data.attributes[l]=c.toJSON(t.data)}let s={},r=!1;for(let l in this.morphAttributes){let c=this.morphAttributes[l],h=[];for(let d=0,u=c.length;d<u;d++){let p=c[d];h.push(p.toJSON(t.data))}h.length>0&&(s[l]=h,r=!0)}r&&(t.data.morphAttributes=s,t.data.morphTargetsRelative=this.morphTargetsRelative);let a=this.groups;a.length>0&&(t.data.groups=JSON.parse(JSON.stringify(a)));let o=this.boundingSphere;return o!==null&&(t.data.boundingSphere=o.toJSON()),t}clone(){return new this.constructor().copy(this)}copy(t){this.index=null,this.attributes={},this.morphAttributes={},this.groups=[],this.boundingBox=null,this.boundingSphere=null;let e={};this.name=t.name;let i=t.index;i!==null&&this.setIndex(i.clone());let s=t.attributes;for(let c in s){let h=s[c];this.setAttribute(c,h.clone(e))}let r=t.morphAttributes;for(let c in r){let h=[],d=r[c];for(let u=0,p=d.length;u<p;u++)h.push(d[u].clone(e));this.morphAttributes[c]=h}this.morphTargetsRelative=t.morphTargetsRelative;let a=t.groups;for(let c=0,h=a.length;c<h;c++){let d=a[c];this.addGroup(d.start,d.count,d.materialIndex)}let o=t.boundingBox;o!==null&&(this.boundingBox=o.clone());let l=t.boundingSphere;return l!==null&&(this.boundingSphere=l.clone()),this.drawRange.start=t.drawRange.start,this.drawRange.count=t.drawRange.count,this.userData=t.userData,this._transformed=t._transformed,this}dispose(){this.dispatchEvent({type:"dispose"})}};var Ec=new U,Ip=new U,Pp=new re,Yn=class{constructor(t=new U(1,0,0),e=0){this.isPlane=!0,this.normal=t,this.constant=e}set(t,e){return this.normal.copy(t),this.constant=e,this}setComponents(t,e,i,s){return this.normal.set(t,e,i),this.constant=s,this}setFromNormalAndCoplanarPoint(t,e){return this.normal.copy(t),this.constant=-e.dot(this.normal),this}setFromCoplanarPoints(t,e,i){let s=Ec.subVectors(i,e).cross(Ip.subVectors(t,e)).normalize();return this.setFromNormalAndCoplanarPoint(s,t),this}copy(t){return this.normal.copy(t.normal),this.constant=t.constant,this}normalize(){let t=1/this.normal.length();return this.normal.multiplyScalar(t),this.constant*=t,this}negate(){return this.constant*=-1,this.normal.negate(),this}distanceToPoint(t){return this.normal.dot(t)+this.constant}distanceToSphere(t){return this.distanceToPoint(t.center)-t.radius}projectPoint(t,e){return e.copy(t).addScaledVector(this.normal,-this.distanceToPoint(t))}intersectLine(t,e,i=!0){let s=t.delta(Ec),r=this.normal.dot(s);if(r===0)return this.distanceToPoint(t.start)===0?e.copy(t.start):null;let a=-(t.start.dot(this.normal)+this.constant)/r;return i===!0&&(a<0||a>1)?null:e.copy(t.start).addScaledVector(s,a)}intersectsLine(t){let e=this.distanceToPoint(t.start),i=this.distanceToPoint(t.end);return e<0&&i>0||i<0&&e>0}intersectsBox(t){return t.intersectsPlane(this)}intersectsSphere(t){return t.intersectsPlane(this)}coplanarPoint(t){return t.copy(this.normal).multiplyScalar(-this.constant)}applyMatrix4(t,e){let i=e||Pp.getNormalMatrix(t),s=this.coplanarPoint(Ec).applyMatrix4(t),r=this.normal.applyMatrix3(i).normalize();return this.constant=-s.dot(r),this}translate(t){return this.constant-=t.dot(this.normal),this}equals(t){return t.normal.equals(this.normal)&&t.constant===this.constant}clone(){return new this.constructor().copy(this)}toJSON(){return{normal:this.normal.toArray(),constant:this.constant}}fromJSON(t){return this.normal.fromArray(t.normal),this.constant=t.constant,this}},Lp=0,Gi=class extends oi{constructor(){super(),this.isMaterial=!0,Object.defineProperty(this,"id",{value:Lp++}),this.uuid=rr(),this.name="",this.type="Material",this.blending=ir,this.side=Yi,this.vertexColors=!1,this.opacity=1,this.transparent=!1,this.alphaHash=!1,this.blendSrc=Zc,this.blendDst=Kc,this.blendEquation=hs,this.blendSrcAlpha=null,this.blendDstAlpha=null,this.blendEquationAlpha=null,this.blendColor=new ae(0,0,0),this.blendAlpha=0,this.depthFunc=Os,this.depthTest=!0,this.depthWrite=!0,this.stencilWriteMask=255,this.stencilFunc=Md,this.stencilRef=0,this.stencilFuncMask=255,this.stencilFail=lo,this.stencilZFail=lo,this.stencilZPass=lo,this.stencilWrite=!1,this.clippingPlanes=null,this.clipIntersection=!1,this.clipShadows=!1,this.shadowSide=null,this.colorWrite=!0,this.precision=null,this.polygonOffset=!1,this.polygonOffsetFactor=0,this.polygonOffsetUnits=0,this.dithering=!1,this.alphaToCoverage=!1,this.premultipliedAlpha=!1,this.forceSinglePass=!1,this.allowOverride=!0,this.visible=!0,this.toneMapped=!0,this.userData={},this.version=0,this._alphaTest=0}get alphaTest(){return this._alphaTest}set alphaTest(t){this._alphaTest>0!=t>0&&this.version++,this._alphaTest=t}onBeforeRender(){}onBeforeCompile(){}customProgramCacheKey(){return this.onBeforeCompile.toString()}setValues(t){if(t!==void 0)for(let e in t){let i=t[e];if(i===void 0){Jt(`Material: parameter '${e}' has value of undefined.`);continue}let s=this[e];if(s===void 0){Jt(`Material: '${e}' is not a property of THREE.${this.type}.`);continue}s&&s.isColor?s.set(i):s&&s.isVector2&&i&&i.isVector2||s&&s.isEuler&&i&&i.isEuler||s&&s.isVector3&&i&&i.isVector3?s.copy(i):this[e]=i}}toJSON(t){let e=t===void 0||typeof t=="string";e&&(t={textures:{},images:{}});let i={metadata:{version:4.7,type:"Material",generator:"Material.toJSON"}};i.uuid=this.uuid,i.type=this.type,i.blending=this.blending,i.side=this.side,i.shadowSide=this.shadowSide,i.vertexColors=this.vertexColors,i.opacity=this.opacity,i.transparent=this.transparent,i.blendSrc=this.blendSrc,i.blendDst=this.blendDst,i.blendEquation=this.blendEquation,i.blendSrcAlpha=this.blendSrcAlpha,i.blendDstAlpha=this.blendDstAlpha,i.blendEquationAlpha=this.blendEquationAlpha,i.blendColor=this.blendColor.getHex(),i.blendAlpha=this.blendAlpha,i.depthFunc=this.depthFunc,i.depthTest=this.depthTest,i.depthWrite=this.depthWrite,i.colorWrite=this.colorWrite,i.clipIntersection=this.clipIntersection,i.clipShadows=this.clipShadows,i.stencilWriteMask=this.stencilWriteMask,i.stencilFunc=this.stencilFunc,i.stencilRef=this.stencilRef,i.stencilFuncMask=this.stencilFuncMask,i.stencilFail=this.stencilFail,i.stencilZFail=this.stencilZFail,i.stencilZPass=this.stencilZPass,i.stencilWrite=this.stencilWrite,i.polygonOffset=this.polygonOffset,i.polygonOffsetFactor=this.polygonOffsetFactor,i.polygonOffsetUnits=this.polygonOffsetUnits,i.dithering=this.dithering,i.alphaTest=this.alphaTest,i.alphaHash=this.alphaHash,i.alphaToCoverage=this.alphaToCoverage,i.premultipliedAlpha=this.premultipliedAlpha,i.forceSinglePass=this.forceSinglePass,i.allowOverride=this.allowOverride,i.visible=this.visible,i.toneMapped=this.toneMapped,i.name=this.name,this.color&&this.color.isColor&&(i.color=this.color.getHex()),this.roughness!==void 0&&(i.roughness=this.roughness),this.metalness!==void 0&&(i.metalness=this.metalness),this.sheen!==void 0&&(i.sheen=this.sheen),this.sheenColor&&this.sheenColor.isColor&&(i.sheenColor=this.sheenColor.getHex()),this.sheenRoughness!==void 0&&(i.sheenRoughness=this.sheenRoughness),this.emissive&&this.emissive.isColor&&(i.emissive=this.emissive.getHex()),this.emissiveIntensity!==void 0&&(i.emissiveIntensity=this.emissiveIntensity),this.specular&&this.specular.isColor&&(i.specular=this.specular.getHex()),this.specularIntensity!==void 0&&(i.specularIntensity=this.specularIntensity),this.specularColor&&this.specularColor.isColor&&(i.specularColor=this.specularColor.getHex()),this.shininess!==void 0&&(i.shininess=this.shininess),this.clearcoat!==void 0&&(i.clearcoat=this.clearcoat),this.clearcoatRoughness!==void 0&&(i.clearcoatRoughness=this.clearcoatRoughness),this.diffuseRoughness!==void 0&&(i.diffuseRoughness=this.diffuseRoughness),this.diffuseRoughnessMap&&this.diffuseRoughnessMap.isTexture&&(i.diffuseRoughnessMap=this.diffuseRoughnessMap.toJSON(t).uuid),this.clearcoatMap&&this.clearcoatMap.isTexture&&(i.clearcoatMap=this.clearcoatMap.toJSON(t).uuid),this.clearcoatRoughnessMap&&this.clearcoatRoughnessMap.isTexture&&(i.clearcoatRoughnessMap=this.clearcoatRoughnessMap.toJSON(t).uuid),this.clearcoatNormalMap&&this.clearcoatNormalMap.isTexture&&(i.clearcoatNormalMap=this.clearcoatNormalMap.toJSON(t).uuid,i.clearcoatNormalScale=this.clearcoatNormalScale.toArray()),this.sheenColorMap&&this.sheenColorMap.isTexture&&(i.sheenColorMap=this.sheenColorMap.toJSON(t).uuid),this.sheenRoughnessMap&&this.sheenRoughnessMap.isTexture&&(i.sheenRoughnessMap=this.sheenRoughnessMap.toJSON(t).uuid),this.dispersion!==void 0&&(i.dispersion=this.dispersion),this.retroreflectivity!==void 0&&(i.retroreflectivity=this.retroreflectivity),this.iridescence!==void 0&&(i.iridescence=this.iridescence),this.iridescenceIOR!==void 0&&(i.iridescenceIOR=this.iridescenceIOR),this.iridescenceThicknessMinimum!==void 0&&(i.iridescenceThicknessMinimum=this.iridescenceThicknessMinimum),this.iridescenceThicknessMaximum!==void 0&&(i.iridescenceThicknessMaximum=this.iridescenceThicknessMaximum),this.iridescenceMap&&this.iridescenceMap.isTexture&&(i.iridescenceMap=this.iridescenceMap.toJSON(t).uuid),this.iridescenceThicknessMap&&this.iridescenceThicknessMap.isTexture&&(i.iridescenceThicknessMap=this.iridescenceThicknessMap.toJSON(t).uuid),this.anisotropy!==void 0&&(i.anisotropy=this.anisotropy),this.anisotropyRotation!==void 0&&(i.anisotropyRotation=this.anisotropyRotation),this.anisotropyMap&&this.anisotropyMap.isTexture&&(i.anisotropyMap=this.anisotropyMap.toJSON(t).uuid),this.map&&this.map.isTexture&&(i.map=this.map.toJSON(t).uuid),this.matcap&&this.matcap.isTexture&&(i.matcap=this.matcap.toJSON(t).uuid),this.alphaMap&&this.alphaMap.isTexture&&(i.alphaMap=this.alphaMap.toJSON(t).uuid),this.lightMap&&this.lightMap.isTexture&&(i.lightMap=this.lightMap.toJSON(t).uuid,i.lightMapIntensity=this.lightMapIntensity),this.aoMap&&this.aoMap.isTexture&&(i.aoMap=this.aoMap.toJSON(t).uuid,i.aoMapIntensity=this.aoMapIntensity),this.bumpMap&&this.bumpMap.isTexture&&(i.bumpMap=this.bumpMap.toJSON(t).uuid,i.bumpScale=this.bumpScale),this.normalMap&&this.normalMap.isTexture&&(i.normalMap=this.normalMap.toJSON(t).uuid,i.normalMapType=this.normalMapType,i.normalScale=this.normalScale.toArray()),this.displacementMap&&this.displacementMap.isTexture&&(i.displacementMap=this.displacementMap.toJSON(t).uuid,i.displacementScale=this.displacementScale,i.displacementBias=this.displacementBias),this.roughnessMap&&this.roughnessMap.isTexture&&(i.roughnessMap=this.roughnessMap.toJSON(t).uuid),this.metalnessMap&&this.metalnessMap.isTexture&&(i.metalnessMap=this.metalnessMap.toJSON(t).uuid),this.emissiveMap&&this.emissiveMap.isTexture&&(i.emissiveMap=this.emissiveMap.toJSON(t).uuid),this.specularMap&&this.specularMap.isTexture&&(i.specularMap=this.specularMap.toJSON(t).uuid),this.specularIntensityMap&&this.specularIntensityMap.isTexture&&(i.specularIntensityMap=this.specularIntensityMap.toJSON(t).uuid),this.specularColorMap&&this.specularColorMap.isTexture&&(i.specularColorMap=this.specularColorMap.toJSON(t).uuid),this.envMap&&this.envMap.isTexture&&(i.envMap=this.envMap.toJSON(t).uuid,this.combine!==void 0&&(i.combine=this.combine)),this.envMapRotation!==void 0&&(i.envMapRotation=this.envMapRotation.toArray()),this.envMapIntensity!==void 0&&(i.envMapIntensity=this.envMapIntensity),this.reflectivity!==void 0&&(i.reflectivity=this.reflectivity),this.refractionRatio!==void 0&&(i.refractionRatio=this.refractionRatio),this.gradientMap&&this.gradientMap.isTexture&&(i.gradientMap=this.gradientMap.toJSON(t).uuid),this.transmission!==void 0&&(i.transmission=this.transmission),this.transmissionMap&&this.transmissionMap.isTexture&&(i.transmissionMap=this.transmissionMap.toJSON(t).uuid),this.thickness!==void 0&&(i.thickness=this.thickness),this.thicknessMap&&this.thicknessMap.isTexture&&(i.thicknessMap=this.thicknessMap.toJSON(t).uuid),this.attenuationDistance!==void 0&&(i.attenuationDistance=this.attenuationDistance),this.attenuationColor!==void 0&&(i.attenuationColor=this.attenuationColor.getHex()),this.size!==void 0&&(i.size=this.size),this.sizeAttenuation!==void 0&&(i.sizeAttenuation=this.sizeAttenuation),Array.isArray(this.clippingPlanes)&&this.clippingPlanes.length>0&&(i.clippingPlanes=this.clippingPlanes.map(r=>r.toJSON())),this.rotation!==void 0&&(i.rotation=this.rotation),this.depthPacking!==void 0&&(i.depthPacking=this.depthPacking),this.linewidth!==void 0&&(i.linewidth=this.linewidth),this.linecap!==void 0&&(i.linecap=this.linecap),this.linejoin!==void 0&&(i.linejoin=this.linejoin),this.dashSize!==void 0&&(i.dashSize=this.dashSize),this.gapSize!==void 0&&(i.gapSize=this.gapSize),this.scale!==void 0&&(i.scale=this.scale),this.wireframe!==void 0&&(i.wireframe=this.wireframe),this.wireframeLinewidth!==void 0&&(i.wireframeLinewidth=this.wireframeLinewidth),this.wireframeLinecap!==void 0&&(i.wireframeLinecap=this.wireframeLinecap),this.wireframeLinejoin!==void 0&&(i.wireframeLinejoin=this.wireframeLinejoin),this.flatShading!==void 0&&(i.flatShading=this.flatShading),this.fog!==void 0&&(i.fog=this.fog),Object.keys(this.userData).length>0&&(i.userData=this.userData);function s(r){let a=[];for(let o in r){let l=r[o];delete l.metadata,a.push(l)}return a}if(e){let r=s(t.textures),a=s(t.images);r.length>0&&(i.textures=r),a.length>0&&(i.images=a)}return i}fromJSON(t,e){if(t.uuid!==void 0&&(this.uuid=t.uuid),t.name!==void 0&&(this.name=t.name),t.color!==void 0&&this.color!==void 0&&this.color.setHex(t.color),t.roughness!==void 0&&(this.roughness=t.roughness),t.metalness!==void 0&&(this.metalness=t.metalness),t.sheen!==void 0&&(this.sheen=t.sheen),t.sheenColor!==void 0&&(this.sheenColor=new ae().setHex(t.sheenColor)),t.sheenRoughness!==void 0&&(this.sheenRoughness=t.sheenRoughness),t.emissive!==void 0&&this.emissive!==void 0&&this.emissive.setHex(t.emissive),t.specular!==void 0&&this.specular!==void 0&&this.specular.setHex(t.specular),t.specularIntensity!==void 0&&(this.specularIntensity=t.specularIntensity),t.specularColor!==void 0&&this.specularColor!==void 0&&this.specularColor.setHex(t.specularColor),t.shininess!==void 0&&(this.shininess=t.shininess),t.clearcoat!==void 0&&(this.clearcoat=t.clearcoat),t.clearcoatRoughness!==void 0&&(this.clearcoatRoughness=t.clearcoatRoughness),t.diffuseRoughness!==void 0&&(this.diffuseRoughness=t.diffuseRoughness),t.dispersion!==void 0&&(this.dispersion=t.dispersion),t.retroreflectivity!==void 0&&(this.retroreflectivity=t.retroreflectivity),t.iridescence!==void 0&&(this.iridescence=t.iridescence),t.iridescenceIOR!==void 0&&(this.iridescenceIOR=t.iridescenceIOR),t.iridescenceThicknessMinimum!==void 0&&(this.iridescenceThicknessMinimum=t.iridescenceThicknessMinimum),t.iridescenceThicknessMaximum!==void 0&&(this.iridescenceThicknessMaximum=t.iridescenceThicknessMaximum),t.iridescenceThicknessRange!==void 0&&(this.iridescenceThicknessMinimum=t.iridescenceThicknessRange[0],this.iridescenceThicknessMaximum=t.iridescenceThicknessRange[1]),t.transmission!==void 0&&(this.transmission=t.transmission),t.thickness!==void 0&&(this.thickness=t.thickness),t.attenuationDistance!==void 0&&(this.attenuationDistance=t.attenuationDistance===null?1/0:t.attenuationDistance),t.attenuationColor!==void 0&&this.attenuationColor!==void 0&&this.attenuationColor.setHex(t.attenuationColor),t.anisotropy!==void 0&&(this.anisotropy=t.anisotropy),t.anisotropyRotation!==void 0&&(this.anisotropyRotation=t.anisotropyRotation),t.fog!==void 0&&(this.fog=t.fog),t.flatShading!==void 0&&(this.flatShading=t.flatShading),t.blending!==void 0&&(this.blending=t.blending),t.combine!==void 0&&(this.combine=t.combine),t.side!==void 0&&(this.side=t.side),t.shadowSide!==void 0&&(this.shadowSide=t.shadowSide),t.opacity!==void 0&&(this.opacity=t.opacity),t.transparent!==void 0&&(this.transparent=t.transparent),t.alphaTest!==void 0&&(this.alphaTest=t.alphaTest),t.alphaHash!==void 0&&(this.alphaHash=t.alphaHash),t.depthFunc!==void 0&&(this.depthFunc=t.depthFunc),t.depthTest!==void 0&&(this.depthTest=t.depthTest),t.depthWrite!==void 0&&(this.depthWrite=t.depthWrite),t.colorWrite!==void 0&&(this.colorWrite=t.colorWrite),t.clippingPlanes!==void 0&&(this.clippingPlanes=t.clippingPlanes.map(i=>new Yn().fromJSON(i))),t.clipIntersection!==void 0&&(this.clipIntersection=t.clipIntersection),t.clipShadows!==void 0&&(this.clipShadows=t.clipShadows),t.depthPacking!==void 0&&(this.depthPacking=t.depthPacking),t.blendSrc!==void 0&&(this.blendSrc=t.blendSrc),t.blendDst!==void 0&&(this.blendDst=t.blendDst),t.blendEquation!==void 0&&(this.blendEquation=t.blendEquation),t.blendSrcAlpha!==void 0&&(this.blendSrcAlpha=t.blendSrcAlpha),t.blendDstAlpha!==void 0&&(this.blendDstAlpha=t.blendDstAlpha),t.blendEquationAlpha!==void 0&&(this.blendEquationAlpha=t.blendEquationAlpha),t.blendColor!==void 0&&this.blendColor!==void 0&&this.blendColor.setHex(t.blendColor),t.blendAlpha!==void 0&&(this.blendAlpha=t.blendAlpha),t.stencilWriteMask!==void 0&&(this.stencilWriteMask=t.stencilWriteMask),t.stencilFunc!==void 0&&(this.stencilFunc=t.stencilFunc),t.stencilRef!==void 0&&(this.stencilRef=t.stencilRef),t.stencilFuncMask!==void 0&&(this.stencilFuncMask=t.stencilFuncMask),t.stencilFail!==void 0&&(this.stencilFail=t.stencilFail),t.stencilZFail!==void 0&&(this.stencilZFail=t.stencilZFail),t.stencilZPass!==void 0&&(this.stencilZPass=t.stencilZPass),t.stencilWrite!==void 0&&(this.stencilWrite=t.stencilWrite),t.wireframe!==void 0&&(this.wireframe=t.wireframe),t.wireframeLinewidth!==void 0&&(this.wireframeLinewidth=t.wireframeLinewidth),t.wireframeLinecap!==void 0&&(this.wireframeLinecap=t.wireframeLinecap),t.wireframeLinejoin!==void 0&&(this.wireframeLinejoin=t.wireframeLinejoin),t.rotation!==void 0&&(this.rotation=t.rotation),t.linewidth!==void 0&&(this.linewidth=t.linewidth),t.linecap!==void 0&&(this.linecap=t.linecap),t.linejoin!==void 0&&(this.linejoin=t.linejoin),t.dashSize!==void 0&&(this.dashSize=t.dashSize),t.gapSize!==void 0&&(this.gapSize=t.gapSize),t.scale!==void 0&&(this.scale=t.scale),t.polygonOffset!==void 0&&(this.polygonOffset=t.polygonOffset),t.polygonOffsetFactor!==void 0&&(this.polygonOffsetFactor=t.polygonOffsetFactor),t.polygonOffsetUnits!==void 0&&(this.polygonOffsetUnits=t.polygonOffsetUnits),t.dithering!==void 0&&(this.dithering=t.dithering),t.alphaToCoverage!==void 0&&(this.alphaToCoverage=t.alphaToCoverage),t.premultipliedAlpha!==void 0&&(this.premultipliedAlpha=t.premultipliedAlpha),t.forceSinglePass!==void 0&&(this.forceSinglePass=t.forceSinglePass),t.allowOverride!==void 0&&(this.allowOverride=t.allowOverride),t.visible!==void 0&&(this.visible=t.visible),t.toneMapped!==void 0&&(this.toneMapped=t.toneMapped),t.userData!==void 0&&(this.userData=t.userData),t.vertexColors!==void 0&&(typeof t.vertexColors=="number"?this.vertexColors=t.vertexColors>0:this.vertexColors=t.vertexColors),t.size!==void 0&&(this.size=t.size),t.sizeAttenuation!==void 0&&(this.sizeAttenuation=t.sizeAttenuation),t.map!==void 0&&(this.map=e[t.map]||null),t.matcap!==void 0&&(this.matcap=e[t.matcap]||null),t.alphaMap!==void 0&&(this.alphaMap=e[t.alphaMap]||null),t.bumpMap!==void 0&&(this.bumpMap=e[t.bumpMap]||null),t.bumpScale!==void 0&&(this.bumpScale=t.bumpScale),t.normalMap!==void 0&&(this.normalMap=e[t.normalMap]||null),t.normalMapType!==void 0&&(this.normalMapType=t.normalMapType),t.normalScale!==void 0){let i=t.normalScale;Array.isArray(i)===!1&&(i=[i,i]),this.normalScale=new ft().fromArray(i)}return t.displacementMap!==void 0&&(this.displacementMap=e[t.displacementMap]||null),t.displacementScale!==void 0&&(this.displacementScale=t.displacementScale),t.displacementBias!==void 0&&(this.displacementBias=t.displacementBias),t.roughnessMap!==void 0&&(this.roughnessMap=e[t.roughnessMap]||null),t.metalnessMap!==void 0&&(this.metalnessMap=e[t.metalnessMap]||null),t.emissiveMap!==void 0&&(this.emissiveMap=e[t.emissiveMap]||null),t.emissiveIntensity!==void 0&&(this.emissiveIntensity=t.emissiveIntensity),t.specularMap!==void 0&&(this.specularMap=e[t.specularMap]||null),t.specularIntensityMap!==void 0&&(this.specularIntensityMap=e[t.specularIntensityMap]||null),t.specularColorMap!==void 0&&(this.specularColorMap=e[t.specularColorMap]||null),t.envMap!==void 0&&(this.envMap=e[t.envMap]||null),t.envMapRotation!==void 0&&this.envMapRotation.fromArray(t.envMapRotation),t.envMapIntensity!==void 0&&(this.envMapIntensity=t.envMapIntensity),t.reflectivity!==void 0&&(this.reflectivity=t.reflectivity),t.refractionRatio!==void 0&&(this.refractionRatio=t.refractionRatio),t.lightMap!==void 0&&(this.lightMap=e[t.lightMap]||null),t.lightMapIntensity!==void 0&&(this.lightMapIntensity=t.lightMapIntensity),t.aoMap!==void 0&&(this.aoMap=e[t.aoMap]||null),t.aoMapIntensity!==void 0&&(this.aoMapIntensity=t.aoMapIntensity),t.gradientMap!==void 0&&(this.gradientMap=e[t.gradientMap]||null),t.clearcoatMap!==void 0&&(this.clearcoatMap=e[t.clearcoatMap]||null),t.clearcoatRoughnessMap!==void 0&&(this.clearcoatRoughnessMap=e[t.clearcoatRoughnessMap]||null),t.clearcoatNormalMap!==void 0&&(this.clearcoatNormalMap=e[t.clearcoatNormalMap]||null),t.clearcoatNormalScale!==void 0&&(this.clearcoatNormalScale=new ft().fromArray(t.clearcoatNormalScale)),t.diffuseRoughnessMap!==void 0&&(this.diffuseRoughnessMap=e[t.diffuseRoughnessMap]||null),t.iridescenceMap!==void 0&&(this.iridescenceMap=e[t.iridescenceMap]||null),t.iridescenceThicknessMap!==void 0&&(this.iridescenceThicknessMap=e[t.iridescenceThicknessMap]||null),t.transmissionMap!==void 0&&(this.transmissionMap=e[t.transmissionMap]||null),t.thicknessMap!==void 0&&(this.thicknessMap=e[t.thicknessMap]||null),t.anisotropyMap!==void 0&&(this.anisotropyMap=e[t.anisotropyMap]||null),t.sheenColorMap!==void 0&&(this.sheenColorMap=e[t.sheenColorMap]||null),t.sheenRoughnessMap!==void 0&&(this.sheenRoughnessMap=e[t.sheenRoughnessMap]||null),this}clone(){return new this.constructor().copy(this)}copy(t){this.name=t.name,this.blending=t.blending,this.side=t.side,this.vertexColors=t.vertexColors,this.opacity=t.opacity,this.transparent=t.transparent,this.blendSrc=t.blendSrc,this.blendDst=t.blendDst,this.blendEquation=t.blendEquation,this.blendSrcAlpha=t.blendSrcAlpha,this.blendDstAlpha=t.blendDstAlpha,this.blendEquationAlpha=t.blendEquationAlpha,this.blendColor.copy(t.blendColor),this.blendAlpha=t.blendAlpha,this.depthFunc=t.depthFunc,this.depthTest=t.depthTest,this.depthWrite=t.depthWrite,this.stencilWriteMask=t.stencilWriteMask,this.stencilFunc=t.stencilFunc,this.stencilRef=t.stencilRef,this.stencilFuncMask=t.stencilFuncMask,this.stencilFail=t.stencilFail,this.stencilZFail=t.stencilZFail,this.stencilZPass=t.stencilZPass,this.stencilWrite=t.stencilWrite;let e=t.clippingPlanes,i=null;if(e!==null){let s=e.length;i=new Array(s);for(let r=0;r!==s;++r)i[r]=e[r].clone()}return this.clippingPlanes=i,this.clipIntersection=t.clipIntersection,this.clipShadows=t.clipShadows,this.shadowSide=t.shadowSide,this.colorWrite=t.colorWrite,this.precision=t.precision,this.polygonOffset=t.polygonOffset,this.polygonOffsetFactor=t.polygonOffsetFactor,this.polygonOffsetUnits=t.polygonOffsetUnits,this.dithering=t.dithering,this.alphaTest=t.alphaTest,this.alphaHash=t.alphaHash,this.alphaToCoverage=t.alphaToCoverage,this.premultipliedAlpha=t.premultipliedAlpha,this.forceSinglePass=t.forceSinglePass,this.allowOverride=t.allowOverride,this.visible=t.visible,this.toneMapped=t.toneMapped,this.userData=JSON.parse(JSON.stringify(t.userData)),this}dispose(){this.dispatchEvent({type:"dispose"})}set needsUpdate(t){t===!0&&this.version++}};var wi=new U,Cc=new U,Ga=new U,Va=new U,To=class{constructor(t=new U,e=new U(0,0,-1)){this.origin=t,this.direction=e}set(t,e){return this.origin.copy(t),this.direction.copy(e),this}copy(t){return this.origin.copy(t.origin),this.direction.copy(t.direction),this}at(t,e){return e.copy(this.origin).addScaledVector(this.direction,t)}lookAt(t){return this.direction.copy(t).sub(this.origin).normalize(),this}recast(t){return this.origin.copy(this.at(t,wi)),this}closestPointToPoint(t,e){e.subVectors(t,this.origin);let i=e.dot(this.direction);return i<0?e.copy(this.origin):e.copy(this.origin).addScaledVector(this.direction,i)}distanceToPoint(t){return Math.sqrt(this.distanceSqToPoint(t))}distanceSqToPoint(t){let e=wi.subVectors(t,this.origin).dot(this.direction);return e<0?this.origin.distanceToSquared(t):(wi.copy(this.origin).addScaledVector(this.direction,e),wi.distanceToSquared(t))}distanceSqToSegment(t,e,i,s){Cc.copy(t).add(e).multiplyScalar(.5),Ga.copy(e).sub(t).normalize(),Va.copy(this.origin).sub(Cc);let r=t.distanceTo(e)*.5,a=-this.direction.dot(Ga),o=Va.dot(this.direction),l=-Va.dot(Ga),c=Va.lengthSq(),h=Math.abs(1-a*a),d,u,p,g;if(h>0)if(d=a*l-o,u=a*o-l,g=r*h,d>=0)if(u>=-g)if(u<=g){let v=1/h;d*=v,u*=v,p=d*(d+a*u+2*o)+u*(a*d+u+2*l)+c}else u=r,d=Math.max(0,-(a*u+o)),p=-d*d+u*(u+2*l)+c;else u=-r,d=Math.max(0,-(a*u+o)),p=-d*d+u*(u+2*l)+c;else u<=-g?(d=Math.max(0,-(-a*r+o)),u=d>0?-r:Math.min(Math.max(-r,-l),r),p=-d*d+u*(u+2*l)+c):u<=g?(d=0,u=Math.min(Math.max(-r,-l),r),p=u*(u+2*l)+c):(d=Math.max(0,-(a*r+o)),u=d>0?r:Math.min(Math.max(-r,-l),r),p=-d*d+u*(u+2*l)+c);else u=a>0?-r:r,d=Math.max(0,-(a*u+o)),p=-d*d+u*(u+2*l)+c;return i&&i.copy(this.origin).addScaledVector(this.direction,d),s&&s.copy(Cc).addScaledVector(Ga,u),p}intersectSphere(t,e){if(t.radius<0)return null;wi.subVectors(t.center,this.origin);let i=wi.dot(this.direction),s=wi.dot(wi)-i*i,r=t.radius*t.radius;if(s>r)return null;let a=Math.sqrt(r-s),o=i-a,l=i+a;return l<0?null:o<0?this.at(l,e):this.at(o,e)}intersectsSphere(t){return t.radius<0?!1:this.distanceSqToPoint(t.center)<=t.radius*t.radius}distanceToPlane(t){let e=t.normal.dot(this.direction);if(e===0)return t.distanceToPoint(this.origin)===0?0:null;let i=-(this.origin.dot(t.normal)+t.constant)/e;return i>=0?i:null}intersectPlane(t,e){let i=this.distanceToPlane(t);return i===null?null:this.at(i,e)}intersectsPlane(t){let e=t.distanceToPoint(this.origin);return e===0||t.normal.dot(this.direction)*e<0}intersectBox(t,e){let i,s,r,a,o,l,c=1/this.direction.x,h=1/this.direction.y,d=1/this.direction.z,u=this.origin;return c>=0?(i=(t.min.x-u.x)*c,s=(t.max.x-u.x)*c):(i=(t.max.x-u.x)*c,s=(t.min.x-u.x)*c),h>=0?(r=(t.min.y-u.y)*h,a=(t.max.y-u.y)*h):(r=(t.max.y-u.y)*h,a=(t.min.y-u.y)*h),i>a||r>s||((r>i||isNaN(i))&&(i=r),(a<s||isNaN(s))&&(s=a),d>=0?(o=(t.min.z-u.z)*d,l=(t.max.z-u.z)*d):(o=(t.max.z-u.z)*d,l=(t.min.z-u.z)*d),i>l||o>s)||((o>i||i!==i)&&(i=o),(l<s||s!==s)&&(s=l),s<0)?null:this.at(i>=0?i:s,e)}intersectsBox(t){return this.intersectBox(t,wi)!==null}intersectTriangle(t,e,i,s,r){let a=this.origin,o=this.direction,l=o.x,c=o.y,h=o.z,d=t.x-a.x,u=t.y-a.y,p=t.z-a.z,g=e.x-a.x,v=e.y-a.y,m=e.z-a.z,_=i.x-a.x,b=i.y-a.y,C=i.z-a.z,T=Math.abs(l),A=Math.abs(c),S=Math.abs(h),x,w,N,P,B,V,F,W,q,nt,X,lt;if(T>=A&&T>=S?(N=l,V=d,q=g,lt=_,l>=0?(x=c,w=h,P=u,B=p,F=v,W=m,nt=b,X=C):(x=h,w=c,P=p,B=u,F=m,W=v,nt=C,X=b)):A>=S?(N=c,V=u,q=v,lt=b,c>=0?(x=h,w=l,P=p,B=d,F=m,W=g,nt=C,X=_):(x=l,w=h,P=d,B=p,F=g,W=m,nt=_,X=C)):(N=h,V=p,q=m,lt=C,h>=0?(x=l,w=c,P=d,B=u,F=g,W=v,nt=_,X=b):(x=c,w=l,P=u,B=d,F=v,W=g,nt=b,X=_)),N===0)return null;let Q=x/N,rt=w/N,bt=1/N,Pt=P-Q*V,Ht=B-rt*V,it=F-Q*q,Et=W-rt*q,Ft=nt-Q*lt,Wt=X-rt*lt,Mt=Ft*Et-Wt*it,Gt=Pt*Wt-Ht*Ft,Ae=it*Ht-Et*Pt;if(s){if(Mt<0||Gt<0||Ae<0)return null}else if((Mt<0||Gt<0||Ae<0)&&(Mt>0||Gt>0||Ae>0))return null;let qt=Mt+Gt+Ae;if(qt===0)return null;let ne=bt*(Mt*V+Gt*q+Ae*lt);return(qt>0?ne<0:ne>0)?null:this.at(ne/qt,r)}applyMatrix4(t){return this.origin.applyMatrix4(t),this.direction.transformDirection(t),this}equals(t){return t.origin.equals(this.origin)&&t.direction.equals(this.direction)}clone(){return new this.constructor().copy(this)}},qs=class extends Gi{constructor(t){super(),this.isMeshBasicMaterial=!0,this.type="MeshBasicMaterial",this.color=new ae(16777215),this.map=null,this.lightMap=null,this.lightMapIntensity=1,this.aoMap=null,this.aoMapIntensity=1,this.specularMap=null,this.alphaMap=null,this.envMap=null,this.envMapRotation=new Ei,this.combine=$c,this.reflectivity=1,this.refractionRatio=.98,this.wireframe=!1,this.wireframeLinewidth=1,this.wireframeLinecap="round",this.wireframeLinejoin="round",this.fog=!0,this.setValues(t)}copy(t){return super.copy(t),this.color.copy(t.color),this.map=t.map,this.lightMap=t.lightMap,this.lightMapIntensity=t.lightMapIntensity,this.aoMap=t.aoMap,this.aoMapIntensity=t.aoMapIntensity,this.specularMap=t.specularMap,this.alphaMap=t.alphaMap,this.envMap=t.envMap,this.envMapRotation.copy(t.envMapRotation),this.combine=t.combine,this.reflectivity=t.reflectivity,this.refractionRatio=t.refractionRatio,this.wireframe=t.wireframe,this.wireframeLinewidth=t.wireframeLinewidth,this.wireframeLinecap=t.wireframeLinecap,this.wireframeLinejoin=t.wireframeLinejoin,this.fog=t.fog,this}},Au=new ge,ns=new To,Ha=new ki,Eu=new U,Wa=new U,Xa=new U,qa=new U,Cu=new U,Ru=new U,Iu=new U,Ya=new ft,Za=new ft,Ka=new ft,Rc=new De,$a=new De,Pu=new U,Ja=new U,xe=class extends Cn{constructor(t=new Ye,e=new qs){super(),this.isMesh=!0,this.type="Mesh",this.geometry=t,this.material=e,this.morphTargetDictionary=void 0,this.morphTargetInfluences=void 0,this.count=1,this.updateMorphTargets()}copy(t,e){return super.copy(t,e),t.morphTargetInfluences!==void 0?this.morphTargetInfluences=t.morphTargetInfluences.slice():this.morphTargetInfluences=void 0,t.morphTargetDictionary!==void 0?this.morphTargetDictionary=Object.assign({},t.morphTargetDictionary):this.morphTargetDictionary=void 0,this.material=Array.isArray(t.material)?t.material.slice():t.material,this.geometry=t.geometry,this.count=t.count,this}updateMorphTargets(){let e=this.geometry.morphAttributes,i=Object.keys(e);if(i.length>0){let s=e[i[0]];if(s!==void 0){this.morphTargetInfluences=[],this.morphTargetDictionary={};for(let r=0,a=s.length;r<a;r++){let o=s[r].name||String(r);this.morphTargetInfluences.push(0),this.morphTargetDictionary[o]=r}}}}getVertexPosition(t,e){return this.getVertexAttribute("position",t,e)}getVertexAttribute(t,e,i){let s=this.geometry,r=s.attributes[t],a=s.morphAttributes[t],o=s.morphTargetsRelative;i.fromBufferAttribute(r,e);let l=this.morphTargetInfluences;if(a&&l){$a.setScalar(0);for(let c=0,h=a.length;c<h;c++){let d=l[c];d!==0&&(Rc.fromBufferAttribute(a[c],e),o?$a.addScaledVector(Rc,d):$a.addScaledVector(Rc.sub(i),d))}i.add($a)}return i}intersectsFrustum(t){return t.intersectsObject(this)}raycast(t,e){let i=this.geometry,s=this.material,r=this.matrixWorld;s!==void 0&&(i.boundingSphere===null&&i.computeBoundingSphere(),Ha.copy(i.boundingSphere),Ha.applyMatrix4(r),ns.copy(t.ray).recast(t.near),!(Ha.containsPoint(ns.origin)===!1&&(ns.intersectSphere(Ha,Eu)===null||ns.origin.distanceToSquared(Eu)>(t.far-t.near)**2))&&(Au.copy(r).invert(),ns.copy(t.ray).applyMatrix4(Au),!(i.boundingBox!==null&&ns.intersectsBox(i.boundingBox)===!1)&&this._computeIntersections(t,e,ns)))}_computeIntersections(t,e,i){let s,r=this.geometry,a=this.material,o=r.index,l=r.attributes.position,c=r.attributes.uv,h=r.attributes.uv1,d=r.attributes.normal,u=r.groups,p=r.drawRange;if(o!==null)if(Array.isArray(a))for(let g=0,v=u.length;g<v;g++){let m=u[g],_=a[m.materialIndex],b=Math.max(m.start,p.start),C=Math.min(o.count,Math.min(m.start+m.count,p.start+p.count));for(let T=b,A=C;T<A;T+=3){let S=o.getX(T),x=o.getX(T+1),w=o.getX(T+2);s=Qa(this,_,t,i,c,h,d,S,x,w),s&&(s.faceIndex=Math.floor(T/3),s.face.materialIndex=m.materialIndex,e.push(s))}}else{let g=Math.max(0,p.start),v=Math.min(o.count,p.start+p.count);for(let m=g,_=v;m<_;m+=3){let b=o.getX(m),C=o.getX(m+1),T=o.getX(m+2);s=Qa(this,a,t,i,c,h,d,b,C,T),s&&(s.faceIndex=Math.floor(m/3),e.push(s))}}else if(l!==void 0)if(Array.isArray(a))for(let g=0,v=u.length;g<v;g++){let m=u[g],_=a[m.materialIndex],b=Math.max(m.start,p.start),C=Math.min(l.count,Math.min(m.start+m.count,p.start+p.count));for(let T=b,A=C;T<A;T+=3){let S=T,x=T+1,w=T+2;s=Qa(this,_,t,i,c,h,d,S,x,w),s&&(s.faceIndex=Math.floor(T/3),s.face.materialIndex=m.materialIndex,e.push(s))}}else{let g=Math.max(0,p.start),v=Math.min(l.count,p.start+p.count);for(let m=g,_=v;m<_;m+=3){let b=m,C=m+1,T=m+2;s=Qa(this,a,t,i,c,h,d,b,C,T),s&&(s.faceIndex=Math.floor(m/3),e.push(s))}}}};function Dp(n,t,e,i,s,r,a,o){let l;if(t.side===rn?l=i.intersectTriangle(a,r,s,!0,o):l=i.intersectTriangle(s,r,a,t.side===Yi,o),l===null)return null;Ja.copy(o),Ja.applyMatrix4(n.matrixWorld);let c=e.ray.origin.distanceTo(Ja);return c<e.near||c>e.far?null:{distance:c,point:Ja.clone(),object:n}}function Qa(n,t,e,i,s,r,a,o,l,c){n.getVertexAttribute("position",o,Wa),n.getVertexAttribute("position",l,Xa),n.getVertexAttribute("position",c,qa);let h=Dp(n,t,e,i,Wa,Xa,qa,Pu);if(h){let d=new U;Nr.getBarycoord(Pu,Wa,Xa,qa,d),s&&(n.getVertexAttribute("uv",o,Ya),n.getVertexAttribute("uv",l,Za),n.getVertexAttribute("uv",c,Ka),h.uv=new ft().addScaledVector(Ya,d.x).addScaledVector(Za,d.y).addScaledVector(Ka,d.z)),r&&(n.getVertexAttribute("uv1",o,Ya),n.getVertexAttribute("uv1",l,Za),n.getVertexAttribute("uv1",c,Ka),h.uv1=new ft().addScaledVector(Ya,d.x).addScaledVector(Za,d.y).addScaledVector(Ka,d.z)),a&&(n.getVertexAttribute("normal",o,Cu),n.getVertexAttribute("normal",l,Ru),n.getVertexAttribute("normal",c,Iu),h.normal=new U().addScaledVector(Cu,d.x).addScaledVector(Ru,d.y).addScaledVector(Iu,d.z),h.normal.dot(i.direction)>0&&h.normal.multiplyScalar(-1));let u={a:o,b:l,c,normal:new U,materialIndex:0};Nr.getNormal(Wa,Xa,qa,u.normal),h.face=u,h.barycoord=d}return h}var Ur=class extends yn{constructor(t=null,e=1,i=1,s,r,a,o,l,c=Ge,h=Ge,d,u){super(null,a,o,l,c,h,s,r,d,u),this.isDataTexture=!0,this.image={data:t,width:e,height:i},this.generateMipmaps=!1,this.flipY=!1,this.unpackAlignment=1}};var Ys=class extends Ke{constructor(t,e,i,s=1){super(t,e,i),this.isInstancedBufferAttribute=!0,this.meshPerAttribute=s}copy(t){return super.copy(t),this.meshPerAttribute=t.meshPerAttribute,this}toJSON(){let t=super.toJSON();return t.meshPerAttribute=this.meshPerAttribute,t.isInstancedBufferAttribute=!0,t}},Ps=new ge,Lu=new ge,ja=[],Du=new Rn,Np=new ge,br=new xe,Tr=new ki,Vi=class extends xe{constructor(t,e,i){super(t,e),this.isInstancedMesh=!0,this.instanceMatrix=new Ys(new Float32Array(i*16),16),this.instanceColor=null,this.morphTexture=null,this.previousMorphTexture=null,this.count=i,this.boundingBox=null,this.boundingSphere=null;for(let s=0;s<i;s++)this.setMatrixAt(s,Np)}computeBoundingBox(){let t=this.geometry,e=this.count;this.boundingBox===null&&(this.boundingBox=new Rn),t.boundingBox===null&&t.computeBoundingBox(),this.boundingBox.makeEmpty();for(let i=0;i<e;i++)this.getMatrixAt(i,Ps),Du.copy(t.boundingBox).applyMatrix4(Ps),this.boundingBox.union(Du)}computeBoundingSphere(){let t=this.geometry,e=this.count;this.boundingSphere===null&&(this.boundingSphere=new ki),t.boundingSphere===null&&t.computeBoundingSphere(),this.boundingSphere.makeEmpty();for(let i=0;i<e;i++)this.getMatrixAt(i,Ps),Tr.copy(t.boundingSphere).applyMatrix4(Ps),this.boundingSphere.union(Tr)}copy(t,e){return super.copy(t,e),this.instanceMatrix.copy(t.instanceMatrix),this.morphTexture=t.morphTexture!==null?t.morphTexture.clone():null,this.instanceColor=t.instanceColor!==null?t.instanceColor.clone():null,this.count=t.count,this.boundingBox=t.boundingBox!==null?t.boundingBox.clone():null,this.boundingSphere=t.boundingSphere!==null?t.boundingSphere.clone():null,this}getColorAt(t,e){return this.instanceColor===null?e.setRGB(1,1,1):e.fromArray(this.instanceColor.array,t*3)}getMatrixAt(t,e){return e.fromArray(this.instanceMatrix.array,t*16)}getMorphAt(t,e){let i=e.morphTargetInfluences,s=this.morphTexture.source.data.data,r=i.length+1,a=t*r+1;for(let o=0;o<i.length;o++)i[o]=s[a+o]}raycast(t,e){let i=this.matrixWorld,s=this.count;if(br.geometry=this.geometry,br.material=this.material,br.material!==void 0&&(this.boundingSphere===null&&this.computeBoundingSphere(),Tr.copy(this.boundingSphere),Tr.applyMatrix4(i),t.ray.intersectsSphere(Tr)!==!1))for(let r=0;r<s;r++){this.getMatrixAt(r,Ps),Lu.multiplyMatrices(i,Ps),br.matrixWorld=Lu,br.raycast(t,ja);for(let a=0,o=ja.length;a<o;a++){let l=ja[a];l.instanceId=r,l.object=this,e.push(l)}ja.length=0}}setColorAt(t,e){return this.instanceColor===null&&(this.instanceColor=new Ys(new Float32Array(this.instanceMatrix.count*3).fill(1),3)),e.toArray(this.instanceColor.array,t*3),this}setMatrixAt(t,e){return e.toArray(this.instanceMatrix.array,t*16),this}setMorphAt(t,e){let i=e.morphTargetInfluences,s=i.length+1;this.morphTexture===null&&(this.morphTexture=new Ur(new Float32Array(s*this.count),s,this.count,$o,un));let r=this.morphTexture.source.data.data,a=0;for(let c=0;c<i.length;c++)a+=i[c];let o=this.geometry.morphTargetsRelative?1:1-a,l=s*t;return r[l]=o,r.set(i,l+1),this}updateMorphTargets(){}dispose(){super.dispose(),this.instanceMatrix.dispose(),this.instanceColor!==null&&this.instanceColor.dispose(),this.morphTexture!==null&&(this.morphTexture.dispose(),this.morphTexture=null),this.previousMorphTexture!==null&&(this.previousMorphTexture.dispose(),this.previousMorphTexture=null)}},is=new ki,Up=new ft(.5,.5),to=new U,Hi=class{constructor(t=new Yn,e=new Yn,i=new Yn,s=new Yn,r=new Yn,a=new Yn){this.planes=[t,e,i,s,r,a]}set(t,e,i,s,r,a){let o=this.planes;return o[0].copy(t),o[1].copy(e),o[2].copy(i),o[3].copy(s),o[4].copy(r),o[5].copy(a),this}copy(t){let e=this.planes;for(let i=0;i<6;i++)e[i].copy(t.planes[i]);return this}setFromProjectionMatrix(t,e=On,i=!1){let s=this.planes,r=t.elements,a=r[0],o=r[1],l=r[2],c=r[3],h=r[4],d=r[5],u=r[6],p=r[7],g=r[8],v=r[9],m=r[10],_=r[11],b=r[12],C=r[13],T=r[14],A=r[15];if(s[0].setComponents(c-a,p-h,_-g,A-b).normalize(),s[1].setComponents(c+a,p+h,_+g,A+b).normalize(),s[2].setComponents(c+o,p+d,_+v,A+C).normalize(),s[3].setComponents(c-o,p-d,_-v,A-C).normalize(),i)s[4].setComponents(l,u,m,T).normalize(),s[5].setComponents(c-l,p-u,_-m,A-T).normalize();else if(s[4].setComponents(c-l,p-u,_-m,A-T).normalize(),e===On)s[5].setComponents(c+l,p+u,_+m,A+T).normalize();else if(e===zs)s[5].setComponents(l,u,m,T).normalize();else throw new Error("THREE.Frustum.setFromProjectionMatrix(): Invalid coordinate system: "+e);return this}intersectsObject(t){if(t.boundingSphere!==void 0)t.boundingSphere===null&&t.computeBoundingSphere(),is.copy(t.boundingSphere).applyMatrix4(t.matrixWorld);else{let e=t.geometry;e.boundingSphere===null&&e.computeBoundingSphere(),is.copy(e.boundingSphere).applyMatrix4(t.matrixWorld)}return this.intersectsSphere(is)}intersectsSprite(t){is.center.set(0,0,0);let e=Up.distanceTo(t.center);return is.radius=.7071067811865476+e,is.applyMatrix4(t.matrixWorld),this.intersectsSphere(is)}intersectsSphere(t){let e=this.planes,i=t.center,s=-t.radius;for(let r=0;r<6;r++)if(e[r].distanceToPoint(i)<s)return!1;return!0}intersectsBox(t){let e=this.planes;for(let i=0;i<6;i++){let s=e[i];if(to.x=s.normal.x>0?t.max.x:t.min.x,to.y=s.normal.y>0?t.max.y:t.min.y,to.z=s.normal.z>0?t.max.z:t.min.z,s.distanceToPoint(to)<0)return!1}return!0}containsPoint(t){let e=this.planes;for(let i=0;i<6;i++)if(e[i].distanceToPoint(t)<0)return!1;return!0}clone(){return new this.constructor().copy(this)}},Nu=new ge,wo=class n{constructor(){this.coordinateSystem=On,this._frustums=[],this._count=0}setFromArrayCamera(t){let e=t.cameras,i=this._frustums;for(let s=0;s<e.length;s++){let r=e[s];Nu.multiplyMatrices(r.projectionMatrix,r.matrixWorldInverse),i[s]===void 0&&(i[s]=new Hi),i[s].setFromProjectionMatrix(Nu,r.coordinateSystem,r.reversedDepth)}return this._count=e.length,this}getFrustum(t){return this._frustums[t]}intersectsObject(t){let e=this._frustums;for(let i=0;i<this._count;i++)if(e[i].intersectsObject(t))return!0;return!1}intersectsSprite(t){let e=this._frustums;for(let i=0;i<this._count;i++)if(e[i].intersectsSprite(t))return!0;return!1}intersectsSphere(t){let e=this._frustums;for(let i=0;i<this._count;i++)if(e[i].intersectsSphere(t))return!0;return!1}intersectsBox(t){let e=this._frustums;for(let i=0;i<this._count;i++)if(e[i].intersectsBox(t))return!0;return!1}containsPoint(t){let e=this._frustums;for(let i=0;i<this._count;i++)if(e[i].containsPoint(t))return!0;return!1}copy(t){this.coordinateSystem=t.coordinateSystem;let e=this._frustums,i=t._frustums;for(let s=0;s<t._count;s++)e[s]===void 0&&(e[s]=new Hi),e[s].copy(i[s]);return this._count=t._count,this}clone(){return new n().copy(this)}};var Fr=class extends yn{constructor(t=[],e=Pi,i,s,r,a,o,l,c,h){super(t,e,i,s,r,a,o,l,c,h),this.isCubeTexture=!0,this.flipY=!1}get images(){return this.image}set images(t){this.image=t}};var Zn=class extends yn{constructor(t,e,i=$n,s,r,a,o=Ge,l=Ge,c,h=ai,d=1){if(h!==ai&&h!==hi)throw new Error("THREE.DepthTexture: format must be either THREE.DepthFormat or THREE.DepthStencilFormat");let u={width:t,height:e,depth:d};super(u,s,r,a,o,l,h,i,c),this.isDepthTexture=!0,this.flipY=!1,this.generateMipmaps=!1,this.compareFunction=null}copy(t){return super.copy(t),this.source=new Vs(Object.assign({},t.image)),this.compareFunction=t.compareFunction,this}toJSON(t){let e=super.toJSON(t);return e.compareFunction=this.compareFunction,e}},Or=class extends Zn{constructor(t,e=$n,i=Pi,s,r,a=Ge,o=Ge,l,c=ai){let h={width:t,height:t,depth:1},d=[h,h,h,h,h,h];super(t,t,e,i,s,r,a,o,l,c),this.image=d,this.isCubeDepthTexture=!0,this.isCubeTexture=!0}get images(){return this.image}set images(t){this.image=t}},Br=class extends yn{constructor(t=null){super(),this.sourceTexture=t,this.isExternalTexture=!0}copy(t){return super.copy(t),this.sourceTexture=t.sourceTexture,this}},In=class n extends Ye{constructor(t=1,e=1,i=1,s=1,r=1,a=1){super(),this.type="BoxGeometry",this.parameters={width:t,height:e,depth:i,widthSegments:s,heightSegments:r,depthSegments:a};let o=this;s=Math.floor(s),r=Math.floor(r),a=Math.floor(a);let l=[],c=[],h=[],d=[],u=0,p=0;g("z","y","x",-1,-1,i,e,t,a,r,0),g("z","y","x",1,-1,i,e,-t,a,r,1),g("x","z","y",1,1,t,i,e,s,a,2),g("x","z","y",1,-1,t,i,-e,s,a,3),g("x","y","z",1,-1,t,e,i,s,r,4),g("x","y","z",-1,-1,t,e,-i,s,r,5),this.setIndex(l),this.setAttribute("position",new pe(c,3)),this.setAttribute("normal",new pe(h,3)),this.setAttribute("uv",new pe(d,2));function g(v,m,_,b,C,T,A,S,x,w,N){let P=T/x,B=A/w,V=T/2,F=A/2,W=S/2,q=x+1,nt=w+1,X=0,lt=0,Q=new U;for(let rt=0;rt<nt;rt++){let bt=rt*B-F;for(let Pt=0;Pt<q;Pt++){let Ht=Pt*P-V;Q[v]=Ht*b,Q[m]=bt*C,Q[_]=W,c.push(Q.x,Q.y,Q.z),Q[v]=0,Q[m]=0,Q[_]=S>0?1:-1,h.push(Q.x,Q.y,Q.z),d.push(Pt/x),d.push(1-rt/w),X+=1}}for(let rt=0;rt<w;rt++)for(let bt=0;bt<x;bt++){let Pt=u+bt+q*rt,Ht=u+bt+q*(rt+1),it=u+(bt+1)+q*(rt+1),Et=u+(bt+1)+q*rt;l.push(Pt,Ht,Et),l.push(Ht,it,Et),lt+=6}o.addGroup(p,lt,N),p+=lt,u+=X}}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.width,t.height,t.depth,t.widthSegments,t.heightSegments,t.depthSegments)}},Ri=class n extends Ye{constructor(t=1,e=1,i=4,s=8,r=1){super(),this.type="CapsuleGeometry",this.parameters={radius:t,height:e,capSegments:i,radialSegments:s,heightSegments:r},e=Math.max(0,e),i=Math.max(1,Math.floor(i)),s=Math.max(3,Math.floor(s)),r=Math.max(1,Math.floor(r));let a=[],o=[],l=[],c=[],h=e/2,d=Math.PI/2*t,u=e,p=2*d+u,g=i*2+r,v=s+1,m=new U,_=new U;for(let b=0;b<=g;b++){let C=0,T=0,A=0,S=0;if(b<=i){let N=b/i,P=N*Math.PI/2;T=-h-t*Math.cos(P),A=t*Math.sin(P),S=-t*Math.cos(P),C=N*d}else if(b<=i+r){let N=(b-i)/r;T=-h+N*e,A=t,S=0,C=d+N*u}else{let N=(b-i-r)/i,P=N*Math.PI/2;T=h+t*Math.sin(P),A=t*Math.cos(P),S=t*Math.sin(P),C=d+u+N*d}let x=Math.max(0,Math.min(1,C/p)),w=0;b===0?w=-.5/s:b===g&&(w=.5/s);for(let N=0;N<=s;N++){let P=N/s,B=P*Math.PI*2,V=Math.sin(B),F=Math.cos(B);_.x=-A*F,_.y=T,_.z=A*V,o.push(_.x,_.y,_.z),m.set(-A*F,S,A*V),m.normalize(),l.push(m.x,m.y,m.z),c.push(P+w,x)}if(b>0){let N=(b-1)*v;for(let P=0;P<s;P++){let B=N+P,V=N+P+1,F=b*v+P,W=b*v+P+1;a.push(B,V,F),a.push(V,W,F)}}}this.setIndex(a),this.setAttribute("position",new pe(o,3)),this.setAttribute("normal",new pe(l,3)),this.setAttribute("uv",new pe(c,2))}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.radius,t.height,t.capSegments,t.radialSegments,t.heightSegments)}},zr=class n extends Ye{constructor(t=1,e=32,i=0,s=Math.PI*2){super(),this.type="CircleGeometry",this.parameters={radius:t,segments:e,thetaStart:i,thetaLength:s},e=Math.max(3,e);let r=[],a=[],o=[],l=[],c=new U,h=new ft;a.push(0,0,0),o.push(0,0,1),l.push(.5,.5);for(let d=0,u=3;d<=e;d++,u+=3){let p=i+d/e*s;c.x=t*Math.cos(p),c.y=t*Math.sin(p),a.push(c.x,c.y,c.z),o.push(0,0,1),h.x=(a[u]/t+1)/2,h.y=(a[u+1]/t+1)/2,l.push(h.x,h.y)}for(let d=1;d<=e;d++)r.push(d,d+1,0);this.setIndex(r),this.setAttribute("position",new pe(a,3)),this.setAttribute("normal",new pe(o,3)),this.setAttribute("uv",new pe(l,2))}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.radius,t.segments,t.thetaStart,t.thetaLength)}},Kn=class n extends Ye{constructor(t=1,e=1,i=1,s=32,r=1,a=!1,o=0,l=Math.PI*2){super(),this.type="CylinderGeometry",this.parameters={radiusTop:t,radiusBottom:e,height:i,radialSegments:s,heightSegments:r,openEnded:a,thetaStart:o,thetaLength:l};let c=this;s=Math.floor(s),r=Math.floor(r);let h=[],d=[],u=[],p=[],g=0,v=[],m=i/2,_=0;b(),a===!1&&(t>0&&C(!0),e>0&&C(!1)),this.setIndex(h),this.setAttribute("position",new pe(d,3)),this.setAttribute("normal",new pe(u,3)),this.setAttribute("uv",new pe(p,2));function b(){let T=new U,A=new U,S=0,x=(e-t)/i;for(let w=0;w<=r;w++){let N=[],P=w/r,B=P*(e-t)+t;for(let V=0;V<=s;V++){let F=V/s,W=F*l+o,q=Math.sin(W),nt=Math.cos(W);A.x=B*q,A.y=-P*i+m,A.z=B*nt,d.push(A.x,A.y,A.z),T.set(q,x,nt).normalize(),u.push(T.x,T.y,T.z),p.push(F,1-P),N.push(g++)}v.push(N)}for(let w=0;w<s;w++)for(let N=0;N<r;N++){let P=v[N][w],B=v[N+1][w],V=v[N+1][w+1],F=v[N][w+1];(t>0||N!==0)&&(h.push(P,B,F),S+=3),(e>0||N!==r-1)&&(h.push(B,V,F),S+=3)}c.addGroup(_,S,0),_+=S}function C(T){let A=g,S=new ft,x=new U,w=0,N=T===!0?t:e,P=T===!0?1:-1;for(let V=1;V<=s;V++)d.push(0,m*P,0),u.push(0,P,0),p.push(.5,.5),g++;let B=g;for(let V=0;V<=s;V++){let W=V/s*l+o,q=Math.cos(W),nt=Math.sin(W);x.x=N*nt,x.y=m*P,x.z=N*q,d.push(x.x,x.y,x.z),u.push(0,P,0),S.x=q*.5+.5,S.y=nt*.5*P+.5,p.push(S.x,S.y),g++}for(let V=0;V<s;V++){let F=A+V,W=B+V;T===!0?h.push(W,W+1,F):h.push(W+1,W,F),w+=3}c.addGroup(_,w,T===!0?1:2),_+=w}}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.radiusTop,t.radiusBottom,t.height,t.radialSegments,t.heightSegments,t.openEnded,t.thetaStart,t.thetaLength)}};var Pn=class{constructor(){this.type="Curve",this.arcLengthDivisions=200,this.needsUpdate=!1,this.cacheArcLengths=null}getPoint(){Jt("Curve: .getPoint() not implemented.")}getPointAt(t,e){let i=this.getUtoTmapping(t);return this.getPoint(i,e)}getPoints(t=5){let e=[];for(let i=0;i<=t;i++)e.push(this.getPoint(i/t));return e}getSpacedPoints(t=5){let e=[];for(let i=0;i<=t;i++)e.push(this.getPointAt(i/t));return e}getLength(){let t=this.getLengths();return t[t.length-1]}getLengths(t=this.arcLengthDivisions){if(this.cacheArcLengths&&this.cacheArcLengths.length===t+1&&!this.needsUpdate)return this.cacheArcLengths;this.needsUpdate=!1;let e=[],i,s=this.getPoint(0),r=0;e.push(0);for(let a=1;a<=t;a++)i=this.getPoint(a/t),r+=i.distanceTo(s),e.push(r),s=i;return this.cacheArcLengths=e,e}updateArcLengths(){this.needsUpdate=!0,this.getLengths()}getUtoTmapping(t,e=null){let i=this.getLengths(),s=0,r=i.length,a;e?a=e:a=t*i[r-1];let o=0,l=r-1,c;for(;o<=l;)if(s=Math.floor(o+(l-o)/2),c=i[s]-a,c<0)o=s+1;else if(c>0)l=s-1;else{l=s;break}if(s=l,i[s]===a)return s/(r-1);let h=i[s],u=i[s+1]-h,p=(a-h)/u;return(s+p)/(r-1)}getTangent(t,e){let s=t-1e-4,r=t+1e-4;s<0&&(s=0),r>1&&(r=1);let a=this.getPoint(s),o=this.getPoint(r),l=e||(a.isVector2?new ft:new U);return l.copy(o).sub(a).normalize(),l}getTangentAt(t,e){let i=this.getUtoTmapping(t);return this.getTangent(i,e)}computeFrenetFrames(t,e=!1){let i=new U,s=[],r=[],a=[],o=new U,l=new ge;for(let p=0;p<=t;p++){let g=p/t;s[p]=this.getTangentAt(g,new U)}r[0]=new U,a[0]=new U;let c=Number.MAX_VALUE,h=Math.abs(s[0].x),d=Math.abs(s[0].y),u=Math.abs(s[0].z);h<=c&&(c=h,i.set(1,0,0)),d<=c&&(c=d,i.set(0,1,0)),u<=c&&i.set(0,0,1),o.crossVectors(s[0],i).normalize(),r[0].crossVectors(s[0],o),a[0].crossVectors(s[0],r[0]);for(let p=1;p<=t;p++){if(r[p]=r[p-1].clone(),a[p]=a[p-1].clone(),o.crossVectors(s[p-1],s[p]),o.length()>Number.EPSILON){o.normalize();let g=Math.acos(fe(s[p-1].dot(s[p]),-1,1));r[p].applyMatrix4(l.makeRotationAxis(o,g))}a[p].crossVectors(s[p],r[p])}if(e===!0){let p=Math.acos(fe(r[0].dot(r[t]),-1,1));p/=t,s[0].dot(o.crossVectors(r[0],r[t]))>0&&(p=-p);for(let g=1;g<=t;g++)r[g].applyMatrix4(l.makeRotationAxis(s[g],p*g)),a[g].crossVectors(s[g],r[g])}return{tangents:s,normals:r,binormals:a}}clone(){return new this.constructor().copy(this)}copy(t){return this.arcLengthDivisions=t.arcLengthDivisions,this.cacheArcLengths=null,this}toJSON(){let t={metadata:{version:4.7,type:"Curve",generator:"Curve.toJSON"}};return t.arcLengthDivisions=this.arcLengthDivisions,t.type=this.type,t}fromJSON(t){return this.arcLengthDivisions=t.arcLengthDivisions,this.cacheArcLengths=null,this}},Zs=class extends Pn{constructor(t=0,e=0,i=1,s=1,r=0,a=Math.PI*2,o=!1,l=0){super(),this.isEllipseCurve=!0,this.type="EllipseCurve",this.aX=t,this.aY=e,this.xRadius=i,this.yRadius=s,this.aStartAngle=r,this.aEndAngle=a,this.aClockwise=o,this.aRotation=l}getPoint(t,e=new ft){let i=e,s=Math.PI*2,r=this.aEndAngle-this.aStartAngle,a=Math.abs(r)<Number.EPSILON;for(;r<0;)r+=s;for(;r>s;)r-=s;r<Number.EPSILON&&(a?r=0:r=s),this.aClockwise===!0&&!a&&(r===s?r=-s:r=r-s);let o=this.aStartAngle+t*r,l=this.aX+this.xRadius*Math.cos(o),c=this.aY+this.yRadius*Math.sin(o);if(this.aRotation!==0){let h=Math.cos(this.aRotation),d=Math.sin(this.aRotation),u=l-this.aX,p=c-this.aY;l=u*h-p*d+this.aX,c=u*d+p*h+this.aY}return i.set(l,c)}copy(t){return super.copy(t),this.aX=t.aX,this.aY=t.aY,this.xRadius=t.xRadius,this.yRadius=t.yRadius,this.aStartAngle=t.aStartAngle,this.aEndAngle=t.aEndAngle,this.aClockwise=t.aClockwise,this.aRotation=t.aRotation,this}toJSON(){let t=super.toJSON();return t.aX=this.aX,t.aY=this.aY,t.xRadius=this.xRadius,t.yRadius=this.yRadius,t.aStartAngle=this.aStartAngle,t.aEndAngle=this.aEndAngle,t.aClockwise=this.aClockwise,t.aRotation=this.aRotation,t}fromJSON(t){return super.fromJSON(t),this.aX=t.aX,this.aY=t.aY,this.xRadius=t.xRadius,this.yRadius=t.yRadius,this.aStartAngle=t.aStartAngle,this.aEndAngle=t.aEndAngle,this.aClockwise=t.aClockwise,this.aRotation=t.aRotation,this}},Ao=class extends Zs{constructor(t,e,i,s,r,a){super(t,e,i,i,s,r,a),this.isArcCurve=!0,this.type="ArcCurve"}};function vh(){let n=0,t=0,e=0,i=0;function s(r,a,o,l){n=r,t=o,e=-3*r+3*a-2*o-l,i=2*r-2*a+o+l}return{initCatmullRom:function(r,a,o,l,c){s(a,o,c*(o-r),c*(l-a))},initNonuniformCatmullRom:function(r,a,o,l,c,h,d){let u=(a-r)/c-(o-r)/(c+h)+(o-a)/h,p=(o-a)/h-(l-a)/(h+d)+(l-o)/d;u*=h,p*=h,s(a,o,u,p)},calc:function(r){let a=r*r,o=a*r;return n+t*r+e*a+i*o}}}var Uu=new U,Fu=new U,Ic=new vh,Pc=new vh,Lc=new vh,Ks=class extends Pn{constructor(t=[],e=!1,i="centripetal",s=.5){super(),this.isCatmullRomCurve3=!0,this.type="CatmullRomCurve3",this.points=t,this.closed=e,this.curveType=i,this.tension=s}getPoint(t,e=new U){let i=e,s=this.points,r=s.length,a=(r-(this.closed?0:1))*t,o=Math.floor(a),l=a-o;this.closed?o+=o>0?0:(Math.floor(Math.abs(o)/r)+1)*r:l===0&&o===r-1&&(o=r-2,l=1);let c,h;this.closed||o>0?c=s[(o-1)%r]:(Fu.subVectors(s[0],s[1]).add(s[0]),c=Fu);let d=s[o%r],u=s[(o+1)%r];if(this.closed||o+2<r?h=s[(o+2)%r]:(Uu.subVectors(s[r-1],s[r-2]).add(s[r-1]),h=Uu),this.curveType==="centripetal"||this.curveType==="chordal"){let p=this.curveType==="chordal"?.5:.25,g=Math.pow(c.distanceToSquared(d),p),v=Math.pow(d.distanceToSquared(u),p),m=Math.pow(u.distanceToSquared(h),p);v<1e-4&&(v=1),g<1e-4&&(g=v),m<1e-4&&(m=v),Ic.initNonuniformCatmullRom(c.x,d.x,u.x,h.x,g,v,m),Pc.initNonuniformCatmullRom(c.y,d.y,u.y,h.y,g,v,m),Lc.initNonuniformCatmullRom(c.z,d.z,u.z,h.z,g,v,m)}else this.curveType==="catmullrom"&&(Ic.initCatmullRom(c.x,d.x,u.x,h.x,this.tension),Pc.initCatmullRom(c.y,d.y,u.y,h.y,this.tension),Lc.initCatmullRom(c.z,d.z,u.z,h.z,this.tension));return i.set(Ic.calc(l),Pc.calc(l),Lc.calc(l)),i}copy(t){super.copy(t),this.points=[];for(let e=0,i=t.points.length;e<i;e++){let s=t.points[e];this.points.push(s.clone())}return this.closed=t.closed,this.curveType=t.curveType,this.tension=t.tension,this}toJSON(){let t=super.toJSON();t.points=[];for(let e=0,i=this.points.length;e<i;e++){let s=this.points[e];t.points.push(s.toArray())}return t.closed=this.closed,t.curveType=this.curveType,t.tension=this.tension,t}fromJSON(t){super.fromJSON(t),this.points=[];for(let e=0,i=t.points.length;e<i;e++){let s=t.points[e];this.points.push(new U().fromArray(s))}return this.closed=t.closed,this.curveType=t.curveType,this.tension=t.tension,this}};function Ou(n,t,e,i,s){let r=(i-t)*.5,a=(s-e)*.5,o=n*n,l=n*o;return(2*e-2*i+r+a)*l+(-3*e+3*i-2*r-a)*o+r*n+e}function Fp(n,t){let e=1-n;return e*e*t}function Op(n,t){return 2*(1-n)*n*t}function Bp(n,t){return n*n*t}function Ar(n,t,e,i){return Fp(n,t)+Op(n,e)+Bp(n,i)}function zp(n,t){let e=1-n;return e*e*e*t}function kp(n,t){let e=1-n;return 3*e*e*n*t}function Gp(n,t){return 3*(1-n)*n*n*t}function Vp(n,t){return n*n*n*t}function Er(n,t,e,i,s){return zp(n,t)+kp(n,e)+Gp(n,i)+Vp(n,s)}var kr=class extends Pn{constructor(t=new ft,e=new ft,i=new ft,s=new ft){super(),this.isCubicBezierCurve=!0,this.type="CubicBezierCurve",this.v0=t,this.v1=e,this.v2=i,this.v3=s}getPoint(t,e=new ft){let i=e,s=this.v0,r=this.v1,a=this.v2,o=this.v3;return i.set(Er(t,s.x,r.x,a.x,o.x),Er(t,s.y,r.y,a.y,o.y)),i}copy(t){return super.copy(t),this.v0.copy(t.v0),this.v1.copy(t.v1),this.v2.copy(t.v2),this.v3.copy(t.v3),this}toJSON(){let t=super.toJSON();return t.v0=this.v0.toArray(),t.v1=this.v1.toArray(),t.v2=this.v2.toArray(),t.v3=this.v3.toArray(),t}fromJSON(t){return super.fromJSON(t),this.v0.fromArray(t.v0),this.v1.fromArray(t.v1),this.v2.fromArray(t.v2),this.v3.fromArray(t.v3),this}},Eo=class extends Pn{constructor(t=new U,e=new U,i=new U,s=new U){super(),this.isCubicBezierCurve3=!0,this.type="CubicBezierCurve3",this.v0=t,this.v1=e,this.v2=i,this.v3=s}getPoint(t,e=new U){let i=e,s=this.v0,r=this.v1,a=this.v2,o=this.v3;return i.set(Er(t,s.x,r.x,a.x,o.x),Er(t,s.y,r.y,a.y,o.y),Er(t,s.z,r.z,a.z,o.z)),i}copy(t){return super.copy(t),this.v0.copy(t.v0),this.v1.copy(t.v1),this.v2.copy(t.v2),this.v3.copy(t.v3),this}toJSON(){let t=super.toJSON();return t.v0=this.v0.toArray(),t.v1=this.v1.toArray(),t.v2=this.v2.toArray(),t.v3=this.v3.toArray(),t}fromJSON(t){return super.fromJSON(t),this.v0.fromArray(t.v0),this.v1.fromArray(t.v1),this.v2.fromArray(t.v2),this.v3.fromArray(t.v3),this}},Gr=class extends Pn{constructor(t=new ft,e=new ft){super(),this.isLineCurve=!0,this.type="LineCurve",this.v1=t,this.v2=e}getPoint(t,e=new ft){let i=e;return t===1?i.copy(this.v2):(i.copy(this.v2).sub(this.v1),i.multiplyScalar(t).add(this.v1)),i}getPointAt(t,e){return this.getPoint(t,e)}getTangent(t,e=new ft){return e.subVectors(this.v2,this.v1).normalize()}getTangentAt(t,e){return this.getTangent(t,e)}copy(t){return super.copy(t),this.v1.copy(t.v1),this.v2.copy(t.v2),this}toJSON(){let t=super.toJSON();return t.v1=this.v1.toArray(),t.v2=this.v2.toArray(),t}fromJSON(t){return super.fromJSON(t),this.v1.fromArray(t.v1),this.v2.fromArray(t.v2),this}},Co=class extends Pn{constructor(t=new U,e=new U){super(),this.isLineCurve3=!0,this.type="LineCurve3",this.v1=t,this.v2=e}getPoint(t,e=new U){let i=e;return t===1?i.copy(this.v2):(i.copy(this.v2).sub(this.v1),i.multiplyScalar(t).add(this.v1)),i}getPointAt(t,e){return this.getPoint(t,e)}getTangent(t,e=new U){return e.subVectors(this.v2,this.v1).normalize()}getTangentAt(t,e){return this.getTangent(t,e)}copy(t){return super.copy(t),this.v1.copy(t.v1),this.v2.copy(t.v2),this}toJSON(){let t=super.toJSON();return t.v1=this.v1.toArray(),t.v2=this.v2.toArray(),t}fromJSON(t){return super.fromJSON(t),this.v1.fromArray(t.v1),this.v2.fromArray(t.v2),this}},Vr=class extends Pn{constructor(t=new ft,e=new ft,i=new ft){super(),this.isQuadraticBezierCurve=!0,this.type="QuadraticBezierCurve",this.v0=t,this.v1=e,this.v2=i}getPoint(t,e=new ft){let i=e,s=this.v0,r=this.v1,a=this.v2;return i.set(Ar(t,s.x,r.x,a.x),Ar(t,s.y,r.y,a.y)),i}copy(t){return super.copy(t),this.v0.copy(t.v0),this.v1.copy(t.v1),this.v2.copy(t.v2),this}toJSON(){let t=super.toJSON();return t.v0=this.v0.toArray(),t.v1=this.v1.toArray(),t.v2=this.v2.toArray(),t}fromJSON(t){return super.fromJSON(t),this.v0.fromArray(t.v0),this.v1.fromArray(t.v1),this.v2.fromArray(t.v2),this}},Hr=class extends Pn{constructor(t=new U,e=new U,i=new U){super(),this.isQuadraticBezierCurve3=!0,this.type="QuadraticBezierCurve3",this.v0=t,this.v1=e,this.v2=i}getPoint(t,e=new U){let i=e,s=this.v0,r=this.v1,a=this.v2;return i.set(Ar(t,s.x,r.x,a.x),Ar(t,s.y,r.y,a.y),Ar(t,s.z,r.z,a.z)),i}copy(t){return super.copy(t),this.v0.copy(t.v0),this.v1.copy(t.v1),this.v2.copy(t.v2),this}toJSON(){let t=super.toJSON();return t.v0=this.v0.toArray(),t.v1=this.v1.toArray(),t.v2=this.v2.toArray(),t}fromJSON(t){return super.fromJSON(t),this.v0.fromArray(t.v0),this.v1.fromArray(t.v1),this.v2.fromArray(t.v2),this}},Wr=class extends Pn{constructor(t=[]){super(),this.isSplineCurve=!0,this.type="SplineCurve",this.points=t}getPoint(t,e=new ft){let i=e,s=this.points,r=(s.length-1)*t,a=Math.floor(r),o=r-a,l=s[a===0?a:a-1],c=s[a],h=s[a>s.length-2?s.length-1:a+1],d=s[a>s.length-3?s.length-1:a+2];return i.set(Ou(o,l.x,c.x,h.x,d.x),Ou(o,l.y,c.y,h.y,d.y)),i}copy(t){super.copy(t),this.points=[];for(let e=0,i=t.points.length;e<i;e++){let s=t.points[e];this.points.push(s.clone())}return this}toJSON(){let t=super.toJSON();t.points=[];for(let e=0,i=this.points.length;e<i;e++){let s=this.points[e];t.points.push(s.toArray())}return t}fromJSON(t){super.fromJSON(t),this.points=[];for(let e=0,i=t.points.length;e<i;e++){let s=t.points[e];this.points.push(new ft().fromArray(s))}return this}},Ro=Object.freeze({__proto__:null,ArcCurve:Ao,CatmullRomCurve3:Ks,CubicBezierCurve:kr,CubicBezierCurve3:Eo,EllipseCurve:Zs,LineCurve:Gr,LineCurve3:Co,QuadraticBezierCurve:Vr,QuadraticBezierCurve3:Hr,SplineCurve:Wr}),Io=class extends Pn{constructor(){super(),this.type="CurvePath",this.curves=[],this.autoClose=!1,this.cacheLengths=null}add(t){this.curves.push(t)}closePath(){let t=this.curves[0].getPoint(0),e=this.curves[this.curves.length-1].getPoint(1);if(!t.equals(e)){let i=t.isVector2===!0?"LineCurve":"LineCurve3";this.curves.push(new Ro[i](e,t))}return this}getPoint(t,e){let i=t*this.getLength(),s=this.getCurveLengths(),r=0;for(;r<s.length;){if(s[r]>=i){let a=s[r]-i,o=this.curves[r],l=o.getLength(),c=l===0?0:1-a/l;return o.getPointAt(c,e)}r++}return null}getLength(){let t=this.getCurveLengths();return t[t.length-1]}updateArcLengths(){this.needsUpdate=!0,this.cacheLengths=null,this.getCurveLengths()}getCurveLengths(){if(this.cacheLengths&&this.cacheLengths.length===this.curves.length)return this.cacheLengths;let t=[],e=0;for(let i=0,s=this.curves.length;i<s;i++)e+=this.curves[i].getLength(),t.push(e);return this.cacheLengths=t,t}getSpacedPoints(t=40){let e=[];for(let i=0;i<=t;i++)e.push(this.getPoint(i/t));return this.autoClose&&e.push(e[0]),e}getPoints(t=12){let e=[],i;for(let s=0,r=this.curves;s<r.length;s++){let a=r[s],o=a.isEllipseCurve?t*2:a.isLineCurve||a.isLineCurve3?1:a.isSplineCurve?t*a.points.length:t,l=a.getPoints(o);for(let c=0;c<l.length;c++){let h=l[c];i&&i.equals(h)||(e.push(h),i=h)}}return this.autoClose&&e.length>1&&!e[e.length-1].equals(e[0])&&e.push(e[0]),e}copy(t){super.copy(t),this.curves=[];for(let e=0,i=t.curves.length;e<i;e++){let s=t.curves[e];this.curves.push(s.clone())}return this.autoClose=t.autoClose,this.cacheLengths=null,this}toJSON(){let t=super.toJSON();t.autoClose=this.autoClose,t.curves=[];for(let e=0,i=this.curves.length;e<i;e++){let s=this.curves[e];t.curves.push(s.toJSON())}return t}fromJSON(t){super.fromJSON(t),this.autoClose=t.autoClose,this.curves=[];for(let e=0,i=t.curves.length;e<i;e++){let s=t.curves[e];this.curves.push(new Ro[s.type]().fromJSON(s))}return this.cacheLengths=null,this}},ss=class extends Io{constructor(t){super(),this.type="Path",this.currentPoint=new ft,t&&this.setFromPoints(t)}setFromPoints(t){this.moveTo(t[0].x,t[0].y);for(let e=1,i=t.length;e<i;e++)this.lineTo(t[e].x,t[e].y);return this}moveTo(t,e){return this.currentPoint.set(t,e),this}lineTo(t,e){let i=new Gr(this.currentPoint.clone(),new ft(t,e));return this.curves.push(i),this.currentPoint.set(t,e),this}quadraticCurveTo(t,e,i,s){let r=new Vr(this.currentPoint.clone(),new ft(t,e),new ft(i,s));return this.curves.push(r),this.currentPoint.set(i,s),this}bezierCurveTo(t,e,i,s,r,a){let o=new kr(this.currentPoint.clone(),new ft(t,e),new ft(i,s),new ft(r,a));return this.curves.push(o),this.currentPoint.set(r,a),this}splineThru(t){let e=[this.currentPoint.clone()].concat(t),i=new Wr(e);return this.curves.push(i),this.currentPoint.copy(t[t.length-1]),this}arc(t,e,i,s,r,a){let o=this.currentPoint.x,l=this.currentPoint.y;return this.absarc(t+o,e+l,i,s,r,a),this}absarc(t,e,i,s,r,a){return this.absellipse(t,e,i,i,s,r,a),this}ellipse(t,e,i,s,r,a,o,l){let c=this.currentPoint.x,h=this.currentPoint.y;return this.absellipse(t+c,e+h,i,s,r,a,o,l),this}absellipse(t,e,i,s,r,a,o,l){let c=new Zs(t,e,i,s,r,a,o,l);if(this.curves.length>0){let d=c.getPoint(0);d.equals(this.currentPoint)||this.lineTo(d.x,d.y)}this.curves.push(c);let h=c.getPoint(1);return this.currentPoint.copy(h),this}copy(t){return super.copy(t),this.currentPoint.copy(t.currentPoint),this}toJSON(){let t=super.toJSON();return t.currentPoint=this.currentPoint.toArray(),t}fromJSON(t){return super.fromJSON(t),this.currentPoint.fromArray(t.currentPoint),this}},li=class extends ss{constructor(t){super(t),this.uuid=rr(),this.type="Shape",this.holes=[]}getPointsHoles(t){let e=[];for(let i=0,s=this.holes.length;i<s;i++)e[i]=this.holes[i].getPoints(t);return e}extractPoints(t){return{shape:this.getPoints(t),holes:this.getPointsHoles(t)}}copy(t){super.copy(t),this.holes=[];for(let e=0,i=t.holes.length;e<i;e++){let s=t.holes[e];this.holes.push(s.clone())}return this}toJSON(){let t=super.toJSON();t.uuid=this.uuid,t.holes=[];for(let e=0,i=this.holes.length;e<i;e++){let s=this.holes[e];t.holes.push(s.toJSON())}return t}fromJSON(t){super.fromJSON(t),this.uuid=t.uuid,this.holes=[];for(let e=0,i=t.holes.length;e<i;e++){let s=t.holes[e];this.holes.push(new ss().fromJSON(s))}return this}};function Hp(n,t,e=2){let i=t&&t.length,s=i?t[0]*e:n.length,r=Dd(n,0,s,e,!0),a=[];if(!r||r.next===r.prev)return a;let o,l,c;if(i&&(r=Zp(n,t,r,e)),n.length>80*e){o=n[0],l=n[1];let h=o,d=l;for(let u=e;u<s;u+=e){let p=n[u],g=n[u+1];p<o&&(o=p),g<l&&(l=g),p>h&&(h=p),g>d&&(d=g)}c=Math.max(h-o,d-l),c=c!==0?32767/c:0}return Xr(r,a,e,o,l,c,0),a}function Dd(n,t,e,i,s){let r;if(s===rm(n,t,e,i)>0)for(let a=t;a<e;a+=i)r=Bu(a/i|0,n[a],n[a+1],r);else for(let a=e-i;a>=t;a-=i)r=Bu(a/i|0,n[a],n[a+1],r);return r&&$s(r,r.next)&&(Yr(r),r=r.next),r}function rs(n,t){if(!n)return n;t||(t=n);let e=n,i;do if(i=!1,!e.steiner&&($s(e,e.next)||ke(e.prev,e,e.next)===0)){if(Yr(e),e=t=e.prev,e===e.next)break;i=!0}else e=e.next;while(i||e!==t);return t}function Xr(n,t,e,i,s,r,a){if(!n)return;!a&&r&&jp(n,i,s,r);let o=n;for(;n.prev!==n.next;){let l=n.prev,c=n.next;if(r?Xp(n,i,s,r):Wp(n)){t.push(l.i,n.i,c.i),Yr(n),n=c.next,o=c.next;continue}if(n=c,n===o){a?a===1?(n=qp(rs(n),t),Xr(n,t,e,i,s,r,2)):a===2&&Yp(n,t,e,i,s,r):Xr(rs(n),t,e,i,s,r,1);break}}}function Wp(n){let t=n.prev,e=n,i=n.next;if(ke(t,e,i)>=0)return!1;let s=t.x,r=e.x,a=i.x,o=t.y,l=e.y,c=i.y,h=Math.min(s,r,a),d=Math.min(o,l,c),u=Math.max(s,r,a),p=Math.max(o,l,c),g=i.next;for(;g!==t;){if(g.x>=h&&g.x<=u&&g.y>=d&&g.y<=p&&wr(s,o,r,l,a,c,g.x,g.y)&&ke(g.prev,g,g.next)>=0)return!1;g=g.next}return!0}function Xp(n,t,e,i){let s=n.prev,r=n,a=n.next;if(ke(s,r,a)>=0)return!1;let o=s.x,l=r.x,c=a.x,h=s.y,d=r.y,u=a.y,p=Math.min(o,l,c),g=Math.min(h,d,u),v=Math.max(o,l,c),m=Math.max(h,d,u),_=Bc(p,g,t,e,i),b=Bc(v,m,t,e,i),C=n.prevZ,T=n.nextZ;for(;C&&C.z>=_&&T&&T.z<=b;){if(C.x>=p&&C.x<=v&&C.y>=g&&C.y<=m&&C!==s&&C!==a&&wr(o,h,l,d,c,u,C.x,C.y)&&ke(C.prev,C,C.next)>=0||(C=C.prevZ,T.x>=p&&T.x<=v&&T.y>=g&&T.y<=m&&T!==s&&T!==a&&wr(o,h,l,d,c,u,T.x,T.y)&&ke(T.prev,T,T.next)>=0))return!1;T=T.nextZ}for(;C&&C.z>=_;){if(C.x>=p&&C.x<=v&&C.y>=g&&C.y<=m&&C!==s&&C!==a&&wr(o,h,l,d,c,u,C.x,C.y)&&ke(C.prev,C,C.next)>=0)return!1;C=C.prevZ}for(;T&&T.z<=b;){if(T.x>=p&&T.x<=v&&T.y>=g&&T.y<=m&&T!==s&&T!==a&&wr(o,h,l,d,c,u,T.x,T.y)&&ke(T.prev,T,T.next)>=0)return!1;T=T.nextZ}return!0}function qp(n,t){let e=n;do{let i=e.prev,s=e.next.next;!$s(i,s)&&Ud(i,e,e.next,s)&&qr(i,s)&&qr(s,i)&&(t.push(i.i,e.i,s.i),Yr(e),Yr(e.next),e=n=s),e=e.next}while(e!==n);return rs(e)}function Yp(n,t,e,i,s,r){let a=n;do{let o=a.next.next;for(;o!==a.prev;){if(a.i!==o.i&&nm(a,o)){let l=Fd(a,o);a=rs(a,a.next),l=rs(l,l.next),Xr(a,t,e,i,s,r,0),Xr(l,t,e,i,s,r,0);return}o=o.next}a=a.next}while(a!==n)}function Zp(n,t,e,i){let s=[];for(let r=0,a=t.length;r<a;r++){let o=t[r]*i,l=r<a-1?t[r+1]*i:n.length,c=Dd(n,o,l,i,!1);c===c.next&&(c.steiner=!0),s.push(em(c))}s.sort(Kp);for(let r=0;r<s.length;r++)e=$p(s[r],e);return e}function Kp(n,t){let e=n.x-t.x;if(e===0&&(e=n.y-t.y,e===0)){let i=(n.next.y-n.y)/(n.next.x-n.x),s=(t.next.y-t.y)/(t.next.x-t.x);e=i-s}return e}function $p(n,t){let e=Jp(n,t);if(!e)return t;let i=Fd(e,n);return rs(i,i.next),rs(e,e.next)}function Jp(n,t){let e=t,i=n.x,s=n.y,r=-1/0,a;if($s(n,e))return e;do{if($s(n,e.next))return e.next;if(s<=e.y&&s>=e.next.y&&e.next.y!==e.y){let d=e.x+(s-e.y)*(e.next.x-e.x)/(e.next.y-e.y);if(d<=i&&d>r&&(r=d,a=e.x<e.next.x?e:e.next,d===i))return a}e=e.next}while(e!==t);if(!a)return null;let o=a,l=a.x,c=a.y,h=1/0;e=a;do{if(i>=e.x&&e.x>=l&&i!==e.x&&Nd(s<c?i:r,s,l,c,s<c?r:i,s,e.x,e.y)){let d=Math.abs(s-e.y)/(i-e.x);qr(e,n)&&(d<h||d===h&&(e.x>a.x||e.x===a.x&&Qp(a,e)))&&(a=e,h=d)}e=e.next}while(e!==o);return a}function Qp(n,t){return ke(n.prev,n,t.prev)<0&&ke(t.next,n,n.next)<0}function jp(n,t,e,i){let s=n;do s.z===0&&(s.z=Bc(s.x,s.y,t,e,i)),s.prevZ=s.prev,s.nextZ=s.next,s=s.next;while(s!==n);s.prevZ.nextZ=null,s.prevZ=null,tm(s)}function tm(n){let t,e=1;do{let i=n,s;n=null;let r=null;for(t=0;i;){t++;let a=i,o=0;for(let c=0;c<e&&(o++,a=a.nextZ,!!a);c++);let l=e;for(;o>0||l>0&&a;)o!==0&&(l===0||!a||i.z<=a.z)?(s=i,i=i.nextZ,o--):(s=a,a=a.nextZ,l--),r?r.nextZ=s:n=s,s.prevZ=r,r=s;i=a}r.nextZ=null,e*=2}while(t>1);return n}function Bc(n,t,e,i,s){return n=(n-e)*s|0,t=(t-i)*s|0,n=(n|n<<8)&16711935,n=(n|n<<4)&252645135,n=(n|n<<2)&858993459,n=(n|n<<1)&1431655765,t=(t|t<<8)&16711935,t=(t|t<<4)&252645135,t=(t|t<<2)&858993459,t=(t|t<<1)&1431655765,n|t<<1}function em(n){let t=n,e=n;do(t.x<e.x||t.x===e.x&&t.y<e.y)&&(e=t),t=t.next;while(t!==n);return e}function Nd(n,t,e,i,s,r,a,o){return(s-a)*(t-o)>=(n-a)*(r-o)&&(n-a)*(i-o)>=(e-a)*(t-o)&&(e-a)*(r-o)>=(s-a)*(i-o)}function wr(n,t,e,i,s,r,a,o){return!(n===a&&t===o)&&Nd(n,t,e,i,s,r,a,o)}function nm(n,t){return n.next.i!==t.i&&n.prev.i!==t.i&&!im(n,t)&&(qr(n,t)&&qr(t,n)&&sm(n,t)&&(ke(n.prev,n,t.prev)||ke(n,t.prev,t))||$s(n,t)&&ke(n.prev,n,n.next)>0&&ke(t.prev,t,t.next)>0)}function ke(n,t,e){return(t.y-n.y)*(e.x-t.x)-(t.x-n.x)*(e.y-t.y)}function $s(n,t){return n.x===t.x&&n.y===t.y}function Ud(n,t,e,i){let s=no(ke(n,t,e)),r=no(ke(n,t,i)),a=no(ke(e,i,n)),o=no(ke(e,i,t));return!!(s!==r&&a!==o||s===0&&eo(n,e,t)||r===0&&eo(n,i,t)||a===0&&eo(e,n,i)||o===0&&eo(e,t,i))}function eo(n,t,e){return t.x<=Math.max(n.x,e.x)&&t.x>=Math.min(n.x,e.x)&&t.y<=Math.max(n.y,e.y)&&t.y>=Math.min(n.y,e.y)}function no(n){return n>0?1:n<0?-1:0}function im(n,t){let e=n;do{if(e.i!==n.i&&e.next.i!==n.i&&e.i!==t.i&&e.next.i!==t.i&&Ud(e,e.next,n,t))return!0;e=e.next}while(e!==n);return!1}function qr(n,t){return ke(n.prev,n,n.next)<0?ke(n,t,n.next)>=0&&ke(n,n.prev,t)>=0:ke(n,t,n.prev)<0||ke(n,n.next,t)<0}function sm(n,t){let e=n,i=!1,s=(n.x+t.x)/2,r=(n.y+t.y)/2;do e.y>r!=e.next.y>r&&e.next.y!==e.y&&s<(e.next.x-e.x)*(r-e.y)/(e.next.y-e.y)+e.x&&(i=!i),e=e.next;while(e!==n);return i}function Fd(n,t){let e=zc(n.i,n.x,n.y),i=zc(t.i,t.x,t.y),s=n.next,r=t.prev;return n.next=t,t.prev=n,e.next=s,s.prev=e,i.next=e,e.prev=i,r.next=i,i.prev=r,i}function Bu(n,t,e,i){let s=zc(n,t,e);return i?(s.next=i.next,s.prev=i,i.next.prev=s,i.next=s):(s.prev=s,s.next=s),s}function Yr(n){n.next.prev=n.prev,n.prev.next=n.next,n.prevZ&&(n.prevZ.nextZ=n.nextZ),n.nextZ&&(n.nextZ.prevZ=n.prevZ)}function zc(n,t,e){return{i:n,x:t,y:e,prev:null,next:null,z:0,prevZ:null,nextZ:null,steiner:!1}}function rm(n,t,e,i){let s=0;for(let r=t,a=e-i;r<e;r+=i)s+=(n[a]-n[r])*(n[r+1]+n[a+1]),a=r;return s}var kc=class{static triangulate(t,e,i=2){return Hp(t,e,i)}},ri=class n{static area(t){let e=t.length,i=0;for(let s=e-1,r=0;r<e;s=r++)i+=t[s].x*t[r].y-t[r].x*t[s].y;return i*.5}static isClockWise(t){return n.area(t)<0}static triangulateShape(t,e){let i=[],s=[],r=[];zu(t),ku(i,t);let a=t.length;e.forEach(zu);for(let l=0;l<e.length;l++)s.push(a),a+=e[l].length,ku(i,e[l]);let o=kc.triangulate(i,s);for(let l=0;l<o.length;l+=3)r.push(o.slice(l,l+3));return r}};function zu(n){let t=n.length;t>2&&n[t-1].equals(n[0])&&n.pop()}function ku(n,t){for(let e=0;e<t.length;e++)n.push(t[e].x),n.push(t[e].y)}var Js=class n extends Ye{constructor(t=new li([new ft(.5,.5),new ft(-.5,.5),new ft(-.5,-.5),new ft(.5,-.5)]),e={}){super(),this.type="ExtrudeGeometry",this.parameters={shapes:t,options:e},t=Array.isArray(t)?t:[t];let i=this,s=[],r=[];for(let o=0,l=t.length;o<l;o++){let c=t[o];a(c)}this.setAttribute("position",new pe(s,3)),this.setAttribute("uv",new pe(r,2)),this.computeVertexNormals();function a(o){let l=[],c=e.curveSegments!==void 0?e.curveSegments:12,h=e.steps!==void 0?e.steps:1,d=e.depth!==void 0?e.depth:1,u=e.bevelEnabled!==void 0?e.bevelEnabled:!0,p=e.bevelThickness!==void 0?e.bevelThickness:.2,g=e.bevelSize!==void 0?e.bevelSize:p-.1,v=e.bevelOffset!==void 0?e.bevelOffset:0,m=e.bevelSegments!==void 0?e.bevelSegments:3,_=e.extrudePath,b=e.UVGenerator!==void 0?e.UVGenerator:am,C,T=!1,A,S,x,w;if(_){C=_.getSpacedPoints(h),T=!0,u=!1;let at=_.isCatmullRomCurve3?_.closed:!1;A=_.computeFrenetFrames(h,at),S=new U,x=new U,w=new U}u||(m=0,p=0,g=0,v=0);let N=o.extractPoints(c),P=N.shape,B=N.holes;!ri.isClockWise(P)&&(P=P.reverse());for(let at=0,Tt=B.length;at<Tt;at++){let pt=B[at];ri.isClockWise(pt)&&(B[at]=pt.reverse())}function F(at){let pt=10000000000000001e-36,Nt=at[0];for(let St=1;St<=at.length;St++){let Yt=St%at.length,Ut=at[Yt],Qt=Ut.x-Nt.x,ce=Ut.y-Nt.y,le=Qt*Qt+ce*ce,O=Math.max(Math.abs(Ut.x),Math.abs(Ut.y),Math.abs(Nt.x),Math.abs(Nt.y)),Ne=pt*O*O;if(le<=Ne){at.splice(Yt,1),St--;continue}Nt=Ut}}F(P),B.forEach(F);let W=B.length,q=P;for(let at=0;at<W;at++){let Tt=B[at];P=P.concat(Tt)}function nt(at,Tt,pt){return Tt||Kt("ExtrudeGeometry: vec does not exist"),at.clone().addScaledVector(Tt,pt)}let X=P.length;function lt(at,Tt,pt){let Nt,St,Yt,Ut=at.x-Tt.x,Qt=at.y-Tt.y,ce=pt.x-at.x,le=pt.y-at.y,O=Ut*Ut+Qt*Qt,Ne=Ut*le-Qt*ce;if(Math.abs(Ne)>Number.EPSILON){let jt=Math.sqrt(O),Se=Math.sqrt(ce*ce+le*le),mt=Tt.x-Qt/jt,Ue=Tt.y+Ut/jt,H=pt.x-le/Se,ht=pt.y+ce/Se,E=((H-mt)*le-(ht-Ue)*ce)/(Ut*le-Qt*ce);Nt=mt+Ut*E-at.x,St=Ue+Qt*E-at.y;let M=Nt*Nt+St*St;if(M<=2)return new ft(Nt,St);Yt=Math.sqrt(M/2)}else{let jt=!1;Ut>Number.EPSILON?ce>Number.EPSILON&&(jt=!0):Ut<-Number.EPSILON?ce<-Number.EPSILON&&(jt=!0):Math.sign(Qt)===Math.sign(le)&&(jt=!0),jt?(Nt=-Qt,St=Ut,Yt=Math.sqrt(O)):(Nt=Ut,St=Qt,Yt=Math.sqrt(O/2))}return new ft(Nt/Yt,St/Yt)}let Q=[];for(let at=0,Tt=q.length,pt=Tt-1,Nt=at+1;at<Tt;at++,pt++,Nt++)pt===Tt&&(pt=0),Nt===Tt&&(Nt=0),Q[at]=lt(q[at],q[pt],q[Nt]);let rt=[],bt,Pt=Q.concat();for(let at=0,Tt=W;at<Tt;at++){let pt=B[at];bt=[];for(let Nt=0,St=pt.length,Yt=St-1,Ut=Nt+1;Nt<St;Nt++,Yt++,Ut++)Yt===St&&(Yt=0),Ut===St&&(Ut=0),bt[Nt]=lt(pt[Nt],pt[Yt],pt[Ut]);rt.push(bt),Pt=Pt.concat(bt)}let Ht;if(m===0)Ht=ri.triangulateShape(q,B);else{let at=[],Tt=[];for(let pt=0;pt<m;pt++){let Nt=pt/m,St=p*Math.cos(Nt*Math.PI/2),Yt=g*Math.sin(Nt*Math.PI/2)+v;for(let Ut=0,Qt=q.length;Ut<Qt;Ut++){let ce=nt(q[Ut],Q[Ut],Yt);Gt(ce.x,ce.y,-St),Nt===0&&at.push(ce)}for(let Ut=0,Qt=W;Ut<Qt;Ut++){let ce=B[Ut];bt=rt[Ut];let le=[];for(let O=0,Ne=ce.length;O<Ne;O++){let jt=nt(ce[O],bt[O],Yt);Gt(jt.x,jt.y,-St),Nt===0&&le.push(jt)}Nt===0&&Tt.push(le)}}Ht=ri.triangulateShape(at,Tt)}let it=Ht.length,Et=g+v;for(let at=0;at<X;at++){let Tt=u?nt(P[at],Pt[at],Et):P[at];T?(x.copy(A.normals[0]).multiplyScalar(Tt.x),S.copy(A.binormals[0]).multiplyScalar(Tt.y),w.copy(C[0]).add(x).add(S),Gt(w.x,w.y,w.z)):Gt(Tt.x,Tt.y,0)}for(let at=1;at<=h;at++)for(let Tt=0;Tt<X;Tt++){let pt=u?nt(P[Tt],Pt[Tt],Et):P[Tt];T?(x.copy(A.normals[at]).multiplyScalar(pt.x),S.copy(A.binormals[at]).multiplyScalar(pt.y),w.copy(C[at]).add(x).add(S),Gt(w.x,w.y,w.z)):Gt(pt.x,pt.y,d/h*at)}for(let at=m-1;at>=0;at--){let Tt=at/m,pt=p*Math.cos(Tt*Math.PI/2),Nt=g*Math.sin(Tt*Math.PI/2)+v;for(let St=0,Yt=q.length;St<Yt;St++){let Ut=nt(q[St],Q[St],Nt);Gt(Ut.x,Ut.y,d+pt)}for(let St=0,Yt=B.length;St<Yt;St++){let Ut=B[St];bt=rt[St];for(let Qt=0,ce=Ut.length;Qt<ce;Qt++){let le=nt(Ut[Qt],bt[Qt],Nt);T?Gt(le.x,le.y+C[h-1].y,C[h-1].x+pt):Gt(le.x,le.y,d+pt)}}}Ft(),Wt();function Ft(){let at=s.length/3;if(u){let Tt=0,pt=X*Tt;for(let Nt=0;Nt<it;Nt++){let St=Ht[Nt];Ae(St[2]+pt,St[1]+pt,St[0]+pt)}Tt=h+m*2,pt=X*Tt;for(let Nt=0;Nt<it;Nt++){let St=Ht[Nt];Ae(St[0]+pt,St[1]+pt,St[2]+pt)}}else{for(let Tt=0;Tt<it;Tt++){let pt=Ht[Tt];Ae(pt[2],pt[1],pt[0])}for(let Tt=0;Tt<it;Tt++){let pt=Ht[Tt];Ae(pt[0]+X*h,pt[1]+X*h,pt[2]+X*h)}}i.addGroup(at,s.length/3-at,0)}function Wt(){let at=s.length/3,Tt=0;Mt(q,Tt),Tt+=q.length;for(let pt=0,Nt=B.length;pt<Nt;pt++){let St=B[pt];Mt(St,Tt),Tt+=St.length}i.addGroup(at,s.length/3-at,1)}function Mt(at,Tt){let pt=at.length;for(;--pt>=0;){let Nt=pt,St=pt-1;St<0&&(St=at.length-1);for(let Yt=0,Ut=h+m*2;Yt<Ut;Yt++){let Qt=X*Yt,ce=X*(Yt+1),le=Tt+Nt+Qt,O=Tt+St+Qt,Ne=Tt+St+ce,jt=Tt+Nt+ce;qt(le,O,Ne,jt)}}}function Gt(at,Tt,pt){l.push(at),l.push(Tt),l.push(pt)}function Ae(at,Tt,pt){ne(at),ne(Tt),ne(pt);let Nt=s.length/3,St=b.generateTopUV(i,s,Nt-3,Nt-2,Nt-1);ie(St[0]),ie(St[1]),ie(St[2])}function qt(at,Tt,pt,Nt){ne(at),ne(Tt),ne(Nt),ne(Tt),ne(pt),ne(Nt);let St=s.length/3,Yt=b.generateSideWallUV(i,s,St-6,St-3,St-2,St-1);ie(Yt[0]),ie(Yt[1]),ie(Yt[3]),ie(Yt[1]),ie(Yt[2]),ie(Yt[3])}function ne(at){s.push(l[at*3+0]),s.push(l[at*3+1]),s.push(l[at*3+2])}function ie(at){r.push(at.x),r.push(at.y)}}}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}toJSON(){let t=super.toJSON(),e=this.parameters.shapes,i=this.parameters.options;return om(e,i,t)}static fromJSON(t,e){let i=[];for(let r=0,a=t.shapes.length;r<a;r++){let o=e[t.shapes[r]];i.push(o)}let s=t.options.extrudePath;return s!==void 0&&(t.options.extrudePath=new Ro[s.type]().fromJSON(s)),new n(i,t.options)}},am={generateTopUV:function(n,t,e,i,s){let r=t[e*3],a=t[e*3+1],o=t[i*3],l=t[i*3+1],c=t[s*3],h=t[s*3+1];return[new ft(r,a),new ft(o,l),new ft(c,h)]},generateSideWallUV:function(n,t,e,i,s,r){let a=t[e*3],o=t[e*3+1],l=t[e*3+2],c=t[i*3],h=t[i*3+1],d=t[i*3+2],u=t[s*3],p=t[s*3+1],g=t[s*3+2],v=t[r*3],m=t[r*3+1],_=t[r*3+2];return Math.abs(o-h)<Math.abs(a-c)?[new ft(a,1-l),new ft(c,1-d),new ft(u,1-g),new ft(v,1-_)]:[new ft(o,1-l),new ft(h,1-d),new ft(p,1-g),new ft(m,1-_)]}};function om(n,t,e){if(e.shapes=[],Array.isArray(n))for(let i=0,s=n.length;i<s;i++){let r=n[i];e.shapes.push(r.uuid)}else e.shapes.push(n.uuid);return e.options=Object.assign({},t),t.extrudePath!==void 0&&(e.options.extrudePath=t.extrudePath.toJSON()),e}var Qs=class n extends Ye{constructor(t=[new ft(0,-.5),new ft(.5,0),new ft(0,.5)],e=12,i=0,s=Math.PI*2){super(),this.type="LatheGeometry",this.parameters={points:t,segments:e,phiStart:i,phiLength:s},e=Math.floor(e),s=fe(s,0,Math.PI*2);let r=[],a=[],o=[],l=[],c=[],h=1/e,d=new U,u=new ft,p=new U,g=new U,v=new U,m=0,_=0;for(let b=0;b<=t.length-1;b++)switch(b){case 0:m=t[b+1].x-t[b].x,_=t[b+1].y-t[b].y,p.x=_*1,p.y=-m,p.z=_*0,v.copy(p),p.normalize(),l.push(p.x,p.y,p.z);break;case t.length-1:v.normalize(),l.push(v.x,v.y,v.z);break;default:m=t[b+1].x-t[b].x,_=t[b+1].y-t[b].y,p.x=_*1,p.y=-m,p.z=_*0,g.copy(p),p.x+=v.x,p.y+=v.y,p.z+=v.z,p.normalize(),l.push(p.x,p.y,p.z),v.copy(g)}for(let b=0;b<=e;b++){let C=i+b*h*s,T=Math.sin(C),A=Math.cos(C);for(let S=0;S<=t.length-1;S++){d.x=t[S].x*T,d.y=t[S].y,d.z=t[S].x*A,a.push(d.x,d.y,d.z),u.x=b/e,u.y=S/(t.length-1),o.push(u.x,u.y);let x=l[3*S+0]*T,w=l[3*S+1],N=l[3*S+0]*A;c.push(x,w,N)}}for(let b=0;b<e;b++)for(let C=0;C<t.length-1;C++){let T=C+b*t.length,A=T,S=T+t.length,x=T+t.length+1,w=T+1;r.push(A,S,w),r.push(x,w,S)}this.setIndex(r),this.setAttribute("position",new pe(a,3)),this.setAttribute("uv",new pe(o,2)),this.setAttribute("normal",new pe(c,3))}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.points,t.segments,t.phiStart,t.phiLength)}};var as=class n extends Ye{constructor(t=1,e=1,i=1,s=1){super(),this.type="PlaneGeometry",this.parameters={width:t,height:e,widthSegments:i,heightSegments:s};let r=t/2,a=e/2,o=Math.floor(i),l=Math.floor(s),c=o+1,h=l+1,d=t/o,u=e/l,p=[],g=[],v=[],m=[];for(let _=0;_<h;_++){let b=_*u-a;for(let C=0;C<c;C++){let T=C*d-r;g.push(T,-b,0),v.push(0,0,1),m.push(C/o),m.push(1-_/l)}}for(let _=0;_<l;_++)for(let b=0;b<o;b++){let C=b+c*_,T=b+c*(_+1),A=b+1+c*(_+1),S=b+1+c*_;p.push(C,T,S),p.push(T,A,S)}this.setIndex(p),this.setAttribute("position",new pe(g,3)),this.setAttribute("normal",new pe(v,3)),this.setAttribute("uv",new pe(m,2))}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.width,t.height,t.widthSegments,t.heightSegments)}};var Zr=class n extends Ye{constructor(t=new li([new ft(0,.5),new ft(-.5,-.5),new ft(.5,-.5)]),e=12){super(),this.type="ShapeGeometry",this.parameters={shapes:t,curveSegments:e};let i=[],s=[],r=[],a=[],o=0,l=0;if(Array.isArray(t)===!1)c(t);else for(let h=0;h<t.length;h++)c(t[h]),this.addGroup(o,l,h),o+=l,l=0;this.setIndex(i),this.setAttribute("position",new pe(s,3)),this.setAttribute("normal",new pe(r,3)),this.setAttribute("uv",new pe(a,2));function c(h){let d=s.length/3,u=h.extractPoints(e),p=u.shape,g=u.holes;ri.isClockWise(p)===!1&&(p=p.reverse());for(let m=0,_=g.length;m<_;m++){let b=g[m];ri.isClockWise(b)===!0&&(g[m]=b.reverse())}let v=ri.triangulateShape(p,g);for(let m=0,_=g.length;m<_;m++){let b=g[m];p=p.concat(b)}for(let m=0,_=p.length;m<_;m++){let b=p[m];s.push(b.x,b.y,0),r.push(0,0,1),a.push(b.x,b.y)}for(let m=0,_=v.length;m<_;m++){let b=v[m],C=b[0]+d,T=b[1]+d,A=b[2]+d;i.push(C,T,A),l+=3}}}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}toJSON(){let t=super.toJSON(),e=this.parameters.shapes;return lm(e,t)}static fromJSON(t,e){let i=[];for(let s=0,r=t.shapes.length;s<r;s++){let a=e[t.shapes[s]];i.push(a)}return new n(i,t.curveSegments)}};function lm(n,t){if(t.shapes=[],Array.isArray(n))for(let e=0,i=n.length;e<i;e++){let s=n[e];t.shapes.push(s.uuid)}else t.shapes.push(n.uuid);return t}var Ii=class n extends Ye{constructor(t=1,e=32,i=16,s=0,r=Math.PI*2,a=0,o=Math.PI){super(),this.type="SphereGeometry",this.parameters={radius:t,widthSegments:e,heightSegments:i,phiStart:s,phiLength:r,thetaStart:a,thetaLength:o},e=Math.max(3,Math.floor(e)),i=Math.max(2,Math.floor(i));let l=Math.min(a+o,Math.PI),c=0,h=[],d=new U,u=new U,p=[],g=[],v=[],m=[];for(let _=0;_<=i;_++){let b=[],C=_/i,T=a+C*o,A=t*Math.cos(T),S=Math.sqrt(t*t-A*A),x=0;_===0&&a===0?x=.5/e:_===i&&l===Math.PI&&(x=-.5/e);for(let w=0;w<=e;w++){let N=w/e,P=s+N*r;d.x=-S*Math.cos(P),d.y=A,d.z=S*Math.sin(P),g.push(d.x,d.y,d.z),u.copy(d).normalize(),v.push(u.x,u.y,u.z),m.push(N+x,1-C),b.push(c++)}h.push(b)}for(let _=0;_<i;_++)for(let b=0;b<e;b++){let C=h[_][b+1],T=h[_][b],A=h[_+1][b],S=h[_+1][b+1];(_!==0||a>0)&&p.push(C,T,S),(_!==i-1||l<Math.PI)&&p.push(T,A,S)}this.setIndex(p),this.setAttribute("position",new pe(g,3)),this.setAttribute("normal",new pe(v,3)),this.setAttribute("uv",new pe(m,2))}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.radius,t.widthSegments,t.heightSegments,t.phiStart,t.phiLength,t.thetaStart,t.thetaLength)}};var Kr=class n extends Ye{constructor(t=1,e=.4,i=12,s=48,r=Math.PI*2,a=0,o=Math.PI*2){super(),this.type="TorusGeometry",this.parameters={radius:t,tube:e,radialSegments:i,tubularSegments:s,arc:r,thetaStart:a,thetaLength:o},i=Math.floor(i),s=Math.floor(s);let l=[],c=[],h=[],d=[],u=new U,p=new U,g=new U;for(let v=0;v<=i;v++){let m=a+v/i*o;for(let _=0;_<=s;_++){let b=_/s*r;p.x=(t+e*Math.cos(m))*Math.cos(b),p.y=(t+e*Math.cos(m))*Math.sin(b),p.z=e*Math.sin(m),c.push(p.x,p.y,p.z),u.x=t*Math.cos(b),u.y=t*Math.sin(b),g.subVectors(p,u).normalize(),h.push(g.x,g.y,g.z),d.push(_/s),d.push(v/i)}}for(let v=1;v<=i;v++)for(let m=1;m<=s;m++){let _=(s+1)*v+m-1,b=(s+1)*(v-1)+m-1,C=(s+1)*(v-1)+m,T=(s+1)*v+m;l.push(_,b,T),l.push(b,C,T)}this.setIndex(l),this.setAttribute("position",new pe(c,3)),this.setAttribute("normal",new pe(h,3)),this.setAttribute("uv",new pe(d,2))}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this}static fromJSON(t){return new n(t.radius,t.tube,t.radialSegments,t.tubularSegments,t.arc,t.thetaStart,t.thetaLength)}};var $r=class n extends Ye{constructor(t=new Hr(new U(-1,-1,0),new U(-1,1,0),new U(1,1,0)),e=64,i=1,s=8,r=!1){super(),this.type="TubeGeometry",this.parameters={path:t,tubularSegments:e,radius:i,radialSegments:s,closed:r};let a=t.computeFrenetFrames(e,r);this.tangents=a.tangents,this.normals=a.normals,this.binormals=a.binormals;let o=new U,l=new U,c=new ft,h=new U,d=[],u=[],p=[],g=[];v(),this.setIndex(g),this.setAttribute("position",new pe(d,3)),this.setAttribute("normal",new pe(u,3)),this.setAttribute("uv",new pe(p,2));function v(){for(let C=0;C<e;C++)m(C);m(r===!1?e:0),b(),_()}function m(C){h=t.getPointAt(C/e,h);let T=a.normals[C],A=a.binormals[C];for(let S=0;S<=s;S++){let x=S/s*Math.PI*2,w=Math.sin(x),N=-Math.cos(x);l.x=N*T.x+w*A.x,l.y=N*T.y+w*A.y,l.z=N*T.z+w*A.z,l.normalize(),u.push(l.x,l.y,l.z),o.x=h.x+i*l.x,o.y=h.y+i*l.y,o.z=h.z+i*l.z,d.push(o.x,o.y,o.z)}}function _(){for(let C=1;C<=e;C++)for(let T=1;T<=s;T++){let A=(s+1)*(C-1)+(T-1),S=(s+1)*C+(T-1),x=(s+1)*C+T,w=(s+1)*(C-1)+T;g.push(A,S,w),g.push(S,x,w)}}function b(){for(let C=0;C<=e;C++)for(let T=0;T<=s;T++)c.x=C/e,c.y=T/s,p.push(c.x,c.y)}}copy(t){return super.copy(t),this.parameters=Object.assign({},t.parameters),this.tangents=t.tangents,this.normals=t.normals,this.binormals=t.binormals,this}toJSON(){let t=super.toJSON();return t.path=this.parameters.path.toJSON(),t}static fromJSON(t){return new n(new Ro[t.path.type]().fromJSON(t.path),t.tubularSegments,t.radius,t.radialSegments,t.closed)}};function fs(n){let t={};for(let e in n){t[e]={};for(let i in n[e]){let s=n[e][i];if(Gu(s))s.isRenderTargetTexture?(Jt("UniformsUtils: Textures of render targets cannot be cloned via cloneUniforms() or mergeUniforms()."),t[e][i]=null):t[e][i]=s.clone();else if(Array.isArray(s))if(Gu(s[0])){let r=[];for(let a=0,o=s.length;a<o;a++)r[a]=s[a].clone();t[e][i]=r}else t[e][i]=s.slice();else t[e][i]=s}}return t}function gn(n){let t={};for(let e=0;e<n.length;e++){let i=fs(n[e]);for(let s in i)t[s]=i[s]}return t}function Gu(n){return n&&(n.isColor||n.isMatrix3||n.isMatrix4||n.isVector2||n.isVector3||n.isVector4||n.isTexture||n.isQuaternion)}function cm(n){let t=[];for(let e=0;e<n.length;e++)t.push(n[e].clone());return t}function yh(n){let t=n.getRenderTarget();return t===null?n.outputColorSpace:t.isXRRenderTarget===!0?t.texture.colorSpace:ye.workingColorSpace}var Od={clone:fs,merge:gn},hm=`void main() {
	gl_Position = projectionMatrix * modelViewMatrix * vec4( position, 1.0 );
}`,um=`void main() {
	gl_FragColor = vec4( 1.0, 0.0, 0.0, 1.0 );
}`,mn=class extends Gi{constructor(t){super(),this.isShaderMaterial=!0,this.type="ShaderMaterial",this.defines={},this.uniforms={},this.uniformsGroups=[],this.vertexShader=hm,this.fragmentShader=um,this.linewidth=1,this.wireframe=!1,this.wireframeLinewidth=1,this.fog=!1,this.lights=!1,this.clipping=!1,this.forceSinglePass=!0,this.extensions={clipCullDistance:!1,multiDraw:!1},this.defaultAttributeValues={color:[1,1,1],uv:[0,0],uv1:[0,0]},this.index0AttributeName=void 0,this.uniformsNeedUpdate=!1,this.glslVersion=null,t!==void 0&&this.setValues(t)}copy(t){return super.copy(t),this.fragmentShader=t.fragmentShader,this.vertexShader=t.vertexShader,this.uniforms=fs(t.uniforms),this.uniformsGroups=cm(t.uniformsGroups),this.defines=Object.assign({},t.defines),this.linewidth=t.linewidth,this.wireframe=t.wireframe,this.wireframeLinewidth=t.wireframeLinewidth,this.fog=t.fog,this.lights=t.lights,this.clipping=t.clipping,this.extensions=Object.assign({},t.extensions),this.glslVersion=t.glslVersion,this.defaultAttributeValues=Object.assign({},t.defaultAttributeValues),this.index0AttributeName=t.index0AttributeName,this.uniformsNeedUpdate=t.uniformsNeedUpdate,this}toJSON(t){let e=super.toJSON(t);e.glslVersion=this.glslVersion,e.uniforms={};for(let s in this.uniforms){let a=this.uniforms[s].value;a&&a.isTexture?e.uniforms[s]={type:"t",value:a.toJSON(t).uuid}:a&&a.isColor?e.uniforms[s]={type:"c",value:a.getHex()}:a&&a.isVector2?e.uniforms[s]={type:"v2",value:a.toArray()}:a&&a.isVector3?e.uniforms[s]={type:"v3",value:a.toArray()}:a&&a.isVector4?e.uniforms[s]={type:"v4",value:a.toArray()}:a&&a.isMatrix3?e.uniforms[s]={type:"m3",value:a.toArray()}:a&&a.isMatrix4?e.uniforms[s]={type:"m4",value:a.toArray()}:e.uniforms[s]={value:a}}Object.keys(this.defines).length>0&&(e.defines=this.defines),e.vertexShader=this.vertexShader,e.fragmentShader=this.fragmentShader,e.lights=this.lights,e.clipping=this.clipping;let i={};for(let s in this.extensions)this.extensions[s]===!0&&(i[s]=!0);return Object.keys(i).length>0&&(e.extensions=i),e}fromJSON(t,e){if(super.fromJSON(t,e),t.uniforms!==void 0)for(let i in t.uniforms){let s=t.uniforms[i];switch(this.uniforms[i]={},s.type){case"t":this.uniforms[i].value=e[s.value]||null;break;case"c":this.uniforms[i].value=new ae().setHex(s.value);break;case"v2":this.uniforms[i].value=new ft().fromArray(s.value);break;case"v3":this.uniforms[i].value=new U().fromArray(s.value);break;case"v4":this.uniforms[i].value=new De().fromArray(s.value);break;case"m3":this.uniforms[i].value=new re().fromArray(s.value);break;case"m4":this.uniforms[i].value=new ge().fromArray(s.value);break;default:this.uniforms[i].value=s.value}}if(t.defines!==void 0&&(this.defines=t.defines),t.vertexShader!==void 0&&(this.vertexShader=t.vertexShader),t.fragmentShader!==void 0&&(this.fragmentShader=t.fragmentShader),t.glslVersion!==void 0&&(this.glslVersion=t.glslVersion),t.extensions!==void 0)for(let i in t.extensions)this.extensions[i]=t.extensions[i];return t.lights!==void 0&&(this.lights=t.lights),t.clipping!==void 0&&(this.clipping=t.clipping),this}},Po=class extends mn{constructor(t){super(t),this.isRawShaderMaterial=!0,this.type="RawShaderMaterial"}},ci=class extends Gi{constructor(t){super(),this.isMeshStandardMaterial=!0,this.type="MeshStandardMaterial",this.defines={STANDARD:""},this.color=new ae(16777215),this.roughness=1,this.metalness=0,this.map=null,this.lightMap=null,this.lightMapIntensity=1,this.aoMap=null,this.aoMapIntensity=1,this.emissive=new ae(0),this.emissiveIntensity=1,this.emissiveMap=null,this.bumpMap=null,this.bumpScale=1,this.normalMap=null,this.normalMapType=Il,this.normalScale=new ft(1,1),this.displacementMap=null,this.displacementScale=1,this.displacementBias=0,this.roughnessMap=null,this.metalnessMap=null,this.alphaMap=null,this.envMap=null,this.envMapRotation=new Ei,this.envMapIntensity=1,this.wireframe=!1,this.wireframeLinewidth=1,this.wireframeLinecap="round",this.wireframeLinejoin="round",this.flatShading=!1,this.fog=!0,this.setValues(t)}copy(t){return super.copy(t),this.defines={STANDARD:""},this.color.copy(t.color),this.roughness=t.roughness,this.metalness=t.metalness,this.map=t.map,this.lightMap=t.lightMap,this.lightMapIntensity=t.lightMapIntensity,this.aoMap=t.aoMap,this.aoMapIntensity=t.aoMapIntensity,this.emissive.copy(t.emissive),this.emissiveMap=t.emissiveMap,this.emissiveIntensity=t.emissiveIntensity,this.bumpMap=t.bumpMap,this.bumpScale=t.bumpScale,this.normalMap=t.normalMap,this.normalMapType=t.normalMapType,this.normalScale.copy(t.normalScale),this.displacementMap=t.displacementMap,this.displacementScale=t.displacementScale,this.displacementBias=t.displacementBias,this.roughnessMap=t.roughnessMap,this.metalnessMap=t.metalnessMap,this.alphaMap=t.alphaMap,this.envMap=t.envMap,this.envMapRotation.copy(t.envMapRotation),this.envMapIntensity=t.envMapIntensity,this.wireframe=t.wireframe,this.wireframeLinewidth=t.wireframeLinewidth,this.wireframeLinecap=t.wireframeLinecap,this.wireframeLinejoin=t.wireframeLinejoin,this.flatShading=t.flatShading,this.fog=t.fog,this}};var js=class extends Gi{constructor(t){super(),this.isMeshDepthMaterial=!0,this.type="MeshDepthMaterial",this.depthPacking=vd,this.map=null,this.alphaMap=null,this.displacementMap=null,this.displacementScale=1,this.displacementBias=0,this.wireframe=!1,this.wireframeLinewidth=1,this.setValues(t)}copy(t){return super.copy(t),this.depthPacking=t.depthPacking,this.map=t.map,this.alphaMap=t.alphaMap,this.displacementMap=t.displacementMap,this.displacementScale=t.displacementScale,this.displacementBias=t.displacementBias,this.wireframe=t.wireframe,this.wireframeLinewidth=t.wireframeLinewidth,this}},Lo=class extends Gi{constructor(t){super(),this.isMeshDistanceMaterial=!0,this.type="MeshDistanceMaterial",this.map=null,this.alphaMap=null,this.displacementMap=null,this.displacementScale=1,this.displacementBias=0,this.setValues(t)}copy(t){return super.copy(t),this.map=t.map,this.alphaMap=t.alphaMap,this.displacementMap=t.displacementMap,this.displacementScale=t.displacementScale,this.displacementBias=t.displacementBias,this}};function Ls(n,t){return!n||n.constructor===t?n:typeof t.BYTES_PER_ELEMENT=="number"?new t(n):Array.prototype.slice.call(n)}function io(n){return n!==void 0&&n.inTangents!==void 0&&n.outTangents!==void 0}var Wi=class{constructor(t,e,i,s){this.parameterPositions=t,this._cachedIndex=0,this.resultBuffer=s!==void 0?s:new e.constructor(i),this.sampleValues=e,this.valueSize=i,this.settings=null,this.DefaultSettings_={}}evaluate(t){let e=this.parameterPositions,i=this._cachedIndex,s=e[i],r=e[i-1];n:{t:{let a;e:{i:if(!(t<s)){for(let o=i+2;;){if(s===void 0){if(t<r)break i;return i=e.length,this._cachedIndex=i,this.copySampleValue_(i-1)}if(i===o)break;if(r=s,s=e[++i],t<s)break t}a=e.length;break e}if(!(t>=r)){let o=e[1];t<o&&(i=2,r=o);for(let l=i-2;;){if(r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(i===l)break;if(s=r,r=e[--i-1],t>=r)break t}a=i,i=0;break e}break n}for(;i<a;){let o=i+a>>>1;t<e[o]?a=o:i=o+1}if(s=e[i],r=e[i-1],r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(s===void 0)return i=e.length,this._cachedIndex=i,this.copySampleValue_(i-1)}this._cachedIndex=i,this.intervalChanged_(i,r,s)}return this.interpolate_(i,r,t,s)}getSettings_(){return this.settings||this.DefaultSettings_}copySampleValue_(t){let e=this.resultBuffer,i=this.sampleValues,s=this.valueSize,r=t*s;for(let a=0;a!==s;++a)e[a]=i[r+a];return e}interpolate_(){throw new Error("THREE.Interpolant: Call to abstract method.")}intervalChanged_(){}},Do=class extends Wi{constructor(t,e,i,s){super(t,e,i,s),this._weightPrev=-0,this._offsetPrev=-0,this._weightNext=-0,this._offsetNext=-0,this.DefaultSettings_={endingStart:Uc,endingEnd:Uc}}intervalChanged_(t,e,i){let s=this.parameterPositions,r=t-2,a=t+1,o=s[r],l=s[a];if(o===void 0)switch(this.getSettings_().endingStart){case Fc:r=t,o=2*e-i;break;case Oc:r=s.length-2,o=e+s[r]-s[r+1];break;default:r=t,o=i}if(l===void 0)switch(this.getSettings_().endingEnd){case Fc:a=t,l=2*i-e;break;case Oc:a=1,l=i+s[1]-s[0];break;default:a=t-1,l=e}let c=(i-e)*.5,h=this.valueSize;this._weightPrev=c/(e-o),this._weightNext=c/(l-i),this._offsetPrev=r*h,this._offsetNext=a*h}interpolate_(t,e,i,s){let r=this.resultBuffer,a=this.sampleValues,o=this.valueSize,l=t*o,c=l-o,h=this._offsetPrev,d=this._offsetNext,u=this._weightPrev,p=this._weightNext,g=(i-e)/(s-e),v=g*g,m=v*g,_=-u*m+2*u*v-u*g,b=(1+u)*m+(-1.5-2*u)*v+(-.5+u)*g+1,C=(-1-p)*m+(1.5+p)*v+.5*g,T=p*m-p*v;for(let A=0;A!==o;++A)r[A]=_*a[h+A]+b*a[c+A]+C*a[l+A]+T*a[d+A];return r}},No=class extends Wi{constructor(t,e,i,s){super(t,e,i,s)}interpolate_(t,e,i,s){let r=this.resultBuffer,a=this.sampleValues,o=this.valueSize,l=t*o,c=l-o,h=(i-e)/(s-e),d=1-h;for(let u=0;u!==o;++u)r[u]=a[c+u]*d+a[l+u]*h;return r}},Uo=class extends Wi{constructor(t,e,i,s){super(t,e,i,s)}interpolate_(t){return this.copySampleValue_(t-1)}},Fo=class extends Wi{interpolate_(t,e,i,s){let r=this.resultBuffer,a=this.sampleValues,o=this.valueSize,l=t*o,c=l-o,h=this.inTangents,d=this.outTangents;if(!h||!d){let g=(i-e)/(s-e),v=1-g;for(let m=0;m!==o;++m)r[m]=a[c+m]*v+a[l+m]*g;return r}let u=o*2,p=t-1;for(let g=0;g!==o;++g){let v=a[c+g],m=a[l+g],_=p*u+g*2,b=d[_],C=d[_+1],T=t*u+g*2,A=h[T],S=h[T+1],x=fm(i,e,b,A,s);r[g]=Bd(x,v,C,S,m)}return r}};function Bd(n,t,e,i,s){let r=1-n;return r*r*r*t+3*r*r*n*e+3*r*n*n*i+n*n*n*s}function dm(n,t,e,i,s){let r=1-n;return 3*r*r*(e-t)+6*r*n*(i-e)+3*n*n*(s-i)}function fm(n,t,e,i,s){let r=(n-t)/(s-t);for(let a=0;a<8;a++){let o=Bd(r,t,e,i,s)-n;if(Math.abs(o)<1e-10)break;let l=dm(r,t,e,i,s);if(Math.abs(l)<1e-10)break;r=Math.max(0,Math.min(1,r-o/l))}return r}var Ln=class{constructor(t,e,i,s){if(t===void 0)throw new Error("THREE.KeyframeTrack: track name is undefined");if(e===void 0||e.length===0)throw new Error("THREE.KeyframeTrack: no keyframes in track named "+t);this.name=t,this.times=Ls(e,this.TimeBufferType),this.values=Ls(i,this.ValueBufferType),this.setInterpolation(s||this.DefaultInterpolation)}static toJSON(t){let e=t.constructor,i;if(e.toJSON!==this.toJSON)i=e.toJSON(t);else{i={name:t.name,times:Ls(t.times,Array),values:Ls(t.values,Array)};let s=t.getInterpolation();s!==t.DefaultInterpolation&&(i.interpolation=s),io(t.settings)&&(i.settings={inTangents:Ls(t.settings.inTangents,Array),outTangents:Ls(t.settings.outTangents,Array)})}return i.type=t.ValueTypeName,i}InterpolantFactoryMethodDiscrete(t){return new Uo(this.times,this.values,this.getValueSize(),t)}InterpolantFactoryMethodLinear(t){return new No(this.times,this.values,this.getValueSize(),t)}InterpolantFactoryMethodSmooth(t){return new Do(this.times,this.values,this.getValueSize(),t)}InterpolantFactoryMethodBezier(t){let e=new Fo(this.times,this.values,this.getValueSize(),t);return this.settings&&(e.inTangents=this.settings.inTangents,e.outTangents=this.settings.outTangents),e}setInterpolation(t){let e;switch(t){case Cr:e=this.InterpolantFactoryMethodDiscrete;break;case vo:e=this.InterpolantFactoryMethodLinear;break;case oo:e=this.InterpolantFactoryMethodSmooth;break;case Nc:e=this.InterpolantFactoryMethodBezier;break}if(e===void 0){let i="unsupported interpolation for "+this.ValueTypeName+" keyframe track named "+this.name;if(this.createInterpolant===void 0)if(t!==this.DefaultInterpolation)this.setInterpolation(this.DefaultInterpolation);else throw new Error(i);return Jt("KeyframeTrack:",i),this}return this.createInterpolant=e,this}getInterpolation(){switch(this.createInterpolant){case this.InterpolantFactoryMethodDiscrete:return Cr;case this.InterpolantFactoryMethodLinear:return vo;case this.InterpolantFactoryMethodSmooth:return oo;case this.InterpolantFactoryMethodBezier:return Nc}}getValueSize(){return this.values.length/this.times.length}shift(t){if(t!==0){let e=this.times;for(let i=0,s=e.length;i!==s;++i)e[i]+=t;io(this.settings)&&(Vu(this.settings.inTangents,t),Vu(this.settings.outTangents,t))}return this}scale(t){if(t!==1){let e=this.times;for(let i=0,s=e.length;i!==s;++i)e[i]*=t;io(this.settings)&&(Hu(this.settings.inTangents,t),Hu(this.settings.outTangents,t))}return this}trim(t,e){let i=this.times,s=i.length,r=0,a=s-1;for(;r!==s&&i[r]<t;)++r;for(;a!==-1&&i[a]>e;)--a;if(++a,r!==0||a!==s){r>=a&&(a=Math.max(a,1),r=a-1);let o=this.getValueSize();this.times=i.slice(r,a),this.values=this.values.slice(r*o,a*o)}return this}validate(){let t=!0,e=this.getValueSize();e-Math.floor(e)!==0&&(Kt("KeyframeTrack: Invalid value size in track.",this),t=!1);let i=this.times,s=this.values,r=i.length;r===0&&(Kt("KeyframeTrack: Track is empty.",this),t=!1);let a=null;for(let o=0;o!==r;o++){let l=i[o];if(typeof l=="number"&&isNaN(l)){Kt("KeyframeTrack: Time is not a valid number.",this,o,l),t=!1;break}if(a!==null&&a>l){Kt("KeyframeTrack: Out of order keys.",this,o,l,a),t=!1;break}a=l}if(s!==void 0&&dp(s))for(let o=0,l=s.length;o!==l;++o){let c=s[o];if(isNaN(c)){Kt("KeyframeTrack: Value is not a valid number.",this,o,c),t=!1;break}}return t}optimize(){let t=this.times.slice(),e=this.values.slice(),i=this.getValueSize(),s=this.getInterpolation()===oo,r=t.length-1,a=1;for(let o=1;o<r;++o){let l=!1,c=t[o],h=t[o+1];if(c!==h&&(o!==1||c!==t[0]))if(s)l=!0;else{let d=o*i,u=d-i,p=d+i;for(let g=0;g!==i;++g){let v=e[d+g];if(v!==e[u+g]||v!==e[p+g]){l=!0;break}}}if(l){if(o!==a){t[a]=t[o];let d=o*i,u=a*i;for(let p=0;p!==i;++p)e[u+p]=e[d+p]}++a}}if(r>0){t[a]=t[r];for(let o=r*i,l=a*i,c=0;c!==i;++c)e[l+c]=e[o+c];++a}return a!==t.length?(this.times=t.slice(0,a),this.values=e.slice(0,a*i)):(this.times=t,this.values=e),this}clone(){let t=this.times.slice(),e=this.values.slice(),i=this.constructor,s=new i(this.name,t,e);return s.createInterpolant=this.createInterpolant,io(this.settings)&&(s.settings={inTangents:this.settings.inTangents.slice(),outTangents:this.settings.outTangents.slice()}),s}};function Vu(n,t){for(let e=0,i=n.length;e!==i;e+=2)n[e]+=t}function Hu(n,t){for(let e=0,i=n.length;e!==i;e+=2)n[e]*=t}Ln.prototype.ValueTypeName="";Ln.prototype.TimeBufferType=Float32Array;Ln.prototype.ValueBufferType=Float32Array;Ln.prototype.DefaultInterpolation=vo;var Xi=class extends Ln{constructor(t,e,i){super(t,e,i)}};Xi.prototype.ValueTypeName="bool";Xi.prototype.ValueBufferType=Array;Xi.prototype.DefaultInterpolation=Cr;Xi.prototype.InterpolantFactoryMethodLinear=void 0;Xi.prototype.InterpolantFactoryMethodSmooth=void 0;var Oo=class extends Ln{constructor(t,e,i,s){super(t,e,i,s)}};Oo.prototype.ValueTypeName="color";var Bo=class extends Ln{constructor(t,e,i,s){super(t,e,i,s)}};Bo.prototype.ValueTypeName="number";var zo=class extends Wi{constructor(t,e,i,s){super(t,e,i,s)}interpolate_(t,e,i,s){let r=this.resultBuffer,a=this.sampleValues,o=this.valueSize,l=(i-e)/(s-e),c=t*o;for(let h=c+o;c!==h;c+=4)Bn.slerpFlat(r,0,a,c-o,a,c,l);return r}},Jr=class extends Ln{constructor(t,e,i,s){super(t,e,i,s)}InterpolantFactoryMethodLinear(t){return new zo(this.times,this.values,this.getValueSize(),t)}};Jr.prototype.ValueTypeName="quaternion";Jr.prototype.InterpolantFactoryMethodSmooth=void 0;var qi=class extends Ln{constructor(t,e,i){super(t,e,i)}};qi.prototype.ValueTypeName="string";qi.prototype.ValueBufferType=Array;qi.prototype.DefaultInterpolation=Cr;qi.prototype.InterpolantFactoryMethodLinear=void 0;qi.prototype.InterpolantFactoryMethodSmooth=void 0;var ko=class extends Ln{constructor(t,e,i,s){super(t,e,i,s)}};ko.prototype.ValueTypeName="vector";var co={enabled:!1,files:{},add:function(n,t){this.enabled!==!1&&(Wu(n)||(this.files[n]=t))},get:function(n){if(this.enabled!==!1&&!Wu(n))return this.files[n]},remove:function(n){delete this.files[n]},clear:function(){this.files={}}};function Wu(n){try{let t=n.slice(n.indexOf(":")+1);return new URL(t).protocol==="blob:"}catch{return!1}}var Go=class{constructor(t,e,i){let s=this,r=!1,a=0,o=0,l,c=[];this.onStart=void 0,this.onLoad=t,this.onProgress=e,this.onError=i,this._abortController=null,this.itemStart=function(h){o++,r===!1&&s.onStart!==void 0&&s.onStart(h,a,o),r=!0},this.itemEnd=function(h){a++,s.onProgress!==void 0&&s.onProgress(h,a,o),a===o&&(r=!1,s.onLoad!==void 0&&s.onLoad())},this.itemError=function(h){s.onError!==void 0&&s.onError(h)},this.resolveURL=function(h){return h=h.normalize("NFC"),l?l(h):h},this.setURLModifier=function(h){return l=h,this},this.addHandler=function(h,d){return c.push(h,d),this},this.removeHandler=function(h){let d=c.indexOf(h);return d!==-1&&c.splice(d,2),this},this.getHandler=function(h){for(let d=0,u=c.length;d<u;d+=2){let p=c[d],g=c[d+1];if(p.global&&(p.lastIndex=0),p.test(h))return g}return null},this.abort=function(){return this.abortController.abort(),this._abortController=null,this}}get abortController(){return this._abortController||(this._abortController=new AbortController),this._abortController}},zd=new Go,tr=class{constructor(t){this.manager=t!==void 0?t:zd,this.crossOrigin="anonymous",this.withCredentials=!1,this.path="",this.resourcePath="",this.requestHeader={},this.priority="auto",this.cache="default",typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}load(){}loadAsync(t,e){let i=this;return new Promise(function(s,r){i.load(t,s,e,r)})}parse(){}setCrossOrigin(t){return this.crossOrigin=t,this}setWithCredentials(t){return this.withCredentials=t,this}setPath(t){return this.path=t,this}setResourcePath(t){return this.resourcePath=t,this}setRequestHeader(t){return this.requestHeader=t,this}setPriority(t){return this.priority=t,this}setCache(t){return this.cache=t,this}abort(){return this}};tr.DEFAULT_MATERIAL_NAME="__DEFAULT";var Ds=new WeakMap,Vo=class extends tr{constructor(t){super(t)}load(t,e,i,s){this.path!==void 0&&(t=this.path+t),t=this.manager.resolveURL(t);let r=this,a=co.get(`image:${t}`);if(a!==void 0){if(a.complete===!0)r.manager.itemStart(t),setTimeout(function(){e&&e(a),r.manager.itemEnd(t)},0);else{let d=Ds.get(a);d===void 0&&(d=[],Ds.set(a,d)),d.push({onLoad:e,onError:s})}return a}let o=ks("img");function l(){h(),e&&e(this);let d=Ds.get(this)||[];for(let u=0;u<d.length;u++){let p=d[u];p.onLoad&&p.onLoad(this)}Ds.delete(this),r.manager.itemEnd(t)}function c(d){h(),s&&s(d),co.remove(`image:${t}`);let u=Ds.get(this)||[];for(let p=0;p<u.length;p++){let g=u[p];g.onError&&g.onError(d)}Ds.delete(this),r.manager.itemError(t),r.manager.itemEnd(t)}function h(){o.removeEventListener("load",l,!1),o.removeEventListener("error",c,!1)}return o.addEventListener("load",l,!1),o.addEventListener("error",c,!1),t.slice(0,5)!=="data:"&&this.crossOrigin!==void 0&&(o.crossOrigin=this.crossOrigin),co.add(`image:${t}`,o),r.manager.itemStart(t),o.fetchPriority=this.priority,o.src=t,o}};var Qr=class extends tr{constructor(t){super(t)}load(t,e,i,s){let r=new yn,a=new Vo(this.manager);return a.setPriority(this.priority),a.setCache(this.cache),a.setCrossOrigin(this.crossOrigin),a.setPath(this.path),a.load(t,function(o){r.image=o,r.needsUpdate=!0,e!==void 0&&e(r)},i,s),r}},Ho=class extends Cn{static registerNode(t){this.prototype._lightNode=t}constructor(t,e=1){super(),this.isLight=!0,this.type="Light",this.color=new ae(t),this.intensity=e}copy(t,e){return super.copy(t,e),this.color.copy(t.color),this.intensity=t.intensity,this}toJSON(t){let e=super.toJSON(t);return e.object.color=this.color.getHex(),e.object.intensity=this.intensity,e}};var Dc=new ge,Xu=new U,qu=new U,Wo=class{constructor(t){this.camera=t,this.intensity=1,this.bias=0,this.biasNode=null,this.filterNode=null,this.shadowNode=null,this.normalBias=0,this.radius=1,this.blurSamples=8,this.mapSize=new ft(512,512),this.mapType=bn,this.map=null,this.mapPass=null,this.matrix=new ge,this.autoUpdate=!0,this.needsUpdate=!1,this._frustum=new Hi,this._frameExtents=new ft(1,1),this._viewportCount=1,this._viewports=[new De(0,0,1,1)]}getViewportCount(){return this._viewportCount}getCamera(){return this.camera}getFrustum(){return this._frustum}updateMatrices(t){let e=this.camera;Xu.setFromMatrixPosition(t.matrixWorld),e.position.copy(Xu),qu.setFromMatrixPosition(t.target.matrixWorld),e.lookAt(qu),e.updateMatrixWorld(),this._updateMatrix(e,this.matrix,this._frustum)}_updateMatrix(t,e,i,s){Dc.multiplyMatrices(t.projectionMatrix,t.matrixWorldInverse),i.setFromProjectionMatrix(Dc,t.coordinateSystem,t.reversedDepth);let r=this._frameExtents,a=s?s.z/r.x:1,o=s?s.w/r.y:1,l=s?s.x/r.x:0,c=s?s.y/r.y:0;t.coordinateSystem===zs||t.reversedDepth?e.set(.5*a,0,0,.5*a+l,0,.5*o,0,.5*o+c,0,0,1,0,0,0,0,1):e.set(.5*a,0,0,.5*a+l,0,.5*o,0,.5*o+c,0,0,.5,.5,0,0,0,1),e.multiply(Dc)}getViewport(t){return this._viewports[t]}getFrameExtents(){return this._frameExtents}dispose(){this.map&&this.map.dispose(),this.mapPass&&this.mapPass.dispose()}copy(t){return this.camera=t.camera.clone(),this.intensity=t.intensity,this.bias=t.bias,this.radius=t.radius,this.autoUpdate=t.autoUpdate,this.needsUpdate=t.needsUpdate,this.normalBias=t.normalBias,this.blurSamples=t.blurSamples,this.mapSize.copy(t.mapSize),this.mapType=t.mapType,this.biasNode=t.biasNode,this.filterNode=t.filterNode,this}clone(){return new this.constructor().copy(this)}toJSON(){let t={};return t.intensity=this.intensity,t.bias=this.bias,t.normalBias=this.normalBias,t.radius=this.radius,t.autoUpdate=this.autoUpdate,t.blurSamples=this.blurSamples,t.mapSize=this.mapSize.toArray(),t.mapType=this.mapType,t.camera=this.camera.toJSON(!1).object,delete t.camera.matrix,t}},so=new U,ro=new Bn,ni=new U,jr=class extends Cn{constructor(){super(),this.isCamera=!0,this.type="Camera",this.matrixWorldInverse=new ge,this.projectionMatrix=new ge,this.projectionMatrixInverse=new ge,this.coordinateSystem=On,this._reversedDepth=!1}get reversedDepth(){return this._reversedDepth}copy(t,e){return super.copy(t,e),this.matrixWorldInverse.copy(t.matrixWorldInverse),this.projectionMatrix.copy(t.projectionMatrix),this.projectionMatrixInverse.copy(t.projectionMatrixInverse),this.coordinateSystem=t.coordinateSystem,this}getWorldDirection(t){return super.getWorldDirection(t).negate()}updateMatrixWorld(t){super.updateMatrixWorld(t),this.matrixWorld.decompose(so,ro,ni),ni.x===1&&ni.y===1&&ni.z===1?this.matrixWorldInverse.copy(this.matrixWorld).invert():this.matrixWorldInverse.compose(so,ro,ni.set(1,1,1)).invert()}updateWorldMatrix(t,e,i=!1){let s=super.updateWorldMatrix(t,e,i);return this.matrixWorld.decompose(so,ro,ni),ni.x===1&&ni.y===1&&ni.z===1?this.matrixWorldInverse.copy(this.matrixWorld).invert():this.matrixWorldInverse.compose(so,ro,ni.set(1,1,1)).invert(),s}clone(){return new this.constructor().copy(this)}},zi=new U,Yu=new ft,Zu=new ft,xn=class extends jr{constructor(t=50,e=1,i=.1,s=2e3){super(),this.isPerspectiveCamera=!0,this.type="PerspectiveCamera",this.fov=t,this.zoom=1,this.near=i,this.far=s,this.focus=10,this.aspect=e,this.view=null,this.filmGauge=35,this.filmOffset=0,this.updateProjectionMatrix()}copy(t,e){return super.copy(t,e),this.fov=t.fov,this.zoom=t.zoom,this.near=t.near,this.far=t.far,this.focus=t.focus,this.aspect=t.aspect,this.view=t.view===null?null:Object.assign({},t.view),this.filmGauge=t.filmGauge,this.filmOffset=t.filmOffset,this}setFocalLength(t){let e=.5*this.getFilmHeight()/t;this.fov=yo*2*Math.atan(e),this.updateProjectionMatrix()}getFocalLength(){let t=Math.tan(oc*.5*this.fov);return .5*this.getFilmHeight()/t}getEffectiveFOV(){return yo*2*Math.atan(Math.tan(oc*.5*this.fov)/this.zoom)}getFilmWidth(){return this.filmGauge*Math.min(this.aspect,1)}getFilmHeight(){return this.filmGauge/Math.max(this.aspect,1)}getViewBounds(t,e,i){zi.set(-1,-1,.5).applyMatrix4(this.projectionMatrixInverse),e.set(zi.x,zi.y).multiplyScalar(-t/zi.z),zi.set(1,1,.5).applyMatrix4(this.projectionMatrixInverse),i.set(zi.x,zi.y).multiplyScalar(-t/zi.z)}getViewSize(t,e){return this.getViewBounds(t,Yu,Zu),e.subVectors(Zu,Yu)}setViewOffset(t,e,i,s,r,a){this.aspect=t/e,this.view===null&&(this.view={enabled:!0,fullWidth:1,fullHeight:1,offsetX:0,offsetY:0,width:1,height:1}),this.view.enabled=!0,this.view.fullWidth=t,this.view.fullHeight=e,this.view.offsetX=i,this.view.offsetY=s,this.view.width=r,this.view.height=a,this.updateProjectionMatrix()}clearViewOffset(){this.view!==null&&(this.view.enabled=!1),this.updateProjectionMatrix()}updateProjectionMatrix(){let t=this.near,e=t*Math.tan(oc*.5*this.fov)/this.zoom,i=2*e,s=this.aspect*i,r=-.5*s,a=this.view;if(this.view!==null&&this.view.enabled){let l=a.fullWidth,c=a.fullHeight;r+=a.offsetX*s/l,e-=a.offsetY*i/c,s*=a.width/l,i*=a.height/c}let o=this.filmOffset;o!==0&&(r+=t*o/this.getFilmWidth()),this.projectionMatrix.makePerspective(r,r+s,e,e-i,t,this.far,this.coordinateSystem,this.reversedDepth),this.projectionMatrixInverse.copy(this.projectionMatrix).invert()}toJSON(t){let e=super.toJSON(t);return e.object.fov=this.fov,e.object.zoom=this.zoom,e.object.near=this.near,e.object.far=this.far,e.object.focus=this.focus,e.object.aspect=this.aspect,this.view!==null&&(e.object.view=Object.assign({},this.view)),e.object.filmGauge=this.filmGauge,e.object.filmOffset=this.filmOffset,e}};var os=class extends jr{constructor(t=-1,e=1,i=1,s=-1,r=.1,a=2e3){super(),this.isOrthographicCamera=!0,this.type="OrthographicCamera",this.zoom=1,this.view=null,this.left=t,this.right=e,this.top=i,this.bottom=s,this.near=r,this.far=a,this.updateProjectionMatrix()}copy(t,e){return super.copy(t,e),this.left=t.left,this.right=t.right,this.top=t.top,this.bottom=t.bottom,this.near=t.near,this.far=t.far,this.zoom=t.zoom,this.view=t.view===null?null:Object.assign({},t.view),this}setViewOffset(t,e,i,s,r,a){this.view===null&&(this.view={enabled:!0,fullWidth:1,fullHeight:1,offsetX:0,offsetY:0,width:1,height:1}),this.view.enabled=!0,this.view.fullWidth=t,this.view.fullHeight=e,this.view.offsetX=i,this.view.offsetY=s,this.view.width=r,this.view.height=a,this.updateProjectionMatrix()}clearViewOffset(){this.view!==null&&(this.view.enabled=!1),this.updateProjectionMatrix()}updateProjectionMatrix(){let t=(this.right-this.left)/(2*this.zoom),e=(this.top-this.bottom)/(2*this.zoom),i=(this.right+this.left)/2,s=(this.top+this.bottom)/2,r=i-t,a=i+t,o=s+e,l=s-e;if(this.view!==null&&this.view.enabled){let c=(this.right-this.left)/this.view.fullWidth/this.zoom,h=(this.top-this.bottom)/this.view.fullHeight/this.zoom;r+=c*this.view.offsetX,a=r+c*this.view.width,o-=h*this.view.offsetY,l=o-h*this.view.height}this.projectionMatrix.makeOrthographic(r,a,o,l,this.near,this.far,this.coordinateSystem,this.reversedDepth),this.projectionMatrixInverse.copy(this.projectionMatrix).invert()}toJSON(t){let e=super.toJSON(t);return e.object.zoom=this.zoom,e.object.left=this.left,e.object.right=this.right,e.object.top=this.top,e.object.bottom=this.bottom,e.object.near=this.near,e.object.far=this.far,this.view!==null&&(e.object.view=Object.assign({},this.view)),e}},Gc=class extends Wo{constructor(){super(new os(-5,5,5,-5,.5,500)),this.isDirectionalLightShadow=!0}},ta=class extends Ho{constructor(t,e){super(t,e),this.isDirectionalLight=!0,this.type="DirectionalLight",this.position.copy(Cn.DEFAULT_UP),this.updateMatrix(),this.target=new Cn,this.shadow=new Gc}dispose(){super.dispose(),this.shadow.dispose()}copy(t,e){return super.copy(t,e),this.target=t.target.clone(),this.shadow=t.shadow.clone(),this}toJSON(t){let e=super.toJSON(t);return e.object.shadow=this.shadow.toJSON(),e.object.target=this.target.uuid,e}};var Ns=-90,Us=1,er=class extends Cn{constructor(t,e,i){super(),this.type="CubeCamera",this.renderTarget=i,this.coordinateSystem=null,this.activeMipmapLevel=0;let s=new xn(Ns,Us,t,e);s.layers=this.layers,this.add(s);let r=new xn(Ns,Us,t,e);r.layers=this.layers,this.add(r);let a=new xn(Ns,Us,t,e);a.layers=this.layers,this.add(a);let o=new xn(Ns,Us,t,e);o.layers=this.layers,this.add(o);let l=new xn(Ns,Us,t,e);l.layers=this.layers,this.add(l);let c=new xn(Ns,Us,t,e);c.layers=this.layers,this.add(c)}updateCoordinateSystem(){let t=this.coordinateSystem,e=this.children.concat(),[i,s,r,a,o,l]=e;for(let c of e)this.remove(c);if(t===On)i.up.set(0,1,0),i.lookAt(1,0,0),s.up.set(0,1,0),s.lookAt(-1,0,0),r.up.set(0,0,-1),r.lookAt(0,1,0),a.up.set(0,0,1),a.lookAt(0,-1,0),o.up.set(0,1,0),o.lookAt(0,0,1),l.up.set(0,1,0),l.lookAt(0,0,-1);else if(t===zs)i.up.set(0,-1,0),i.lookAt(-1,0,0),s.up.set(0,-1,0),s.lookAt(1,0,0),r.up.set(0,0,1),r.lookAt(0,1,0),a.up.set(0,0,-1),a.lookAt(0,-1,0),o.up.set(0,-1,0),o.lookAt(0,0,1),l.up.set(0,-1,0),l.lookAt(0,0,-1);else throw new Error("THREE.CubeCamera.updateCoordinateSystem(): Invalid coordinate system: "+t);for(let c of e)this.add(c),c.updateMatrixWorld()}update(t,e){this.parent===null&&this.updateMatrixWorld();let{renderTarget:i,activeMipmapLevel:s}=this;this.coordinateSystem!==t.coordinateSystem&&(this.coordinateSystem=t.coordinateSystem,this.updateCoordinateSystem());let[r,a,o,l,c,h]=this.children,d=t.getRenderTarget(),u=t.getActiveCubeFace(),p=t.getActiveMipmapLevel(),g=t.xr.enabled;t.xr.enabled=!1;let v=i.texture.mipmapsAutoUpdate;i.texture.mipmapsAutoUpdate=!1;let m=!1;t.isWebGLRenderer===!0?m=t.state.buffers.depth.getReversed():m=t.reversedDepthBuffer,t.setRenderTarget(i,0,s),m&&t.autoClear===!1&&t.clearDepth(),t.render(e,r),t.setRenderTarget(i,1,s),m&&t.autoClear===!1&&t.clearDepth(),t.render(e,a),t.setRenderTarget(i,2,s),m&&t.autoClear===!1&&t.clearDepth(),t.render(e,o),t.setRenderTarget(i,3,s),m&&t.autoClear===!1&&t.clearDepth(),t.render(e,l),t.setRenderTarget(i,4,s),m&&t.autoClear===!1&&t.clearDepth(),t.render(e,c),i.texture.mipmapsAutoUpdate=v,t.setRenderTarget(i,5,s),m&&t.autoClear===!1&&t.clearDepth(),t.render(e,h),t.setRenderTarget(d,u,p),t.xr.enabled=g,i.texture.needsPMREMUpdate=!0}},Xo=class extends xn{constructor(t=[]){super(),this.isArrayCamera=!0,this.isMultiViewCamera=!1,this.cameras=t,this.perCameraFrustumCulled=!1}};var Mh="\\[\\]\\.:\\/",pm=new RegExp("["+Mh+"]","g"),Sh="[^"+Mh+"]",mm="[^"+Mh.replace("\\.","")+"]",gm=/((?:WC+[\/:])*)/.source.replace("WC",Sh),_m=/(WCOD+)?/.source.replace("WCOD",mm),xm=/(?:\.(WC+)(?:\[(.+)\])?)?/.source.replace("WC",Sh),vm=/\.(WC+)(?:\[(.+)\])?/.source.replace("WC",Sh),ym=new RegExp("^"+gm+_m+xm+vm+"$"),Mm=["material","materials","bones","map"],ao=["__proto__","constructor","prototype"],Vc=class{constructor(t,e,i){let s=i||Oe.parseTrackName(e);this._targetGroup=t,this._bindings=t.subscribe_(e,s)}getValue(t,e){this.bind();let i=this._targetGroup.nCachedObjects_,s=this._bindings[i];s!==void 0&&s.getValue(t,e)}setValue(t,e){let i=this._bindings;for(let s=this._targetGroup.nCachedObjects_,r=i.length;s!==r;++s)i[s].setValue(t,e)}bind(){let t=this._bindings;for(let e=this._targetGroup.nCachedObjects_,i=t.length;e!==i;++e)t[e].bind()}unbind(){let t=this._bindings;for(let e=this._targetGroup.nCachedObjects_,i=t.length;e!==i;++e)t[e].unbind()}},Oe=class n{constructor(t,e,i){this.path=e,this.parsedPath=i||n.parseTrackName(e),this.node=n.findNode(t,this.parsedPath.nodeName),this.rootNode=t,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}static create(t,e,i){return t&&t.isAnimationObjectGroup?new n.Composite(t,e,i):new n(t,e,i)}static sanitizeNodeName(t){return t.replace(/\s/g,"_").replace(pm,"")}static parseTrackName(t){let e=ym.exec(t);if(e===null)throw new Error("THREE.PropertyBinding: Cannot parse trackName: "+t);let i={nodeName:e[2],objectName:e[3],objectIndex:e[4],propertyName:e[5],propertyIndex:e[6]},s=i.nodeName&&i.nodeName.lastIndexOf(".");if(s!==void 0&&s!==-1){let r=i.nodeName.substring(s+1);Mm.indexOf(r)!==-1&&(i.nodeName=i.nodeName.substring(0,s),i.objectName=r)}if(i.propertyName===null||i.propertyName.length===0)throw new Error("THREE.PropertyBinding: can not parse propertyName from trackName: "+t);return i}static findNode(t,e){if(e===void 0||e===""||e==="."||e===-1||e===t.name||e===t.uuid)return t;if(t.skeleton){let i=t.skeleton.getBoneByName(e);if(i!==void 0)return i}if(t.children){let i=function(r){for(let a=0;a<r.length;a++){let o=r[a];if(o.name===e||o.uuid===e)return o;let l=i(o.children);if(l)return l}return null},s=i(t.children);if(s)return s}return null}_getValue_unavailable(){}_setValue_unavailable(){}_getValue_direct(t,e){t[e]=this.targetObject[this.propertyName]}_getValue_array(t,e){let i=this.resolvedProperty;for(let s=0,r=i.length;s!==r;++s)t[e++]=i[s]}_getValue_arrayElement(t,e){t[e]=this.resolvedProperty[this.propertyIndex]}_getValue_toArray(t,e){this.resolvedProperty.toArray(t,e)}_setValue_direct(t,e){this.targetObject[this.propertyName]=t[e]}_setValue_direct_setNeedsUpdate(t,e){this.targetObject[this.propertyName]=t[e],this.targetObject.needsUpdate=!0}_setValue_direct_setMatrixWorldNeedsUpdate(t,e){this.targetObject[this.propertyName]=t[e],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_array(t,e){let i=this.resolvedProperty;for(let s=0,r=i.length;s!==r;++s)i[s]=t[e++]}_setValue_array_setNeedsUpdate(t,e){let i=this.resolvedProperty;for(let s=0,r=i.length;s!==r;++s)i[s]=t[e++];this.targetObject.needsUpdate=!0}_setValue_array_setMatrixWorldNeedsUpdate(t,e){let i=this.resolvedProperty;for(let s=0,r=i.length;s!==r;++s)i[s]=t[e++];this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_arrayElement(t,e){this.resolvedProperty[this.propertyIndex]=t[e]}_setValue_arrayElement_setNeedsUpdate(t,e){this.resolvedProperty[this.propertyIndex]=t[e],this.targetObject.needsUpdate=!0}_setValue_arrayElement_setMatrixWorldNeedsUpdate(t,e){this.resolvedProperty[this.propertyIndex]=t[e],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_fromArray(t,e){this.resolvedProperty.fromArray(t,e)}_setValue_fromArray_setNeedsUpdate(t,e){this.resolvedProperty.fromArray(t,e),this.targetObject.needsUpdate=!0}_setValue_fromArray_setMatrixWorldNeedsUpdate(t,e){this.resolvedProperty.fromArray(t,e),this.targetObject.matrixWorldNeedsUpdate=!0}_getValue_unbound(t,e){this.bind(),this.getValue(t,e)}_setValue_unbound(t,e){this.bind(),this.setValue(t,e)}bind(){let t=this.node,e=this.parsedPath,i=e.objectName,s=e.propertyName,r=e.propertyIndex;if(t||(t=n.findNode(this.rootNode,e.nodeName),this.node=t),this.getValue=this._getValue_unavailable,this.setValue=this._setValue_unavailable,!t){Jt("PropertyBinding: No target node found for track: "+this.path+".");return}if(ao.includes(i)||ao.includes(e.objectIndex)||ao.includes(s)||ao.includes(r)){Kt("PropertyBinding: Can not bind to unsafe property for track: "+this.path+".");return}if(i){let c=e.objectIndex;switch(i){case"materials":if(!t.material){Kt("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!t.material.materials){Kt("PropertyBinding: Can not bind to material.materials as node.material does not have a materials array.",this);return}t=t.material.materials;break;case"bones":if(!t.skeleton){Kt("PropertyBinding: Can not bind to bones as node does not have a skeleton.",this);return}t=t.skeleton.bones;for(let h=0;h<t.length;h++)if(t[h].name===c){c=h;break}break;case"map":if("map"in t){t=t.map;break}if(!t.material){Kt("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!t.material.map){Kt("PropertyBinding: Can not bind to material.map as node.material does not have a map.",this);return}t=t.material.map;break;default:if(t[i]===void 0){Kt("PropertyBinding: Can not bind to objectName of node undefined.",this);return}t=t[i]}if(c!==void 0){if(t[c]===void 0){Kt("PropertyBinding: Trying to bind to objectIndex of objectName, but is undefined.",this,t);return}t=t[c]}}let a=t[s];if(a===void 0){let c=e.nodeName;Kt("PropertyBinding: Trying to update property for track: "+c+"."+s+" but it wasn't found.",t);return}let o=this.Versioning.None;this.targetObject=t,t.isMaterial===!0?o=this.Versioning.NeedsUpdate:t.isObject3D===!0&&(o=this.Versioning.MatrixWorldNeedsUpdate);let l=this.BindingType.Direct;if(r!==void 0){if(s==="morphTargetInfluences"){if(!t.geometry){Kt("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.",this);return}if(!t.geometry.morphAttributes){Kt("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.morphAttributes.",this);return}t.morphTargetDictionary[r]!==void 0&&(r=t.morphTargetDictionary[r])}if(a[r]===void 0){Kt("PropertyBinding: Trying to update property index for track: "+this.path+" but it wasn't found.",t);return}l=this.BindingType.ArrayElement,this.resolvedProperty=a,this.propertyIndex=r}else a.fromArray!==void 0&&a.toArray!==void 0?(l=this.BindingType.HasFromToArray,this.resolvedProperty=a):Array.isArray(a)?(l=this.BindingType.EntireArray,this.resolvedProperty=a):this.propertyName=s;this.getValue=this.GetterByBindingType[l],this.setValue=this.SetterByBindingTypeAndVersioning[l][o]}unbind(){this.node=null,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}};Oe.Composite=Vc;Oe.prototype.BindingType={Direct:0,EntireArray:1,ArrayElement:2,HasFromToArray:3};Oe.prototype.Versioning={None:0,NeedsUpdate:1,MatrixWorldNeedsUpdate:2};Oe.prototype.GetterByBindingType=[Oe.prototype._getValue_direct,Oe.prototype._getValue_array,Oe.prototype._getValue_arrayElement,Oe.prototype._getValue_toArray];Oe.prototype.SetterByBindingTypeAndVersioning=[[Oe.prototype._setValue_direct,Oe.prototype._setValue_direct_setNeedsUpdate,Oe.prototype._setValue_direct_setMatrixWorldNeedsUpdate],[Oe.prototype._setValue_array,Oe.prototype._setValue_array_setNeedsUpdate,Oe.prototype._setValue_array_setMatrixWorldNeedsUpdate],[Oe.prototype._setValue_arrayElement,Oe.prototype._setValue_arrayElement_setNeedsUpdate,Oe.prototype._setValue_arrayElement_setMatrixWorldNeedsUpdate],[Oe.prototype._setValue_fromArray,Oe.prototype._setValue_fromArray_setNeedsUpdate,Oe.prototype._setValue_fromArray_setMatrixWorldNeedsUpdate]];var Vy=new Float32Array(1);var Hc=class{static{this.prototype.isMatrix2=!0}constructor(t,e,i,s){this.elements=[1,0,0,1],t!==void 0&&this.set(t,e,i,s)}identity(){return this.set(1,0,0,1),this}fromArray(t,e=0){for(let i=0;i<4;i++)this.elements[i]=t[i+e];return this}set(t,e,i,s){let r=this.elements;return r[0]=t,r[2]=e,r[1]=i,r[3]=s,this}};function bh(n,t,e,i){let s=Sm(i);switch(e){case hh:return n*t;case $o:return n*t/s.components*s.byteLength;case Jo:return n*t/s.components*s.byteLength;case Ki:return n*t*2/s.components*s.byteLength;case Qo:return n*t*2/s.components*s.byteLength;case uh:return n*t*3/s.components*s.byteLength;case Jn:return n*t*4/s.components*s.byteLength;case jo:return n*t*4/s.components*s.byteLength;case ia:case sa:return Math.floor((n+3)/4)*Math.floor((t+3)/4)*8;case ra:case aa:return Math.floor((n+3)/4)*Math.floor((t+3)/4)*16;case el:case il:return Math.max(n,16)*Math.max(t,8)/4;case tl:case nl:return Math.max(n,8)*Math.max(t,8)/2;case sl:case rl:case ol:case ll:return Math.floor((n+3)/4)*Math.floor((t+3)/4)*8;case al:case oa:case cl:return Math.floor((n+3)/4)*Math.floor((t+3)/4)*16;case hl:return Math.floor((n+3)/4)*Math.floor((t+3)/4)*16;case ul:return Math.floor((n+4)/5)*Math.floor((t+3)/4)*16;case dl:return Math.floor((n+4)/5)*Math.floor((t+4)/5)*16;case fl:return Math.floor((n+5)/6)*Math.floor((t+4)/5)*16;case pl:return Math.floor((n+5)/6)*Math.floor((t+5)/6)*16;case ml:return Math.floor((n+7)/8)*Math.floor((t+4)/5)*16;case gl:return Math.floor((n+7)/8)*Math.floor((t+5)/6)*16;case _l:return Math.floor((n+7)/8)*Math.floor((t+7)/8)*16;case xl:return Math.floor((n+9)/10)*Math.floor((t+4)/5)*16;case vl:return Math.floor((n+9)/10)*Math.floor((t+5)/6)*16;case yl:return Math.floor((n+9)/10)*Math.floor((t+7)/8)*16;case Ml:return Math.floor((n+9)/10)*Math.floor((t+9)/10)*16;case Sl:return Math.floor((n+11)/12)*Math.floor((t+9)/10)*16;case bl:return Math.floor((n+11)/12)*Math.floor((t+11)/12)*16;case Tl:case wl:case Al:return Math.ceil(n/4)*Math.ceil(t/4)*16;case El:case Cl:return Math.ceil(n/4)*Math.ceil(t/4)*8;case la:case Rl:return Math.ceil(n/4)*Math.ceil(t/4)*16}throw new Error(`Unable to determine texture byte length for ${e} format.`)}function Sm(n){switch(n){case bn:case ah:return{byteLength:1,components:1};case sr:case oh:case Dn:return{byteLength:2,components:1};case Zo:case Ko:return{byteLength:2,components:4};case $n:case Yo:case un:return{byteLength:4,components:1};case lh:case ch:return{byteLength:4,components:3}}throw new Error(`THREE.TextureUtils: Unknown texture type ${n}.`)}typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("register",{detail:{revision:"188"}}));typeof window<"u"&&(window.__THREE__?Jt("WARNING: Multiple instances of Three.js being imported."):window.__THREE__="188");/**
 * @license
 * Copyright 2010-2026 Three.js Authors
 * SPDX-License-Identifier: MIT
 */function lf(){let n=null,t=!1,e=null,i=null;function s(r,a){i=n.requestAnimationFrame(s),e(r,a)}return{start:function(){t!==!0&&e!==null&&n!==null&&(i=n.requestAnimationFrame(s),t=!0)},stop:function(){n!==null&&n.cancelAnimationFrame(i),t=!1},setAnimationLoop:function(r){e=r},setContext:function(r){n=r}}}function Im(n){let t=new WeakMap;function e(l,c){let h=l.array,d=l.usage,u=h.byteLength,p=n.createBuffer();n.bindBuffer(c,p),n.bufferData(c,h,d),l.onUploadCallback();let g;if(h instanceof Float32Array)g=n.FLOAT;else if(typeof Float16Array<"u"&&h instanceof Float16Array)g=n.HALF_FLOAT;else if(h instanceof Uint16Array)g=n.UNSIGNED_SHORT;else if(h instanceof Int16Array)g=n.SHORT;else if(h instanceof Uint32Array)g=n.UNSIGNED_INT;else if(h instanceof Int32Array)g=n.INT;else if(h instanceof Int8Array)g=n.BYTE;else if(h instanceof Uint8Array)g=n.UNSIGNED_BYTE;else if(h instanceof Uint8ClampedArray)g=n.UNSIGNED_BYTE;else throw new Error("THREE.WebGLAttributes: Unsupported buffer data format: "+h);return{buffer:p,type:g,bytesPerElement:h.BYTES_PER_ELEMENT,version:l.version,size:u}}function i(l,c,h){let d=c.array,u=c.updateRanges;if(n.bindBuffer(h,l),u.length===0)n.bufferSubData(h,0,d);else{u.sort(s);let p=0;for(let g=1;g<u.length;g++){let v=u[p],m=u[g];m.start<=v.start+v.count+1?v.count=Math.max(v.count,m.start+m.count-v.start):(++p,u[p]=m)}u.length=p+1;for(let g=0,v=u.length;g<v;g++){let m=u[g];n.bufferSubData(h,m.start*d.BYTES_PER_ELEMENT,d,m.start,m.count)}c.clearUpdateRanges()}c.onUploadCallback()}function s(l,c){return l.start-c.start}function r(l){return l.isInterleavedBufferAttribute&&(l=l.data),t.get(l)}function a(l){l.isInterleavedBufferAttribute&&(l=l.data);let c=t.get(l);c&&(n.deleteBuffer(c.buffer),t.delete(l))}function o(l,c){if(l.isInterleavedBufferAttribute&&(l=l.data),l.isGLBufferAttribute){let d=t.get(l);(!d||d.version<l.version)&&t.set(l,{buffer:l.buffer,type:l.type,bytesPerElement:l.elementSize,version:l.version});return}let h=t.get(l);if(h===void 0)t.set(l,e(l,c));else if(h.version<l.version){if(h.size!==l.array.byteLength)throw new Error("THREE.WebGLAttributes: The size of the buffer attribute's array buffer does not match the original size. Resizing buffer attributes is not supported.");i(h.buffer,l,c),h.version=l.version}}return{get:r,remove:a,update:o}}var Pm=`#ifdef USE_ALPHAHASH
	if ( diffuseColor.a < getAlphaHashThreshold( vPosition ) ) discard;
#endif`,Lm=`#ifdef USE_ALPHAHASH
	const float ALPHA_HASH_SCALE = 0.05;
	float hash2D( vec2 value ) {
		return fract( 1.0e4 * sin( 17.0 * value.x + 0.1 * value.y ) * ( 0.1 + abs( sin( 13.0 * value.y + value.x ) ) ) );
	}
	float hash3D( vec3 value ) {
		return hash2D( vec2( hash2D( value.xy ), value.z ) );
	}
	float getAlphaHashThreshold( vec3 position ) {
		float maxDeriv = max(
			length( dFdx( position.xyz ) ),
			length( dFdy( position.xyz ) )
		);
		float pixScale = 1.0 / ( ALPHA_HASH_SCALE * maxDeriv );
		vec2 pixScales = vec2(
			exp2( floor( log2( pixScale ) ) ),
			exp2( ceil( log2( pixScale ) ) )
		);
		vec2 alpha = vec2(
			hash3D( floor( pixScales.x * position.xyz ) ),
			hash3D( floor( pixScales.y * position.xyz ) )
		);
		float lerpFactor = fract( log2( pixScale ) );
		float x = ( 1.0 - lerpFactor ) * alpha.x + lerpFactor * alpha.y;
		float a = min( lerpFactor, 1.0 - lerpFactor );
		vec3 cases = vec3(
			x * x / ( 2.0 * a * ( 1.0 - a ) ),
			( x - 0.5 * a ) / ( 1.0 - a ),
			1.0 - ( ( 1.0 - x ) * ( 1.0 - x ) / ( 2.0 * a * ( 1.0 - a ) ) )
		);
		float threshold = ( x < ( 1.0 - a ) )
			? ( ( x < a ) ? cases.x : cases.y )
			: cases.z;
		return clamp( threshold , 1.0e-6, 1.0 );
	}
#endif`,Dm=`#ifdef USE_ALPHAMAP
	diffuseColor.a *= texture2D( alphaMap, vAlphaMapUv ).g;
#endif`,Nm=`#ifdef USE_ALPHAMAP
	uniform sampler2D alphaMap;
#endif`,Um=`#ifdef USE_ALPHATEST
	#ifdef ALPHA_TO_COVERAGE
	diffuseColor.a = smoothstep( alphaTest, alphaTest + fwidth( diffuseColor.a ), diffuseColor.a );
	if ( diffuseColor.a == 0.0 ) discard;
	#else
	if ( diffuseColor.a < alphaTest ) discard;
	#endif
#endif`,Fm=`#ifdef USE_ALPHATEST
	uniform float alphaTest;
#endif`,Om=`#ifdef USE_AOMAP
	float ambientOcclusion = ( texture2D( aoMap, vAoMapUv ).r - 1.0 ) * aoMapIntensity + 1.0;
	#if defined( STANDARD )
		reflectedLight.indirectDiffuse *= computeMultiBounceOcclusion( ambientOcclusion, material.diffuseContribution );
	#else
		reflectedLight.indirectDiffuse *= ambientOcclusion;
	#endif
	#if defined( USE_CLEARCOAT ) 
		clearcoatSpecularIndirect *= computeSpecularOcclusion( saturate( dot( geometryClearcoatNormal, geometryViewDir ) ), ambientOcclusion, material.clearcoatRoughness );
	#endif
	#if defined( USE_SHEEN ) 
		sheenSpecularIndirect *= ambientOcclusion;
	#endif
	#if defined( STANDARD )
		float dotNV = saturate( dot( geometryNormal, geometryViewDir ) );
		float specularOcclusion = computeSpecularOcclusion( dotNV, ambientOcclusion, material.roughness );
		reflectedLight.indirectSpecular *= computeMultiBounceOcclusion( specularOcclusion, material.specularColorBlended );
	#endif
#endif`,Bm=`#ifdef USE_AOMAP
	uniform sampler2D aoMap;
	uniform float aoMapIntensity;
#endif`,zm=`#ifdef USE_BATCHING
	#if ! defined( GL_ANGLE_multi_draw )
	#define gl_DrawID _gl_DrawID
	uniform int _gl_DrawID;
	#endif
	uniform highp sampler2D batchingTexture;
	uniform highp usampler2D batchingIdTexture;
	mat4 getBatchingMatrix( const in float i ) {
		int size = textureSize( batchingTexture, 0 ).x;
		int j = int( i ) * 4;
		int x = j % size;
		int y = j / size;
		vec4 v1 = texelFetch( batchingTexture, ivec2( x, y ), 0 );
		vec4 v2 = texelFetch( batchingTexture, ivec2( x + 1, y ), 0 );
		vec4 v3 = texelFetch( batchingTexture, ivec2( x + 2, y ), 0 );
		vec4 v4 = texelFetch( batchingTexture, ivec2( x + 3, y ), 0 );
		return mat4( v1, v2, v3, v4 );
	}
	float getIndirectIndex( const in int i ) {
		int size = textureSize( batchingIdTexture, 0 ).x;
		int x = i % size;
		int y = i / size;
		return float( texelFetch( batchingIdTexture, ivec2( x, y ), 0 ).r );
	}
#endif
#ifdef USE_BATCHING_COLOR
	uniform sampler2D batchingColorTexture;
	vec4 getBatchingColor( const in float i ) {
		int size = textureSize( batchingColorTexture, 0 ).x;
		int j = int( i );
		int x = j % size;
		int y = j / size;
		return texelFetch( batchingColorTexture, ivec2( x, y ), 0 );
	}
#endif`,km=`#ifdef USE_BATCHING
	mat4 batchingMatrix = getBatchingMatrix( getIndirectIndex( gl_DrawID ) );
#endif`,Gm=`vec3 transformed = vec3( position );
#ifdef USE_ALPHAHASH
	vPosition = vec3( position );
#endif`,Vm=`vec3 objectNormal = vec3( normal );
#ifdef USE_TANGENT
	vec3 objectTangent = vec3( tangent.xyz );
#endif`,Hm=`float G_BlinnPhong_Implicit( ) {
	return 0.25;
}
float D_BlinnPhong( const in float shininess, const in float dotNH ) {
	return RECIPROCAL_PI * ( shininess * 0.5 + 1.0 ) * pow( dotNH, shininess );
}
vec3 BRDF_BlinnPhong( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in vec3 specularColor, const in float shininess ) {
	vec3 halfDir = normalize( lightDir + viewDir );
	float dotNH = saturate( dot( normal, halfDir ) );
	float dotVH = saturate( dot( viewDir, halfDir ) );
	vec3 F = F_Schlick( specularColor, 1.0, dotVH );
	float G = G_BlinnPhong_Implicit( );
	float D = D_BlinnPhong( shininess, dotNH );
	return F * ( G * D );
} // validated`,Wm=`#ifdef USE_IRIDESCENCE
	const mat3 XYZ_TO_REC709 = mat3(
		 3.2404542, -0.9692660,  0.0556434,
		-1.5371385,  1.8760108, -0.2040259,
		-0.4985314,  0.0415560,  1.0572252
	);
	vec3 Fresnel0ToIor( vec3 fresnel0 ) {
		vec3 sqrtF0 = sqrt( fresnel0 );
		return ( vec3( 1.0 ) + sqrtF0 ) / ( vec3( 1.0 ) - sqrtF0 );
	}
	vec3 IorToFresnel0( vec3 transmittedIor, float incidentIor ) {
		return pow2( ( transmittedIor - vec3( incidentIor ) ) / ( transmittedIor + vec3( incidentIor ) ) );
	}
	float IorToFresnel0( float transmittedIor, float incidentIor ) {
		return pow2( ( transmittedIor - incidentIor ) / ( transmittedIor + incidentIor ));
	}
	vec3 evalSensitivity( float OPD, vec3 shift ) {
		float phase = 2.0 * PI * OPD * 1.0e-9;
		vec3 val = vec3( 5.4856e-13, 4.4201e-13, 5.2481e-13 );
		vec3 pos = vec3( 1.6810e+06, 1.7953e+06, 2.2084e+06 );
		vec3 var = vec3( 4.3278e+09, 9.3046e+09, 6.6121e+09 );
		vec3 xyz = val * sqrt( 2.0 * PI * var ) * cos( pos * phase + shift ) * exp( - pow2( phase ) * var );
		xyz.x += 9.7470e-14 * sqrt( 2.0 * PI * 4.5282e+09 ) * cos( 2.2399e+06 * phase + shift[ 0 ] ) * exp( - 4.5282e+09 * pow2( phase ) );
		xyz /= 1.0685e-7;
		vec3 rgb = XYZ_TO_REC709 * xyz;
		return rgb;
	}
	vec3 evalIridescence( float outsideIOR, float eta2, float cosTheta1, float thinFilmThickness, vec3 baseF0 ) {
		vec3 I;
		float iridescenceIOR = mix( outsideIOR, eta2, smoothstep( 0.0, 0.03, thinFilmThickness ) );
		float sinTheta2Sq = pow2( outsideIOR / iridescenceIOR ) * ( 1.0 - pow2( cosTheta1 ) );
		float cosTheta2Sq = 1.0 - sinTheta2Sq;
		if ( cosTheta2Sq < 0.0 ) {
			return vec3( 1.0 );
		}
		float cosTheta2 = sqrt( cosTheta2Sq );
		float R0 = IorToFresnel0( iridescenceIOR, outsideIOR );
		float R12 = F_Schlick( R0, 1.0, cosTheta1 );
		float T121 = 1.0 - R12;
		float phi12 = 0.0;
		if ( iridescenceIOR < outsideIOR ) phi12 = PI;
		float phi21 = PI - phi12;
		vec3 baseIOR = Fresnel0ToIor( clamp( baseF0, 0.0, 0.9999 ) );		vec3 R1 = IorToFresnel0( baseIOR, iridescenceIOR );
		vec3 R23 = F_Schlick( R1, 1.0, cosTheta2 );
		vec3 phi23 = vec3( 0.0 );
		if ( baseIOR[ 0 ] < iridescenceIOR ) phi23[ 0 ] = PI;
		if ( baseIOR[ 1 ] < iridescenceIOR ) phi23[ 1 ] = PI;
		if ( baseIOR[ 2 ] < iridescenceIOR ) phi23[ 2 ] = PI;
		float OPD = 2.0 * iridescenceIOR * thinFilmThickness * cosTheta2;
		vec3 phi = vec3( phi21 ) + phi23;
		vec3 R123 = clamp( R12 * R23, 1e-5, 0.9999 );
		vec3 r123 = sqrt( R123 );
		vec3 Rs = pow2( T121 ) * R23 / ( vec3( 1.0 ) - R123 );
		vec3 C0 = R12 + Rs;
		I = C0;
		vec3 Cm = Rs - T121;
		for ( int m = 1; m <= 2; ++ m ) {
			Cm *= r123;
			vec3 Sm = 2.0 * evalSensitivity( float( m ) * OPD, float( m ) * phi );
			I += Cm * Sm;
		}
		return max( I, vec3( 0.0 ) );
	}
#endif`,Xm=`#ifdef USE_BUMPMAP
	uniform sampler2D bumpMap;
	uniform float bumpScale;
	vec2 dHdxy_fwd() {
		vec2 dSTdx = dFdx( vBumpMapUv );
		vec2 dSTdy = dFdy( vBumpMapUv );
		float Hll = bumpScale * texture2D( bumpMap, vBumpMapUv ).x;
		float dBx = bumpScale * texture2D( bumpMap, vBumpMapUv + dSTdx ).x - Hll;
		float dBy = bumpScale * texture2D( bumpMap, vBumpMapUv + dSTdy ).x - Hll;
		return vec2( dBx, dBy );
	}
	vec3 perturbNormalArb( vec3 surf_pos, vec3 surf_norm, vec2 dHdxy, float faceDirection ) {
		vec3 vSigmaX = normalize( dFdx( surf_pos.xyz ) );
		vec3 vSigmaY = normalize( dFdy( surf_pos.xyz ) );
		vec3 vN = surf_norm;
		vec3 R1 = cross( vSigmaY, vN );
		vec3 R2 = cross( vN, vSigmaX );
		float fDet = dot( vSigmaX, R1 ) * faceDirection;
		vec3 vGrad = sign( fDet ) * ( dHdxy.x * R1 + dHdxy.y * R2 );
		return normalize( abs( fDet ) * surf_norm - vGrad );
	}
#endif`,qm=`#if NUM_CLIPPING_PLANES > 0
	vec4 plane;
	#ifdef ALPHA_TO_COVERAGE
		float distanceToPlane, distanceGradient;
		float clipOpacity = 1.0;
		#pragma unroll_loop_start
		for ( int i = 0; i < UNION_CLIPPING_PLANES; i ++ ) {
			plane = clippingPlanes[ i ];
			distanceToPlane = - dot( vClipPosition, plane.xyz ) + plane.w;
			distanceGradient = fwidth( distanceToPlane ) / 2.0;
			clipOpacity *= smoothstep( - distanceGradient, distanceGradient, distanceToPlane );
			if ( clipOpacity == 0.0 ) discard;
		}
		#pragma unroll_loop_end
		#if UNION_CLIPPING_PLANES < NUM_CLIPPING_PLANES
			float unionClipOpacity = 1.0;
			#pragma unroll_loop_start
			for ( int i = UNION_CLIPPING_PLANES; i < NUM_CLIPPING_PLANES; i ++ ) {
				plane = clippingPlanes[ i ];
				distanceToPlane = - dot( vClipPosition, plane.xyz ) + plane.w;
				distanceGradient = fwidth( distanceToPlane ) / 2.0;
				unionClipOpacity *= 1.0 - smoothstep( - distanceGradient, distanceGradient, distanceToPlane );
			}
			#pragma unroll_loop_end
			clipOpacity *= 1.0 - unionClipOpacity;
		#endif
		diffuseColor.a *= clipOpacity;
		if ( diffuseColor.a == 0.0 ) discard;
	#else
		#pragma unroll_loop_start
		for ( int i = 0; i < UNION_CLIPPING_PLANES; i ++ ) {
			plane = clippingPlanes[ i ];
			if ( dot( vClipPosition, plane.xyz ) > plane.w ) discard;
		}
		#pragma unroll_loop_end
		#if UNION_CLIPPING_PLANES < NUM_CLIPPING_PLANES
			bool clipped = true;
			#pragma unroll_loop_start
			for ( int i = UNION_CLIPPING_PLANES; i < NUM_CLIPPING_PLANES; i ++ ) {
				plane = clippingPlanes[ i ];
				clipped = ( dot( vClipPosition, plane.xyz ) > plane.w ) && clipped;
			}
			#pragma unroll_loop_end
			if ( clipped ) discard;
		#endif
	#endif
#endif`,Ym=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
	uniform vec4 clippingPlanes[ NUM_CLIPPING_PLANES ];
#endif`,Zm=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
#endif`,Km=`#if NUM_CLIPPING_PLANES > 0
	vClipPosition = - mvPosition.xyz;
#endif`,$m=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	diffuseColor *= vColor;
#endif`,Jm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	varying vec4 vColor;
#endif`,Qm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
	varying vec4 vColor;
#endif`,jm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
	vColor = vec4( 1.0 );
#endif
#ifdef USE_COLOR_ALPHA
	vColor *= color;
#elif defined( USE_COLOR )
	vColor.rgb *= color;
#endif
#ifdef USE_INSTANCING_COLOR
	vColor.rgb *= instanceColor.rgb;
#endif
#ifdef USE_BATCHING_COLOR
	vColor *= getBatchingColor( getIndirectIndex( gl_DrawID ) );
#endif`,t0=`#define PI 3.141592653589793
#define PI2 6.283185307179586
#define PI_HALF 1.5707963267948966
#define RECIPROCAL_PI 0.3183098861837907
#define RECIPROCAL_PI2 0.15915494309189535
#define EPSILON 1e-6
#ifndef saturate
#define saturate( a ) clamp( a, 0.0, 1.0 )
#endif
#define whiteComplement( a ) ( 1.0 - saturate( a ) )
float pow2( const in float x ) { return x*x; }
vec3 pow2( const in vec3 x ) { return x*x; }
float pow3( const in float x ) { return x*x*x; }
float pow4( const in float x ) { float x2 = x*x; return x2*x2; }
float max3( const in vec3 v ) { return max( max( v.x, v.y ), v.z ); }
float average( const in vec3 v ) { return dot( v, vec3( 0.3333333 ) ); }
highp float rand( const in vec2 uv ) {
	const highp float a = 12.9898, b = 78.233, c = 43758.5453;
	highp float dt = dot( uv.xy, vec2( a,b ) ), sn = mod( dt, PI );
	return fract( sin( sn ) * c );
}
#ifdef HIGH_PRECISION
	float precisionSafeLength( vec3 v ) { return length( v ); }
#else
	float precisionSafeLength( vec3 v ) {
		float maxComponent = max3( abs( v ) );
		return length( v / maxComponent ) * maxComponent;
	}
#endif
struct IncidentLight {
	vec3 color;
	vec3 direction;
	bool visible;
};
struct ReflectedLight {
	vec3 directDiffuse;
	vec3 directSpecular;
	vec3 indirectDiffuse;
	vec3 indirectSpecular;
};
#ifdef USE_ALPHAHASH
	varying vec3 vPosition;
#endif
vec3 transformDirection( in vec3 dir, in mat4 matrix ) {
	return normalize( ( matrix * vec4( dir, 0.0 ) ).xyz );
}
#define inverseTransformDirection transformDirectionByInverseViewMatrix
vec3 transformNormalByInverseViewMatrix( in vec3 normal, in mat4 viewMatrix ) {
	return normalize( ( vec4( normal, 0.0 ) * viewMatrix ).xyz );
}
vec3 transformDirectionByInverseViewMatrix( in vec3 dir, in mat4 viewMatrix ) {
	return normalize( ( vec4( dir, 0.0 ) * viewMatrix ).xyz );
}
bool isPerspectiveMatrix( mat4 m ) {
	return m[ 2 ][ 3 ] == - 1.0;
}
vec2 equirectUv( in vec3 dir ) {
	float u = atan( dir.z, dir.x ) * RECIPROCAL_PI2 + 0.5;
	float v = asin( clamp( dir.y, - 1.0, 1.0 ) ) * RECIPROCAL_PI + 0.5;
	return vec2( u, v );
}
vec3 BRDF_Lambert( const in vec3 diffuseColor ) {
	return RECIPROCAL_PI * diffuseColor;
}
vec3 F_Schlick( const in vec3 f0, const in float f90, const in float dotVH ) {
	float fresnel = exp2( ( - 5.55473 * dotVH - 6.98316 ) * dotVH );
	return f0 * ( 1.0 - fresnel ) + ( f90 * fresnel );
}
float F_Schlick( const in float f0, const in float f90, const in float dotVH ) {
	float fresnel = exp2( ( - 5.55473 * dotVH - 6.98316 ) * dotVH );
	return f0 * ( 1.0 - fresnel ) + ( f90 * fresnel );
} // validated`,e0=`vec3 transformedNormal = objectNormal;
#ifdef USE_TANGENT
	vec3 transformedTangent = objectTangent;
#endif
#ifdef USE_BATCHING
	mat3 bm = mat3( batchingMatrix );
	transformedNormal /= vec3( dot( bm[ 0 ], bm[ 0 ] ), dot( bm[ 1 ], bm[ 1 ] ), dot( bm[ 2 ], bm[ 2 ] ) );
	transformedNormal = bm * transformedNormal;
	#ifdef USE_TANGENT
		transformedTangent = bm * transformedTangent;
	#endif
#endif
#ifdef USE_INSTANCING
	mat3 im = mat3( instanceMatrix );
	transformedNormal /= vec3( dot( im[ 0 ], im[ 0 ] ), dot( im[ 1 ], im[ 1 ] ), dot( im[ 2 ], im[ 2 ] ) );
	transformedNormal = im * transformedNormal;
	#ifdef USE_TANGENT
		transformedTangent = im * transformedTangent;
	#endif
#endif
transformedNormal = normalMatrix * transformedNormal;
#ifdef FLIP_SIDED
	transformedNormal = - transformedNormal;
#endif
#ifdef USE_TANGENT
	transformedTangent = ( modelViewMatrix * vec4( transformedTangent, 0.0 ) ).xyz;
#endif`,n0=`#ifdef USE_DISPLACEMENTMAP
	uniform sampler2D displacementMap;
	uniform float displacementScale;
	uniform float displacementBias;
#endif`,i0=`#ifdef USE_DISPLACEMENTMAP
	transformed += normalize( objectNormal ) * ( texture2D( displacementMap, vDisplacementMapUv ).x * displacementScale + displacementBias );
#endif`,s0=`#ifdef USE_EMISSIVEMAP
	vec4 emissiveColor = texture2D( emissiveMap, vEmissiveMapUv );
	#ifdef DECODE_VIDEO_TEXTURE_EMISSIVE
		emissiveColor = sRGBTransferEOTF( emissiveColor );
	#endif
	totalEmissiveRadiance *= emissiveColor.rgb;
#endif`,r0=`#ifdef USE_EMISSIVEMAP
	uniform sampler2D emissiveMap;
#endif`,a0="gl_FragColor = linearToOutputTexel( gl_FragColor );",o0=`vec4 LinearTransferOETF( in vec4 value ) {
	return value;
}
vec4 sRGBTransferEOTF( in vec4 value ) {
	return vec4( mix( pow( value.rgb * 0.9478672986 + vec3( 0.0521327014 ), vec3( 2.4 ) ), value.rgb * 0.0773993808, vec3( lessThanEqual( value.rgb, vec3( 0.04045 ) ) ) ), value.a );
}
vec4 sRGBTransferOETF( in vec4 value ) {
	return vec4( mix( pow( value.rgb, vec3( 0.41666 ) ) * 1.055 - vec3( 0.055 ), value.rgb * 12.92, vec3( lessThanEqual( value.rgb, vec3( 0.0031308 ) ) ) ), value.a );
}`,l0=`#ifdef USE_ENVMAP
	#ifdef ENV_WORLDPOS
		vec3 cameraToFrag;
		if ( isOrthographic ) {
			cameraToFrag = normalize( vec3( - viewMatrix[ 0 ][ 2 ], - viewMatrix[ 1 ][ 2 ], - viewMatrix[ 2 ][ 2 ] ) );
		} else {
			cameraToFrag = normalize( vWorldPosition - cameraPosition );
		}
		vec3 worldNormal = transformNormalByInverseViewMatrix( normal, viewMatrix );
		#ifdef ENVMAP_MODE_REFLECTION
			vec3 reflectVec = reflect( cameraToFrag, worldNormal );
		#else
			vec3 reflectVec = refract( cameraToFrag, worldNormal, refractionRatio );
		#endif
	#else
		vec3 reflectVec = vReflect;
	#endif
	#ifdef ENVMAP_TYPE_CUBE
		vec4 envColor = textureCube( envMap, envMapRotation * reflectVec );
		#ifdef ENVMAP_BLENDING_MULTIPLY
			outgoingLight = mix( outgoingLight, outgoingLight * envColor.xyz, specularStrength * reflectivity );
		#elif defined( ENVMAP_BLENDING_MIX )
			outgoingLight = mix( outgoingLight, envColor.xyz, specularStrength * reflectivity );
		#elif defined( ENVMAP_BLENDING_ADD )
			outgoingLight += envColor.xyz * specularStrength * reflectivity;
		#endif
	#endif
#endif`,c0=`#ifdef USE_ENVMAP
	uniform float envMapIntensity;
	uniform mat3 envMapRotation;
	uniform samplerCube envMap;
	#ifdef ENVMAP_TYPE_PMREM
		float roughnessToMip( const in float roughness ) {
			float r = clamp( roughness, 0.0, 1.0 );
			return ENVMAP_MAX_LOD * r * ( 2.0 - r );
		}
	#endif
#endif`,h0=`#ifdef USE_ENVMAP
	uniform float reflectivity;
	#if defined( USE_BUMPMAP ) || defined( USE_NORMALMAP ) || defined( PHONG ) || defined( LAMBERT )
		#define ENV_WORLDPOS
	#endif
	#ifdef ENV_WORLDPOS
		varying vec3 vWorldPosition;
		uniform float refractionRatio;
	#else
		varying vec3 vReflect;
	#endif
#endif`,u0=`#ifdef USE_ENVMAP
	#if defined( USE_BUMPMAP ) || defined( USE_NORMALMAP ) || defined( PHONG ) || defined( LAMBERT )
		#define ENV_WORLDPOS
	#endif
	#ifdef ENV_WORLDPOS
		
		varying vec3 vWorldPosition;
	#else
		varying vec3 vReflect;
		uniform float refractionRatio;
	#endif
#endif`,d0=`#ifdef USE_ENVMAP
	#ifdef ENV_WORLDPOS
		vWorldPosition = worldPosition.xyz;
	#else
		vec3 cameraToVertex;
		if ( isOrthographic ) {
			cameraToVertex = normalize( vec3( - viewMatrix[ 0 ][ 2 ], - viewMatrix[ 1 ][ 2 ], - viewMatrix[ 2 ][ 2 ] ) );
		} else {
			cameraToVertex = normalize( worldPosition.xyz - cameraPosition );
		}
		vec3 worldNormal = transformNormalByInverseViewMatrix( transformedNormal, viewMatrix );
		#ifdef ENVMAP_MODE_REFLECTION
			vReflect = reflect( cameraToVertex, worldNormal );
		#else
			vReflect = refract( cameraToVertex, worldNormal, refractionRatio );
		#endif
	#endif
#endif`,f0=`#ifdef USE_FOG
	vFogDepth = - mvPosition.z;
#endif`,p0=`#ifdef USE_FOG
	varying float vFogDepth;
#endif`,m0=`#ifdef USE_FOG
	#ifdef FOG_EXP2
		float fogFactor = 1.0 - exp( - fogDensity * fogDensity * vFogDepth * vFogDepth );
	#else
		float fogFactor = smoothstep( fogNear, fogFar, vFogDepth );
	#endif
	gl_FragColor.rgb = mix( gl_FragColor.rgb, fogColor, fogFactor );
#endif`,g0=`#ifdef USE_FOG
	uniform vec3 fogColor;
	varying float vFogDepth;
	#ifdef FOG_EXP2
		uniform float fogDensity;
	#else
		uniform float fogNear;
		uniform float fogFar;
	#endif
#endif`,_0=`#ifdef USE_GRADIENTMAP
	uniform sampler2D gradientMap;
#endif
vec3 getGradientIrradiance( vec3 normal, vec3 lightDirection ) {
	float dotNL = dot( normal, lightDirection );
	vec2 coord = vec2( dotNL * 0.5 + 0.5, 0.0 );
	#ifdef USE_GRADIENTMAP
		return vec3( textureLod( gradientMap, coord, 0.0 ).r );
	#else
		vec2 fw = fwidth( coord ) * 0.5;
		return mix( vec3( 0.7 ), vec3( 1.0 ), smoothstep( 0.7 - fw.x, 0.7 + fw.x, coord.x ) );
	#endif
}`,x0=`#ifdef USE_LIGHTMAP
	uniform sampler2D lightMap;
	uniform float lightMapIntensity;
#endif`,v0=`LambertMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularStrength = specularStrength;`,y0=`varying vec3 vViewPosition;
struct LambertMaterial {
	vec3 diffuseColor;
	float specularStrength;
};
void RE_Direct_Lambert( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in LambertMaterial material, inout ReflectedLight reflectedLight ) {
	float dotNL = saturate( dot( geometryNormal, directLight.direction ) );
	vec3 irradiance = dotNL * directLight.color;
	reflectedLight.directDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
void RE_IndirectDiffuse_Lambert( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in LambertMaterial material, inout ReflectedLight reflectedLight ) {
	reflectedLight.indirectDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
#define RE_Direct				RE_Direct_Lambert
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Lambert`,M0=`uniform bool receiveShadow;
uniform vec3 ambientLightColor;
vec3 getAmbientLightIrradiance( const in vec3 ambientLightColor ) {
	vec3 irradiance = ambientLightColor;
	return irradiance;
}
float getDistanceAttenuation( const in float lightDistance, const in float cutoffDistance, const in float decayExponent ) {
	float distanceFalloff = 1.0 / max( pow( lightDistance, decayExponent ), 0.01 );
	if ( cutoffDistance > 0.0 ) {
		distanceFalloff *= pow2( saturate( 1.0 - pow4( lightDistance / cutoffDistance ) ) );
	}
	return distanceFalloff;
}
float getSpotAttenuation( const in float coneCosine, const in float penumbraCosine, const in float angleCosine ) {
	return smoothstep( coneCosine, penumbraCosine, angleCosine );
}
#if NUM_SUN_LIGHTS > 0
	struct SunLight {
		vec3 direction;
		vec3 color;
	};
	uniform SunLight sunLights[ NUM_SUN_LIGHTS ];
	void getSunLightInfo( const in SunLight sunLight, out IncidentLight light ) {
		light.color = sunLight.color;
		light.direction = sunLight.direction;
		light.visible = true;
	}
#endif
#if NUM_DIR_LIGHTS > 0
	struct DirectionalLight {
		vec3 direction;
		vec3 color;
	};
	uniform DirectionalLight directionalLights[ NUM_DIR_LIGHTS ];
	void getDirectionalLightInfo( const in DirectionalLight directionalLight, out IncidentLight light ) {
		light.color = directionalLight.color;
		light.direction = directionalLight.direction;
		light.visible = true;
	}
#endif
#if NUM_POINT_LIGHTS > 0
	struct PointLight {
		vec3 position;
		vec3 color;
		float distance;
		float decay;
	};
	uniform PointLight pointLights[ NUM_POINT_LIGHTS ];
	void getPointLightInfo( const in PointLight pointLight, const in vec3 geometryPosition, out IncidentLight light ) {
		vec3 lVector = pointLight.position - geometryPosition;
		light.direction = normalize( lVector );
		float lightDistance = length( lVector );
		light.color = pointLight.color;
		light.color *= getDistanceAttenuation( lightDistance, pointLight.distance, pointLight.decay );
		light.visible = ( light.color != vec3( 0.0 ) );
	}
#endif
#if NUM_SPOT_LIGHTS > 0
	struct SpotLight {
		vec3 position;
		vec3 direction;
		vec3 color;
		float distance;
		float decay;
		float coneCos;
		float penumbraCos;
	};
	uniform SpotLight spotLights[ NUM_SPOT_LIGHTS ];
	void getSpotLightInfo( const in SpotLight spotLight, const in vec3 geometryPosition, out IncidentLight light ) {
		vec3 lVector = spotLight.position - geometryPosition;
		light.direction = normalize( lVector );
		float angleCos = dot( light.direction, spotLight.direction );
		float spotAttenuation = getSpotAttenuation( spotLight.coneCos, spotLight.penumbraCos, angleCos );
		if ( spotAttenuation > 0.0 ) {
			float lightDistance = length( lVector );
			light.color = spotLight.color * spotAttenuation;
			light.color *= getDistanceAttenuation( lightDistance, spotLight.distance, spotLight.decay );
			light.visible = ( light.color != vec3( 0.0 ) );
		} else {
			light.color = vec3( 0.0 );
			light.visible = false;
		}
	}
#endif
#if NUM_RECT_AREA_LIGHTS > 0
	struct RectAreaLight {
		vec3 color;
		vec3 position;
		vec3 halfWidth;
		vec3 halfHeight;
	};
	uniform sampler2D ltc_1;	uniform sampler2D ltc_2;
	uniform RectAreaLight rectAreaLights[ NUM_RECT_AREA_LIGHTS ];
#endif
#if NUM_HEMI_LIGHTS > 0
	struct HemisphereLight {
		vec3 direction;
		vec3 skyColor;
		vec3 groundColor;
	};
	uniform HemisphereLight hemisphereLights[ NUM_HEMI_LIGHTS ];
	vec3 getHemisphereLightIrradiance( const in HemisphereLight hemiLight, const in vec3 normal ) {
		float dotNL = dot( normal, hemiLight.direction );
		float hemiDiffuseWeight = 0.5 * dotNL + 0.5;
		vec3 irradiance = mix( hemiLight.groundColor, hemiLight.skyColor, hemiDiffuseWeight );
		return irradiance;
	}
	vec3 getHemisphereLightRadiance( const in HemisphereLight hemiLight, const in vec3 radianceVec, const in float roughness ) {
		float alpha = pow2( roughness );
		float t = 2.0 * alpha / ( 1.0 + alpha );
		float dotRL = dot( radianceVec, hemiLight.direction );
		float pixelHalfWidth = 0.5 * length( vec2( dFdx( dotRL ), dFdy( dotRL ) ) );
		float lobeWidth2 = pow2( t ) * ( 1.0 - pow2( dotRL ) );
		float upper = sqrt( pow2( dotRL + pixelHalfWidth ) + lobeWidth2 );
		float lower = sqrt( pow2( dotRL - pixelHalfWidth ) + lobeWidth2 );
		float hemiSpecularWeight = saturate( dotRL / max( upper + lower, 2e-4 ) + 0.5 );
		return mix( hemiLight.groundColor, hemiLight.skyColor, hemiSpecularWeight ) * RECIPROCAL_PI;
	}
#endif
vec3 getIndirectLightRadiance( const in vec3 lookupVec, const in vec3 lookupNormal, const in float roughness ) {
	vec3 radiance = getAmbientLightIrradiance( ambientLightColor ) * RECIPROCAL_PI;
	#if ( NUM_HEMI_LIGHTS > 0 )
		vec3 radianceVec = normalize( mix( lookupVec, lookupNormal, pow4( roughness ) ) );
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_HEMI_LIGHTS; i ++ ) {
			radiance += getHemisphereLightRadiance( hemisphereLights[ i ], radianceVec, roughness );
		}
		#pragma unroll_loop_end
	#endif
	return radiance;
}
#include <lightprobes_pars_fragment>`,S0=`#ifdef USE_ANISOTROPY
	vec3 getAnisotropyBentNormal( const in vec3 viewDir, const in vec3 normal, const in float roughness, const in vec3 bitangent, const in float anisotropy ) {
		vec3 bentNormal = cross( bitangent, viewDir );
		bentNormal = normalize( cross( bentNormal, bitangent ) );
		return normalize( mix( bentNormal, normal, pow2( pow2( 1.0 - anisotropy * ( 1.0 - roughness ) ) ) ) );
	}
#endif
#ifdef USE_ENVMAP
	vec3 getIBLIrradiance( const in vec3 normal ) {
		#ifdef ENVMAP_TYPE_PMREM
			vec3 worldNormal = transformNormalByInverseViewMatrix( normal, viewMatrix );
			vec4 envMapColor = textureLod( envMap, envMapRotation * worldNormal, ENVMAP_MAX_LOD );
			return PI * envMapColor.rgb * envMapIntensity;
		#else
			return vec3( 0.0 );
		#endif
	}
	vec3 getIBLRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness ) {
		#ifdef ENVMAP_TYPE_PMREM
			vec3 reflectVec = reflect( - viewDir, normal );
			reflectVec = normalize( mix( reflectVec, normal, pow4( roughness ) ) );
			reflectVec = transformDirectionByInverseViewMatrix( reflectVec, viewMatrix );
			vec4 envMapColor = textureLod( envMap, envMapRotation * reflectVec, roughnessToMip( roughness ) );
			return envMapColor.rgb * envMapIntensity;
		#else
			return vec3( 0.0 );
		#endif
	}
	#ifdef USE_RETROREFLECTION
		vec3 getIBLRetroRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness ) {
			#ifdef ENVMAP_TYPE_PMREM
				vec3 retroVec = normalize( mix( viewDir, normal, pow4( roughness ) ) );
				retroVec = transformDirectionByInverseViewMatrix( retroVec, viewMatrix );
				vec4 envMapColor = textureLod( envMap, envMapRotation * retroVec, roughnessToMip( roughness ) );
				return envMapColor.rgb * envMapIntensity;
			#else
				return vec3( 0.0 );
			#endif
		}
	#endif
	#ifdef USE_ANISOTROPY
		vec3 getIBLAnisotropyRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness, const in vec3 bitangent, const in float anisotropy ) {
			#ifdef ENVMAP_TYPE_PMREM
				return getIBLRadiance( viewDir, getAnisotropyBentNormal( viewDir, normal, roughness, bitangent, anisotropy ), roughness );
			#else
				return vec3( 0.0 );
			#endif
		}
		#ifdef USE_RETROREFLECTION
			vec3 getIBLAnisotropyRetroRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness, const in vec3 bitangent, const in float anisotropy ) {
				#ifdef ENVMAP_TYPE_PMREM
					return getIBLRetroRadiance( viewDir, getAnisotropyBentNormal( viewDir, normal, roughness, bitangent, anisotropy ), roughness );
				#else
					return vec3( 0.0 );
				#endif
			}
		#endif
	#endif
#endif`,b0=`ToonMaterial material;
material.diffuseColor = diffuseColor.rgb;`,T0=`varying vec3 vViewPosition;
struct ToonMaterial {
	vec3 diffuseColor;
};
void RE_Direct_Toon( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in ToonMaterial material, inout ReflectedLight reflectedLight ) {
	vec3 irradiance = getGradientIrradiance( geometryNormal, directLight.direction ) * directLight.color;
	reflectedLight.directDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
void RE_IndirectDiffuse_Toon( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in ToonMaterial material, inout ReflectedLight reflectedLight ) {
	reflectedLight.indirectDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
#define RE_Direct				RE_Direct_Toon
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Toon`,w0=`BlinnPhongMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularColor = specular;
material.specularShininess = shininess;
material.specularStrength = specularStrength;`,A0=`varying vec3 vViewPosition;
struct BlinnPhongMaterial {
	vec3 diffuseColor;
	vec3 specularColor;
	float specularShininess;
	float specularStrength;
};
void RE_Direct_BlinnPhong( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in BlinnPhongMaterial material, inout ReflectedLight reflectedLight ) {
	float dotNL = saturate( dot( geometryNormal, directLight.direction ) );
	vec3 irradiance = dotNL * directLight.color;
	reflectedLight.directDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
	reflectedLight.directSpecular += irradiance * BRDF_BlinnPhong( directLight.direction, geometryViewDir, geometryNormal, material.specularColor, material.specularShininess ) * material.specularStrength;
}
void RE_IndirectDiffuse_BlinnPhong( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in BlinnPhongMaterial material, inout ReflectedLight reflectedLight ) {
	reflectedLight.indirectDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
#define RE_Direct				RE_Direct_BlinnPhong
#define RE_IndirectDiffuse		RE_IndirectDiffuse_BlinnPhong`,E0=`PhysicalMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.diffuseContribution = diffuseColor.rgb * ( 1.0 - metalnessFactor );
material.metalness = metalnessFactor;
vec3 dxy = max( abs( dFdx( nonPerturbedNormal ) ), abs( dFdy( nonPerturbedNormal ) ) );
float geometryRoughness = max( max( dxy.x, dxy.y ), dxy.z );
material.roughness = max( roughnessFactor, 0.045 );
material.roughness += geometryRoughness;
material.roughness = min( material.roughness, 1.0 );
#ifdef USE_DIFFUSE_ROUGHNESS
	float diffuseRoughnessFactor = diffuseRoughness;
	#ifdef USE_DIFFUSE_ROUGHNESSMAP
		diffuseRoughnessFactor *= texture2D( diffuseRoughnessMap, vDiffuseRoughnessMapUv ).r;
	#endif
	material.diffuseRoughness = saturate( diffuseRoughnessFactor );
#endif
#ifdef IOR
	material.ior = ior;
	#ifdef USE_SPECULAR
		float specularIntensityFactor = specularIntensity;
		vec3 specularColorFactor = specularColor;
		#ifdef USE_SPECULAR_COLORMAP
			specularColorFactor *= texture2D( specularColorMap, vSpecularColorMapUv ).rgb;
		#endif
		#ifdef USE_SPECULAR_INTENSITYMAP
			specularIntensityFactor *= texture2D( specularIntensityMap, vSpecularIntensityMapUv ).a;
		#endif
		material.specularF90 = mix( specularIntensityFactor, 1.0, metalnessFactor );
	#else
		float specularIntensityFactor = 1.0;
		vec3 specularColorFactor = vec3( 1.0 );
		material.specularF90 = 1.0;
	#endif
	material.specularColor = min( pow2( ( material.ior - 1.0 ) / ( material.ior + 1.0 ) ) * specularColorFactor, vec3( 1.0 ) ) * specularIntensityFactor;
	material.specularColorBlended = mix( material.specularColor, diffuseColor.rgb, metalnessFactor );
#else
	material.specularColor = vec3( 0.04 );
	material.specularColorBlended = mix( material.specularColor, diffuseColor.rgb, metalnessFactor );
	material.specularF90 = 1.0;
#endif
#ifdef USE_CLEARCOAT
	material.clearcoat = clearcoat;
	material.clearcoatRoughness = clearcoatRoughness;
	material.clearcoatF0 = vec3( 0.04 );
	material.clearcoatF90 = 1.0;
	#ifdef USE_CLEARCOATMAP
		material.clearcoat *= texture2D( clearcoatMap, vClearcoatMapUv ).x;
	#endif
	#ifdef USE_CLEARCOAT_ROUGHNESSMAP
		material.clearcoatRoughness *= texture2D( clearcoatRoughnessMap, vClearcoatRoughnessMapUv ).y;
	#endif
	material.clearcoat = saturate( material.clearcoat );	material.clearcoatRoughness = max( material.clearcoatRoughness, 0.045 );
	material.clearcoatRoughness += geometryRoughness;
	material.clearcoatRoughness = min( material.clearcoatRoughness, 1.0 );
#endif
#ifdef USE_DISPERSION
	material.dispersion = dispersion;
#endif
#ifdef USE_RETROREFLECTION
	material.retroreflectivity = retroreflectivity;
#endif
#ifdef USE_IRIDESCENCE
	material.iridescence = iridescence;
	material.iridescenceIOR = iridescenceIOR;
	#ifdef USE_IRIDESCENCEMAP
		material.iridescence *= texture2D( iridescenceMap, vIridescenceMapUv ).r;
	#endif
	#ifdef USE_IRIDESCENCE_THICKNESSMAP
		material.iridescenceThickness = (iridescenceThicknessMaximum - iridescenceThicknessMinimum) * texture2D( iridescenceThicknessMap, vIridescenceThicknessMapUv ).g + iridescenceThicknessMinimum;
	#else
		material.iridescenceThickness = iridescenceThicknessMaximum;
	#endif
#endif
#ifdef USE_SHEEN
	material.sheenColor = sheenColor;
	#ifdef USE_SHEEN_COLORMAP
		material.sheenColor *= texture2D( sheenColorMap, vSheenColorMapUv ).rgb;
	#endif
	material.sheenRoughness = clamp( sheenRoughness, 0.0001, 1.0 );
	#ifdef USE_SHEEN_ROUGHNESSMAP
		material.sheenRoughness *= texture2D( sheenRoughnessMap, vSheenRoughnessMapUv ).a;
	#endif
#endif
#ifdef USE_ANISOTROPY
	#ifdef USE_ANISOTROPYMAP
		mat2 anisotropyMat = mat2( anisotropyVector.x, anisotropyVector.y, - anisotropyVector.y, anisotropyVector.x );
		vec3 anisotropyPolar = texture2D( anisotropyMap, vAnisotropyMapUv ).rgb;
		vec2 anisotropyV = anisotropyMat * normalize( 2.0 * anisotropyPolar.rg - vec2( 1.0 ) ) * anisotropyPolar.b;
	#else
		vec2 anisotropyV = anisotropyVector;
	#endif
	material.anisotropy = length( anisotropyV );
	if( material.anisotropy == 0.0 ) {
		anisotropyV = vec2( 1.0, 0.0 );
	} else {
		anisotropyV /= material.anisotropy;
		material.anisotropy = saturate( material.anisotropy );
	}
	material.alphaT = mix( pow2( material.roughness ), 1.0, pow2( material.anisotropy ) );
	material.anisotropyT = tbn[ 0 ] * anisotropyV.x + tbn[ 1 ] * anisotropyV.y;
	material.anisotropyB = tbn[ 1 ] * anisotropyV.x - tbn[ 0 ] * anisotropyV.y;
#endif`,C0=`uniform sampler2D dfgLUT;
struct PhysicalMaterial {
	vec3 diffuseColor;
	vec3 diffuseContribution;
	vec3 specularColor;
	vec3 specularColorBlended;
	float roughness;
	float metalness;
	float specularF90;
	float dispersion;
	vec2 dfg;
	vec3 multiScatteringCompensation;
	#ifdef USE_DIFFUSE_ROUGHNESS
		float diffuseRoughness;
	#endif
	#ifdef USE_RETROREFLECTION
		float retroreflectivity;
	#endif
	#ifdef USE_CLEARCOAT
		float clearcoat;
		float clearcoatRoughness;
		vec3 clearcoatF0;
		float clearcoatF90;
	#endif
	#ifdef USE_IRIDESCENCE
		float iridescence;
		float iridescenceIOR;
		float iridescenceThickness;
		vec3 iridescenceFresnel;
		vec3 iridescenceF0Dielectric;
		vec3 iridescenceF0Metallic;
	#endif
	#ifdef USE_SHEEN
		vec3 sheenColor;
		float sheenRoughness;
	#endif
	#ifdef IOR
		float ior;
	#endif
	#ifdef USE_TRANSMISSION
		float transmission;
		float transmissionAlpha;
		float thickness;
		float attenuationDistance;
		vec3 attenuationColor;
	#endif
	#ifdef USE_ANISOTROPY
		float anisotropy;
		float alphaT;
		vec3 anisotropyT;
		vec3 anisotropyB;
	#endif
};
vec3 clearcoatSpecularDirect = vec3( 0.0 );
vec3 clearcoatSpecularIndirect = vec3( 0.0 );
vec3 sheenSpecularDirect = vec3( 0.0 );
vec3 sheenSpecularIndirect = vec3(0.0 );
vec3 Schlick_to_F0( const in vec3 f, const in float f90, const in float dotVH ) {
    float x = clamp( 1.0 - dotVH, 0.0, 1.0 );
    float x2 = x * x;
    float x5 = clamp( x * x2 * x2, 0.0, 0.9999 );
    return ( f - vec3( f90 ) * x5 ) / ( 1.0 - x5 );
}
#ifdef USE_DIFFUSE_ROUGHNESS
	const float EON_EPSILON = 1e-7;
	float FON_DirectionalAlbedo( const in float mu, const in float roughness, const in float A ) {
		float muComp = 1.0 - mu;
		float gOverPi = muComp * ( 0.0571085289 + muComp * ( 0.491881867 + muComp * ( - 0.332181442 + muComp * 0.0714429953 ) ) );
		return A * ( 1.0 + roughness * gOverPi );
	}
	vec3 BRDF_EON( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in vec3 diffuseColor, const in float roughness ) {
		vec3 rho = saturate( diffuseColor );
		if ( roughness <= EON_EPSILON ) return BRDF_Lambert( rho );
		float dotNL = saturate( dot( normal, lightDir ) );
		float dotNV = saturate( dot( normal, viewDir ) );
		float s = dot( lightDir, viewDir ) - dotNL * dotNV;
		float sOverT = ( s > 0.0 ) ? s / max( max( dotNL, dotNV ), EON_EPSILON ) : s;
		float A = 1.0 / ( 1.0 + ( 0.5 - 2.0 / ( 3.0 * PI ) ) * roughness );
		vec3 singleScatter = rho * RECIPROCAL_PI * A * ( 1.0 + roughness * sOverT );
		float averageAlbedo = A * ( 1.0 + ( 2.0 / 3.0 - 28.0 / ( 15.0 * PI ) ) * roughness );
		float albedoV = FON_DirectionalAlbedo( dotNV, roughness, A );
		float albedoL = FON_DirectionalAlbedo( dotNL, roughness, A );
		vec3 rhoMultiScatter = rho * rho * averageAlbedo / max( vec3( EON_EPSILON ), vec3( 1.0 ) - rho * ( 1.0 - averageAlbedo ) );
		vec3 multiScatter = rhoMultiScatter * RECIPROCAL_PI
			* max( EON_EPSILON, 1.0 - albedoV )
			* max( EON_EPSILON, 1.0 - albedoL )
			/ max( EON_EPSILON, 1.0 - averageAlbedo );
		return singleScatter + multiScatter;
	}
	vec3 EON_DirectionalAlbedo( const in vec3 diffuseColor, const in float roughness, const in float dotNV ) {
		vec3 rho = saturate( diffuseColor );
		if ( roughness <= EON_EPSILON ) return rho;
		float A = 1.0 / ( 1.0 + ( 0.5 - 2.0 / ( 3.0 * PI ) ) * roughness );
		float directionalAlbedo = FON_DirectionalAlbedo( dotNV, roughness, A );
		float averageAlbedo = A * ( 1.0 + ( 2.0 / 3.0 - 28.0 / ( 15.0 * PI ) ) * roughness );
		vec3 rhoMultiScatter = rho * rho * averageAlbedo / max( vec3( EON_EPSILON ), vec3( 1.0 ) - rho * ( 1.0 - averageAlbedo ) );
		return rho * directionalAlbedo + rhoMultiScatter * ( 1.0 - directionalAlbedo );
	}
#endif
float V_GGX_SmithCorrelated( const in float alpha, const in float dotNL, const in float dotNV ) {
	float a2 = pow2( alpha );
	float gv = dotNL * sqrt( a2 + ( 1.0 - a2 ) * pow2( dotNV ) );
	float gl = dotNV * sqrt( a2 + ( 1.0 - a2 ) * pow2( dotNL ) );
	return 0.5 / max( gv + gl, EPSILON );
}
float D_GGX( const in float alpha, const in float dotNH ) {
	float a2 = pow2( alpha );
	float denom = pow2( dotNH ) * ( a2 - 1.0 ) + 1.0;
	return RECIPROCAL_PI * a2 / pow2( denom );
}
#ifdef USE_ANISOTROPY
	float V_GGX_SmithCorrelated_Anisotropic( const in float alphaT, const in float alphaB, const in float dotTV, const in float dotBV, const in float dotTL, const in float dotBL, const in float dotNV, const in float dotNL ) {
		float gv = dotNL * length( vec3( alphaT * dotTV, alphaB * dotBV, dotNV ) );
		float gl = dotNV * length( vec3( alphaT * dotTL, alphaB * dotBL, dotNL ) );
		return 0.5 / max( gv + gl, EPSILON );
	}
	float D_GGX_Anisotropic( const in float alphaT, const in float alphaB, const in float dotNH, const in float dotTH, const in float dotBH ) {
		float a2 = alphaT * alphaB;
		highp vec3 v = vec3( alphaB * dotTH, alphaT * dotBH, a2 * dotNH );
		highp float v2 = dot( v, v );
		float w2 = a2 / v2;
		return RECIPROCAL_PI * a2 * pow2 ( w2 );
	}
#endif
#ifdef USE_CLEARCOAT
	vec3 BRDF_GGX_Clearcoat( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in PhysicalMaterial material) {
		vec3 f0 = material.clearcoatF0;
		float f90 = material.clearcoatF90;
		float roughness = max( material.clearcoatRoughness, 0.045 );
		float alpha = pow2( roughness );
		vec3 halfDir = normalize( lightDir + viewDir );
		float dotNL = saturate( dot( normal, lightDir ) );
		float dotNV = saturate( dot( normal, viewDir ) );
		float dotNH = saturate( dot( normal, halfDir ) );
		float dotVH = saturate( dot( viewDir, halfDir ) );
		vec3 F = F_Schlick( f0, f90, dotVH );
		float V = V_GGX_SmithCorrelated( alpha, dotNL, dotNV );
		float D = D_GGX( alpha, dotNH );
		return F * ( V * D );
	}
#endif
vec3 BRDF_GGX( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in PhysicalMaterial material ) {
	vec3 f0 = material.specularColorBlended;
	float f90 = material.specularF90;
	float roughness = max( material.roughness, 0.045 );
	float alpha = pow2( roughness );
	vec3 halfDir = normalize( lightDir + viewDir );
	float dotNL = saturate( dot( normal, lightDir ) );
	float dotNV = saturate( dot( normal, viewDir ) );
	float dotNH = saturate( dot( normal, halfDir ) );
	float dotVH = saturate( dot( viewDir, halfDir ) );
	vec3 F = F_Schlick( f0, f90, dotVH );
	#ifdef USE_IRIDESCENCE
		F = mix( F, material.iridescenceFresnel, material.iridescence );
	#endif
	#ifdef USE_ANISOTROPY
		float dotTL = dot( material.anisotropyT, lightDir );
		float dotTV = dot( material.anisotropyT, viewDir );
		float dotTH = dot( material.anisotropyT, halfDir );
		float dotBL = dot( material.anisotropyB, lightDir );
		float dotBV = dot( material.anisotropyB, viewDir );
		float dotBH = dot( material.anisotropyB, halfDir );
		float alphaT = max( material.alphaT, alpha );
		float V = V_GGX_SmithCorrelated_Anisotropic( alphaT, alpha, dotTV, dotBV, dotTL, dotBL, dotNV, dotNL );
		float D = D_GGX_Anisotropic( alphaT, alpha, dotNH, dotTH, dotBH );
	#else
		float V = V_GGX_SmithCorrelated( alpha, dotNL, dotNV );
		float D = D_GGX( alpha, dotNH );
	#endif
	return F * ( V * D );
}
vec2 LTC_Uv( const in vec3 N, const in vec3 V, const in float roughness ) {
	const float LUT_SIZE = 64.0;
	const float LUT_SCALE = ( LUT_SIZE - 1.0 ) / LUT_SIZE;
	const float LUT_BIAS = 0.5 / LUT_SIZE;
	float dotNV = saturate( dot( N, V ) );
	vec2 uv = vec2( roughness, sqrt( 1.0 - dotNV ) );
	uv = uv * LUT_SCALE + LUT_BIAS;
	return uv;
}
float LTC_ClippedSphereFormFactor( const in vec3 f ) {
	float l = length( f );
	return max( ( l * l + f.z ) / ( l + 1.0 ), 0.0 );
}
vec3 LTC_EdgeVectorFormFactor( const in vec3 v1, const in vec3 v2 ) {
	float x = dot( v1, v2 );
	float y = abs( x );
	float a = 0.8543985 + ( 0.4965155 + 0.0145206 * y ) * y;
	float b = 3.4175940 + ( 4.1616724 + y ) * y;
	float v = a / b;
	float theta_sintheta = ( x > 0.0 ) ? v : 0.5 * inversesqrt( max( 1.0 - x * x, 1e-7 ) ) - v;
	return cross( v1, v2 ) * theta_sintheta;
}
vec3 LTC_Evaluate( const in vec3 N, const in vec3 V, const in vec3 P, const in mat3 mInv, const in vec3 rectCoords[ 4 ] ) {
	vec3 v1 = rectCoords[ 1 ] - rectCoords[ 0 ];
	vec3 v2 = rectCoords[ 3 ] - rectCoords[ 0 ];
	vec3 lightNormal = cross( v1, v2 );
	if( dot( lightNormal, P - rectCoords[ 0 ] ) < 0.0 ) return vec3( 0.0 );
	vec3 T1, T2;
	T1 = normalize( V - N * dot( V, N ) );
	T2 = - cross( N, T1 );
	mat3 mat = mInv * transpose( mat3( T1, T2, N ) );
	vec3 coords[ 4 ];
	coords[ 0 ] = mat * ( rectCoords[ 0 ] - P );
	coords[ 1 ] = mat * ( rectCoords[ 1 ] - P );
	coords[ 2 ] = mat * ( rectCoords[ 2 ] - P );
	coords[ 3 ] = mat * ( rectCoords[ 3 ] - P );
	coords[ 0 ] = normalize( coords[ 0 ] );
	coords[ 1 ] = normalize( coords[ 1 ] );
	coords[ 2 ] = normalize( coords[ 2 ] );
	coords[ 3 ] = normalize( coords[ 3 ] );
	vec3 vectorFormFactor = vec3( 0.0 );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 0 ], coords[ 1 ] );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 1 ], coords[ 2 ] );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 2 ], coords[ 3 ] );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 3 ], coords[ 0 ] );
	float result = LTC_ClippedSphereFormFactor( vectorFormFactor );
	return vec3( result );
}
#if defined( USE_SHEEN )
float D_Charlie( float roughness, float dotNH ) {
	float alpha = pow2( roughness );
	float invAlpha = 1.0 / alpha;
	float cos2h = dotNH * dotNH;
	float sin2h = max( 1.0 - cos2h, 0.0078125 );
	return ( 2.0 + invAlpha ) * pow( sin2h, invAlpha * 0.5 ) / ( 2.0 * PI );
}
float V_Neubelt( float dotNV, float dotNL ) {
	return saturate( 1.0 / ( 4.0 * ( dotNL + dotNV - dotNL * dotNV ) ) );
}
vec3 BRDF_Sheen( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, vec3 sheenColor, const in float sheenRoughness ) {
	vec3 halfDir = normalize( lightDir + viewDir );
	float dotNL = saturate( dot( normal, lightDir ) );
	float dotNV = saturate( dot( normal, viewDir ) );
	float dotNH = saturate( dot( normal, halfDir ) );
	float D = D_Charlie( sheenRoughness, dotNH );
	float V = V_Neubelt( dotNV, dotNL );
	return sheenColor * ( D * V );
}
#endif
float IBLSheenBRDF( const in vec3 normal, const in vec3 viewDir, const in float roughness ) {
	float dotNV = saturate( dot( normal, viewDir ) );
	float r2 = roughness * roughness;
	float rInv = 1.0 / ( roughness + 0.1 );
	float a = -1.9362 + 1.0678 * roughness + 0.4573 * r2 - 0.8469 * rInv;
	float b = -0.6014 + 0.5538 * roughness - 0.4670 * r2 - 0.1255 * rInv;
	float DG = exp( a * dotNV + b );
	return saturate( DG );
}
vec3 EnvironmentBRDF( const in vec3 normal, const in vec3 viewDir, const in vec3 specularColor, const in float specularF90, const in float roughness ) {
	float dotNV = saturate( dot( normal, viewDir ) );
	vec2 fab = textureLod( dfgLUT, vec2( roughness, dotNV ), 0.0 ).rg;
	return specularColor * fab.x + specularF90 * fab.y;
}
#ifdef USE_IRIDESCENCE
void computeMultiscatteringIridescence( const in vec2 fab, const in vec3 specularColor, const in float specularF90, const in float iridescence, const in vec3 iridescenceF0, inout vec3 singleScatter, inout vec3 multiScatter ) {
#else
void computeMultiscattering( const in vec2 fab, const in vec3 specularColor, const in float specularF90, inout vec3 singleScatter, inout vec3 multiScatter ) {
#endif
	#ifdef USE_IRIDESCENCE
		vec3 Fr = mix( specularColor, iridescenceF0, iridescence );
	#else
		vec3 Fr = specularColor;
	#endif
	vec3 FssEss = Fr * fab.x + specularF90 * fab.y;
	float Ess = fab.x + fab.y;
	float Ems = 1.0 - Ess;
	vec3 Favg = Fr + ( 1.0 - Fr ) * 0.047619;	vec3 Fms = FssEss * Favg / ( 1.0 - Ems * Favg );
	singleScatter += FssEss;
	multiScatter += Fms * Ems;
}
#if NUM_RECT_AREA_LIGHTS > 0
	void RE_Direct_RectArea_Physical( const in RectAreaLight rectAreaLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight ) {
		vec3 normal = geometryNormal;
		vec3 viewDir = geometryViewDir;
		vec3 position = geometryPosition;
		vec3 lightPos = rectAreaLight.position;
		vec3 halfWidth = rectAreaLight.halfWidth;
		vec3 halfHeight = rectAreaLight.halfHeight;
		vec3 lightColor = rectAreaLight.color;
		float roughness = material.roughness;
		vec3 rectCoords[ 4 ];
		rectCoords[ 0 ] = lightPos + halfWidth - halfHeight;		rectCoords[ 1 ] = lightPos - halfWidth - halfHeight;
		rectCoords[ 2 ] = lightPos - halfWidth + halfHeight;
		rectCoords[ 3 ] = lightPos + halfWidth + halfHeight;
		vec2 uv = LTC_Uv( normal, viewDir, roughness );
		vec4 t1 = textureLod( ltc_1, uv, 0.0 );
		vec4 t2 = textureLod( ltc_2, uv, 0.0 );
		mat3 mInv = mat3(
			vec3( t1.x, 0, t1.y ),
			vec3(    0, 1,    0 ),
			vec3( t1.z, 0, t1.w )
		);
		vec3 fresnel = ( material.specularColorBlended * t2.x + ( material.specularF90 - material.specularColorBlended ) * t2.y );
		reflectedLight.directSpecular += lightColor * fresnel * LTC_Evaluate( normal, viewDir, position, mInv, rectCoords );
		reflectedLight.directDiffuse += lightColor * material.diffuseContribution * LTC_Evaluate( normal, viewDir, position, mat3( 1.0 ), rectCoords );
		#ifdef USE_CLEARCOAT
			vec3 Ncc = geometryClearcoatNormal;
			vec2 uvClearcoat = LTC_Uv( Ncc, viewDir, material.clearcoatRoughness );
			vec4 t1Clearcoat = textureLod( ltc_1, uvClearcoat, 0.0 );
			vec4 t2Clearcoat = textureLod( ltc_2, uvClearcoat, 0.0 );
			mat3 mInvClearcoat = mat3(
				vec3( t1Clearcoat.x, 0, t1Clearcoat.y ),
				vec3(             0, 1,             0 ),
				vec3( t1Clearcoat.z, 0, t1Clearcoat.w )
			);
			vec3 fresnelClearcoat = material.clearcoatF0 * t2Clearcoat.x + ( material.clearcoatF90 - material.clearcoatF0 ) * t2Clearcoat.y;
			clearcoatSpecularDirect += lightColor * fresnelClearcoat * LTC_Evaluate( Ncc, viewDir, position, mInvClearcoat, rectCoords );
		#endif
	}
#endif
void RE_Direct_Physical( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight ) {
	float dotNL = saturate( dot( geometryNormal, directLight.direction ) );
	vec3 irradiance = dotNL * directLight.color;
	#ifdef USE_CLEARCOAT
		float dotNLcc = saturate( dot( geometryClearcoatNormal, directLight.direction ) );
		vec3 ccIrradiance = dotNLcc * directLight.color;
		clearcoatSpecularDirect += ccIrradiance * BRDF_GGX_Clearcoat( directLight.direction, geometryViewDir, geometryClearcoatNormal, material );
	#endif
	#ifdef USE_SHEEN
 
 		sheenSpecularDirect += irradiance * BRDF_Sheen( directLight.direction, geometryViewDir, geometryNormal, material.sheenColor, material.sheenRoughness );
 
 		float sheenAlbedoV = IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness );
 		float sheenAlbedoL = IBLSheenBRDF( geometryNormal, directLight.direction, material.sheenRoughness );
 
 		float sheenEnergyComp = 1.0 - max3( material.sheenColor ) * max( sheenAlbedoV, sheenAlbedoL );
 
 		irradiance *= sheenEnergyComp;
 
 	#endif
	vec3 specularBRDF = BRDF_GGX( directLight.direction, geometryViewDir, geometryNormal, material );
	#ifdef USE_RETROREFLECTION
		vec3 retroViewDir = reflect( - geometryViewDir, geometryNormal );
		vec3 retroSpecularBRDF = BRDF_GGX( directLight.direction, retroViewDir, geometryNormal, material );
		specularBRDF = mix( specularBRDF, retroSpecularBRDF, saturate( material.retroreflectivity ) );
	#endif
	reflectedLight.directSpecular += irradiance * specularBRDF * material.multiScatteringCompensation;
	vec3 halfDir = normalize( directLight.direction + geometryViewDir );
	float dotVH = saturate( dot( geometryViewDir, halfDir ) );
	vec3 F = F_Schlick( material.specularColor, material.specularF90, dotVH );
	#ifdef USE_RETROREFLECTION
		vec3 retroHalfDir = normalize( directLight.direction + retroViewDir );
		float dotRetroVH = saturate( dot( retroViewDir, retroHalfDir ) );
		vec3 retroF = F_Schlick( material.specularColor, material.specularF90, dotRetroVH );
		F = mix( F, retroF, saturate( material.retroreflectivity ) );
	#endif
	#ifdef USE_DIFFUSE_ROUGHNESS
		vec3 diffuseBRDF = BRDF_EON( directLight.direction, geometryViewDir, geometryNormal, material.diffuseColor, material.diffuseRoughness ) * ( 1.0 - material.metalness );
	#else
		vec3 diffuseBRDF = BRDF_Lambert( material.diffuseContribution );
	#endif
	reflectedLight.directDiffuse += irradiance * diffuseBRDF * ( 1.0 - F );
}
void RE_IndirectDiffuse_Physical( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight ) {
	vec3 singleScattering = vec3( 0.0 );
	vec3 multiScattering = vec3( 0.0 );
	#ifdef USE_IRIDESCENCE
		computeMultiscatteringIridescence( material.dfg, material.specularColor, material.specularF90, material.iridescence, material.iridescenceF0Dielectric, singleScattering, multiScattering );
	#else
		computeMultiscattering( material.dfg, material.specularColor, material.specularF90, singleScattering, multiScattering );
	#endif
	#ifdef USE_DIFFUSE_ROUGHNESS
		float dotNV = saturate( dot( geometryNormal, geometryViewDir ) );
		vec3 diffuseAlbedo = EON_DirectionalAlbedo( material.diffuseColor, material.diffuseRoughness, dotNV ) * ( 1.0 - material.metalness );
		vec3 diffuse = irradiance * RECIPROCAL_PI * diffuseAlbedo * ( 1.0 - singleScattering - multiScattering );
	#else
		vec3 diffuse = irradiance * BRDF_Lambert( material.diffuseContribution ) * ( 1.0 - singleScattering - multiScattering );
	#endif
	#ifdef USE_SHEEN
		float sheenAlbedo = IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness );
		sheenSpecularIndirect += irradiance * material.sheenColor * sheenAlbedo * RECIPROCAL_PI;
		float sheenEnergyComp = 1.0 - max3( material.sheenColor ) * sheenAlbedo;
		diffuse *= sheenEnergyComp;
	#endif
	reflectedLight.indirectDiffuse += diffuse;
}
void RE_IndirectSpecular_Physical( const in vec3 radiance, const in vec3 clearcoatRadiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight) {
	#ifdef USE_CLEARCOAT
		clearcoatSpecularIndirect += clearcoatRadiance * EnvironmentBRDF( geometryClearcoatNormal, geometryViewDir, material.clearcoatF0, material.clearcoatF90, material.clearcoatRoughness );
	#endif
	vec3 singleScatteringDielectric = vec3( 0.0 );
	vec3 multiScatteringDielectric = vec3( 0.0 );
	vec3 singleScatteringMetallic = vec3( 0.0 );
	vec3 multiScatteringMetallic = vec3( 0.0 );
	#ifdef USE_IRIDESCENCE
		computeMultiscatteringIridescence( material.dfg, material.specularColor, material.specularF90, material.iridescence, material.iridescenceF0Dielectric, singleScatteringDielectric, multiScatteringDielectric );
		computeMultiscatteringIridescence( material.dfg, material.diffuseColor, material.specularF90, material.iridescence, material.iridescenceF0Metallic, singleScatteringMetallic, multiScatteringMetallic );
	#else
		computeMultiscattering( material.dfg, material.specularColor, material.specularF90, singleScatteringDielectric, multiScatteringDielectric );
		computeMultiscattering( material.dfg, material.diffuseColor, material.specularF90, singleScatteringMetallic, multiScatteringMetallic );
	#endif
	vec3 singleScattering = mix( singleScatteringDielectric, singleScatteringMetallic, material.metalness );
	vec3 multiScattering = mix( multiScatteringDielectric, multiScatteringMetallic, material.metalness );
	vec3 indirectSpecular = radiance * ( singleScattering + multiScattering );
	#ifdef USE_SHEEN
		float sheenAlbedo = IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness );
		float sheenEnergyComp = 1.0 - max3( material.sheenColor ) * sheenAlbedo;
		indirectSpecular *= sheenEnergyComp;
	#endif
	reflectedLight.indirectSpecular += indirectSpecular;
}
#define RE_Direct				RE_Direct_Physical
#define RE_Direct_RectArea		RE_Direct_RectArea_Physical
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Physical
#define RE_IndirectSpecular		RE_IndirectSpecular_Physical
float computeSpecularOcclusion( const in float dotNV, const in float ambientOcclusion, const in float roughness ) {
	return saturate( pow( dotNV + ambientOcclusion, exp2( - 16.0 * roughness - 1.0 ) ) - 1.0 + ambientOcclusion );
}
vec3 computeMultiBounceOcclusion( const in float visibility, const in vec3 albedo ) {
	vec3 a = 2.0404 * albedo - 0.3324;
	vec3 b = - 4.7951 * albedo + 0.6417;
	vec3 c = 2.7552 * albedo + 0.6903;
	return max( vec3( visibility ), ( ( visibility * a + b ) * visibility + c ) * visibility );
}`,R0=`
vec3 geometryPosition = - vViewPosition;
vec3 geometryNormal = normal;
vec3 geometryViewDir = ( isOrthographic ) ? vec3( 0, 0, 1 ) : normalize( vViewPosition );
vec3 geometryClearcoatNormal = vec3( 0.0 );
#ifdef USE_CLEARCOAT
	geometryClearcoatNormal = clearcoatNormal;
#endif
#ifdef USE_IRIDESCENCE
	float dotNVi = saturate( dot( normal, geometryViewDir ) );
	if ( material.iridescenceThickness == 0.0 ) {
		material.iridescence = 0.0;
	} else {
		material.iridescence = saturate( material.iridescence );
	}
	if ( material.iridescence > 0.0 ) {
		vec3 iridescenceFresnelDielectric = evalIridescence( 1.0, material.iridescenceIOR, dotNVi, material.iridescenceThickness, material.specularColor );
		vec3 iridescenceFresnelMetallic = evalIridescence( 1.0, material.iridescenceIOR, dotNVi, material.iridescenceThickness, material.diffuseColor );
		material.iridescenceFresnel = mix( iridescenceFresnelDielectric, iridescenceFresnelMetallic, material.metalness );
		material.iridescenceF0Dielectric = Schlick_to_F0( iridescenceFresnelDielectric, 1.0, dotNVi );
		material.iridescenceF0Metallic = Schlick_to_F0( iridescenceFresnelMetallic, 1.0, dotNVi );
	}
#endif
#ifdef STANDARD
	float dotNVms = saturate( dot( geometryNormal, geometryViewDir ) );
	material.dfg = textureLod( dfgLUT, vec2( material.roughness, dotNVms ), 0.0 ).rg;
	#if ( NUM_SUN_LIGHTS > 0 || NUM_DIR_LIGHTS > 0 || NUM_POINT_LIGHTS > 0 || NUM_SPOT_LIGHTS > 0 )
		float EssMs = material.dfg.x + material.dfg.y;
		material.multiScatteringCompensation = 1.0 + material.specularColorBlended * ( 1.0 / EssMs - 1.0 );
	#endif
#endif
IncidentLight directLight;
#if ( NUM_POINT_LIGHTS > 0 ) && defined( RE_Direct )
	PointLight pointLight;
	#if defined( USE_SHADOWMAP ) && NUM_POINT_LIGHT_SHADOWS > 0
	PointLightShadow pointLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_POINT_LIGHTS; i ++ ) {
		pointLight = pointLights[ i ];
		getPointLightInfo( pointLight, geometryPosition, directLight );
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_POINT_LIGHT_SHADOWS ) && ( defined( SHADOWMAP_TYPE_PCF ) || defined( SHADOWMAP_TYPE_BASIC ) )
		pointLightShadow = pointLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getPointShadow( pointShadowMap[ i ], pointLightShadow.shadowMapSize, pointLightShadow.shadowIntensity, pointLightShadow.shadowBias, pointLightShadow.shadowRadius, vPointShadowCoord[ i ], pointLightShadow.shadowCameraNear, pointLightShadow.shadowCameraFar ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_SPOT_LIGHTS > 0 ) && defined( RE_Direct )
	SpotLight spotLight;
	vec4 spotColor;
	vec3 spotLightCoord;
	bool inSpotLightMap;
	#if defined( USE_SHADOWMAP ) && NUM_SPOT_LIGHT_SHADOWS > 0
	SpotLightShadow spotLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SPOT_LIGHTS; i ++ ) {
		spotLight = spotLights[ i ];
		getSpotLightInfo( spotLight, geometryPosition, directLight );
		#if ( UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS_WITH_MAPS )
		#define SPOT_LIGHT_MAP_INDEX UNROLLED_LOOP_INDEX
		#elif ( UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS )
		#define SPOT_LIGHT_MAP_INDEX NUM_SPOT_LIGHT_MAPS
		#else
		#define SPOT_LIGHT_MAP_INDEX ( UNROLLED_LOOP_INDEX - NUM_SPOT_LIGHT_SHADOWS + NUM_SPOT_LIGHT_SHADOWS_WITH_MAPS )
		#endif
		#if ( SPOT_LIGHT_MAP_INDEX < NUM_SPOT_LIGHT_MAPS )
			spotLightCoord = vSpotLightCoord[ i ].xyz / vSpotLightCoord[ i ].w;
			inSpotLightMap = all( lessThan( abs( spotLightCoord * 2. - 1. ), vec3( 1.0 ) ) );
			spotColor = texture2D( spotLightMap[ SPOT_LIGHT_MAP_INDEX ], spotLightCoord.xy );
			directLight.color = inSpotLightMap ? directLight.color * spotColor.rgb : directLight.color;
		#endif
		#undef SPOT_LIGHT_MAP_INDEX
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS )
		spotLightShadow = spotLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getShadow( spotShadowMap[ i ], spotLightShadow.shadowMapSize, spotLightShadow.shadowIntensity, spotLightShadow.shadowBias, spotLightShadow.shadowRadius, vSpotLightCoord[ i ] ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_SUN_LIGHTS > 0 ) && defined( RE_Direct )
	SunLight sunLight;
	#if defined( USE_SHADOWMAP ) && NUM_SUN_LIGHT_SHADOWS > 0
	SunLightShadow sunLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SUN_LIGHTS; i ++ ) {
		sunLight = sunLights[ i ];
		getSunLightInfo( sunLight, directLight );
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_SUN_LIGHT_SHADOWS )
		sunLightShadow = sunLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getSunShadow( sunShadowMap[ i ], sunLightShadow, UNROLLED_LOOP_INDEX ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_DIR_LIGHTS > 0 ) && defined( RE_Direct )
	DirectionalLight directionalLight;
	#if defined( USE_SHADOWMAP ) && NUM_DIR_LIGHT_SHADOWS > 0
	DirectionalLightShadow directionalLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_DIR_LIGHTS; i ++ ) {
		directionalLight = directionalLights[ i ];
		getDirectionalLightInfo( directionalLight, directLight );
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_DIR_LIGHT_SHADOWS )
		directionalLightShadow = directionalLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getShadow( directionalShadowMap[ i ], directionalLightShadow.shadowMapSize, directionalLightShadow.shadowIntensity, directionalLightShadow.shadowBias, directionalLightShadow.shadowRadius, vDirectionalShadowCoord[ i ] ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_RECT_AREA_LIGHTS > 0 ) && defined( RE_Direct_RectArea )
	RectAreaLight rectAreaLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_RECT_AREA_LIGHTS; i ++ ) {
		rectAreaLight = rectAreaLights[ i ];
		RE_Direct_RectArea( rectAreaLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if defined( RE_IndirectDiffuse )
	vec3 irradiance = getAmbientLightIrradiance( ambientLightColor );
	#if ( NUM_HEMI_LIGHTS > 0 )
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_HEMI_LIGHTS; i ++ ) {
			irradiance += getHemisphereLightIrradiance( hemisphereLights[ i ], geometryNormal );
		}
		#pragma unroll_loop_end
	#endif
	#if NUM_LIGHT_PROBE_GRIDS > 0
		vec3 probeWorldPos = ( ( vec4( geometryPosition, 1.0 ) - viewMatrix[ 3 ] ) * viewMatrix ).xyz;
		vec3 probeWorldNormal = transformNormalByInverseViewMatrix( geometryNormal, viewMatrix );
		int probeGrid = - 1;
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_LIGHT_PROBE_GRIDS; i ++ ) {
			if ( isInsideLightProbeGrid( probeWorldPos, probeWorldNormal, probesMin[ i ], probesMax[ i ], probesResolution[ i ] ) ) probeGrid = UNROLLED_LOOP_INDEX;
		}
		#pragma unroll_loop_end
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_LIGHT_PROBE_GRIDS; i ++ ) {
			if ( probeGrid == UNROLLED_LOOP_INDEX ) irradiance += getLightProbeGridIrradiance( probesSH[ i ], probesMin[ i ], probesMax[ i ], probesResolution[ i ], probeWorldPos, probeWorldNormal ) * probesIntensity[ i ];
		}
		#pragma unroll_loop_end
	#endif
#endif
#if defined( RE_IndirectSpecular )
	#ifdef USE_ANISOTROPY
		vec3 radianceNormal = getAnisotropyBentNormal( geometryViewDir, geometryNormal, material.roughness, material.anisotropyB, material.anisotropy );
	#else
		vec3 radianceNormal = geometryNormal;
	#endif
	vec3 radiance = getIndirectLightRadiance( reflect( - geometryViewDir, radianceNormal ), radianceNormal, material.roughness );
	#ifdef USE_RETROREFLECTION
		radiance = mix( radiance, getIndirectLightRadiance( geometryViewDir, radianceNormal, material.roughness ), saturate( material.retroreflectivity ) );
	#endif
	vec3 clearcoatRadiance = vec3( 0.0 );
	#ifdef USE_CLEARCOAT
		clearcoatRadiance += getIndirectLightRadiance( reflect( - geometryViewDir, geometryClearcoatNormal ), geometryClearcoatNormal, material.clearcoatRoughness );
	#endif
#endif`,I0=`#if defined( RE_IndirectDiffuse )
	#ifdef USE_LIGHTMAP
		vec4 lightMapTexel = texture2D( lightMap, vLightMapUv );
		vec3 lightMapIrradiance = lightMapTexel.rgb * lightMapIntensity;
		irradiance += lightMapIrradiance;
	#endif
	#if defined( USE_ENVMAP ) && defined( ENVMAP_TYPE_PMREM )
		#if defined( STANDARD ) || defined( LAMBERT ) || defined( PHONG )
			irradiance += getIBLIrradiance( geometryNormal );
		#endif
	#endif
#endif
#if defined( USE_ENVMAP ) && defined( RE_IndirectSpecular )
	#ifdef USE_ANISOTROPY
		vec3 iblRadiance = getIBLAnisotropyRadiance( geometryViewDir, geometryNormal, material.roughness, material.anisotropyB, material.anisotropy );
	#else
		vec3 iblRadiance = getIBLRadiance( geometryViewDir, geometryNormal, material.roughness );
	#endif
	#ifdef USE_RETROREFLECTION
		#ifdef USE_ANISOTROPY
			vec3 retroIBLRadiance = getIBLAnisotropyRetroRadiance( geometryViewDir, geometryNormal, material.roughness, material.anisotropyB, material.anisotropy );
		#else
			vec3 retroIBLRadiance = getIBLRetroRadiance( geometryViewDir, geometryNormal, material.roughness );
		#endif
		iblRadiance = mix( iblRadiance, retroIBLRadiance, saturate( material.retroreflectivity ) );
	#endif
	radiance += iblRadiance;
	#ifdef USE_CLEARCOAT
		clearcoatRadiance += getIBLRadiance( geometryViewDir, geometryClearcoatNormal, material.clearcoatRoughness );
	#endif
#endif`,P0=`#if defined( RE_IndirectDiffuse )
	RE_IndirectDiffuse( irradiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif
#if defined( RE_IndirectSpecular )
	RE_IndirectSpecular( radiance, clearcoatRadiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif`,L0=`#if NUM_LIGHT_PROBE_GRIDS > 0
uniform highp sampler3D probesSH[ NUM_LIGHT_PROBE_GRIDS ];
uniform vec3 probesMin[ NUM_LIGHT_PROBE_GRIDS ];
uniform vec3 probesMax[ NUM_LIGHT_PROBE_GRIDS ];
uniform vec3 probesResolution[ NUM_LIGHT_PROBE_GRIDS ];
uniform float probesIntensity[ NUM_LIGHT_PROBE_GRIDS ];
bool isInsideLightProbeGrid( vec3 worldPos, vec3 worldNormal, vec3 probesMin, vec3 probesMax, vec3 probesResolution ) {
	vec3 spacing = ( probesMax - probesMin ) / probesResolution;
	vec3 samplePos = worldPos + worldNormal * spacing * 0.5 * step( 1.5, probesResolution );
	vec3 margin = spacing * 0.01;
	return all( greaterThanEqual( samplePos, probesMin - margin ) ) && all( lessThanEqual( samplePos, probesMax + margin ) );
}
vec3 getLightProbeGridIrradiance( highp sampler3D probesSH, vec3 probesMin, vec3 probesMax, vec3 probesResolution, vec3 worldPos, vec3 worldNormal ) {
	vec3 res = probesResolution;
	vec3 gridRange = probesMax - probesMin;
	vec3 probeSpacing = gridRange / res;
	vec3 samplePos = worldPos + worldNormal * probeSpacing * 0.5;
	vec3 uvw = clamp( ( samplePos - probesMin ) / gridRange, 0.5 / res, 1.0 - 0.5 / res );
	float nz          = res.z;
	float paddedSlices = nz + 2.0;
	float atlasDepth  = 7.0 * paddedSlices;
	float uvZBase     = uvw.z * nz + 1.0;
	vec4 s0 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase                       ) / atlasDepth ), 0.0 );
	vec4 s1 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase +       paddedSlices   ) / atlasDepth ), 0.0 );
	vec4 s2 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase + 2.0 * paddedSlices   ) / atlasDepth ), 0.0 );
	vec4 s3 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase + 3.0 * paddedSlices   ) / atlasDepth ), 0.0 );
	vec4 s4 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase + 4.0 * paddedSlices   ) / atlasDepth ), 0.0 );
	vec4 s5 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase + 5.0 * paddedSlices   ) / atlasDepth ), 0.0 );
	vec4 s6 = textureLod( probesSH, vec3( uvw.xy, ( uvZBase + 6.0 * paddedSlices   ) / atlasDepth ), 0.0 );
	vec3 c0 = s0.xyz;
	vec3 c1 = vec3( s0.w, s1.xy );
	vec3 c2 = vec3( s1.zw, s2.x );
	vec3 c3 = s2.yzw;
	vec3 c4 = s3.xyz;
	vec3 c5 = vec3( s3.w, s4.xy );
	vec3 c6 = vec3( s4.zw, s5.x );
	vec3 c7 = s5.yzw;
	vec3 c8 = s6.xyz;
	float x = worldNormal.x, y = worldNormal.y, z = worldNormal.z;
	vec3 result = c0 * 0.886227;
	result += c1 * 2.0 * 0.511664 * y;
	result += c2 * 2.0 * 0.511664 * z;
	result += c3 * 2.0 * 0.511664 * x;
	result += c4 * 2.0 * 0.429043 * x * y;
	result += c5 * 2.0 * 0.429043 * y * z;
	result += c6 * ( 0.743125 * z * z - 0.247708 );
	result += c7 * 2.0 * 0.429043 * x * z;
	result += c8 * 0.429043 * ( x * x - y * y );
	return max( result, vec3( 0.0 ) );
}
#endif`,D0=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	gl_FragDepth = vIsPerspective == 0.0 ? gl_FragCoord.z : log2( vFragDepth ) * logDepthBufFC * 0.5;
#endif`,N0=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	uniform float logDepthBufFC;
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,U0=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,F0=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	vFragDepth = 1.0 + gl_Position.w;
	vIsPerspective = float( isPerspectiveMatrix( projectionMatrix ) );
#endif`,O0=`#ifdef USE_MAP
	vec4 sampledDiffuseColor = texture2D( map, vMapUv );
	#ifdef DECODE_VIDEO_TEXTURE
		sampledDiffuseColor = sRGBTransferEOTF( sampledDiffuseColor );
	#endif
	diffuseColor *= sampledDiffuseColor;
#endif`,B0=`#ifdef USE_MAP
	uniform sampler2D map;
#endif`,z0=`#if defined( USE_MAP ) || defined( USE_ALPHAMAP )
	#if defined( USE_POINTS_UV )
		vec2 uv = vUv;
	#else
		vec2 uv = ( uvTransform * vec3( gl_PointCoord.x, 1.0 - gl_PointCoord.y, 1 ) ).xy;
	#endif
#endif
#ifdef USE_MAP
	diffuseColor *= texture2D( map, uv );
#endif
#ifdef USE_ALPHAMAP
	diffuseColor.a *= texture2D( alphaMap, uv ).g;
#endif`,k0=`#if defined( USE_POINTS_UV )
	varying vec2 vUv;
#else
	#if defined( USE_MAP ) || defined( USE_ALPHAMAP )
		uniform mat3 uvTransform;
	#endif
#endif
#ifdef USE_MAP
	uniform sampler2D map;
#endif
#ifdef USE_ALPHAMAP
	uniform sampler2D alphaMap;
#endif`,G0=`float metalnessFactor = metalness;
#ifdef USE_METALNESSMAP
	vec4 texelMetalness = texture2D( metalnessMap, vMetalnessMapUv );
	metalnessFactor *= texelMetalness.b;
#endif`,V0=`#ifdef USE_METALNESSMAP
	uniform sampler2D metalnessMap;
#endif`,H0=`#ifdef USE_INSTANCING_MORPH
	float morphTargetInfluences[ MORPHTARGETS_COUNT ];
	float morphTargetBaseInfluence = texelFetch( morphTexture, ivec2( 0, gl_InstanceID ), 0 ).r;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		morphTargetInfluences[i] =  texelFetch( morphTexture, ivec2( i + 1, gl_InstanceID ), 0 ).r;
	}
#endif`,W0=`#if defined( USE_MORPHCOLORS )
	#if defined( USE_COLOR_ALPHA )
		vColor *= morphTargetBaseInfluence;
	#elif defined( USE_COLOR )
		vColor.rgb *= morphTargetBaseInfluence;
	#endif
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		#if defined( USE_COLOR_ALPHA )
			if ( morphTargetInfluences[ i ] != 0.0 ) vColor += getMorph( gl_VertexID, i, 2 ) * morphTargetInfluences[ i ];
		#elif defined( USE_COLOR )
			if ( morphTargetInfluences[ i ] != 0.0 ) vColor.rgb += getMorph( gl_VertexID, i, 2 ).rgb * morphTargetInfluences[ i ];
		#endif
	}
#endif`,X0=`#ifdef USE_MORPHNORMALS
	objectNormal *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) objectNormal += getMorph( gl_VertexID, i, 1 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,q0=`#ifdef USE_MORPHTARGETS
	#ifndef USE_INSTANCING_MORPH
		uniform float morphTargetBaseInfluence;
		uniform float morphTargetInfluences[ MORPHTARGETS_COUNT ];
	#endif
	uniform sampler2DArray morphTargetsTexture;
	uniform ivec2 morphTargetsTextureSize;
	vec4 getMorph( const in int vertexIndex, const in int morphTargetIndex, const in int offset ) {
		int texelIndex = vertexIndex * MORPHTARGETS_TEXTURE_STRIDE + offset;
		int y = texelIndex / morphTargetsTextureSize.x;
		int x = texelIndex - y * morphTargetsTextureSize.x;
		ivec3 morphUV = ivec3( x, y, morphTargetIndex );
		return texelFetch( morphTargetsTexture, morphUV, 0 );
	}
#endif`,Y0=`#ifdef USE_MORPHTARGETS
	transformed *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) transformed += getMorph( gl_VertexID, i, 0 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,Z0=`float faceDirection = gl_FrontFacing ? 1.0 : - 1.0;
#ifdef FLAT_SHADED
	vec3 fdx = dFdx( vViewPosition );
	vec3 fdy = dFdy( vViewPosition );
	vec3 normal = normalize( cross( fdx, fdy ) );
#else
	vec3 normal = normalize( vNormal );
	#ifdef DOUBLE_SIDED
		normal *= faceDirection;
	#endif
#endif
#if defined( USE_NORMALMAP_TANGENTSPACE ) || defined( USE_CLEARCOAT_NORMALMAP ) || defined( USE_ANISOTROPY )
	#ifdef USE_TANGENT
		mat3 tbn = mat3( normalize( vTangent ), normalize( vBitangent ), normal );
	#else
		mat3 tbn = getTangentFrame( - vViewPosition, normal,
		#if defined( USE_NORMALMAP )
			vNormalMapUv
		#elif defined( USE_CLEARCOAT_NORMALMAP )
			vClearcoatNormalMapUv
		#else
			vUv
		#endif
		);
	#endif
	#ifdef DOUBLE_SIDED
		tbn[0] *= faceDirection;
		tbn[1] *= faceDirection;
	#endif
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	#ifdef USE_TANGENT
		mat3 tbn2 = mat3( normalize( vTangent ), normalize( vBitangent ), normal );
	#else
		mat3 tbn2 = getTangentFrame( - vViewPosition, normal, vClearcoatNormalMapUv );
	#endif
	#ifdef DOUBLE_SIDED
		tbn2[0] *= faceDirection;
		tbn2[1] *= faceDirection;
	#endif
#endif
vec3 nonPerturbedNormal = normal;`,K0=`#ifdef USE_NORMALMAP_OBJECTSPACE
	normal = texture2D( normalMap, vNormalMapUv ).xyz * 2.0 - 1.0;
	#ifdef FLIP_SIDED
		normal = - normal;
	#endif
	#ifdef DOUBLE_SIDED
		normal = normal * faceDirection;
	#endif
	normal = normalize( normalMatrix * normal );
#elif defined( USE_NORMALMAP_TANGENTSPACE )
	vec3 mapN = texture2D( normalMap, vNormalMapUv ).xyz * 2.0 - 1.0;
	#if defined( USE_PACKED_NORMALMAP )
		mapN = vec3( mapN.xy, sqrt( saturate( 1.0 - dot( mapN.xy, mapN.xy ) ) ) );
	#endif
	mapN.xy *= normalScale;
	normal = normalize( tbn * mapN );
#elif defined( USE_BUMPMAP )
	normal = perturbNormalArb( - vViewPosition, normal, dHdxy_fwd(), faceDirection );
#endif`,$0=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,J0=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,Q0=`#ifndef FLAT_SHADED
	vNormal = normalize( transformedNormal );
	#ifdef USE_TANGENT
		vTangent = normalize( transformedTangent );
		vBitangent = normalize( cross( vNormal, vTangent ) * tangent.w );
		#ifdef FLIP_SIDED
			vBitangent = - vBitangent;
		#endif
	#endif
#endif`,j0=`#ifdef USE_NORMALMAP
	uniform sampler2D normalMap;
	uniform vec2 normalScale;
#endif
#ifdef USE_NORMALMAP_OBJECTSPACE
	uniform mat3 normalMatrix;
#endif
#if ! defined ( USE_TANGENT ) && ( defined ( USE_NORMALMAP_TANGENTSPACE ) || defined ( USE_CLEARCOAT_NORMALMAP ) || defined( USE_ANISOTROPY ) )
	mat3 getTangentFrame( vec3 eye_pos, vec3 surf_norm, vec2 uv ) {
		vec3 q0 = dFdx( eye_pos.xyz );
		vec3 q1 = dFdy( eye_pos.xyz );
		vec2 st0 = dFdx( uv.st );
		vec2 st1 = dFdy( uv.st );
		vec3 N = surf_norm;
		vec3 q1perp = cross( q1, N );
		vec3 q0perp = cross( N, q0 );
		vec3 T = q1perp * st0.x + q0perp * st1.x;
		vec3 B = q1perp * st0.y + q0perp * st1.y;
		float det = max( dot( T, T ), dot( B, B ) );
		float scale = ( det == 0.0 ) ? 0.0 : inversesqrt( det );
		return mat3( T * scale, B * scale, N );
	}
#endif`,tg=`#ifdef USE_CLEARCOAT
	vec3 clearcoatNormal = nonPerturbedNormal;
#endif`,eg=`#ifdef USE_CLEARCOAT_NORMALMAP
	vec3 clearcoatMapN = texture2D( clearcoatNormalMap, vClearcoatNormalMapUv ).xyz * 2.0 - 1.0;
	clearcoatMapN.xy *= clearcoatNormalScale;
	clearcoatNormal = normalize( tbn2 * clearcoatMapN );
#endif`,ng=`#ifdef USE_CLEARCOATMAP
	uniform sampler2D clearcoatMap;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	uniform sampler2D clearcoatNormalMap;
	uniform vec2 clearcoatNormalScale;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	uniform sampler2D clearcoatRoughnessMap;
#endif`,ig=`#ifdef USE_IRIDESCENCEMAP
	uniform sampler2D iridescenceMap;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	uniform sampler2D iridescenceThicknessMap;
#endif`,sg=`#ifdef OPAQUE
diffuseColor.a = 1.0;
#endif
#ifdef USE_TRANSMISSION
diffuseColor.a *= material.transmissionAlpha;
#endif
gl_FragColor = vec4( outgoingLight, diffuseColor.a );`,rg=`vec3 packNormalToRGB( const in vec3 normal ) {
	return normalize( normal ) * 0.5 + 0.5;
}
vec3 unpackRGBToNormal( const in vec3 rgb ) {
	return 2.0 * rgb.xyz - 1.0;
}
const float PackUpscale = 256. / 255.;const float UnpackDownscale = 255. / 256.;const float ShiftRight8 = 1. / 256.;
const float Inv255 = 1. / 255.;
const vec4 PackFactors = vec4( 1.0, 256.0, 256.0 * 256.0, 256.0 * 256.0 * 256.0 );
const vec2 UnpackFactors2 = vec2( UnpackDownscale, 1.0 / PackFactors.g );
const vec3 UnpackFactors3 = vec3( UnpackDownscale / PackFactors.rg, 1.0 / PackFactors.b );
const vec4 UnpackFactors4 = vec4( UnpackDownscale / PackFactors.rgb, 1.0 / PackFactors.a );
vec4 packDepthToRGBA( const in float v ) {
	if( v <= 0.0 )
		return vec4( 0., 0., 0., 0. );
	if( v >= 1.0 )
		return vec4( 1., 1., 1., 1. );
	float vuf;
	float af = modf( v * PackFactors.a, vuf );
	float bf = modf( vuf * ShiftRight8, vuf );
	float gf = modf( vuf * ShiftRight8, vuf );
	return vec4( vuf * Inv255, gf * PackUpscale, bf * PackUpscale, af );
}
vec3 packDepthToRGB( const in float v ) {
	if( v <= 0.0 )
		return vec3( 0., 0., 0. );
	if( v >= 1.0 )
		return vec3( 1., 1., 1. );
	float vuf;
	float bf = modf( v * PackFactors.b, vuf );
	float gf = modf( vuf * ShiftRight8, vuf );
	return vec3( vuf * Inv255, gf * PackUpscale, bf );
}
vec2 packDepthToRG( const in float v ) {
	if( v <= 0.0 )
		return vec2( 0., 0. );
	if( v >= 1.0 )
		return vec2( 1., 1. );
	float vuf;
	float gf = modf( v * 256., vuf );
	return vec2( vuf * Inv255, gf );
}
float unpackRGBAToDepth( const in vec4 v ) {
	return dot( v, UnpackFactors4 );
}
float unpackRGBToDepth( const in vec3 v ) {
	return dot( v, UnpackFactors3 );
}
float unpackRGToDepth( const in vec2 v ) {
	return v.r * UnpackFactors2.r + v.g * UnpackFactors2.g;
}
vec4 pack2HalfToRGBA( const in vec2 v ) {
	vec4 r = vec4( v.x, fract( v.x * 255.0 ), v.y, fract( v.y * 255.0 ) );
	return vec4( r.x - r.y / 255.0, r.y, r.z - r.w / 255.0, r.w );
}
vec2 unpackRGBATo2Half( const in vec4 v ) {
	return vec2( v.x + ( v.y / 255.0 ), v.z + ( v.w / 255.0 ) );
}
float viewZToOrthographicDepth( const in float viewZ, const in float near, const in float far ) {
	return ( viewZ + near ) / ( near - far );
}
float orthographicDepthToViewZ( const in float depth, const in float near, const in float far ) {
	#ifdef USE_REVERSED_DEPTH_BUFFER
	
		return depth * ( far - near ) - far;
	#else
		return depth * ( near - far ) - near;
	#endif
}
float viewZToPerspectiveDepth( const in float viewZ, const in float near, const in float far ) {
	return ( ( near + viewZ ) * far ) / ( ( far - near ) * viewZ );
}
float perspectiveDepthToViewZ( const in float depth, const in float near, const in float far ) {
	
	#ifdef USE_REVERSED_DEPTH_BUFFER
		return ( near * far ) / ( ( near - far ) * depth - near );
	#else
		return ( near * far ) / ( ( far - near ) * depth - far );
	#endif
}`,ag=`#ifdef PREMULTIPLIED_ALPHA
	gl_FragColor.rgb *= gl_FragColor.a;
#endif`,og=`vec4 mvPosition = vec4( transformed, 1.0 );
#ifdef USE_BATCHING
	mvPosition = batchingMatrix * mvPosition;
#endif
#ifdef USE_INSTANCING
	mvPosition = instanceMatrix * mvPosition;
#endif
mvPosition = modelViewMatrix * mvPosition;
gl_Position = projectionMatrix * mvPosition;`,lg=`#ifdef DITHERING
	gl_FragColor.rgb = dithering( gl_FragColor.rgb );
#endif`,cg=`#ifdef DITHERING
	vec3 dithering( vec3 color ) {
		float grid_position = rand( gl_FragCoord.xy );
		vec3 dither_shift_RGB = vec3( 0.25 / 255.0, -0.25 / 255.0, 0.25 / 255.0 );
		dither_shift_RGB = mix( 2.0 * dither_shift_RGB, -2.0 * dither_shift_RGB, grid_position );
		return color + dither_shift_RGB;
	}
#endif`,hg=`float roughnessFactor = roughness;
#ifdef USE_ROUGHNESSMAP
	vec4 texelRoughness = texture2D( roughnessMap, vRoughnessMapUv );
	roughnessFactor *= texelRoughness.g;
#endif`,ug=`#ifdef USE_ROUGHNESSMAP
	uniform sampler2D roughnessMap;
#endif`,dg=`#if NUM_SPOT_LIGHT_COORDS > 0
	varying vec4 vSpotLightCoord[ NUM_SPOT_LIGHT_COORDS ];
#endif
#if NUM_SPOT_LIGHT_MAPS > 0
	uniform sampler2D spotLightMap[ NUM_SPOT_LIGHT_MAPS ];
#endif
#ifdef USE_SHADOWMAP
	#if NUM_SUN_LIGHT_SHADOWS > 0
		#define SUN_LIGHT_CASCADES 2
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform sampler2DShadow sunShadowMap[ NUM_SUN_LIGHT_SHADOWS ];
		#else
			uniform sampler2D sunShadowMap[ NUM_SUN_LIGHT_SHADOWS ];
		#endif
		uniform mat4 sunShadowMatrix[ NUM_SUN_LIGHT_SHADOWS * SUN_LIGHT_CASCADES ];
		uniform vec4 sunShadowCascade[ NUM_SUN_LIGHT_SHADOWS * SUN_LIGHT_CASCADES ];
		varying vec4 vSunShadowWorldPosition;
		varying vec3 vSunShadowWorldNormal;
		struct SunLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform SunLightShadow sunLightShadows[ NUM_SUN_LIGHT_SHADOWS ];
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform sampler2DShadow directionalShadowMap[ NUM_DIR_LIGHT_SHADOWS ];
		#else
			uniform sampler2D directionalShadowMap[ NUM_DIR_LIGHT_SHADOWS ];
		#endif
		varying vec4 vDirectionalShadowCoord[ NUM_DIR_LIGHT_SHADOWS ];
		struct DirectionalLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform DirectionalLightShadow directionalLightShadows[ NUM_DIR_LIGHT_SHADOWS ];
	#endif
	#if NUM_SPOT_LIGHT_SHADOWS > 0
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform sampler2DShadow spotShadowMap[ NUM_SPOT_LIGHT_SHADOWS ];
		#else
			uniform sampler2D spotShadowMap[ NUM_SPOT_LIGHT_SHADOWS ];
		#endif
		struct SpotLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform SpotLightShadow spotLightShadows[ NUM_SPOT_LIGHT_SHADOWS ];
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform samplerCubeShadow pointShadowMap[ NUM_POINT_LIGHT_SHADOWS ];
		#elif defined( SHADOWMAP_TYPE_BASIC )
			uniform samplerCube pointShadowMap[ NUM_POINT_LIGHT_SHADOWS ];
		#endif
		varying vec4 vPointShadowCoord[ NUM_POINT_LIGHT_SHADOWS ];
		struct PointLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
			float shadowCameraNear;
			float shadowCameraFar;
		};
		uniform PointLightShadow pointLightShadows[ NUM_POINT_LIGHT_SHADOWS ];
	#endif
	#if defined( SHADOWMAP_TYPE_PCF )
		float interleavedGradientNoise( vec2 position ) {
			return fract( 52.9829189 * fract( dot( position, vec2( 0.06711056, 0.00583715 ) ) ) );
		}
		vec2 vogelDiskSample( int sampleIndex, int samplesCount, float phi ) {
			const float goldenAngle = 2.399963229728653;
			float r = sqrt( ( float( sampleIndex ) + 0.5 ) / float( samplesCount ) );
			float theta = float( sampleIndex ) * goldenAngle + phi;
			return vec2( cos( theta ), sin( theta ) ) * r;
		}
	#endif
	#if defined( SHADOWMAP_TYPE_PCF )
		float getShadow( sampler2DShadow shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord ) {
			float shadow = 1.0;
			shadowCoord.xyz /= shadowCoord.w;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				shadowCoord.z -= shadowBias;
			#else
				shadowCoord.z += shadowBias;
			#endif
			bool inFrustum = shadowCoord.x >= 0.0 && shadowCoord.x <= 1.0 && shadowCoord.y >= 0.0 && shadowCoord.y <= 1.0;
			bool frustumTest = inFrustum && shadowCoord.z <= 1.0;
			if ( frustumTest ) {
				vec2 texelSize = vec2( 1.0 ) / shadowMapSize;
				vec2 radius = shadowRadius * texelSize;
				float phi = interleavedGradientNoise( gl_FragCoord.xy ) * PI2;
				shadow = (
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 0, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 1, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 2, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 3, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 4, 5, phi ) * radius, shadowCoord.z ) )
				) * 0.2;
			}
			return mix( 1.0, shadow, shadowIntensity );
		}
	#elif defined( SHADOWMAP_TYPE_VSM )
		float getShadow( sampler2D shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord ) {
			float shadow = 1.0;
			shadowCoord.xyz /= shadowCoord.w;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				shadowCoord.z -= shadowBias;
			#else
				shadowCoord.z += shadowBias;
			#endif
			bool inFrustum = shadowCoord.x >= 0.0 && shadowCoord.x <= 1.0 && shadowCoord.y >= 0.0 && shadowCoord.y <= 1.0;
			bool frustumTest = inFrustum && shadowCoord.z <= 1.0;
			if ( frustumTest ) {
				vec2 distribution = textureLod( shadowMap, shadowCoord.xy, 0.0 ).rg;
				float mean = distribution.x;
				float variance = distribution.y * distribution.y;
				#ifdef USE_REVERSED_DEPTH_BUFFER
					float hard_shadow = step( mean, shadowCoord.z );
				#else
					float hard_shadow = step( shadowCoord.z, mean );
				#endif
				
				if ( hard_shadow == 1.0 ) {
					shadow = 1.0;
				} else {
					variance = max( variance, 0.0000001 );
					float d = shadowCoord.z - mean;
					float p_max = variance / ( variance + d * d );
					p_max = clamp( ( p_max - 0.3 ) / 0.65, 0.0, 1.0 );
					shadow = max( hard_shadow, p_max );
				}
			}
			return mix( 1.0, shadow, shadowIntensity );
		}
	#else
		float getShadow( sampler2D shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord ) {
			float shadow = 1.0;
			shadowCoord.xyz /= shadowCoord.w;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				shadowCoord.z -= shadowBias;
			#else
				shadowCoord.z += shadowBias;
			#endif
			bool inFrustum = shadowCoord.x >= 0.0 && shadowCoord.x <= 1.0 && shadowCoord.y >= 0.0 && shadowCoord.y <= 1.0;
			bool frustumTest = inFrustum && shadowCoord.z <= 1.0;
			if ( frustumTest ) {
				float depth = textureLod( shadowMap, shadowCoord.xy, 0.0 ).r;
				#ifdef USE_REVERSED_DEPTH_BUFFER
					shadow = step( depth, shadowCoord.z );
				#else
					shadow = step( shadowCoord.z, depth );
				#endif
			}
			return mix( 1.0, shadow, shadowIntensity );
		}
	#endif
	#if NUM_SUN_LIGHT_SHADOWS > 0
		float getSunShadow(
			#if defined( SHADOWMAP_TYPE_PCF )
				sampler2DShadow shadowMap,
			#else
				sampler2D shadowMap,
			#endif
			SunLightShadow sunLightShadow,
			int shadowIndex
		) {
			vec4 shadowWorldPosition = vec4( vSunShadowWorldPosition.xyz + vSunShadowWorldNormal * sunLightShadow.shadowNormalBias, 1.0 );
			float viewDepth = vSunShadowWorldPosition.w;
			int cascadeOffset = shadowIndex * SUN_LIGHT_CASCADES;
			float shadow = 1.0;
			for ( int i = SUN_LIGHT_CASCADES - 1; i >= 0; i -- ) {
				vec4 cascade = sunShadowCascade[ cascadeOffset + i ];
				if ( viewDepth >= cascade.x && viewDepth < cascade.y ) {
					float cascadeShadow = getShadow(
						shadowMap,
						sunLightShadow.shadowMapSize,
						sunLightShadow.shadowIntensity,
						sunLightShadow.shadowBias,
						sunLightShadow.shadowRadius,
						sunShadowMatrix[ cascadeOffset + i ] * shadowWorldPosition
					);
					shadow = mix( cascadeShadow, shadow, smoothstep( cascade.z, cascade.y, viewDepth ) );
				}
			}
			return shadow;
		}
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
	#if defined( SHADOWMAP_TYPE_PCF )
	float getPointShadow( samplerCubeShadow shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord, float shadowCameraNear, float shadowCameraFar ) {
		float shadow = 1.0;
		vec3 lightToPosition = shadowCoord.xyz;
		vec3 bd3D = normalize( lightToPosition );
		vec3 absVec = abs( lightToPosition );
		float viewSpaceZ = max( max( absVec.x, absVec.y ), absVec.z );
		if ( viewSpaceZ - shadowCameraFar <= 0.0 && viewSpaceZ - shadowCameraNear >= 0.0 ) {
			float lightDistance = length( lightToPosition );
			float depthRange = shadowCameraFar - shadowCameraNear;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				float depthA = - shadowCameraNear / depthRange - shadowBias;
				float depthB = shadowCameraNear * shadowCameraFar / ( depthRange * lightDistance );
			#else
				float depthA = shadowCameraFar / depthRange + shadowBias;
				float depthB = - shadowCameraNear * shadowCameraFar / ( depthRange * lightDistance );
			#endif
			float texelSize = shadowRadius / shadowMapSize.x;
			vec3 absDir = abs( bd3D );
			vec3 tangent = absDir.x > absDir.z ? vec3( 0.0, 1.0, 0.0 ) : vec3( 1.0, 0.0, 0.0 );
			tangent = normalize( cross( bd3D, tangent ) );
			vec3 bitangent = cross( bd3D, tangent );
			float phi = interleavedGradientNoise( gl_FragCoord.xy ) * PI2;
			shadow = 0.0;
			for ( int i = 0; i < 5; i ++ ) {
				vec2 offset = vogelDiskSample( i, 5, phi );
				vec3 direction = bd3D + ( tangent * offset.x + bitangent * offset.y ) * texelSize;
				vec3 absDirection = abs( direction );
				float dp = depthA + depthB / max( max( absDirection.x, absDirection.y ), absDirection.z );
				shadow += texture( shadowMap, vec4( direction, dp ) );
			}
			shadow *= 0.2;
		}
		return mix( 1.0, shadow, shadowIntensity );
	}
	#elif defined( SHADOWMAP_TYPE_BASIC )
	float getPointShadow( samplerCube shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord, float shadowCameraNear, float shadowCameraFar ) {
		float shadow = 1.0;
		vec3 lightToPosition = shadowCoord.xyz;
		vec3 absVec = abs( lightToPosition );
		float viewSpaceZ = max( max( absVec.x, absVec.y ), absVec.z );
		if ( viewSpaceZ - shadowCameraFar <= 0.0 && viewSpaceZ - shadowCameraNear >= 0.0 ) {
			float dp = ( shadowCameraFar * ( viewSpaceZ - shadowCameraNear ) ) / ( viewSpaceZ * ( shadowCameraFar - shadowCameraNear ) );
			dp += shadowBias;
			vec3 bd3D = normalize( lightToPosition );
			float depth = textureLod( shadowMap, bd3D, 0.0 ).r;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				depth = 1.0 - depth;
			#endif
			shadow = step( dp, depth );
		}
		return mix( 1.0, shadow, shadowIntensity );
	}
	#endif
	#endif
#endif`,fg=`#if NUM_SPOT_LIGHT_COORDS > 0
	uniform mat4 spotLightMatrix[ NUM_SPOT_LIGHT_COORDS ];
	varying vec4 vSpotLightCoord[ NUM_SPOT_LIGHT_COORDS ];
#endif
#ifdef USE_SHADOWMAP
	#if NUM_SUN_LIGHT_SHADOWS > 0
		varying vec4 vSunShadowWorldPosition;
		varying vec3 vSunShadowWorldNormal;
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
		uniform mat4 directionalShadowMatrix[ NUM_DIR_LIGHT_SHADOWS ];
		varying vec4 vDirectionalShadowCoord[ NUM_DIR_LIGHT_SHADOWS ];
		struct DirectionalLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform DirectionalLightShadow directionalLightShadows[ NUM_DIR_LIGHT_SHADOWS ];
	#endif
	#if NUM_SPOT_LIGHT_SHADOWS > 0
		struct SpotLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform SpotLightShadow spotLightShadows[ NUM_SPOT_LIGHT_SHADOWS ];
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
		uniform mat4 pointShadowMatrix[ NUM_POINT_LIGHT_SHADOWS ];
		varying vec4 vPointShadowCoord[ NUM_POINT_LIGHT_SHADOWS ];
		struct PointLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
			float shadowCameraNear;
			float shadowCameraFar;
		};
		uniform PointLightShadow pointLightShadows[ NUM_POINT_LIGHT_SHADOWS ];
	#endif
#endif`,pg=`#if ( defined( USE_SHADOWMAP ) && ( NUM_DIR_LIGHT_SHADOWS > 0 || NUM_SUN_LIGHT_SHADOWS > 0 || NUM_POINT_LIGHT_SHADOWS > 0 ) ) || ( NUM_SPOT_LIGHT_COORDS > 0 )
	#ifdef HAS_NORMAL
		vec3 shadowWorldNormal = transformNormalByInverseViewMatrix( transformedNormal, viewMatrix );
	#else
		vec3 shadowWorldNormal = vec3( 0.0 );
	#endif
	vec4 shadowWorldPosition;
#endif
#if defined( USE_SHADOWMAP )
	#if NUM_SUN_LIGHT_SHADOWS > 0
		vSunShadowWorldPosition = vec4( worldPosition.xyz, - mvPosition.z );
		vSunShadowWorldNormal = shadowWorldNormal;
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_DIR_LIGHT_SHADOWS; i ++ ) {
			shadowWorldPosition = worldPosition + vec4( shadowWorldNormal * directionalLightShadows[ i ].shadowNormalBias, 0 );
			vDirectionalShadowCoord[ i ] = directionalShadowMatrix[ i ] * shadowWorldPosition;
		}
		#pragma unroll_loop_end
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_POINT_LIGHT_SHADOWS; i ++ ) {
			shadowWorldPosition = worldPosition + vec4( shadowWorldNormal * pointLightShadows[ i ].shadowNormalBias, 0 );
			vPointShadowCoord[ i ] = pointShadowMatrix[ i ] * shadowWorldPosition;
		}
		#pragma unroll_loop_end
	#endif
#endif
#if NUM_SPOT_LIGHT_COORDS > 0
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SPOT_LIGHT_COORDS; i ++ ) {
		shadowWorldPosition = worldPosition;
		#if ( defined( USE_SHADOWMAP ) && UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS )
			shadowWorldPosition.xyz += shadowWorldNormal * spotLightShadows[ i ].shadowNormalBias;
		#endif
		vSpotLightCoord[ i ] = spotLightMatrix[ i ] * shadowWorldPosition;
	}
	#pragma unroll_loop_end
#endif`,mg=`float getShadowMask() {
	float shadow = 1.0;
	#ifdef USE_SHADOWMAP
	#if NUM_SUN_LIGHT_SHADOWS > 0
	SunLightShadow sunLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SUN_LIGHT_SHADOWS; i ++ ) {
		sunLight = sunLightShadows[ i ];
		shadow *= receiveShadow ? getSunShadow( sunShadowMap[ i ], sunLight, UNROLLED_LOOP_INDEX ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
	DirectionalLightShadow directionalLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_DIR_LIGHT_SHADOWS; i ++ ) {
		directionalLight = directionalLightShadows[ i ];
		shadow *= receiveShadow ? getShadow( directionalShadowMap[ i ], directionalLight.shadowMapSize, directionalLight.shadowIntensity, directionalLight.shadowBias, directionalLight.shadowRadius, vDirectionalShadowCoord[ i ] ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#if NUM_SPOT_LIGHT_SHADOWS > 0
	SpotLightShadow spotLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SPOT_LIGHT_SHADOWS; i ++ ) {
		spotLight = spotLightShadows[ i ];
		shadow *= receiveShadow ? getShadow( spotShadowMap[ i ], spotLight.shadowMapSize, spotLight.shadowIntensity, spotLight.shadowBias, spotLight.shadowRadius, vSpotLightCoord[ i ] ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0 && ( defined( SHADOWMAP_TYPE_PCF ) || defined( SHADOWMAP_TYPE_BASIC ) )
	PointLightShadow pointLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_POINT_LIGHT_SHADOWS; i ++ ) {
		pointLight = pointLightShadows[ i ];
		shadow *= receiveShadow ? getPointShadow( pointShadowMap[ i ], pointLight.shadowMapSize, pointLight.shadowIntensity, pointLight.shadowBias, pointLight.shadowRadius, vPointShadowCoord[ i ], pointLight.shadowCameraNear, pointLight.shadowCameraFar ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#endif
	return shadow;
}`,gg=`#ifdef USE_SKINNING
	mat4 boneMatX = getBoneMatrix( skinIndex.x );
	mat4 boneMatY = getBoneMatrix( skinIndex.y );
	mat4 boneMatZ = getBoneMatrix( skinIndex.z );
	mat4 boneMatW = getBoneMatrix( skinIndex.w );
#endif`,_g=`#ifdef USE_SKINNING
	uniform mat4 bindMatrix;
	uniform mat4 bindMatrixInverse;
	uniform highp sampler2D boneTexture;
	mat4 getBoneMatrix( const in float i ) {
		int size = textureSize( boneTexture, 0 ).x;
		int j = int( i ) * 4;
		int x = j % size;
		int y = j / size;
		vec4 v1 = texelFetch( boneTexture, ivec2( x, y ), 0 );
		vec4 v2 = texelFetch( boneTexture, ivec2( x + 1, y ), 0 );
		vec4 v3 = texelFetch( boneTexture, ivec2( x + 2, y ), 0 );
		vec4 v4 = texelFetch( boneTexture, ivec2( x + 3, y ), 0 );
		return mat4( v1, v2, v3, v4 );
	}
#endif`,xg=`#ifdef USE_SKINNING
	vec4 skinVertex = bindMatrix * vec4( transformed, 1.0 );
	vec4 skinned = vec4( 0.0 );
	skinned += boneMatX * skinVertex * skinWeight.x;
	skinned += boneMatY * skinVertex * skinWeight.y;
	skinned += boneMatZ * skinVertex * skinWeight.z;
	skinned += boneMatW * skinVertex * skinWeight.w;
	transformed = ( bindMatrixInverse * skinned ).xyz;
#endif`,vg=`#ifdef USE_SKINNING
	mat4 skinMatrix = mat4( 0.0 );
	skinMatrix += skinWeight.x * boneMatX;
	skinMatrix += skinWeight.y * boneMatY;
	skinMatrix += skinWeight.z * boneMatZ;
	skinMatrix += skinWeight.w * boneMatW;
	skinMatrix = bindMatrixInverse * skinMatrix * bindMatrix;
	objectNormal = vec4( skinMatrix * vec4( objectNormal, 0.0 ) ).xyz;
	#ifdef USE_TANGENT
		objectTangent = vec4( skinMatrix * vec4( objectTangent, 0.0 ) ).xyz;
	#endif
#endif`,yg=`float specularStrength;
#ifdef USE_SPECULARMAP
	vec4 texelSpecular = texture2D( specularMap, vSpecularMapUv );
	specularStrength = texelSpecular.r;
#else
	specularStrength = 1.0;
#endif`,Mg=`#ifdef USE_SPECULARMAP
	uniform sampler2D specularMap;
#endif`,Sg=`#if defined( TONE_MAPPING )
	gl_FragColor.rgb = toneMapping( gl_FragColor.rgb );
#endif`,bg=`#ifndef saturate
#define saturate( a ) clamp( a, 0.0, 1.0 )
#endif
uniform float toneMappingExposure;
vec3 LinearToneMapping( vec3 color ) {
	return saturate( toneMappingExposure * color );
}
vec3 ReinhardToneMapping( vec3 color ) {
	color *= toneMappingExposure;
	return saturate( color / ( vec3( 1.0 ) + color ) );
}
vec3 CineonToneMapping( vec3 color ) {
	color *= toneMappingExposure;
	color = max( vec3( 0.0 ), color - 0.004 );
	return pow( ( color * ( 6.2 * color + 0.5 ) ) / ( color * ( 6.2 * color + 1.7 ) + 0.06 ), vec3( 2.2 ) );
}
vec3 RRTAndODTFit( vec3 v ) {
	vec3 a = v * ( v + 0.0245786 ) - 0.000090537;
	vec3 b = v * ( 0.983729 * v + 0.4329510 ) + 0.238081;
	return a / b;
}
vec3 ACESFilmicToneMapping( vec3 color ) {
	const mat3 ACESInputMat = mat3(
		vec3( 0.59719, 0.07600, 0.02840 ),		vec3( 0.35458, 0.90834, 0.13383 ),
		vec3( 0.04823, 0.01566, 0.83777 )
	);
	const mat3 ACESOutputMat = mat3(
		vec3(  1.60475, -0.10208, -0.00327 ),		vec3( -0.53108,  1.10813, -0.07276 ),
		vec3( -0.07367, -0.00605,  1.07602 )
	);
	color *= toneMappingExposure / 0.6;
	color = ACESInputMat * color;
	color = RRTAndODTFit( color );
	color = ACESOutputMat * color;
	return saturate( color );
}
const mat3 LINEAR_REC2020_TO_LINEAR_SRGB = mat3(
	vec3( 1.6605, - 0.1246, - 0.0182 ),
	vec3( - 0.5876, 1.1329, - 0.1006 ),
	vec3( - 0.0728, - 0.0083, 1.1187 )
);
const mat3 LINEAR_SRGB_TO_LINEAR_REC2020 = mat3(
	vec3( 0.6274, 0.0691, 0.0164 ),
	vec3( 0.3293, 0.9195, 0.0880 ),
	vec3( 0.0433, 0.0113, 0.8956 )
);
vec3 agxDefaultContrastApprox( vec3 x ) {
	vec3 x2 = x * x;
	vec3 x4 = x2 * x2;
	return + 15.5 * x4 * x2
		- 40.14 * x4 * x
		+ 31.96 * x4
		- 6.868 * x2 * x
		+ 0.4298 * x2
		+ 0.1191 * x
		- 0.00232;
}
vec3 AgXToneMapping( vec3 color ) {
	const mat3 AgXInsetMatrix = mat3(
		vec3( 0.856627153315983, 0.137318972929847, 0.11189821299995 ),
		vec3( 0.0951212405381588, 0.761241990602591, 0.0767994186031903 ),
		vec3( 0.0482516061458583, 0.101439036467562, 0.811302368396859 )
	);
	const mat3 AgXOutsetMatrix = mat3(
		vec3( 1.1271005818144368, - 0.1413297634984383, - 0.14132976349843826 ),
		vec3( - 0.11060664309660323, 1.157823702216272, - 0.11060664309660294 ),
		vec3( - 0.016493938717834573, - 0.016493938717834257, 1.2519364065950405 )
	);
	const float AgxMinEv = - 12.47393;	const float AgxMaxEv = 4.026069;
	color *= toneMappingExposure;
	color = LINEAR_SRGB_TO_LINEAR_REC2020 * color;
	color = AgXInsetMatrix * color;
	color = max( color, 1e-10 );	color = log2( color );
	color = ( color - AgxMinEv ) / ( AgxMaxEv - AgxMinEv );
	color = clamp( color, 0.0, 1.0 );
	color = agxDefaultContrastApprox( color );
	color = AgXOutsetMatrix * color;
	color = pow( max( vec3( 0.0 ), color ), vec3( 2.2 ) );
	color = LINEAR_REC2020_TO_LINEAR_SRGB * color;
	color = clamp( color, 0.0, 1.0 );
	return color;
}
vec3 NeutralToneMapping( vec3 color ) {
	const float StartCompression = 0.8 - 0.04;
	const float Desaturation = 0.15;
	color *= toneMappingExposure;
	float x = min( color.r, min( color.g, color.b ) );
	float offset = x < 0.08 ? x - 6.25 * x * x : 0.04;
	color -= offset;
	float peak = max( color.r, max( color.g, color.b ) );
	if ( peak < StartCompression ) return color;
	float d = 1. - StartCompression;
	float newPeak = 1. - d * d / ( peak + d - StartCompression );
	color *= newPeak / peak;
	float g = 1. - 1. / ( Desaturation * ( peak - newPeak ) + 1. );
	return mix( color, vec3( newPeak ), g );
}
vec3 CustomToneMapping( vec3 color ) { return color; }`,Tg=`#ifdef USE_TRANSMISSION
	material.transmission = transmission;
	material.transmissionAlpha = 1.0;
	material.thickness = thickness;
	material.attenuationDistance = attenuationDistance;
	material.attenuationColor = attenuationColor;
	#ifdef USE_TRANSMISSIONMAP
		material.transmission *= texture2D( transmissionMap, vTransmissionMapUv ).r;
	#endif
	#ifdef USE_THICKNESSMAP
		material.thickness *= texture2D( thicknessMap, vThicknessMapUv ).g;
	#endif
	vec3 pos = vWorldPosition;
	vec3 v = normalize( cameraPosition - pos );
	vec3 n = transformNormalByInverseViewMatrix( normal, viewMatrix );
	vec4 transmitted = getIBLVolumeRefraction(
		n, v, material.roughness, material.diffuseContribution, material.specularColorBlended, material.specularF90,
		pos, modelMatrix, viewMatrix, projectionMatrix, material.dispersion, material.ior, material.thickness,
		material.attenuationColor, material.attenuationDistance );
	material.transmissionAlpha = mix( material.transmissionAlpha, transmitted.a, material.transmission );
	totalDiffuse = mix( totalDiffuse, transmitted.rgb, material.transmission );
#endif`,wg=`#ifdef USE_TRANSMISSION
	uniform float transmission;
	uniform float thickness;
	uniform float attenuationDistance;
	uniform vec3 attenuationColor;
	#ifdef USE_TRANSMISSIONMAP
		uniform sampler2D transmissionMap;
	#endif
	#ifdef USE_THICKNESSMAP
		uniform sampler2D thicknessMap;
	#endif
	uniform vec2 transmissionSamplerSize;
	uniform sampler2D transmissionSamplerMap;
	uniform mat4 modelMatrix;
	uniform mat4 projectionMatrix;
	varying vec3 vWorldPosition;
	float w0( float a ) {
		return ( 1.0 / 6.0 ) * ( a * ( a * ( - a + 3.0 ) - 3.0 ) + 1.0 );
	}
	float w1( float a ) {
		return ( 1.0 / 6.0 ) * ( a *  a * ( 3.0 * a - 6.0 ) + 4.0 );
	}
	float w2( float a ){
		return ( 1.0 / 6.0 ) * ( a * ( a * ( - 3.0 * a + 3.0 ) + 3.0 ) + 1.0 );
	}
	float w3( float a ) {
		return ( 1.0 / 6.0 ) * ( a * a * a );
	}
	float g0( float a ) {
		return w0( a ) + w1( a );
	}
	float g1( float a ) {
		return w2( a ) + w3( a );
	}
	float h0( float a ) {
		return - 1.0 + w1( a ) / ( w0( a ) + w1( a ) );
	}
	float h1( float a ) {
		return 1.0 + w3( a ) / ( w2( a ) + w3( a ) );
	}
	vec4 bicubic( sampler2D tex, vec2 uv, vec4 texelSize, float lod ) {
		uv = uv * texelSize.zw + 0.5;
		vec2 iuv = floor( uv );
		vec2 fuv = fract( uv );
		float g0x = g0( fuv.x );
		float g1x = g1( fuv.x );
		float h0x = h0( fuv.x );
		float h1x = h1( fuv.x );
		float h0y = h0( fuv.y );
		float h1y = h1( fuv.y );
		vec2 p0 = ( vec2( iuv.x + h0x, iuv.y + h0y ) - 0.5 ) * texelSize.xy;
		vec2 p1 = ( vec2( iuv.x + h1x, iuv.y + h0y ) - 0.5 ) * texelSize.xy;
		vec2 p2 = ( vec2( iuv.x + h0x, iuv.y + h1y ) - 0.5 ) * texelSize.xy;
		vec2 p3 = ( vec2( iuv.x + h1x, iuv.y + h1y ) - 0.5 ) * texelSize.xy;
		return g0( fuv.y ) * ( g0x * textureLod( tex, p0, lod ) + g1x * textureLod( tex, p1, lod ) ) +
			g1( fuv.y ) * ( g0x * textureLod( tex, p2, lod ) + g1x * textureLod( tex, p3, lod ) );
	}
	vec4 textureBicubic( sampler2D sampler, vec2 uv, float lod ) {
		vec2 fLodSize = vec2( textureSize( sampler, int( lod ) ) );
		vec2 cLodSize = vec2( textureSize( sampler, int( lod + 1.0 ) ) );
		vec2 fLodSizeInv = 1.0 / fLodSize;
		vec2 cLodSizeInv = 1.0 / cLodSize;
		vec4 fSample = bicubic( sampler, uv, vec4( fLodSizeInv, fLodSize ), floor( lod ) );
		vec4 cSample = bicubic( sampler, uv, vec4( cLodSizeInv, cLodSize ), ceil( lod ) );
		return mix( fSample, cSample, fract( lod ) );
	}
	vec3 getVolumeTransmissionRay( const in vec3 n, const in vec3 v, const in float thickness, const in float ior, const in mat4 modelMatrix ) {
		vec3 refractionVector = refract( - v, normalize( n ), 1.0 / ior );
		vec3 modelScale;
		modelScale.x = length( vec3( modelMatrix[ 0 ].xyz ) );
		modelScale.y = length( vec3( modelMatrix[ 1 ].xyz ) );
		modelScale.z = length( vec3( modelMatrix[ 2 ].xyz ) );
		return normalize( refractionVector ) * thickness * modelScale;
	}
	float applyIorToRoughness( const in float roughness, const in float ior ) {
		return roughness * clamp( ior * 2.0 - 2.0, 0.0, 1.0 );
	}
	vec4 getTransmissionSample( const in vec2 fragCoord, const in float roughness, const in float ior ) {
		float lod = log2( transmissionSamplerSize.x ) * applyIorToRoughness( roughness, ior );
		return textureBicubic( transmissionSamplerMap, fragCoord.xy, lod );
	}
	vec3 volumeAttenuation( const in float transmissionDistance, const in vec3 attenuationColor, const in float attenuationDistance ) {
		if ( isinf( attenuationDistance ) ) {
			return vec3( 1.0 );
		} else {
			vec3 attenuationCoefficient = -log( attenuationColor ) / attenuationDistance;
			vec3 transmittance = exp( - attenuationCoefficient * transmissionDistance );			return transmittance;
		}
	}
	vec4 getIBLVolumeRefraction( const in vec3 n, const in vec3 v, const in float roughness, const in vec3 diffuseColor,
		const in vec3 specularColor, const in float specularF90, const in vec3 position, const in mat4 modelMatrix,
		const in mat4 viewMatrix, const in mat4 projMatrix, const in float dispersion, const in float ior, const in float thickness,
		const in vec3 attenuationColor, const in float attenuationDistance ) {
		vec4 transmittedLight;
		vec3 transmittance;
		#ifdef USE_DISPERSION
			float halfSpread = ( ior - 1.0 ) * 0.025 * dispersion;
			vec3 iors = vec3( ior - halfSpread, ior, ior + halfSpread );
			for ( int i = 0; i < 3; i ++ ) {
				vec3 transmissionRay = getVolumeTransmissionRay( n, v, thickness, iors[ i ], modelMatrix );
				vec3 refractedRayExit = position + transmissionRay;
				vec4 ndcPos = projMatrix * viewMatrix * vec4( refractedRayExit, 1.0 );
				vec2 refractionCoords = ndcPos.xy / ndcPos.w;
				refractionCoords += 1.0;
				refractionCoords /= 2.0;
				vec4 transmissionSample = getTransmissionSample( refractionCoords, roughness, iors[ i ] );
				transmittedLight[ i ] = transmissionSample[ i ];
				transmittedLight.a += transmissionSample.a;
				transmittance[ i ] = diffuseColor[ i ] * volumeAttenuation( length( transmissionRay ), attenuationColor, attenuationDistance )[ i ];
			}
			transmittedLight.a /= 3.0;
		#else
			vec3 transmissionRay = getVolumeTransmissionRay( n, v, thickness, ior, modelMatrix );
			vec3 refractedRayExit = position + transmissionRay;
			vec4 ndcPos = projMatrix * viewMatrix * vec4( refractedRayExit, 1.0 );
			vec2 refractionCoords = ndcPos.xy / ndcPos.w;
			refractionCoords += 1.0;
			refractionCoords /= 2.0;
			transmittedLight = getTransmissionSample( refractionCoords, roughness, ior );
			transmittance = diffuseColor * volumeAttenuation( length( transmissionRay ), attenuationColor, attenuationDistance );
		#endif
		vec3 attenuatedColor = transmittance * transmittedLight.rgb;
		vec3 F = EnvironmentBRDF( n, v, specularColor, specularF90, roughness );
		float transmittanceFactor = ( transmittance.r + transmittance.g + transmittance.b ) / 3.0;
		return vec4( ( 1.0 - F ) * attenuatedColor, 1.0 - ( 1.0 - transmittedLight.a ) * transmittanceFactor );
	}
#endif`,Ag=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
	varying vec2 vUv;
#endif
#ifdef USE_MAP
	varying vec2 vMapUv;
#endif
#ifdef USE_ALPHAMAP
	varying vec2 vAlphaMapUv;
#endif
#ifdef USE_LIGHTMAP
	varying vec2 vLightMapUv;
#endif
#ifdef USE_AOMAP
	varying vec2 vAoMapUv;
#endif
#ifdef USE_BUMPMAP
	varying vec2 vBumpMapUv;
#endif
#ifdef USE_NORMALMAP
	varying vec2 vNormalMapUv;
#endif
#ifdef USE_EMISSIVEMAP
	varying vec2 vEmissiveMapUv;
#endif
#ifdef USE_METALNESSMAP
	varying vec2 vMetalnessMapUv;
#endif
#ifdef USE_ROUGHNESSMAP
	varying vec2 vRoughnessMapUv;
#endif
#ifdef USE_DIFFUSE_ROUGHNESSMAP
	varying vec2 vDiffuseRoughnessMapUv;
#endif
#ifdef USE_ANISOTROPYMAP
	varying vec2 vAnisotropyMapUv;
#endif
#ifdef USE_CLEARCOATMAP
	varying vec2 vClearcoatMapUv;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	varying vec2 vClearcoatNormalMapUv;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	varying vec2 vClearcoatRoughnessMapUv;
#endif
#ifdef USE_IRIDESCENCEMAP
	varying vec2 vIridescenceMapUv;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	varying vec2 vIridescenceThicknessMapUv;
#endif
#ifdef USE_SHEEN_COLORMAP
	varying vec2 vSheenColorMapUv;
#endif
#ifdef USE_SHEEN_ROUGHNESSMAP
	varying vec2 vSheenRoughnessMapUv;
#endif
#ifdef USE_SPECULARMAP
	varying vec2 vSpecularMapUv;
#endif
#ifdef USE_SPECULAR_COLORMAP
	varying vec2 vSpecularColorMapUv;
#endif
#ifdef USE_SPECULAR_INTENSITYMAP
	varying vec2 vSpecularIntensityMapUv;
#endif
#ifdef USE_TRANSMISSIONMAP
	uniform mat3 transmissionMapTransform;
	varying vec2 vTransmissionMapUv;
#endif
#ifdef USE_THICKNESSMAP
	uniform mat3 thicknessMapTransform;
	varying vec2 vThicknessMapUv;
#endif`,Eg=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
	varying vec2 vUv;
#endif
#ifdef USE_MAP
	uniform mat3 mapTransform;
	varying vec2 vMapUv;
#endif
#ifdef USE_ALPHAMAP
	uniform mat3 alphaMapTransform;
	varying vec2 vAlphaMapUv;
#endif
#ifdef USE_LIGHTMAP
	uniform mat3 lightMapTransform;
	varying vec2 vLightMapUv;
#endif
#ifdef USE_AOMAP
	uniform mat3 aoMapTransform;
	varying vec2 vAoMapUv;
#endif
#ifdef USE_BUMPMAP
	uniform mat3 bumpMapTransform;
	varying vec2 vBumpMapUv;
#endif
#ifdef USE_NORMALMAP
	uniform mat3 normalMapTransform;
	varying vec2 vNormalMapUv;
#endif
#ifdef USE_DISPLACEMENTMAP
	uniform mat3 displacementMapTransform;
	varying vec2 vDisplacementMapUv;
#endif
#ifdef USE_EMISSIVEMAP
	uniform mat3 emissiveMapTransform;
	varying vec2 vEmissiveMapUv;
#endif
#ifdef USE_METALNESSMAP
	uniform mat3 metalnessMapTransform;
	varying vec2 vMetalnessMapUv;
#endif
#ifdef USE_ROUGHNESSMAP
	uniform mat3 roughnessMapTransform;
	varying vec2 vRoughnessMapUv;
#endif
#ifdef USE_DIFFUSE_ROUGHNESSMAP
	uniform mat3 diffuseRoughnessMapTransform;
	varying vec2 vDiffuseRoughnessMapUv;
#endif
#ifdef USE_ANISOTROPYMAP
	uniform mat3 anisotropyMapTransform;
	varying vec2 vAnisotropyMapUv;
#endif
#ifdef USE_CLEARCOATMAP
	uniform mat3 clearcoatMapTransform;
	varying vec2 vClearcoatMapUv;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	uniform mat3 clearcoatNormalMapTransform;
	varying vec2 vClearcoatNormalMapUv;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	uniform mat3 clearcoatRoughnessMapTransform;
	varying vec2 vClearcoatRoughnessMapUv;
#endif
#ifdef USE_SHEEN_COLORMAP
	uniform mat3 sheenColorMapTransform;
	varying vec2 vSheenColorMapUv;
#endif
#ifdef USE_SHEEN_ROUGHNESSMAP
	uniform mat3 sheenRoughnessMapTransform;
	varying vec2 vSheenRoughnessMapUv;
#endif
#ifdef USE_IRIDESCENCEMAP
	uniform mat3 iridescenceMapTransform;
	varying vec2 vIridescenceMapUv;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	uniform mat3 iridescenceThicknessMapTransform;
	varying vec2 vIridescenceThicknessMapUv;
#endif
#ifdef USE_SPECULARMAP
	uniform mat3 specularMapTransform;
	varying vec2 vSpecularMapUv;
#endif
#ifdef USE_SPECULAR_COLORMAP
	uniform mat3 specularColorMapTransform;
	varying vec2 vSpecularColorMapUv;
#endif
#ifdef USE_SPECULAR_INTENSITYMAP
	uniform mat3 specularIntensityMapTransform;
	varying vec2 vSpecularIntensityMapUv;
#endif
#ifdef USE_TRANSMISSIONMAP
	uniform mat3 transmissionMapTransform;
	varying vec2 vTransmissionMapUv;
#endif
#ifdef USE_THICKNESSMAP
	uniform mat3 thicknessMapTransform;
	varying vec2 vThicknessMapUv;
#endif`,Cg=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
	vUv = vec3( uv, 1 ).xy;
#endif
#ifdef USE_MAP
	vMapUv = ( mapTransform * vec3( MAP_UV, 1 ) ).xy;
#endif
#ifdef USE_ALPHAMAP
	vAlphaMapUv = ( alphaMapTransform * vec3( ALPHAMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_LIGHTMAP
	vLightMapUv = ( lightMapTransform * vec3( LIGHTMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_AOMAP
	vAoMapUv = ( aoMapTransform * vec3( AOMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_BUMPMAP
	vBumpMapUv = ( bumpMapTransform * vec3( BUMPMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_NORMALMAP
	vNormalMapUv = ( normalMapTransform * vec3( NORMALMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_DISPLACEMENTMAP
	vDisplacementMapUv = ( displacementMapTransform * vec3( DISPLACEMENTMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_EMISSIVEMAP
	vEmissiveMapUv = ( emissiveMapTransform * vec3( EMISSIVEMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_METALNESSMAP
	vMetalnessMapUv = ( metalnessMapTransform * vec3( METALNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_ROUGHNESSMAP
	vRoughnessMapUv = ( roughnessMapTransform * vec3( ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_DIFFUSE_ROUGHNESSMAP
	vDiffuseRoughnessMapUv = ( diffuseRoughnessMapTransform * vec3( DIFFUSE_ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_ANISOTROPYMAP
	vAnisotropyMapUv = ( anisotropyMapTransform * vec3( ANISOTROPYMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_CLEARCOATMAP
	vClearcoatMapUv = ( clearcoatMapTransform * vec3( CLEARCOATMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	vClearcoatNormalMapUv = ( clearcoatNormalMapTransform * vec3( CLEARCOAT_NORMALMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	vClearcoatRoughnessMapUv = ( clearcoatRoughnessMapTransform * vec3( CLEARCOAT_ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_IRIDESCENCEMAP
	vIridescenceMapUv = ( iridescenceMapTransform * vec3( IRIDESCENCEMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	vIridescenceThicknessMapUv = ( iridescenceThicknessMapTransform * vec3( IRIDESCENCE_THICKNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SHEEN_COLORMAP
	vSheenColorMapUv = ( sheenColorMapTransform * vec3( SHEEN_COLORMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SHEEN_ROUGHNESSMAP
	vSheenRoughnessMapUv = ( sheenRoughnessMapTransform * vec3( SHEEN_ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SPECULARMAP
	vSpecularMapUv = ( specularMapTransform * vec3( SPECULARMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SPECULAR_COLORMAP
	vSpecularColorMapUv = ( specularColorMapTransform * vec3( SPECULAR_COLORMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SPECULAR_INTENSITYMAP
	vSpecularIntensityMapUv = ( specularIntensityMapTransform * vec3( SPECULAR_INTENSITYMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_TRANSMISSIONMAP
	vTransmissionMapUv = ( transmissionMapTransform * vec3( TRANSMISSIONMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_THICKNESSMAP
	vThicknessMapUv = ( thicknessMapTransform * vec3( THICKNESSMAP_UV, 1 ) ).xy;
#endif`,Rg=`#if defined( USE_ENVMAP ) || defined( DISTANCE ) || defined ( USE_SHADOWMAP ) || defined ( USE_TRANSMISSION ) || NUM_SPOT_LIGHT_COORDS > 0
	vec4 worldPosition = vec4( transformed, 1.0 );
	#ifdef USE_BATCHING
		worldPosition = batchingMatrix * worldPosition;
	#endif
	#ifdef USE_INSTANCING
		worldPosition = instanceMatrix * worldPosition;
	#endif
	worldPosition = modelMatrix * worldPosition;
#endif`,Ig=`varying vec2 vUv;
uniform mat3 uvTransform;
void main() {
	vUv = ( uvTransform * vec3( uv, 1 ) ).xy;
	gl_Position = vec4( position.xy, 1.0, 1.0 );
}`,Pg=`uniform sampler2D t2D;
uniform float backgroundIntensity;
varying vec2 vUv;
void main() {
	vec4 texColor = texture2D( t2D, vUv );
	#ifdef DECODE_VIDEO_TEXTURE
		texColor = vec4( mix( pow( texColor.rgb * 0.9478672986 + vec3( 0.0521327014 ), vec3( 2.4 ) ), texColor.rgb * 0.0773993808, vec3( lessThanEqual( texColor.rgb, vec3( 0.04045 ) ) ) ), texColor.w );
	#endif
	texColor.rgb *= backgroundIntensity;
	gl_FragColor = texColor;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Lg=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Dg=`uniform float backgroundBlurriness;
uniform float backgroundIntensity;
uniform mat3 backgroundRotation;
varying vec3 vWorldDirection;
#include <envmap_common_pars_fragment>
#ifndef ENVMAP_TYPE_PMREM
vec3 cubeDirection( int axis, float side, vec2 uv ) {
	vec3 d = vec3( 2.0 * uv - 1.0, side );
	return axis == 0 ? d.zxy : axis == 1 ? d.yzx : d;
}
vec4 sampleBlurred( vec3 direction ) {
	vec3 a = abs( direction );
	int axis = a.x > a.z && a.x > a.y ? 0 : a.z > a.y ? 2 : 1;
	vec3 d = direction / max( max( a.x, a.y ), a.z );
	float side = d[ axis ];
	vec2 uv = 0.5 * ( axis == 0 ? d.yz : axis == 1 ? d.zx : d.xy ) + 0.5;
	float size = float( textureSize( envMap, 0 ).x );
	vec2 p = uv * size - 0.5;
	vec2 i = floor( p );
	vec2 f = p - i;
	vec2 s1 = ( 1.0 + f * ( 3.0 + f * ( 3.0 - 2.0 * f ) ) ) / 6.0;
	vec2 s0 = 1.0 - s1;
	vec2 q = 1.0 - f;
	vec2 t0 = ( i + 0.5 - q * q * q / ( 6.0 * s0 ) ) / size;
	vec2 t1 = ( i + 1.5 + f * f * f / ( 6.0 * s1 ) ) / size;
	return mix(
		mix( textureCube( envMap, cubeDirection( axis, side, t0 ) ), textureCube( envMap, cubeDirection( axis, side, vec2( t1.x, t0.y ) ) ), s1.x ),
		mix( textureCube( envMap, cubeDirection( axis, side, vec2( t0.x, t1.y ) ) ), textureCube( envMap, cubeDirection( axis, side, t1 ) ), s1.x ),
		s1.y
	);
}
#endif
void main() {
	#ifdef ENVMAP_TYPE_PMREM
		vec4 texColor = textureLod( envMap, backgroundRotation * vWorldDirection, roughnessToMip( backgroundBlurriness ) );
	#else
		vec3 direction = backgroundRotation * vWorldDirection;
		vec4 texColor;
		if ( backgroundBlurriness > 0.0 ) {
			texColor = sampleBlurred( direction );
		} else {
			texColor = textureCube( envMap, direction );
		}
	#endif
	texColor.rgb *= backgroundIntensity;
	gl_FragColor = texColor;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Ng=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Ug=`uniform samplerCube tCube;
uniform float tFlip;
uniform float opacity;
varying vec3 vWorldDirection;
void main() {
	vec4 texColor = textureCube( tCube, vec3( tFlip * vWorldDirection.x, vWorldDirection.yz ) );
	gl_FragColor = texColor;
	gl_FragColor.a *= opacity;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Fg=`#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
varying vec2 vHighPrecisionZW;
void main() {
	#include <uv_vertex>
	#include <batching_vertex>
	#include <skinbase_vertex>
	#include <morphinstance_vertex>
	#ifdef USE_DISPLACEMENTMAP
		#include <beginnormal_vertex>
		#include <morphnormal_vertex>
		#include <skinnormal_vertex>
	#endif
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vHighPrecisionZW = gl_Position.zw;
}`,Og=`#if DEPTH_PACKING == 3200
	uniform float opacity;
#endif
#include <common>
#include <packing>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
varying vec2 vHighPrecisionZW;
void main() {
	vec4 diffuseColor = vec4( 1.0 );
	#include <clipping_planes_fragment>
	#if DEPTH_PACKING == 3200
		diffuseColor.a = opacity;
	#endif
	#include <map_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <logdepthbuf_fragment>
	#ifdef USE_REVERSED_DEPTH_BUFFER
		float fragCoordZ = vHighPrecisionZW[ 0 ] / vHighPrecisionZW[ 1 ];
	#else
		float fragCoordZ = 0.5 * vHighPrecisionZW[ 0 ] / vHighPrecisionZW[ 1 ] + 0.5;
	#endif
	#if DEPTH_PACKING == 3200
		gl_FragColor = vec4( vec3( 1.0 - fragCoordZ ), opacity );
	#elif DEPTH_PACKING == 3201
		gl_FragColor = packDepthToRGBA( fragCoordZ );
	#elif DEPTH_PACKING == 3202
		gl_FragColor = vec4( packDepthToRGB( fragCoordZ ), 1.0 );
	#elif DEPTH_PACKING == 3203
		gl_FragColor = vec4( packDepthToRG( fragCoordZ ), 0.0, 1.0 );
	#endif
}`,Bg=`#define DISTANCE
varying vec3 vWorldPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <batching_vertex>
	#include <skinbase_vertex>
	#include <morphinstance_vertex>
	#ifdef USE_DISPLACEMENTMAP
		#include <beginnormal_vertex>
		#include <morphnormal_vertex>
		#include <skinnormal_vertex>
	#endif
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <worldpos_vertex>
	#include <clipping_planes_vertex>
	vWorldPosition = worldPosition.xyz;
}`,zg=`#define DISTANCE
uniform vec3 referencePosition;
uniform float nearDistance;
uniform float farDistance;
varying vec3 vWorldPosition;
#include <common>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( 1.0 );
	#include <clipping_planes_fragment>
	#include <map_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	float dist = length( vWorldPosition - referencePosition );
	dist = ( dist - nearDistance ) / ( farDistance - nearDistance );
	dist = saturate( dist );
	gl_FragColor = vec4( dist, 0.0, 0.0, 1.0 );
}`,kg=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
}`,Gg=`uniform sampler2D tEquirect;
varying vec3 vWorldDirection;
#include <common>
void main() {
	vec3 direction = normalize( vWorldDirection );
	vec2 sampleUV = equirectUv( direction );
	gl_FragColor = texture2D( tEquirect, sampleUV );
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Vg=`uniform float scale;
attribute float lineDistance;
varying float vLineDistance;
#include <common>
#include <uv_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	vLineDistance = scale * lineDistance;
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <fog_vertex>
}`,Hg=`uniform vec3 diffuse;
uniform float opacity;
uniform float dashSize;
uniform float totalSize;
varying float vLineDistance;
#include <common>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <fog_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	if ( mod( vLineDistance, totalSize ) > dashSize ) {
		discard;
	}
	vec3 outgoingLight = vec3( 0.0 );
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	outgoingLight = diffuseColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
}`,Wg=`#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <envmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#if defined ( USE_ENVMAP ) || defined ( USE_SKINNING )
		#include <beginnormal_vertex>
		#include <morphnormal_vertex>
		#include <skinbase_vertex>
		#include <skinnormal_vertex>
		#include <defaultnormal_vertex>
	#endif
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <worldpos_vertex>
	#include <envmap_vertex>
	#include <fog_vertex>
}`,Xg=`uniform vec3 diffuse;
uniform float opacity;
#ifndef FLAT_SHADED
	varying vec3 vNormal;
#endif
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_pars_fragment>
#include <fog_pars_fragment>
#include <specularmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <specularmap_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	#ifdef USE_LIGHTMAP
		vec4 lightMapTexel = texture2D( lightMap, vLightMapUv );
		reflectedLight.indirectDiffuse += lightMapTexel.rgb * lightMapIntensity * RECIPROCAL_PI;
	#else
		reflectedLight.indirectDiffuse += vec3( 1.0 );
	#endif
	#include <aomap_fragment>
	reflectedLight.indirectDiffuse *= diffuseColor.rgb;
	vec3 outgoingLight = reflectedLight.indirectDiffuse;
	#include <envmap_fragment>
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,qg=`#define LAMBERT
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <envmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <envmap_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,Yg=`#define LAMBERT
uniform vec3 diffuse;
uniform vec3 emissive;
uniform float opacity;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_pars_fragment>
#include <envmap_physical_pars_fragment>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_lambert_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <specularmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <specularmap_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_lambert_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 outgoingLight = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse + totalEmissiveRadiance;
	#include <envmap_fragment>
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,Zg=`#define MATCAP
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <color_pars_vertex>
#include <displacementmap_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <fog_vertex>
	vViewPosition = - mvPosition.xyz;
}`,Kg=`#define MATCAP
uniform vec3 diffuse;
uniform float opacity;
uniform sampler2D matcap;
varying vec3 vViewPosition;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <fog_pars_fragment>
#include <normal_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	vec3 viewDir = normalize( vViewPosition );
	vec3 x = normalize( vec3( viewDir.z, 0.0, - viewDir.x ) );
	vec3 y = cross( viewDir, x );
	vec2 uv = vec2( dot( x, normal ), dot( y, normal ) ) * 0.495 + 0.5;
	#ifdef USE_MATCAP
		vec4 matcapColor = texture2D( matcap, uv );
	#else
		vec4 matcapColor = vec4( vec3( mix( 0.2, 0.8, uv.y ) ), 1.0 );
	#endif
	vec3 outgoingLight = diffuseColor.rgb * matcapColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,$g=`#define NORMAL
#if defined( FLAT_SHADED ) || defined( USE_BUMPMAP ) || defined( USE_NORMALMAP_TANGENTSPACE )
	varying vec3 vViewPosition;
#endif
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphinstance_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
#if defined( FLAT_SHADED ) || defined( USE_BUMPMAP ) || defined( USE_NORMALMAP_TANGENTSPACE )
	vViewPosition = - mvPosition.xyz;
#endif
}`,Jg=`#define NORMAL
uniform float opacity;
#if defined( FLAT_SHADED ) || defined( USE_BUMPMAP ) || defined( USE_NORMALMAP_TANGENTSPACE )
	varying vec3 vViewPosition;
#endif
#include <uv_pars_fragment>
#include <normal_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( 0.0, 0.0, 0.0, opacity );
	#include <clipping_planes_fragment>
	#include <logdepthbuf_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	gl_FragColor = vec4( normalize( normal ) * 0.5 + 0.5, diffuseColor.a );
	#ifdef OPAQUE
		gl_FragColor.a = 1.0;
	#endif
}`,Qg=`#define PHONG
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <envmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphinstance_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <envmap_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,jg=`#define PHONG
uniform vec3 diffuse;
uniform vec3 emissive;
uniform vec3 specular;
uniform float shininess;
uniform float opacity;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_pars_fragment>
#include <envmap_physical_pars_fragment>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_phong_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <specularmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <specularmap_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_phong_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 outgoingLight = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse + reflectedLight.directSpecular + reflectedLight.indirectSpecular + totalEmissiveRadiance;
	#include <envmap_fragment>
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,t_=`#define STANDARD
varying vec3 vViewPosition;
#ifdef USE_TRANSMISSION
	varying vec3 vWorldPosition;
#endif
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
#ifdef USE_TRANSMISSION
	vWorldPosition = worldPosition.xyz;
#endif
}`,e_=`#define STANDARD
#ifdef PHYSICAL
	#define IOR
	#define USE_SPECULAR
#endif
uniform vec3 diffuse;
uniform vec3 emissive;
uniform float roughness;
uniform float metalness;
uniform float opacity;
#ifdef IOR
	uniform float ior;
#endif
#ifdef USE_SPECULAR
	uniform float specularIntensity;
	uniform vec3 specularColor;
	#ifdef USE_SPECULAR_COLORMAP
		uniform sampler2D specularColorMap;
	#endif
	#ifdef USE_SPECULAR_INTENSITYMAP
		uniform sampler2D specularIntensityMap;
	#endif
#endif
#ifdef USE_CLEARCOAT
	uniform float clearcoat;
	uniform float clearcoatRoughness;
#endif
#ifdef USE_DIFFUSE_ROUGHNESS
	uniform float diffuseRoughness;
	#ifdef USE_DIFFUSE_ROUGHNESSMAP
		uniform sampler2D diffuseRoughnessMap;
	#endif
#endif
#ifdef USE_DISPERSION
	uniform float dispersion;
#endif
#ifdef USE_RETROREFLECTION
	uniform float retroreflectivity;
#endif
#ifdef USE_IRIDESCENCE
	uniform float iridescence;
	uniform float iridescenceIOR;
	uniform float iridescenceThicknessMinimum;
	uniform float iridescenceThicknessMaximum;
#endif
#ifdef USE_SHEEN
	uniform vec3 sheenColor;
	uniform float sheenRoughness;
	#ifdef USE_SHEEN_COLORMAP
		uniform sampler2D sheenColorMap;
	#endif
	#ifdef USE_SHEEN_ROUGHNESSMAP
		uniform sampler2D sheenRoughnessMap;
	#endif
#endif
#ifdef USE_ANISOTROPY
	uniform vec2 anisotropyVector;
	#ifdef USE_ANISOTROPYMAP
		uniform sampler2D anisotropyMap;
	#endif
#endif
varying vec3 vViewPosition;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <iridescence_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_physical_pars_fragment>
#include <fog_pars_fragment>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_physical_pars_fragment>
#include <transmission_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <clearcoat_pars_fragment>
#include <iridescence_pars_fragment>
#include <roughnessmap_pars_fragment>
#include <metalnessmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <roughnessmap_fragment>
	#include <metalnessmap_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <clearcoat_normal_fragment_begin>
	#include <clearcoat_normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_physical_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 totalDiffuse = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse;
	vec3 totalSpecular = reflectedLight.directSpecular + reflectedLight.indirectSpecular;
	#include <transmission_fragment>
	vec3 outgoingLight = totalDiffuse + totalSpecular + totalEmissiveRadiance;
	#ifdef USE_SHEEN
 
		outgoingLight = outgoingLight + sheenSpecularDirect + sheenSpecularIndirect;
 
 	#endif
	#ifdef USE_CLEARCOAT
		float dotNVcc = saturate( dot( geometryClearcoatNormal, geometryViewDir ) );
		vec3 Fcc = F_Schlick( material.clearcoatF0, material.clearcoatF90, dotNVcc );
		outgoingLight = outgoingLight * ( 1.0 - material.clearcoat * Fcc ) + ( clearcoatSpecularDirect + clearcoatSpecularIndirect ) * material.clearcoat;
	#endif
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,n_=`#define TOON
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,i_=`#define TOON
uniform vec3 diffuse;
uniform vec3 emissive;
uniform float opacity;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <gradientmap_pars_fragment>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_toon_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_toon_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 outgoingLight = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse + totalEmissiveRadiance;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,s_=`uniform float size;
uniform float scale;
#include <common>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
#ifdef USE_POINTS_UV
	varying vec2 vUv;
	uniform mat3 uvTransform;
#endif
void main() {
	#ifdef USE_POINTS_UV
		vUv = ( uvTransform * vec3( uv, 1 ) ).xy;
	#endif
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <project_vertex>
	gl_PointSize = size;
	#ifdef USE_SIZEATTENUATION
		bool isPerspective = isPerspectiveMatrix( projectionMatrix );
		if ( isPerspective ) gl_PointSize *= ( scale / - mvPosition.z );
	#endif
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <worldpos_vertex>
	#include <fog_vertex>
}`,r_=`uniform vec3 diffuse;
uniform float opacity;
#include <common>
#include <color_pars_fragment>
#include <map_particle_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <fog_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	vec3 outgoingLight = vec3( 0.0 );
	#include <logdepthbuf_fragment>
	#include <map_particle_fragment>
	#include <color_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	outgoingLight = diffuseColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
}`,a_=`#include <common>
#include <batching_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <shadowmap_pars_vertex>
void main() {
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphinstance_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <worldpos_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,o_=`uniform vec3 color;
uniform float opacity;
#include <common>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <logdepthbuf_pars_fragment>
#include <shadowmap_pars_fragment>
#include <shadowmask_pars_fragment>
void main() {
	#include <logdepthbuf_fragment>
	gl_FragColor = vec4( color, opacity * ( 1.0 - getShadowMask() ) );
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
}`,l_=`uniform float rotation;
uniform vec2 center;
#include <common>
#include <uv_pars_vertex>
#include <fog_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	vec4 mvPosition = modelViewMatrix[ 3 ];
	vec2 scale = vec2( length( modelMatrix[ 0 ].xyz ), length( modelMatrix[ 1 ].xyz ) );
	#ifndef USE_SIZEATTENUATION
		bool isPerspective = isPerspectiveMatrix( projectionMatrix );
		if ( isPerspective ) scale *= - mvPosition.z;
	#endif
	vec2 alignedPosition = ( position.xy - ( center - vec2( 0.5 ) ) ) * scale;
	vec2 rotatedPosition;
	rotatedPosition.x = cos( rotation ) * alignedPosition.x - sin( rotation ) * alignedPosition.y;
	rotatedPosition.y = sin( rotation ) * alignedPosition.x + cos( rotation ) * alignedPosition.y;
	mvPosition.xy += rotatedPosition;
	gl_Position = projectionMatrix * mvPosition;
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <fog_vertex>
}`,c_=`uniform vec3 diffuse;
uniform float opacity;
#include <common>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <fog_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	vec3 outgoingLight = vec3( 0.0 );
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	outgoingLight = diffuseColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
}`,he={alphahash_fragment:Pm,alphahash_pars_fragment:Lm,alphamap_fragment:Dm,alphamap_pars_fragment:Nm,alphatest_fragment:Um,alphatest_pars_fragment:Fm,aomap_fragment:Om,aomap_pars_fragment:Bm,batching_pars_vertex:zm,batching_vertex:km,begin_vertex:Gm,beginnormal_vertex:Vm,bsdfs:Hm,iridescence_fragment:Wm,bumpmap_pars_fragment:Xm,clipping_planes_fragment:qm,clipping_planes_pars_fragment:Ym,clipping_planes_pars_vertex:Zm,clipping_planes_vertex:Km,color_fragment:$m,color_pars_fragment:Jm,color_pars_vertex:Qm,color_vertex:jm,common:t0,defaultnormal_vertex:e0,displacementmap_pars_vertex:n0,displacementmap_vertex:i0,emissivemap_fragment:s0,emissivemap_pars_fragment:r0,colorspace_fragment:a0,colorspace_pars_fragment:o0,envmap_fragment:l0,envmap_common_pars_fragment:c0,envmap_pars_fragment:h0,envmap_pars_vertex:u0,envmap_physical_pars_fragment:S0,envmap_vertex:d0,fog_vertex:f0,fog_pars_vertex:p0,fog_fragment:m0,fog_pars_fragment:g0,gradientmap_pars_fragment:_0,lightmap_pars_fragment:x0,lights_lambert_fragment:v0,lights_lambert_pars_fragment:y0,lights_pars_begin:M0,lights_toon_fragment:b0,lights_toon_pars_fragment:T0,lights_phong_fragment:w0,lights_phong_pars_fragment:A0,lights_physical_fragment:E0,lights_physical_pars_fragment:C0,lights_fragment_begin:R0,lights_fragment_maps:I0,lights_fragment_end:P0,lightprobes_pars_fragment:L0,logdepthbuf_fragment:D0,logdepthbuf_pars_fragment:N0,logdepthbuf_pars_vertex:U0,logdepthbuf_vertex:F0,map_fragment:O0,map_pars_fragment:B0,map_particle_fragment:z0,map_particle_pars_fragment:k0,metalnessmap_fragment:G0,metalnessmap_pars_fragment:V0,morphinstance_vertex:H0,morphcolor_vertex:W0,morphnormal_vertex:X0,morphtarget_pars_vertex:q0,morphtarget_vertex:Y0,normal_fragment_begin:Z0,normal_fragment_maps:K0,normal_pars_fragment:$0,normal_pars_vertex:J0,normal_vertex:Q0,normalmap_pars_fragment:j0,clearcoat_normal_fragment_begin:tg,clearcoat_normal_fragment_maps:eg,clearcoat_pars_fragment:ng,iridescence_pars_fragment:ig,opaque_fragment:sg,packing:rg,premultiplied_alpha_fragment:ag,project_vertex:og,dithering_fragment:lg,dithering_pars_fragment:cg,roughnessmap_fragment:hg,roughnessmap_pars_fragment:ug,shadowmap_pars_fragment:dg,shadowmap_pars_vertex:fg,shadowmap_vertex:pg,shadowmask_pars_fragment:mg,skinbase_vertex:gg,skinning_pars_vertex:_g,skinning_vertex:xg,skinnormal_vertex:vg,specularmap_fragment:yg,specularmap_pars_fragment:Mg,tonemapping_fragment:Sg,tonemapping_pars_fragment:bg,transmission_fragment:Tg,transmission_pars_fragment:wg,uv_pars_fragment:Ag,uv_pars_vertex:Eg,uv_vertex:Cg,worldpos_vertex:Rg,background_vert:Ig,background_frag:Pg,backgroundCube_vert:Lg,backgroundCube_frag:Dg,cube_vert:Ng,cube_frag:Ug,depth_vert:Fg,depth_frag:Og,distance_vert:Bg,distance_frag:zg,equirect_vert:kg,equirect_frag:Gg,linedashed_vert:Vg,linedashed_frag:Hg,meshbasic_vert:Wg,meshbasic_frag:Xg,meshlambert_vert:qg,meshlambert_frag:Yg,meshmatcap_vert:Zg,meshmatcap_frag:Kg,meshnormal_vert:$g,meshnormal_frag:Jg,meshphong_vert:Qg,meshphong_frag:jg,meshphysical_vert:t_,meshphysical_frag:e_,meshtoon_vert:n_,meshtoon_frag:i_,points_vert:s_,points_frag:r_,shadow_vert:a_,shadow_frag:o_,sprite_vert:l_,sprite_frag:c_},ua=class extends hn{constructor(t=1,e={}){super(t,t,e),this.isWebGLCubeRenderTarget=!0;let i={width:t,height:t,depth:1},s=[i,i,i,i,i,i];this.texture=new Fr(s),this._setTextureOptions(e),this.texture.isRenderTargetTexture=!0}fromEquirectangularTexture(t,e){this.texture.type=e.type,this.texture.colorSpace=e.colorSpace,this.texture.generateMipmaps=e.generateMipmaps,this.texture.minFilter=e.minFilter,this.texture.magFilter=e.magFilter;let i={uniforms:{tEquirect:{value:null}},vertexShader:`

				varying vec3 vWorldDirection;

				vec3 transformDirection( in vec3 dir, in mat4 matrix ) {

					return normalize( ( matrix * vec4( dir, 0.0 ) ).xyz );

				}

				void main() {

					vWorldDirection = transformDirection( position, modelMatrix );

					#include <begin_vertex>
					#include <project_vertex>

				}
			`,fragmentShader:`

				uniform sampler2D tEquirect;

				varying vec3 vWorldDirection;

				#include <common>

				void main() {

					vec3 direction = normalize( vWorldDirection );

					vec2 sampleUV = equirectUv( direction );

					gl_FragColor = texture2D( tEquirect, sampleUV );

				}
			`},s=new In(5,5,5),r=new mn({name:"CubemapFromEquirect",uniforms:fs(i.uniforms),vertexShader:i.vertexShader,fragmentShader:i.fragmentShader,side:rn,blending:cs});r.uniforms.tEquirect.value=e;let a=new xe(s,r),o=e.minFilter;return e.minFilter===us&&(e.minFilter=vn),new er(1,10,this).update(t,a),e.minFilter=o,a.geometry.dispose(),a.material.dispose(),this}clear(t,e=!0,i=!0,s=!0){let r=t.getRenderTarget();for(let a=0;a<6;a++)t.setRenderTarget(this,a),t.clear(e,i,s);t.setRenderTarget(r)}},Nl=class{constructor(t,e){this._renderer=t,this._name=e,this._cubeCamera=new er(1,10,null),this._boxMesh=new xe(new In(5,5,5),null),this._cubemapMaterial=null,this._equirectMaterial=null}fromTexture(t,e){let i;return t.mapping===Pi||t.mapping===Zi?(this._cubemapMaterial===null&&(this._cubemapMaterial=Gd(this._name)),i=this._cubemapMaterial,i.uniforms.flipEnvMap.value=t.isRenderTargetTexture===!1?-1:1):(this._equirectMaterial===null&&(this._equirectMaterial=kd(this._name)),i=this._equirectMaterial),i.uniforms.envMap.value=t,this.render(e,0,i),e}render(t,e,i){let s=this._boxMesh,r=this._cubeCamera;s.material=i,r.renderTarget=t,r.activeMipmapLevel=e;let a=t.width>>e;t.viewport.set(0,0,a,a),r.update(this._renderer,s),t.viewport.set(0,0,t.width,t.height)}compileCubemapShader(){this._cubemapMaterial===null&&(this._cubemapMaterial=Gd(this._name),this._compileMaterial(this._cubemapMaterial))}compileEquirectangularShader(){this._equirectMaterial===null&&(this._equirectMaterial=kd(this._name),this._compileMaterial(this._equirectMaterial))}dispose(){this._cubemapMaterial!==null&&this._cubemapMaterial.dispose(),this._equirectMaterial!==null&&this._equirectMaterial.dispose(),this._boxMesh.geometry.dispose()}_compileMaterial(t){this._boxMesh.material=t,this._renderer.compile(this._boxMesh,this._cubeCamera.children[0])}};function Ul(n,t,e){return new ua(n,{minFilter:us,generateMipmaps:t,type:Dn,colorSpace:Rr,depthBuffer:e})}function lr(n,t,e){return new mn({name:n,uniforms:t,vertexShader:he.cube_vert,fragmentShader:e,side:rn,blending:cs,depthTest:!1,depthWrite:!1})}function kd(n){return lr(n+"EquirectangularToCubemap",{envMap:{value:null}},`

		varying vec3 vWorldDirection;

		uniform sampler2D envMap;

		#include <common>

		void main() {

			// Average four subpixel samples to preserve small, bright features.
			vec3 direction = normalize( vWorldDirection );
			vec3 dx = dFdx( direction ) * 0.25;
			vec3 dy = dFdy( direction ) * 0.25;

			vec3 color = textureLod( envMap, equirectUv( normalize( direction - dx - dy ) ), 0.0 ).rgb;
			color += textureLod( envMap, equirectUv( normalize( direction + dx - dy ) ), 0.0 ).rgb;
			color += textureLod( envMap, equirectUv( normalize( direction - dx + dy ) ), 0.0 ).rgb;
			color += textureLod( envMap, equirectUv( normalize( direction + dx + dy ) ), 0.0 ).rgb;
			gl_FragColor = vec4( color * 0.25, 1.0 );

		}
	`)}function Gd(n){return lr(n+"CubemapToCubemap",{envMap:{value:null},flipEnvMap:{value:-1}},`

		varying vec3 vWorldDirection;

		uniform samplerCube envMap;
		uniform float flipEnvMap;

		void main() {

			gl_FragColor = vec4( textureLod( envMap, vec3( flipEnvMap * vWorldDirection.x, vWorldDirection.yz ), 0.0 ).rgb, 1.0 );

		}
	`)}var h_=256,Vd=256,u_=512,Ah=class{constructor(t){this._cubeMapGenerator=new Nl(t,"BackgroundBlur"),this._sourceTarget=null,this._blurMaterial=null}fromTexture(t,e,i=null){let s=e*9-1,r=(s<0?Math.max(s+1,0):Math.pow(2,s))/64,a=Math.min(Math.max(Pl(6/r),16),h_),o=Math.min(2*a,Vd),l=2/o,c=2/a,h=Math.max(Math.sqrt(Math.max(r*r-c*c/3-l*l/6,0)),.25*c);i!==null&&i.width!==a&&(i.dispose(),i=null),i===null&&(i=Ul(a,!1,!1),i.texture.minFilter=vn);let d=this._getSourceTarget(t);this._blurMaterial===null&&(this._blurMaterial=d_());let u=this._blurMaterial.uniforms;return u.envMap.value=d.texture,u.falloff.value=-.5/(h*h),u.level.value=Math.log2(d.width/o),u.sourceSize.value=o,u.radius.value=a>16?Math.ceil(4*h/l):0,this._cubeMapGenerator.render(i,0,this._blurMaterial),i}dispose(){this._sourceTarget!==null&&this._sourceTarget.dispose(),this._blurMaterial!==null&&this._blurMaterial.dispose(),this._cubeMapGenerator.dispose()}_getSourceTarget(t){let e=t.image,s=t.mapping===Pi||t.mapping===Zi?e[0].width||e[0].image.width:e.width/8,r=Math.min(Math.max(Pl(s),Vd),u_);return this._sourceTarget!==null&&this._sourceTarget.width!==r&&(this._sourceTarget.dispose(),this._sourceTarget=null),this._sourceTarget===null&&(this._sourceTarget=Ul(r,!0,!1)),this._cubeMapGenerator.fromTexture(t,this._sourceTarget),this._sourceTarget}};function d_(){return lr("BackgroundBlur",{envMap:{value:null},falloff:{value:0},level:{value:0},sourceSize:{value:0},radius:{value:0}},`

		#include <common>

		uniform samplerCube envMap;
		uniform float falloff;
		uniform float level;
		uniform int sourceSize;
		uniform int radius;

		varying vec3 vWorldDirection;

		// The texels of a cube map get smaller towards the edges of a face.
		// Taps read a coarser level there, so that they do not skip texels.
		vec3 sampleSource( vec3 tap ) {

			vec3 a = abs( tap );

			float m = max( a.x, max( a.y, a.z ) );

			return textureLod( envMap, tap, m < 1.0 ? level - 2.0 * log2( m ) : level ).rgb;

		}

		void main() {

			vec3 direction = normalize( vWorldDirection );
			float spacing = 2.0 / float( sourceSize );
			vec3 color = vec3( 0.0 );
			float weightSum = 0.0;

			if ( radius > 0 ) {

				vec3 up = abs( direction.z ) < 0.999 ? vec3( 0.0, 0.0, 1.0 ) : vec3( 1.0, 0.0, 0.0 );
				vec3 tangent = normalize( cross( up, direction ) );
				vec3 bitangent = cross( direction, tangent );

				// Weight tangent-plane taps by angular Gaussian and solid angle.
				// Uniform bounds prevent loop unrolling.
				int radius2 = radius * radius;

				for ( int i = - radius; i <= radius; i ++ ) {

					int jMax = int( sqrt( float( radius2 - i * i ) + 0.5 ) );
					float ox = float( i ) * spacing;
					vec3 row = direction + ox * tangent;

					for ( int j = 0; j <= jMax; j ++ ) {

						float oy = float( j ) * spacing;
						float r2 = ox * ox + oy * oy;
						float theta = atan( sqrt( r2 ) );
						float invR = inversesqrt( 1.0 + r2 );
						float weight = exp( falloff * theta * theta ) * invR * invR * invR;
						vec3 dy = oy * bitangent;

						color += weight * sampleSource( row + dy );
						weightSum += weight;

						// Mirrored taps share Gaussian and solid angle weights.
						if ( j > 0 ) {

							color += weight * sampleSource( row - dy );
							weightSum += weight;

						}

					}

				}

			} else {

				// Wide blurs pair every texel of the source with its antipode.
				for ( int axis = 0; axis < 3; axis ++ ) {

					for ( int y = 0; y < sourceSize; y ++ ) {

						for ( int x = 0; x < sourceSize; x ++ ) {

							vec2 st = ( vec2( float( x ), float( y ) ) + 0.5 ) * spacing - 1.0;

							vec3 d = axis == 0 ? vec3( 1.0, st ) : axis == 1 ? vec3( st.x, 1.0, st.y ) : vec3( st, 1.0 );
							float r2 = dot( d, d );
							float solidAngle = inversesqrt( r2 * r2 * r2 );
							float theta = acos( clamp( dot( direction, d * inversesqrt( r2 ) ), - 1.0, 1.0 ) );
							float weight = exp( falloff * theta * theta ) * solidAngle;

							color += weight * textureLod( envMap, d, level ).rgb;
							weightSum += weight;

							theta = PI - theta;
							weight = exp( falloff * theta * theta ) * solidAngle;

							color += weight * textureLod( envMap, - d, level ).rgb;
							weightSum += weight;

						}

					}

				}

			}

			gl_FragColor = vec4( color / weightSum, 1.0 );

		}
	`)}var Dt={common:{diffuse:{value:new ae(16777215)},opacity:{value:1},map:{value:null},mapTransform:{value:new re},alphaMap:{value:null},alphaMapTransform:{value:new re},alphaTest:{value:0}},specularmap:{specularMap:{value:null},specularMapTransform:{value:new re}},envmap:{envMap:{value:null},envMapRotation:{value:new re},reflectivity:{value:1},ior:{value:1.5},refractionRatio:{value:.98},dfgLUT:{value:null}},aomap:{aoMap:{value:null},aoMapIntensity:{value:1},aoMapTransform:{value:new re}},lightmap:{lightMap:{value:null},lightMapIntensity:{value:1},lightMapTransform:{value:new re}},bumpmap:{bumpMap:{value:null},bumpMapTransform:{value:new re},bumpScale:{value:1}},normalmap:{normalMap:{value:null},normalMapTransform:{value:new re},normalScale:{value:new ft(1,1)}},displacementmap:{displacementMap:{value:null},displacementMapTransform:{value:new re},displacementScale:{value:1},displacementBias:{value:0}},emissivemap:{emissiveMap:{value:null},emissiveMapTransform:{value:new re}},metalnessmap:{metalnessMap:{value:null},metalnessMapTransform:{value:new re}},roughnessmap:{roughnessMap:{value:null},roughnessMapTransform:{value:new re}},gradientmap:{gradientMap:{value:null}},fog:{fogDensity:{value:25e-5},fogNear:{value:1},fogFar:{value:2e3},fogColor:{value:new ae(16777215)}},lights:{ambientLightColor:{value:[]},sunLights:{value:[],properties:{direction:{},color:{}}},sunLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},sunShadowMatrix:{value:[]},sunShadowCascade:{value:[]},directionalLights:{value:[],properties:{direction:{},color:{}}},directionalLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},directionalShadowMatrix:{value:[]},spotLights:{value:[],properties:{color:{},position:{},direction:{},distance:{},coneCos:{},penumbraCos:{},decay:{}}},spotLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},spotLightMap:{value:[]},spotLightMatrix:{value:[]},pointLights:{value:[],properties:{color:{},position:{},decay:{},distance:{}}},pointLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{},shadowCameraNear:{},shadowCameraFar:{}}},pointShadowMatrix:{value:[]},hemisphereLights:{value:[],properties:{direction:{},skyColor:{},groundColor:{}}},rectAreaLights:{value:[],properties:{color:{},position:{},width:{},height:{}}},ltc_1:{value:null},ltc_2:{value:null},probesSH:{value:[]},probesMin:{value:[]},probesMax:{value:[]},probesResolution:{value:[]},probesIntensity:{value:[]}},points:{diffuse:{value:new ae(16777215)},opacity:{value:1},size:{value:1},scale:{value:1},map:{value:null},alphaMap:{value:null},alphaMapTransform:{value:new re},alphaTest:{value:0},uvTransform:{value:new re}},sprite:{diffuse:{value:new ae(16777215)},opacity:{value:1},center:{value:new ft(.5,.5)},rotation:{value:0},map:{value:null},mapTransform:{value:new re},alphaMap:{value:null},alphaMapTransform:{value:new re},alphaTest:{value:0}}},di={basic:{uniforms:gn([Dt.common,Dt.specularmap,Dt.envmap,Dt.aomap,Dt.lightmap,Dt.fog]),vertexShader:he.meshbasic_vert,fragmentShader:he.meshbasic_frag},lambert:{uniforms:gn([Dt.common,Dt.specularmap,Dt.envmap,Dt.aomap,Dt.lightmap,Dt.emissivemap,Dt.bumpmap,Dt.normalmap,Dt.displacementmap,Dt.fog,Dt.lights,{emissive:{value:new ae(0)},envMapIntensity:{value:1}}]),vertexShader:he.meshlambert_vert,fragmentShader:he.meshlambert_frag},phong:{uniforms:gn([Dt.common,Dt.specularmap,Dt.envmap,Dt.aomap,Dt.lightmap,Dt.emissivemap,Dt.bumpmap,Dt.normalmap,Dt.displacementmap,Dt.fog,Dt.lights,{emissive:{value:new ae(0)},specular:{value:new ae(1118481)},shininess:{value:30},envMapIntensity:{value:1}}]),vertexShader:he.meshphong_vert,fragmentShader:he.meshphong_frag},standard:{uniforms:gn([Dt.common,Dt.envmap,Dt.aomap,Dt.lightmap,Dt.emissivemap,Dt.bumpmap,Dt.normalmap,Dt.displacementmap,Dt.roughnessmap,Dt.metalnessmap,Dt.fog,Dt.lights,{emissive:{value:new ae(0)},roughness:{value:1},metalness:{value:0},envMapIntensity:{value:1}}]),vertexShader:he.meshphysical_vert,fragmentShader:he.meshphysical_frag},toon:{uniforms:gn([Dt.common,Dt.aomap,Dt.lightmap,Dt.emissivemap,Dt.bumpmap,Dt.normalmap,Dt.displacementmap,Dt.gradientmap,Dt.fog,Dt.lights,{emissive:{value:new ae(0)}}]),vertexShader:he.meshtoon_vert,fragmentShader:he.meshtoon_frag},matcap:{uniforms:gn([Dt.common,Dt.bumpmap,Dt.normalmap,Dt.displacementmap,Dt.fog,{matcap:{value:null}}]),vertexShader:he.meshmatcap_vert,fragmentShader:he.meshmatcap_frag},points:{uniforms:gn([Dt.points,Dt.fog]),vertexShader:he.points_vert,fragmentShader:he.points_frag},dashed:{uniforms:gn([Dt.common,Dt.fog,{scale:{value:1},dashSize:{value:1},totalSize:{value:2}}]),vertexShader:he.linedashed_vert,fragmentShader:he.linedashed_frag},depth:{uniforms:gn([Dt.common,Dt.displacementmap]),vertexShader:he.depth_vert,fragmentShader:he.depth_frag},normal:{uniforms:gn([Dt.common,Dt.bumpmap,Dt.normalmap,Dt.displacementmap,{opacity:{value:1}}]),vertexShader:he.meshnormal_vert,fragmentShader:he.meshnormal_frag},sprite:{uniforms:gn([Dt.sprite,Dt.fog]),vertexShader:he.sprite_vert,fragmentShader:he.sprite_frag},background:{uniforms:{uvTransform:{value:new re},t2D:{value:null},backgroundIntensity:{value:1}},vertexShader:he.background_vert,fragmentShader:he.background_frag},backgroundCube:{uniforms:{envMap:{value:null},backgroundBlurriness:{value:0},backgroundIntensity:{value:1},backgroundRotation:{value:new re}},vertexShader:he.backgroundCube_vert,fragmentShader:he.backgroundCube_frag},cube:{uniforms:{tCube:{value:null},tFlip:{value:-1},opacity:{value:1}},vertexShader:he.cube_vert,fragmentShader:he.cube_frag},equirect:{uniforms:{tEquirect:{value:null}},vertexShader:he.equirect_vert,fragmentShader:he.equirect_frag},distance:{uniforms:gn([Dt.common,Dt.displacementmap,{referencePosition:{value:new U},nearDistance:{value:1},farDistance:{value:1e3}}]),vertexShader:he.distance_vert,fragmentShader:he.distance_frag},shadow:{uniforms:gn([Dt.lights,Dt.fog,{color:{value:new ae(0)},opacity:{value:1}}]),vertexShader:he.shadow_vert,fragmentShader:he.shadow_frag}};di.physical={uniforms:gn([di.standard.uniforms,{clearcoat:{value:0},clearcoatMap:{value:null},clearcoatMapTransform:{value:new re},clearcoatNormalMap:{value:null},clearcoatNormalMapTransform:{value:new re},clearcoatNormalScale:{value:new ft(1,1)},clearcoatRoughness:{value:0},clearcoatRoughnessMap:{value:null},clearcoatRoughnessMapTransform:{value:new re},diffuseRoughness:{value:0},diffuseRoughnessMap:{value:null},diffuseRoughnessMapTransform:{value:new re},dispersion:{value:0},retroreflectivity:{value:0},iridescence:{value:0},iridescenceMap:{value:null},iridescenceMapTransform:{value:new re},iridescenceIOR:{value:1.3},iridescenceThicknessMinimum:{value:100},iridescenceThicknessMaximum:{value:400},iridescenceThicknessMap:{value:null},iridescenceThicknessMapTransform:{value:new re},sheen:{value:0},sheenColor:{value:new ae(0)},sheenColorMap:{value:null},sheenColorMapTransform:{value:new re},sheenRoughness:{value:1},sheenRoughnessMap:{value:null},sheenRoughnessMapTransform:{value:new re},transmission:{value:0},transmissionMap:{value:null},transmissionMapTransform:{value:new re},transmissionSamplerSize:{value:new ft},transmissionSamplerMap:{value:null},thickness:{value:0},thicknessMap:{value:null},thicknessMapTransform:{value:new re},attenuationDistance:{value:0},attenuationColor:{value:new ae(0)},specularColor:{value:new ae(1,1,1)},specularColorMap:{value:null},specularColorMapTransform:{value:new re},specularIntensity:{value:1},specularIntensityMap:{value:null},specularIntensityMapTransform:{value:new re},anisotropyVector:{value:new ft},anisotropyMap:{value:null},anisotropyMapTransform:{value:new re}}]),vertexShader:he.meshphysical_vert,fragmentShader:he.meshphysical_frag};var Ll={r:0,b:0,g:0},f_=new ge,cf=new re;cf.set(-1,0,0,0,1,0,0,0,1);function p_(n,t,e,i,s,r){let a=new ae(0),o=s===!0?0:1,l,c,h=null,d=0,u=null,p=new WeakMap,g=null;function v(A){let S=A.isScene===!0?A.background:null;if(S&&S.isTexture){let x=S.mapping;(x===Pi||x===Zi||x===ea||x===na)&&A.backgroundBlurriness>0&&S.isPMREMTexture===!1?S=m(A):S=t.get(S)}return S}function m(A){let S=A.background,x=p.get(A);x===void 0&&(x={texture:null,version:0,blurriness:0,renderTarget:null,onTextureDispose:function(){x.texture.removeEventListener("dispose",x.onTextureDispose),x.texture=null,x.renderTarget.dispose(),x.renderTarget=null}},p.set(A,x));let w=A.backgroundBlurriness;if(x.texture!==S||x.version!==S.pmremVersion||x.blurriness!==w){let N=S.image;if(!(N&&(S.isCubeTexture===!0?N.length===6&&N.includes(void 0)===!1:N.height>0)))return null;g===null&&(g=new Ah(n)),x.renderTarget=g.fromTexture(S,w,x.renderTarget),x.texture!==S&&(x.texture!==null&&x.texture.removeEventListener("dispose",x.onTextureDispose),S.addEventListener("dispose",x.onTextureDispose),x.texture=S),x.version=S.pmremVersion,x.blurriness=w}return x.renderTarget.texture}function _(A){let S=!1,x=v(A);x===null?C(a,o):x&&x.isColor&&(C(x,1),S=!0);let w=n.xr.getEnvironmentBlendMode();w==="additive"?e.buffers.color.setClear(0,0,0,1,r):w==="alpha-blend"&&e.buffers.color.setClear(0,0,0,0,r),(n.autoClear||S)&&(e.buffers.depth.setTest(!0),e.buffers.depth.setMask(!0),e.buffers.color.setMask(!0),n.clear(n.autoClearColor,n.autoClearDepth,n.autoClearStencil))}function b(A,S){let x=v(S);x&&x.isCubeTexture?(c===void 0&&(c=new xe(new In(1,1,1),new mn({name:"BackgroundCubeMaterial",uniforms:fs(di.backgroundCube.uniforms),vertexShader:di.backgroundCube.vertexShader,fragmentShader:di.backgroundCube.fragmentShader,side:rn,depthTest:!1,depthWrite:!1,fog:!1,allowOverride:!1})),c.geometry.deleteAttribute("normal"),c.geometry.deleteAttribute("uv"),c.onBeforeRender=function(w,N,P){this.matrixWorld.copyPosition(P.matrixWorld)},Object.defineProperty(c.material,"envMap",{get:function(){return this.uniforms.envMap.value}}),i.update(c)),c.material.uniforms.envMap.value=x,c.material.uniforms.backgroundBlurriness.value=S.backgroundBlurriness,c.material.uniforms.backgroundIntensity.value=S.backgroundIntensity,c.material.uniforms.backgroundRotation.value.setFromMatrix4(f_.makeRotationFromEuler(S.backgroundRotation)).transpose(),x.isRenderTargetTexture===!1&&c.material.uniforms.backgroundRotation.value.premultiply(cf),c.material.toneMapped=ye.getTransfer(x.colorSpace)!==Le,(h!==x||d!==x.version||u!==n.toneMapping)&&(c.material.needsUpdate=!0,h=x,d=x.version,u=n.toneMapping),c.layers.enableAll(),A.unshift(c,c.geometry,c.material,0,0,null)):x&&x.isTexture&&(l===void 0&&(l=new xe(new as(2,2),new mn({name:"BackgroundMaterial",uniforms:fs(di.background.uniforms),vertexShader:di.background.vertexShader,fragmentShader:di.background.fragmentShader,side:Yi,depthTest:!1,depthWrite:!1,fog:!1,allowOverride:!1})),l.geometry.deleteAttribute("normal"),Object.defineProperty(l.material,"map",{get:function(){return this.uniforms.t2D.value}}),i.update(l)),l.material.uniforms.t2D.value=x,l.material.uniforms.backgroundIntensity.value=S.backgroundIntensity,l.material.toneMapped=ye.getTransfer(x.colorSpace)!==Le,x.matrixAutoUpdate===!0&&x.updateMatrix(),l.material.uniforms.uvTransform.value.copy(x.matrix),(h!==x||d!==x.version||u!==n.toneMapping)&&(l.material.needsUpdate=!0,h=x,d=x.version,u=n.toneMapping),l.layers.enableAll(),A.unshift(l,l.geometry,l.material,0,0,null))}function C(A,S){A.getRGB(Ll,yh(n)),e.buffers.color.setClear(Ll.r,Ll.g,Ll.b,S,r)}function T(){c!==void 0&&(c.geometry.dispose(),c.material.dispose(),c=void 0),l!==void 0&&(l.geometry.dispose(),l.material.dispose(),l=void 0),p=new WeakMap,g!==null&&(g.dispose(),g=null)}return{getClearColor:function(){return a},setClearColor:function(A,S=1){a.set(A),o=S,C(a,o)},getClearAlpha:function(){return o},setClearAlpha:function(A){o=A,C(a,o)},render:_,addToRenderList:b,dispose:T}}function m_(n,t){let e=n.getParameter(n.MAX_VERTEX_ATTRIBS),i={},s=u(null),r=s,a=!1;function o(B,V,F,W,q){let nt=!1,X=d(B,W,F,V);r!==X&&(r=X,c(r.object)),nt=p(B,W,F,q),nt&&g(B,W,F,q),q!==null&&t.update(q,n.ELEMENT_ARRAY_BUFFER),(nt||a)&&(a=!1,T(B,V,F,W),q!==null&&n.bindBuffer(n.ELEMENT_ARRAY_BUFFER,t.get(q).buffer))}function l(){return n.createVertexArray()}function c(B){return n.bindVertexArray(B)}function h(B){return n.deleteVertexArray(B)}function d(B,V,F,W){let q=W.wireframe===!0,nt=i[V.id];nt===void 0&&(nt={},i[V.id]=nt);let X=B.isInstancedMesh===!0?B.id:0,lt=nt[X];lt===void 0&&(lt={},nt[X]=lt);let Q=lt[F.id];Q===void 0&&(Q={},lt[F.id]=Q);let rt=Q[q];return rt===void 0&&(rt=u(l()),Q[q]=rt),rt}function u(B){let V=[],F=[],W=[];for(let q=0;q<e;q++)V[q]=0,F[q]=0,W[q]=0;return{geometry:null,program:null,wireframe:!1,newAttributes:V,enabledAttributes:F,attributeDivisors:W,object:B,attributes:{},index:null}}function p(B,V,F,W){let q=r.attributes,nt=V.attributes,X=0,lt=F.getAttributes();for(let Q in lt)if(lt[Q].location>=0){let bt=q[Q],Pt=nt[Q];if(Pt===void 0&&(Q==="instanceMatrix"&&B.instanceMatrix&&(Pt=B.instanceMatrix),Q==="instanceColor"&&B.instanceColor&&(Pt=B.instanceColor)),bt===void 0||bt.attribute!==Pt||Pt&&bt.data!==Pt.data)return!0;X++}return r.attributesNum!==X||r.index!==W}function g(B,V,F,W){let q={},nt=V.attributes,X=0,lt=F.getAttributes();for(let Q in lt)if(lt[Q].location>=0){let bt=nt[Q];bt===void 0&&(Q==="instanceMatrix"&&B.instanceMatrix&&(bt=B.instanceMatrix),Q==="instanceColor"&&B.instanceColor&&(bt=B.instanceColor));let Pt={};Pt.attribute=bt,bt&&bt.data&&(Pt.data=bt.data),q[Q]=Pt,X++}r.attributes=q,r.attributesNum=X,r.index=W}function v(){let B=r.newAttributes;for(let V=0,F=B.length;V<F;V++)B[V]=0}function m(B){_(B,0)}function _(B,V){let F=r.newAttributes,W=r.enabledAttributes,q=r.attributeDivisors;F[B]=1,W[B]===0&&(n.enableVertexAttribArray(B),W[B]=1),q[B]!==V&&(n.vertexAttribDivisor(B,V),q[B]=V)}function b(){let B=r.newAttributes,V=r.enabledAttributes;for(let F=0,W=V.length;F<W;F++)V[F]!==B[F]&&(n.disableVertexAttribArray(F),V[F]=0)}function C(B,V,F,W,q,nt,X){X===!0?n.vertexAttribIPointer(B,V,F,q,nt):n.vertexAttribPointer(B,V,F,W,q,nt)}function T(B,V,F,W){v();let q=W.attributes,nt=F.getAttributes(),X=V.defaultAttributeValues;for(let lt in nt){let Q=nt[lt];if(Q.location>=0){let rt=q[lt];if(rt===void 0&&(lt==="instanceMatrix"&&B.instanceMatrix&&(rt=B.instanceMatrix),lt==="instanceColor"&&B.instanceColor&&(rt=B.instanceColor)),rt!==void 0){let bt=rt.normalized,Pt=rt.itemSize,Ht=t.get(rt);if(Ht===void 0)continue;let it=Ht.buffer,Et=Ht.type,Ft=Ht.bytesPerElement,Wt=Et===n.INT||Et===n.UNSIGNED_INT||rt.gpuType===Yo;if(rt.isInterleavedBufferAttribute){let Mt=rt.data,Gt=Mt.isInterleavedBuffer===!0?Mt.stride:Mt.itemSize,Ae=rt.offset;if(Mt.isInstancedInterleavedBuffer||Mt.isInstancedBufferAttribute){for(let qt=0;qt<Q.locationSize;qt++)_(Q.location+qt,Mt.meshPerAttribute);B.isInstancedMesh!==!0&&W._maxInstanceCount===void 0&&(W._maxInstanceCount=Mt.meshPerAttribute*Mt.count)}else for(let qt=0;qt<Q.locationSize;qt++)m(Q.location+qt);n.bindBuffer(n.ARRAY_BUFFER,it);for(let qt=0;qt<Q.locationSize;qt++)C(Q.location+qt,Pt/Q.locationSize,Et,bt,Gt*Ft,(Ae+Pt/Q.locationSize*qt)*Ft,Wt)}else{if(rt.isInstancedBufferAttribute){for(let Mt=0;Mt<Q.locationSize;Mt++)_(Q.location+Mt,rt.meshPerAttribute);B.isInstancedMesh!==!0&&W._maxInstanceCount===void 0&&(W._maxInstanceCount=rt.meshPerAttribute*rt.count)}else for(let Mt=0;Mt<Q.locationSize;Mt++)m(Q.location+Mt);n.bindBuffer(n.ARRAY_BUFFER,it);for(let Mt=0;Mt<Q.locationSize;Mt++)C(Q.location+Mt,Pt/Q.locationSize,Et,bt,Pt*Ft,Pt/Q.locationSize*Mt*Ft,Wt)}}else if(X!==void 0){let bt=X[lt];if(bt!==void 0)switch(bt.length){case 2:n.vertexAttrib2fv(Q.location,bt);break;case 3:n.vertexAttrib3fv(Q.location,bt);break;case 4:n.vertexAttrib4fv(Q.location,bt);break;default:n.vertexAttrib1fv(Q.location,bt)}}}}b()}function A(){N();for(let B in i){let V=i[B];for(let F in V){let W=V[F];for(let q in W){let nt=W[q];for(let X in nt)h(nt[X].object),delete nt[X];delete W[q]}}delete i[B]}}function S(B){if(i[B.id]===void 0)return;let V=i[B.id];for(let F in V){let W=V[F];for(let q in W){let nt=W[q];for(let X in nt)h(nt[X].object),delete nt[X];delete W[q]}}delete i[B.id]}function x(B){for(let V in i){let F=i[V];for(let W in F){let q=F[W];if(q[B.id]===void 0)continue;let nt=q[B.id];for(let X in nt)h(nt[X].object),delete nt[X];delete q[B.id]}}}function w(B){for(let V in i){let F=i[V],W=B.isInstancedMesh===!0?B.id:0,q=F[W];if(q!==void 0){for(let nt in q){let X=q[nt];for(let lt in X)h(X[lt].object),delete X[lt];delete q[nt]}delete F[W],Object.keys(F).length===0&&delete i[V]}}}function N(){P(),a=!0,r!==s&&(r=s,c(r.object))}function P(){s.geometry=null,s.program=null,s.wireframe=!1}return{setup:o,reset:N,resetDefaultState:P,dispose:A,releaseStatesOfGeometry:S,releaseStatesOfObject:w,releaseStatesOfProgram:x,initAttributes:v,enableAttribute:m,disableUnusedAttributes:b}}function g_(n,t,e){let i;function s(l){i=l}function r(l,c){n.drawArrays(i,l,c),e.update(c,i,1)}function a(l,c,h){h!==0&&(n.drawArraysInstanced(i,l,c,h),e.update(c,i,h))}function o(l,c,h){if(h===0)return;t.get("WEBGL_multi_draw").multiDrawArraysWEBGL(i,l,0,c,0,h);let u=0;for(let p=0;p<h;p++)u+=c[p];e.update(u,i,1)}this.setMode=s,this.render=r,this.renderInstances=a,this.renderMultiDraw=o}function __(n,t,e,i){let s;function r(){if(s!==void 0)return s;if(t.has("EXT_texture_filter_anisotropic")===!0){let x=t.get("EXT_texture_filter_anisotropic");s=n.getParameter(x.MAX_TEXTURE_MAX_ANISOTROPY_EXT)}else s=0;return s}function a(x){return!(x!==Jn&&i.convert(x)!==n.getParameter(n.IMPLEMENTATION_COLOR_READ_FORMAT))}function o(x){let w=x===Dn&&(t.has("EXT_color_buffer_half_float")||t.has("EXT_color_buffer_float"));return!(x!==bn&&x!==un&&!w&&i.convert(x)!==n.getParameter(n.IMPLEMENTATION_COLOR_READ_TYPE))}function l(x){if(x==="highp"){if(n.getShaderPrecisionFormat(n.VERTEX_SHADER,n.HIGH_FLOAT).precision>0&&n.getShaderPrecisionFormat(n.FRAGMENT_SHADER,n.HIGH_FLOAT).precision>0)return"highp";x="mediump"}return x==="mediump"&&n.getShaderPrecisionFormat(n.VERTEX_SHADER,n.MEDIUM_FLOAT).precision>0&&n.getShaderPrecisionFormat(n.FRAGMENT_SHADER,n.MEDIUM_FLOAT).precision>0?"mediump":"lowp"}let c=e.precision!==void 0?e.precision:"highp",h=l(c);h!==c&&(Jt("WebGLRenderer:",c,"not supported, using",h,"instead."),c=h);let d=e.reversedDepthBuffer===!0&&t.has("EXT_clip_control"),u=e.logarithmicDepthBuffer===!0&&d===!1;e.reversedDepthBuffer===!0&&d===!1&&Jt("WebGLRenderer: Unable to use reversed depth buffer due to missing EXT_clip_control extension. Fallback to default depth buffer."),e.logarithmicDepthBuffer===!0&&d===!0&&Jt("WebGLRenderer: Logarithmic depth buffer is ignored when reversed depth buffer is enabled.");let p=n.getParameter(n.MAX_TEXTURE_IMAGE_UNITS),g=n.getParameter(n.MAX_VERTEX_TEXTURE_IMAGE_UNITS),v=n.getParameter(n.MAX_TEXTURE_SIZE),m=n.getParameter(n.MAX_CUBE_MAP_TEXTURE_SIZE),_=n.getParameter(n.MAX_VERTEX_ATTRIBS),b=n.getParameter(n.MAX_VERTEX_UNIFORM_VECTORS),C=n.getParameter(n.MAX_VARYING_VECTORS),T=n.getParameter(n.MAX_FRAGMENT_UNIFORM_VECTORS),A=n.getParameter(n.MAX_SAMPLES),S=n.getParameter(n.SAMPLES);return{isWebGL2:!0,getMaxAnisotropy:r,getMaxPrecision:l,textureFormatReadable:a,textureTypeReadable:o,precision:c,logarithmicDepthBuffer:u,reversedDepthBuffer:d,maxTextures:p,maxVertexTextures:g,maxTextureSize:v,maxCubemapSize:m,maxAttributes:_,maxVertexUniforms:b,maxVaryings:C,maxFragmentUniforms:T,maxSamples:A,samples:S}}function x_(n){let t=this,e=null,i=0,s=!1,r=!1,a=new Yn,o=new re,l={value:null,needsUpdate:!1};this.uniform=l,this.numPlanes=0,this.numIntersection=0,this.init=function(d,u){let p=d.length!==0||u||i!==0||s;return s=u,i=d.length,p},this.beginShadows=function(){r=!0,h(null)},this.endShadows=function(){r=!1},this.setGlobalState=function(d,u){e=h(d,u,0)},this.setState=function(d,u,p){let g=d.clippingPlanes,v=d.clipIntersection,m=d.clipShadows,_=n.get(d);if(!s||g===null||g.length===0||r&&!m)r?h(null):c();else{let b=r?0:i,C=b*4,T=_.clippingState||null;l.value=T,T=h(g,u,C,p);for(let A=0;A!==C;++A)T[A]=e[A];_.clippingState=T,this.numIntersection=v?this.numPlanes:0,this.numPlanes+=b}};function c(){l.value!==e&&(l.value=e,l.needsUpdate=i>0),t.numPlanes=i,t.numIntersection=0}function h(d,u,p,g){let v=d!==null?d.length:0,m=null;if(v!==0){if(m=l.value,g!==!0||m===null){let _=p+v*4,b=u.matrixWorldInverse;o.getNormalMatrix(b),(m===null||m.length<_)&&(m=new Float32Array(_));for(let C=0,T=p;C!==v;++C,T+=4)a.copy(d[C]).applyMatrix4(b,o),a.normal.toArray(m,T),m[T+3]=a.constant}l.value=m,l.needsUpdate=!0}return t.numPlanes=v,t.numIntersection=0,m}}var Hd=256,v_=3,y_=20,hf=256,uf=16,M_=3,S_=new U,b_=new ae,or=class n{constructor(t){this._renderer=t,this._cubeSize=0,this._sourceTarget=null,this._cubeMapGenerator=new Nl(t,"PMREM"),this._blurMaterial=null,this._ggxMaterial=null,this._integrationMaterial=null}fromScene(t,e=0,i=.1,s=100,r={}){let{size:a=256,position:o=S_}=r,l=this._renderer;this._setSize(a);let c=this._allocateTarget(),h=this._getSourceTarget(!0);e>0&&(h.texture.mipmapsAutoUpdate=!1);let d=l.autoClear,u=l.autoClearColor,p=l.autoClearDepth,g=l.autoClearStencil,v=t.background;l.autoClear=!0,l.autoClearColor=!0,l.autoClearDepth=!0,l.autoClearStencil=!0,v===null&&(t.background=l.getClearColor(b_));let m=new er(i,s,h);return m.position.copy(o),m.update(l,t),l.autoClear=d,l.autoClearColor=u,l.autoClearDepth=p,l.autoClearStencil=g,t.background=v,e>0&&(h.texture.mipmapsAutoUpdate=!0,this._blur(c,e)),this._applyPMREM(c),c}fromEquirectangular(t,e=null){return this._fromTexture(t,e)}fromCubemap(t,e=null){return this._fromTexture(t,e)}compileCubemapShader(){this._cubeMapGenerator.compileCubemapShader()}compileEquirectangularShader(){this._cubeMapGenerator.compileEquirectangularShader()}dispose(){this._sourceTarget!==null&&this._sourceTarget.dispose(),this._blurMaterial!==null&&this._blurMaterial.dispose(),this._ggxMaterial!==null&&this._ggxMaterial.dispose(),this._integrationMaterial!==null&&this._integrationMaterial.dispose(),this._cubeMapGenerator.dispose()}static lodToRoughness(t,e){return e>0?1-Math.sqrt(1-t/e):0}_setSize(t){this._cubeSize=Math.max(Hd,Pl(t))}_fromTexture(t,e){t.mapping===Pi||t.mapping===Zi?this._setSize(t.image.length===0?Hd:t.image[0].width||t.image[0].image.width):this._setSize(t.image.width/4);let i=e||this._allocateTarget();return this._cubeMapGenerator.fromTexture(t,this._getSourceTarget()),this._applyPMREM(i),i}_allocateTarget(){let t=this._cubeSize,e=Ul(t,!1,!1),i=Math.log2(t)-v_;for(let s=0;s<=i;s++)e.texture.mipmaps.push({width:t>>s,height:t>>s});return e.texture.name="PMREM",e.texture.isPMREMTexture=!0,e}_getSourceTarget(t=!1){let e=this._cubeSize,i=this._sourceTarget;return(i===null||i.width!==e||t&&i.depthBuffer===!1)&&(i!==null&&i.dispose(),this._sourceTarget=Ul(e,!0,t)),this._sourceTarget}_applyPMREM(t){this._ggxMaterial===null&&(this._ggxMaterial=T_(),this._integrationMaterial=w_());let e=this._cubeSize,i=t.texture.mipmaps.length-1,s=this._ggxMaterial.uniforms;s.envMap.value=this._sourceTarget.texture;let r=this._integrationMaterial.uniforms;r.envMap.value=this._sourceTarget.texture,r.sourceLod.value=Math.log2(e/uf);for(let a=0;a<=i;a++){let o=n.lodToRoughness(a,i);if(a>i-M_)r.roughness.value=o,this._cubeMapGenerator.render(t,a,this._integrationMaterial);else{let l=o>0?Math.log2(e)+.5*Math.log2(6/(hf*Math.pow(o,4)))+.5:0;s.roughness.value=o,s.lodBias.value=l,this._cubeMapGenerator.render(t,a,this._ggxMaterial)}}}_blur(t,e){this._blurMaterial===null&&(this._blurMaterial=A_());let i=this._blurMaterial,s=i.uniforms,r=this._sourceTarget;s.sigma.value=Math.min(e,Math.PI)/Math.SQRT2,s.envMap.value=r.texture,this._cubeMapGenerator.render(t,0,i),s.envMap.value=t.texture,this._cubeMapGenerator.render(r,0,i)}};function T_(){return lr("PMREMGGXConvolution",{envMap:{value:null},roughness:{value:0},lodBias:{value:0}},`

		#define GGX_SAMPLES ${hf}u

		varying vec3 vWorldDirection;

		uniform samplerCube envMap;
		uniform float roughness;
		uniform float lodBias;

		#include <common>

		// Van der Corput radical inverse
		float radicalInverse_VdC( uint bits ) {

			bits = ( bits << 16u ) | ( bits >> 16u );
			bits = ( ( bits & 0x55555555u ) << 1u ) | ( ( bits & 0xAAAAAAAAu ) >> 1u );
			bits = ( ( bits & 0x33333333u ) << 2u ) | ( ( bits & 0xCCCCCCCCu ) >> 2u );
			bits = ( ( bits & 0x0F0F0F0Fu ) << 4u ) | ( ( bits & 0xF0F0F0F0u ) >> 4u );
			bits = ( ( bits & 0x00FF00FFu ) << 8u ) | ( ( bits & 0xFF00FF00u ) >> 8u );
			return float( bits ) * 2.3283064365386963e-10; // / 0x100000000

		}

		// Hammersley sequence
		vec2 hammersley( uint i, uint N ) {

			return vec2( float( i ) / float( N ), radicalInverse_VdC( i ) );

		}

		void main() {

			vec3 N = normalize( vWorldDirection );

			// For very low roughness, just sample the environment directly
			if ( roughness < 0.001 ) {

				gl_FragColor = vec4( textureLod( envMap, N, 0.0 ).rgb, 1.0 );
				return;

			}

			float alpha = roughness * roughness;
			float alpha2 = alpha * alpha;

			// Tangent space basis for VNDF sampling
			vec3 up = abs( N.z ) < 0.999 ? vec3( 0.0, 0.0, 1.0 ) : vec3( 1.0, 0.0, 0.0 );
			vec3 tangent = normalize( cross( up, N ) );
			vec3 bitangent = cross( N, tangent );

			vec3 prefilteredColor = vec3( 0.0 );
			float totalWeight = 0.0;

			for ( uint i = 0u; i < GGX_SAMPLES; i ++ ) {

				vec2 Xi = hammersley( i, GGX_SAMPLES );

				// With V = N, sample the reflected direction directly.
				float invQ = 1.0 / ( 1.0 - Xi.x + alpha2 * Xi.x );
				float NdotL = ( 1.0 - Xi.x - alpha2 * Xi.x ) * invQ;

				if ( NdotL > 0.0 ) {

					float phi = 2.0 * PI * Xi.y;
					float sinTheta = 2.0 * alpha * sqrt( Xi.x * ( 1.0 - Xi.x ) ) * invQ;
					vec3 L = N * NdotL + ( tangent * cos( phi ) + bitangent * sin( phi ) ) * sinTheta;

					// Match the source mip to the sample's solid angle. The terms
					// independent of the sample are precomputed in lodBias.
					float d = alpha2 * invQ;
					float lod = max( log2( d ) + lodBias, 0.0 );

					// Weight by NdotL for the split-sum approximation
					prefilteredColor += textureLod( envMap, L, lod ).rgb * NdotL;
					totalWeight += NdotL;

				}

			}

			gl_FragColor = vec4( prefilteredColor / totalWeight, 1.0 );

		}
	`)}function w_(){return lr("PMREMGGXIntegration",{envMap:{value:null},roughness:{value:0},sourceLod:{value:0},sourceSize:{value:uf}},`

		varying vec3 vWorldDirection;

		uniform samplerCube envMap;
		uniform float roughness;
		uniform float sourceLod;
		uniform int sourceSize;

		void main() {

			vec3 N = normalize( vWorldDirection );

			float alpha = roughness * roughness;
			float alpha2 = alpha * alpha;

			float texelSize = 2.0 / float( sourceSize );

			vec3 prefilteredColor = vec3( 0.0 );
			float totalWeight = 0.0;

			// Pair opposite texels: only the one in N's hemisphere contributes.
			for ( int face = 0; face < 3; face ++ ) {

				for ( int y = 0; y < sourceSize; y ++ ) {

					for ( int x = 0; x < sourceSize; x ++ ) {

						vec2 uv = ( vec2( x, y ) + 0.5 ) * texelSize - 1.0;
						vec3 texelDirection = face == 0 ? vec3( 1.0, uv ) : ( face == 1 ? vec3( uv.x, 1.0, uv.y ) : vec3( uv, 1.0 ) );

						float invDistance = inversesqrt( 1.0 + dot( uv, uv ) );
						float NdotL = dot( N, texelDirection );
						texelDirection *= NdotL < 0.0 ? - 1.0 : 1.0;
						NdotL = abs( NdotL ) * invDistance;

						// With V = N, NdotH squared is ( 1 + NdotL ) / 2. Common factors
						// in the GGX distribution and texel solid angle cancel when normalized.
						float d = 1.0 + alpha2 + ( alpha2 - 1.0 ) * NdotL;
						float weight = NdotL * invDistance * invDistance * invDistance / ( d * d );

						prefilteredColor += textureLod( envMap, texelDirection, sourceLod ).rgb * weight;
						totalWeight += weight;

					}

				}

			}

			gl_FragColor = vec4( prefilteredColor / totalWeight, 1.0 );

		}
	`)}function A_(){return lr("PMREMSphericalGaussianBlur",{envMap:{value:null},sigma:{value:0}},`

		#define SAMPLES ${y_}
		#define GOLDEN_ANGLE 2.39996322973

		varying vec3 vWorldDirection;

		uniform samplerCube envMap;
		uniform float sigma;

		#include <common>

		void main() {

			vec3 outputDirection = normalize( vWorldDirection );

			vec3 up = abs( outputDirection.z ) < 0.999 ? vec3( 0.0, 0.0, 1.0 ) : vec3( 1.0, 0.0, 0.0 );
			vec3 tangent = normalize( cross( up, outputDirection ) );
			vec3 bitangent = cross( outputDirection, tangent );

			// Truncate the kernel at three standard deviations or at the antipode.
			float thetaMax = min( 3.0 * sigma, PI );
			float truncation = 1.0 - exp( - 0.5 * thetaMax * thetaMax / ( sigma * sigma ) );

			vec3 accumColor = vec3( 0.0 );
			float accumWeight = 0.0;

			for ( int i = 0; i < SAMPLES; i ++ ) {

				// Stratified inverse-CDF sampling of the Gaussian, placed on a golden-angle spiral.
				float stratum = ( float( i ) + 0.5 ) / float( SAMPLES );
				float theta = sigma * sqrt( - 2.0 * log( 1.0 - stratum * truncation ) );
				float phi = float( i ) * GOLDEN_ANGLE;

				vec3 offset = cos( phi ) * tangent + sin( phi ) * bitangent;
				vec3 sampleDirection = cos( theta ) * outputDirection + sin( theta ) * offset;

				// Correct the planar sample density to solid angle.
				float weight = sin( theta ) / theta;

				accumColor += weight * textureLod( envMap, sampleDirection, 0.0 ).rgb;
				accumWeight += weight;

			}

			gl_FragColor = vec4( accumColor / accumWeight, 1.0 );

		}
	`)}function E_(n){let t=new WeakMap,e=new WeakMap,i=null;function s(u,p=!1){return u==null?null:p?a(u):r(u)}function r(u){if(u&&u.isTexture){let p=u.mapping;if(p===ea||p===na)if(t.has(u)){let g=t.get(u).texture;return o(g,u.mapping)}else{let g=u.image;if(g&&g.height>0){let v=new ua(g.height);return v.fromEquirectangularTexture(n,u),t.set(u,v),u.addEventListener("dispose",c),o(v.texture,u.mapping)}else return null}}return u}function a(u){if(u&&u.isTexture&&u.isPMREMTexture!==!0){let p=u.mapping,g=p===ea||p===na,v=p===Pi||p===Zi;if(g||v){let m=e.get(u),_=m!==void 0?m.texture.pmremVersion:0;if(u.isRenderTargetTexture&&u.pmremVersion!==_)return i===null&&(i=new or(n)),m=g?i.fromEquirectangular(u,m):i.fromCubemap(u,m),m.texture.pmremVersion=u.pmremVersion,e.set(u,m),m.texture;if(m!==void 0)return m.texture;{let b=u.image;return g&&b&&b.height>0||v&&b&&l(b)?(i===null&&(i=new or(n)),m=g?i.fromEquirectangular(u):i.fromCubemap(u),m.texture.pmremVersion=u.pmremVersion,e.set(u,m),u.addEventListener("dispose",h),m.texture):null}}}return u}function o(u,p){return p===ea?u.mapping=Pi:p===na&&(u.mapping=Zi),u}function l(u){let p=0,g=6;for(let v=0;v<g;v++)u[v]!==void 0&&p++;return p===g}function c(u){let p=u.target;p.removeEventListener("dispose",c);let g=t.get(p);g!==void 0&&(t.delete(p),g.dispose())}function h(u){let p=u.target;p.removeEventListener("dispose",h);let g=e.get(p);g!==void 0&&(e.delete(p),g.dispose())}function d(){t=new WeakMap,e=new WeakMap,i!==null&&(i.dispose(),i=null)}return{get:s,dispose:d}}function C_(n){let t={};function e(i){if(t[i]!==void 0)return t[i];let s=n.getExtension(i);return t[i]=s,s}return{has:function(i){return e(i)!==null},init:function(){e("EXT_color_buffer_float"),e("WEBGL_clip_cull_distance"),e("OES_texture_float_linear"),e("EXT_color_buffer_half_float"),e("WEBGL_multisampled_render_to_texture"),e("WEBGL_render_shared_exponent")},get:function(i){let s=e(i);return s===null&&si("WebGLRenderer: "+i+" extension not supported."),s}}}function R_(n,t,e,i){let s={},r=new WeakMap,a=new FinalizationRegistry(g=>delete s[g]);function o(g){l(g.target)}function l(g){g.index!==null&&t.remove(g.index);for(let m in g.attributes)t.remove(g.attributes[m]);g.removeEventListener("dispose",o),delete s[g.id],a.unregister(g);let v=r.get(g);v&&(t.remove(v),r.delete(g)),i.releaseStatesOfGeometry(g),g.isInstancedBufferGeometry===!0&&delete g._maxInstanceCount,e.memory.geometries--}function c(g,v){return s[v.id]!==void 0||(v.addEventListener("dispose",o),s[v.id]=new WeakRef(v),a.register(v,v.id,v),e.memory.geometries++),v}function h(g){let v=g.attributes;for(let m in v)t.update(v[m],n.ARRAY_BUFFER)}function d(g){let v=g.index,m=g.attributes.position,_=0;if(m===void 0)return;let b=v!==null?v.count:m.count-1,C=m.count>=65535?Xs:Ws,T=new C(Math.ceil(b/3)*6,1),A=T.array;if(v!==null){let x=v.array;_=v.version;for(let w=0,N=0;w<b;w+=3){let P=x[w+0],B=x[w+1],V=x[w+2];A[N++]=P,A[N++]=B,A[N++]=B,A[N++]=V,A[N++]=V,A[N++]=P}}else{_=m.version;for(let x=0,w=0;x<b;x+=3){let N=x+0,P=x+1,B=x+2;A[w++]=N,A[w++]=P,A[w++]=P,A[w++]=B,A[w++]=B,A[w++]=N}}T.version=_;let S=r.get(g);S&&t.remove(S),r.set(g,T)}function u(g){let v=r.get(g);if(v){let m=g.index;m!==null&&v.version<m.version&&d(g)}else d(g);return r.get(g)}function p(){for(let g in s){let v=s[g].deref();v!==void 0&&l(v)}}return{get:c,update:h,getWireframeAttribute:u,dispose:p}}function I_(n,t,e){let i;function s(d){i=d}let r,a;function o(d){r=d.type,a=d.bytesPerElement}function l(d,u){n.drawElements(i,u,r,d*a),e.update(u,i,1)}function c(d,u,p){p!==0&&(n.drawElementsInstanced(i,u,r,d*a,p),e.update(u,i,p))}function h(d,u,p){if(p===0)return;t.get("WEBGL_multi_draw").multiDrawElementsWEBGL(i,u,0,r,d,0,p);let v=0;for(let m=0;m<p;m++)v+=u[m];e.update(v,i,1)}this.setMode=s,this.setIndex=o,this.render=l,this.renderInstances=c,this.renderMultiDraw=h}function P_(n){let t={geometries:0,textures:0},e={frame:0,calls:0,triangles:0,points:0,lines:0};function i(r,a,o){switch(e.calls++,a){case n.TRIANGLES:e.triangles+=o*(r/3);break;case n.LINES:e.lines+=o*(r/2);break;case n.LINE_STRIP:e.lines+=o*(r-1);break;case n.LINE_LOOP:e.lines+=o*r;break;case n.POINTS:e.points+=o*r;break;default:Kt("WebGLInfo: Unknown draw mode:",a);break}}function s(){e.calls=0,e.triangles=0,e.points=0,e.lines=0}return{memory:t,render:e,programs:null,autoReset:!0,reset:s,update:i}}function L_(n,t,e){let i=new WeakMap,s=new De;function r(a,o,l){let c=a.morphTargetInfluences,h=o.morphAttributes.position||o.morphAttributes.normal||o.morphAttributes.color,d=h!==void 0?h.length:0,u=i.get(o);if(u===void 0||u.count!==d){let N=function(){x.dispose(),i.delete(o),o.removeEventListener("dispose",N)};u!==void 0&&u.texture.dispose();let p=o.morphAttributes.position!==void 0,g=o.morphAttributes.normal!==void 0,v=o.morphAttributes.color!==void 0,m=o.morphAttributes.position||[],_=o.morphAttributes.normal||[],b=o.morphAttributes.color||[],C=0;p===!0&&(C=1),g===!0&&(C=2),v===!0&&(C=3);let T=o.attributes.position.count*C,A=1;T>t.maxTextureSize&&(A=Math.ceil(T/t.maxTextureSize),T=t.maxTextureSize);let S=new Float32Array(T*A*4*d),x=new Pr(S,T,A,d);x.type=un,x.needsUpdate=!0;let w=C*4;for(let P=0;P<d;P++){let B=m[P],V=_[P],F=b[P],W=T*A*4*P;for(let q=0;q<B.count;q++){let nt=q*w;p===!0&&(s.fromBufferAttribute(B,q),S[W+nt+0]=s.x,S[W+nt+1]=s.y,S[W+nt+2]=s.z,S[W+nt+3]=0),g===!0&&(s.fromBufferAttribute(V,q),S[W+nt+4]=s.x,S[W+nt+5]=s.y,S[W+nt+6]=s.z,S[W+nt+7]=0),v===!0&&(s.fromBufferAttribute(F,q),S[W+nt+8]=s.x,S[W+nt+9]=s.y,S[W+nt+10]=s.z,S[W+nt+11]=F.itemSize===4?s.w:1)}}u={count:d,texture:x,size:new ft(T,A)},i.set(o,u),o.addEventListener("dispose",N)}if(a.isInstancedMesh===!0&&a.morphTexture!==null)l.getUniforms().setValue(n,"morphTexture",a.morphTexture,e);else{let p=0;for(let v=0;v<c.length;v++)p+=c[v];let g=o.morphTargetsRelative?1:1-p;l.getUniforms().setValue(n,"morphTargetBaseInfluence",g),l.getUniforms().setValue(n,"morphTargetInfluences",c)}l.getUniforms().setValue(n,"morphTargetsTexture",u.texture,e),l.getUniforms().setValue(n,"morphTargetsTextureSize",u.size)}return{update:r}}function D_(n,t,e,i,s){let r=new WeakMap;function a(c){let h=s.render.frame,d=c.geometry,u=t.get(c,d);if(r.get(u)!==h&&(t.update(u),r.set(u,h)),c.isInstancedMesh&&(c.hasEventListener("dispose",l)===!1&&c.addEventListener("dispose",l),r.get(c)!==h&&(e.update(c.instanceMatrix,n.ARRAY_BUFFER),c.instanceColor!==null&&e.update(c.instanceColor,n.ARRAY_BUFFER),r.set(c,h))),c.isSkinnedMesh){let p=c.skeleton;r.get(p)!==h&&(p.update(),r.set(p,h))}return u}function o(){r=new WeakMap}function l(c){let h=c.target;h.removeEventListener("dispose",l),i.releaseStatesOfObject(h),e.remove(h.instanceMatrix),h.instanceColor!==null&&e.remove(h.instanceColor)}return{update:a,dispose:o}}var N_={[Jc]:"LINEAR_TONE_MAPPING",[Qc]:"REINHARD_TONE_MAPPING",[jc]:"CINEON_TONE_MAPPING",[th]:"ACES_FILMIC_TONE_MAPPING",[nh]:"AGX_TONE_MAPPING",[ih]:"NEUTRAL_TONE_MAPPING",[eh]:"CUSTOM_TONE_MAPPING"};function U_(n,t,e,i,s,r){let a=new hn(t,e,{type:n,depthBuffer:s,stencilBuffer:r,samples:i?4:0,storeMultisampledDepthBuffer:!1,storeMultisampledStencilBuffer:!1,resolveDepthBuffer:!1,resolveStencilBuffer:!1}),o=null,l=null,c=null,h=new Ye;h.setAttribute("position",new pe([-1,3,0,-1,-1,0,3,-1,0],3)),h.setAttribute("uv",new pe([0,2,0,0,2,0],2));let d=new Po({uniforms:{tDiffuse:{value:null}},vertexShader:`
			precision highp float;

			uniform mat4 modelViewMatrix;
			uniform mat4 projectionMatrix;

			attribute vec3 position;
			attribute vec2 uv;

			varying vec2 vUv;

			void main() {
				vUv = uv;
				gl_Position = projectionMatrix * modelViewMatrix * vec4( position, 1.0 );
			}`,fragmentShader:`
			precision highp float;

			uniform sampler2D tDiffuse;

			varying vec2 vUv;

			#include <tonemapping_pars_fragment>
			#include <colorspace_pars_fragment>

			void main() {
				gl_FragColor = texture2D( tDiffuse, vUv );

				#ifdef LINEAR_TONE_MAPPING
					gl_FragColor.rgb = LinearToneMapping( gl_FragColor.rgb );
				#elif defined( REINHARD_TONE_MAPPING )
					gl_FragColor.rgb = ReinhardToneMapping( gl_FragColor.rgb );
				#elif defined( CINEON_TONE_MAPPING )
					gl_FragColor.rgb = CineonToneMapping( gl_FragColor.rgb );
				#elif defined( ACES_FILMIC_TONE_MAPPING )
					gl_FragColor.rgb = ACESFilmicToneMapping( gl_FragColor.rgb );
				#elif defined( AGX_TONE_MAPPING )
					gl_FragColor.rgb = AgXToneMapping( gl_FragColor.rgb );
				#elif defined( NEUTRAL_TONE_MAPPING )
					gl_FragColor.rgb = NeutralToneMapping( gl_FragColor.rgb );
				#elif defined( CUSTOM_TONE_MAPPING )
					gl_FragColor.rgb = CustomToneMapping( gl_FragColor.rgb );
				#endif

				#ifdef SRGB_TRANSFER
					gl_FragColor = sRGBTransferOETF( gl_FragColor );
				#endif
			}`,depthTest:!1,depthWrite:!1}),u=new xe(h,d),p=new os(-1,1,1,-1,0,1),g=null,v=null,m=!1,_,b=null,C=[],T=!1,A=performance.now();this.setSize=function(S,x){a.setSize(S,x),o!==null&&o.setSize(S,x),l!==null&&l.setSize(S,x);for(let w=0;w<C.length;w++){let N=C[w];N.setSize&&N.setSize(S,x)}},this.setEffects=function(S){C=S,T=C.length>0&&C[0].isRenderPass===!0;let x=a.width,w=a.height;C.length>0&&o===null&&(o=new hn(x,w,{type:Dn,depthBuffer:!1,stencilBuffer:!1}),l=new hn(x,w,{type:Dn,depthBuffer:!1,stencilBuffer:!1}));let N=s===!0&&C.some(P=>P.needsDepthTexture===!0);N!==(a.depthTexture!==null)&&(N===!0&&c===null&&(c=new Zn(x,w),r===!0&&(c.format=hi,c.type=ds)),a.dispose(),a.depthTexture=N?c:null,a.resolveDepthBuffer=N,a.storeMultisampledDepthBuffer=N);for(let P=0;P<C.length;P++){let B=C[P];B.setSize&&B.setSize(x,w),N&&B.needsDepthTexture===!0&&B.setDepthTexture&&B.setDepthTexture(c)}},this.begin=function(S,x){if(m||S.toneMapping===zn&&C.length===0)return!1;if(b=x,x!==null){let w=x.width,N=x.height;(a.width!==w||a.height!==N)&&this.setSize(w,N)}return T===!1&&S.setRenderTarget(a),_=S.toneMapping,S.toneMapping=zn,!0},this.hasRenderPass=function(){return T},this.end=function(S){S.toneMapping=_,m=!0;let x=performance.now(),w=(x-A)/1e3;A=x;let N=a,P=o;for(let B=0;B<C.length;B++){let V=C[B];V.enabled!==!1&&(V.render(S,P,N,w),V.needsSwap!==!1&&(N=P,P=P===o?l:o))}if(g!==S.outputColorSpace||v!==S.toneMapping){g=S.outputColorSpace,v=S.toneMapping,d.defines={},ye.getTransfer(g)===Le&&(d.defines.SRGB_TRANSFER="");let B=N_[v];B&&(d.defines[B]=""),d.needsUpdate=!0}d.uniforms.tDiffuse.value=N.texture,S.setRenderTarget(b),S.render(u,p),b=null,m=!1},this.isCompositing=function(){return m},this.dispose=function(){a.dispose(),o!==null&&o.dispose(),l!==null&&l.dispose(),c!==null&&c.dispose(),h.dispose(),d.dispose()}}var df=new yn,ff=new Zn(1,1),pf=new Or(1),mf=new Pr,gf=new bo,_f=new Fr,Wd=[],Xd=[],qd=new Float32Array(16),Yd=new Float32Array(9),Zd=new Float32Array(4);function cr(n,t,e){let i=n[0];if(i<=0||i>0)return n;let s=t*e,r=Wd[s];if(r===void 0&&(r=new Float32Array(s),Wd[s]=r),t!==0){i.toArray(r,0);for(let a=1,o=0;a!==t;++a)o+=e,n[a].toArray(r,o)}return r}function Qe(n,t){if(n.length!==t.length)return!1;for(let e=0,i=n.length;e<i;e++)if(n[e]!==t[e])return!1;return!0}function je(n,t){for(let e=0,i=t.length;e<i;e++)n[e]=t[e]}function Ol(n,t){let e=Xd[t];e===void 0&&(e=new Int32Array(t),Xd[t]=e);for(let i=0;i!==t;++i)e[i]=n.allocateTextureUnit();return e}function F_(n,t){let e=this.cache;e[0]!==t&&(n.uniform1f(this.addr,t),e[0]=t)}function O_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y)&&(n.uniform2f(this.addr,t.x,t.y),e[0]=t.x,e[1]=t.y);else{if(Qe(e,t))return;n.uniform2fv(this.addr,t),je(e,t)}}function B_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y||e[2]!==t.z)&&(n.uniform3f(this.addr,t.x,t.y,t.z),e[0]=t.x,e[1]=t.y,e[2]=t.z);else if(t.r!==void 0)(e[0]!==t.r||e[1]!==t.g||e[2]!==t.b)&&(n.uniform3f(this.addr,t.r,t.g,t.b),e[0]=t.r,e[1]=t.g,e[2]=t.b);else{if(Qe(e,t))return;n.uniform3fv(this.addr,t),je(e,t)}}function z_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y||e[2]!==t.z||e[3]!==t.w)&&(n.uniform4f(this.addr,t.x,t.y,t.z,t.w),e[0]=t.x,e[1]=t.y,e[2]=t.z,e[3]=t.w);else{if(Qe(e,t))return;n.uniform4fv(this.addr,t),je(e,t)}}function k_(n,t){let e=this.cache,i=t.elements;if(i===void 0){if(Qe(e,t))return;n.uniformMatrix2fv(this.addr,!1,t),je(e,t)}else{if(Qe(e,i))return;Zd.set(i),n.uniformMatrix2fv(this.addr,!1,Zd),je(e,i)}}function G_(n,t){let e=this.cache,i=t.elements;if(i===void 0){if(Qe(e,t))return;n.uniformMatrix3fv(this.addr,!1,t),je(e,t)}else{if(Qe(e,i))return;Yd.set(i),n.uniformMatrix3fv(this.addr,!1,Yd),je(e,i)}}function V_(n,t){let e=this.cache,i=t.elements;if(i===void 0){if(Qe(e,t))return;n.uniformMatrix4fv(this.addr,!1,t),je(e,t)}else{if(Qe(e,i))return;qd.set(i),n.uniformMatrix4fv(this.addr,!1,qd),je(e,i)}}function H_(n,t){let e=this.cache;t=Number(t),e[0]!==t&&(n.uniform1i(this.addr,t),e[0]=t)}function W_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y)&&(n.uniform2i(this.addr,t.x,t.y),e[0]=t.x,e[1]=t.y);else{if(Qe(e,t))return;n.uniform2iv(this.addr,t),je(e,t)}}function X_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y||e[2]!==t.z)&&(n.uniform3i(this.addr,t.x,t.y,t.z),e[0]=t.x,e[1]=t.y,e[2]=t.z);else{if(Qe(e,t))return;n.uniform3iv(this.addr,t),je(e,t)}}function q_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y||e[2]!==t.z||e[3]!==t.w)&&(n.uniform4i(this.addr,t.x,t.y,t.z,t.w),e[0]=t.x,e[1]=t.y,e[2]=t.z,e[3]=t.w);else{if(Qe(e,t))return;n.uniform4iv(this.addr,t),je(e,t)}}function Y_(n,t){let e=this.cache;e[0]!==t&&(n.uniform1ui(this.addr,t),e[0]=t)}function Z_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y)&&(n.uniform2ui(this.addr,t.x,t.y),e[0]=t.x,e[1]=t.y);else{if(Qe(e,t))return;n.uniform2uiv(this.addr,t),je(e,t)}}function K_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y||e[2]!==t.z)&&(n.uniform3ui(this.addr,t.x,t.y,t.z),e[0]=t.x,e[1]=t.y,e[2]=t.z);else{if(Qe(e,t))return;n.uniform3uiv(this.addr,t),je(e,t)}}function $_(n,t){let e=this.cache;if(t.x!==void 0)(e[0]!==t.x||e[1]!==t.y||e[2]!==t.z||e[3]!==t.w)&&(n.uniform4ui(this.addr,t.x,t.y,t.z,t.w),e[0]=t.x,e[1]=t.y,e[2]=t.z,e[3]=t.w);else{if(Qe(e,t))return;n.uniform4uiv(this.addr,t),je(e,t)}}function Bl(n){return n.version===0&&(n.compareFunction=mh,n.needsUpdate=!0),n}function J_(n,t,e){let i=this.cache,s=e.allocateTextureUnit();i[0]!==s&&(n.uniform1i(this.addr,s),i[0]=s);let r;this.type===n.SAMPLER_2D_SHADOW?r=Bl(ff):r=df,e.setTexture2D(t||r,s)}function Q_(n,t,e){let i=this.cache,s=e.allocateTextureUnit();i[0]!==s&&(n.uniform1i(this.addr,s),i[0]=s),e.setTexture3D(t||gf,s)}function j_(n,t,e){let i=this.cache,s=e.allocateTextureUnit();i[0]!==s&&(n.uniform1i(this.addr,s),i[0]=s);let r;this.type===n.SAMPLER_CUBE_SHADOW?r=Bl(pf):r=_f,e.setTextureCube(t||r,s)}function tx(n,t,e){let i=this.cache,s=e.allocateTextureUnit();i[0]!==s&&(n.uniform1i(this.addr,s),i[0]=s),e.setTexture2DArray(t||mf,s)}function ex(n){switch(n){case 5126:return F_;case 35664:return O_;case 35665:return B_;case 35666:return z_;case 35674:return k_;case 35675:return G_;case 35676:return V_;case 5124:case 35670:return H_;case 35667:case 35671:return W_;case 35668:case 35672:return X_;case 35669:case 35673:return q_;case 5125:return Y_;case 36294:return Z_;case 36295:return K_;case 36296:return $_;case 35678:case 36198:case 36298:case 36306:case 35682:return J_;case 35679:case 36299:case 36307:return Q_;case 35680:case 36300:case 36308:case 36293:return j_;case 36289:case 36303:case 36311:case 36292:return tx}}function nx(n,t){n.uniform1fv(this.addr,t)}function ix(n,t){let e=cr(t,this.size,2);n.uniform2fv(this.addr,e)}function sx(n,t){let e=cr(t,this.size,3);n.uniform3fv(this.addr,e)}function rx(n,t){let e=cr(t,this.size,4);n.uniform4fv(this.addr,e)}function ax(n,t){let e=cr(t,this.size,4);n.uniformMatrix2fv(this.addr,!1,e)}function ox(n,t){let e=cr(t,this.size,9);n.uniformMatrix3fv(this.addr,!1,e)}function lx(n,t){let e=cr(t,this.size,16);n.uniformMatrix4fv(this.addr,!1,e)}function cx(n,t){n.uniform1iv(this.addr,t)}function hx(n,t){n.uniform2iv(this.addr,t)}function ux(n,t){n.uniform3iv(this.addr,t)}function dx(n,t){n.uniform4iv(this.addr,t)}function fx(n,t){n.uniform1uiv(this.addr,t)}function px(n,t){n.uniform2uiv(this.addr,t)}function mx(n,t){n.uniform3uiv(this.addr,t)}function gx(n,t){n.uniform4uiv(this.addr,t)}function _x(n,t,e){let i=this.cache,s=t.length,r=Ol(e,s);Qe(i,r)||(n.uniform1iv(this.addr,r),je(i,r));let a;this.type===n.SAMPLER_2D_SHADOW?a=Bl(ff):a=df;for(let o=0;o!==s;++o)e.setTexture2D(t[o]||a,r[o])}function xx(n,t,e){let i=this.cache,s=t.length,r=Ol(e,s);Qe(i,r)||(n.uniform1iv(this.addr,r),je(i,r));for(let a=0;a!==s;++a)e.setTexture3D(t[a]||gf,r[a])}function vx(n,t,e){let i=this.cache,s=t.length,r=Ol(e,s);Qe(i,r)||(n.uniform1iv(this.addr,r),je(i,r));let a;this.type===n.SAMPLER_CUBE_SHADOW?a=Bl(pf):a=_f;for(let o=0;o!==s;++o)e.setTextureCube(t[o]||a,r[o])}function yx(n,t,e){let i=this.cache,s=t.length,r=Ol(e,s);Qe(i,r)||(n.uniform1iv(this.addr,r),je(i,r));for(let a=0;a!==s;++a)e.setTexture2DArray(t[a]||mf,r[a])}function Mx(n){switch(n){case 5126:return nx;case 35664:return ix;case 35665:return sx;case 35666:return rx;case 35674:return ax;case 35675:return ox;case 35676:return lx;case 5124:case 35670:return cx;case 35667:case 35671:return hx;case 35668:case 35672:return ux;case 35669:case 35673:return dx;case 5125:return fx;case 36294:return px;case 36295:return mx;case 36296:return gx;case 35678:case 36198:case 36298:case 36306:case 35682:return _x;case 35679:case 36299:case 36307:return xx;case 35680:case 36300:case 36308:case 36293:return vx;case 36289:case 36303:case 36311:case 36292:return yx}}var Eh=class{constructor(t,e,i){this.id=t,this.addr=i,this.cache=[],this.type=e.type,this.setValue=ex(e.type)}},Ch=class{constructor(t,e,i){this.id=t,this.addr=i,this.cache=[],this.type=e.type,this.size=e.size,this.setValue=Mx(e.type)}},Rh=class{constructor(t){this.id=t,this.seq=[],this.map={}}setValue(t,e,i){let s=this.seq;for(let r=0,a=s.length;r!==a;++r){let o=s[r];o.setValue(t,e[o.id],i)}}},Th=/(\w+)(\])?(\[|\.)?/g;function Kd(n,t){n.seq.push(t),n.map[t.id]=t}function Sx(n,t,e){let i=n.name,s=i.length;for(Th.lastIndex=0;;){let r=Th.exec(i),a=Th.lastIndex,o=r[1],l=r[2]==="]",c=r[3];if(l&&(o=o|0),c===void 0||c==="["&&a+2===s){Kd(e,c===void 0?new Eh(o,n,t):new Ch(o,n,t));break}else{let d=e.map[o];d===void 0&&(d=new Rh(o),Kd(e,d)),e=d}}}var ar=class{constructor(t,e){this.seq=[],this.map={};let i=t.getProgramParameter(e,t.ACTIVE_UNIFORMS);for(let a=0;a<i;++a){let o=t.getActiveUniform(e,a),l=t.getUniformLocation(e,o.name);Sx(o,l,this)}let s=[],r=[];for(let a of this.seq)a.type===t.SAMPLER_2D_SHADOW||a.type===t.SAMPLER_CUBE_SHADOW||a.type===t.SAMPLER_2D_ARRAY_SHADOW?s.push(a):r.push(a);s.length>0&&(this.seq=s.concat(r))}setValue(t,e,i,s){let r=this.map[e];r!==void 0&&r.setValue(t,i,s)}setOptional(t,e,i){let s=e[i];s!==void 0&&this.setValue(t,i,s)}static upload(t,e,i,s){for(let r=0,a=e.length;r!==a;++r){let o=e[r],l=i[o.id];l.needsUpdate!==!1&&o.setValue(t,l.value,s)}}static seqWithValue(t,e){let i=[];for(let s=0,r=t.length;s!==r;++s){let a=t[s];a.id in e&&i.push(a)}return i}};function $d(n,t,e){let i=n.createShader(t);return n.shaderSource(i,e),n.compileShader(i),i}var bx=37297,Tx=0;function wx(n,t){let e=n.split(`
`),i=[],s=Math.max(t-6,0),r=Math.min(t+6,e.length);for(let a=s;a<r;a++){let o=a+1;i.push(`${o===t?">":" "} ${o}: ${e[a]}`)}return i.join(`
`)}var Jd=new re;function Ax(n){ye._getMatrix(Jd,ye.workingColorSpace,n);let t=`mat3( ${Jd.elements.map(e=>e.toFixed(4))} )`;switch(ye.getTransfer(n)){case Ir:return[t,"LinearTransferOETF"];case Le:return[t,"sRGBTransferOETF"];default:return Jt("WebGLProgram: Unsupported color space: ",n),[t,"LinearTransferOETF"]}}function Qd(n,t,e){let i=n.getShaderParameter(t,n.COMPILE_STATUS),r=(n.getShaderInfoLog(t)||"").trim();if(i&&r==="")return"";let a=/ERROR: 0:(\d+)/.exec(r);if(a){let o=parseInt(a[1]);return e.toUpperCase()+`

`+r+`

`+wx(n.getShaderSource(t),o)}else return r}function Ex(n,t){let e=Ax(t);return[`vec4 ${n}( vec4 value ) {`,`	return ${e[1]}( vec4( ${e[0]} * value.rgb, value.a ) );`,"}"].join(`
`)}var Cx={[Jc]:"Linear",[Qc]:"Reinhard",[jc]:"Cineon",[th]:"ACESFilmic",[nh]:"AgX",[ih]:"Neutral",[eh]:"Custom"};function Rx(n,t){let e=Cx[t];return e===void 0?(Jt("WebGLProgram: Unsupported toneMapping:",t),"vec3 "+n+"( vec3 color ) { return LinearToneMapping( color ); }"):"vec3 "+n+"( vec3 color ) { return "+e+"ToneMapping( color ); }"}var Dl=new U;function Ix(){ye.getLuminanceCoefficients(Dl);let n=Dl.x.toFixed(4),t=Dl.y.toFixed(4),e=Dl.z.toFixed(4);return["float luminance( const in vec3 rgb ) {",`	const vec3 weights = vec3( ${n}, ${t}, ${e} );`,"	return dot( weights, rgb );","}"].join(`
`)}function Px(n){return[n.extensionClipCullDistance?"#extension GL_ANGLE_clip_cull_distance : require":"",n.extensionMultiDraw?"#extension GL_ANGLE_multi_draw : require":""].filter(ha).join(`
`)}function Lx(n){let t=[];for(let e in n){let i=n[e];i!==!1&&t.push("#define "+e+" "+i)}return t.join(`
`)}function Dx(n,t){let e={},i=n.getProgramParameter(t,n.ACTIVE_ATTRIBUTES);for(let s=0;s<i;s++){let r=n.getActiveAttrib(t,s),a=r.name,o=1;r.type===n.FLOAT_MAT2&&(o=2),r.type===n.FLOAT_MAT3&&(o=3),r.type===n.FLOAT_MAT4&&(o=4),e[a]={type:r.type,location:n.getAttribLocation(t,a),locationSize:o}}return e}function ha(n){return n!==""}function jd(n,t){let e=t.numSpotLightShadows+t.numSpotLightMaps-t.numSpotLightShadowsWithMaps;return n.replace(/NUM_SUN_LIGHTS/g,t.numSunLights).replace(/NUM_DIR_LIGHTS/g,t.numDirLights).replace(/NUM_SPOT_LIGHTS/g,t.numSpotLights).replace(/NUM_SPOT_LIGHT_MAPS/g,t.numSpotLightMaps).replace(/NUM_SPOT_LIGHT_COORDS/g,e).replace(/NUM_RECT_AREA_LIGHTS/g,t.numRectAreaLights).replace(/NUM_POINT_LIGHTS/g,t.numPointLights).replace(/NUM_HEMI_LIGHTS/g,t.numHemiLights).replace(/NUM_SUN_LIGHT_SHADOWS/g,t.numSunLightShadows).replace(/NUM_DIR_LIGHT_SHADOWS/g,t.numDirLightShadows).replace(/NUM_SPOT_LIGHT_SHADOWS_WITH_MAPS/g,t.numSpotLightShadowsWithMaps).replace(/NUM_SPOT_LIGHT_SHADOWS/g,t.numSpotLightShadows).replace(/NUM_POINT_LIGHT_SHADOWS/g,t.numPointLightShadows).replace(/NUM_LIGHT_PROBE_GRIDS/g,t.numLightProbeGrids)}function tf(n,t){return n.replace(/NUM_CLIPPING_PLANES/g,t.numClippingPlanes).replace(/UNION_CLIPPING_PLANES/g,t.numClippingPlanes-t.numClipIntersection)}var Nx=/^[ \t]*#include +<([\w\d./]+)>/gm;function Ih(n){return n.replace(Nx,Ux)}function Ux(n,t){let e=he[t];if(e===void 0)throw new Error("THREE.WebGLProgram: Can not resolve #include <"+t+">");return Ih(e)}var Fx=/#pragma unroll_loop_start\s+for\s*\(\s*int\s+i\s*=\s*(\d+)\s*;\s*i\s*<\s*(\d+)\s*;\s*i\s*\+\+\s*\)\s*{([\s\S]+?)}\s+#pragma unroll_loop_end/g;function ef(n){return n.replace(Fx,Ox)}function Ox(n,t,e,i){let s="";for(let r=parseInt(t);r<parseInt(e);r++)s+=i.replace(/\[\s*i\s*\]/g,"[ "+r+" ]").replace(/UNROLLED_LOOP_INDEX/g,r);return s}function nf(n){let t=`precision ${n.precision} float;
	precision ${n.precision} int;
	precision ${n.precision} sampler2D;
	precision ${n.precision} samplerCube;
	precision ${n.precision} sampler3D;
	precision ${n.precision} sampler2DArray;
	precision ${n.precision} sampler2DShadow;
	precision ${n.precision} samplerCubeShadow;
	precision ${n.precision} sampler2DArrayShadow;
	precision ${n.precision} isampler2D;
	precision ${n.precision} isampler3D;
	precision ${n.precision} isamplerCube;
	precision ${n.precision} isampler2DArray;
	precision ${n.precision} usampler2D;
	precision ${n.precision} usampler3D;
	precision ${n.precision} usamplerCube;
	precision ${n.precision} usampler2DArray;
	`;return n.precision==="highp"?t+=`
#define HIGH_PRECISION`:n.precision==="mediump"?t+=`
#define MEDIUM_PRECISION`:n.precision==="lowp"&&(t+=`
#define LOW_PRECISION`),t}var Bx={[ls]:"SHADOWMAP_TYPE_PCF",[nr]:"SHADOWMAP_TYPE_VSM"};function zx(n){return Bx[n.shadowMapType]||"SHADOWMAP_TYPE_BASIC"}var kx={[Zi]:"ENVMAP_MODE_REFRACTION"};function Gx(n){return n.envMap===!1?"ENVMAP_MODE_REFLECTION":kx[n.envMapMode]||"ENVMAP_MODE_REFLECTION"}var Vx={[$c]:"ENVMAP_BLENDING_MULTIPLY",[gd]:"ENVMAP_BLENDING_MIX",[_d]:"ENVMAP_BLENDING_ADD"};function Hx(n){return n.envMap===!1?"ENVMAP_BLENDING_NONE":Vx[n.combine]||"ENVMAP_BLENDING_NONE"}function Wx(n,t,e,i){let s=n.getContext(),r=e.defines,a=e.vertexShader,o=e.fragmentShader,l=zx(e),c=e.envMapPMREM===!0?"ENVMAP_TYPE_PMREM":"ENVMAP_TYPE_CUBE",h=Gx(e),d=Hx(e),u=Px(e),p=Lx(r),g=s.createProgram(),v,m,_=e.glslVersion?"#version "+e.glslVersion+`
`:"";e.isRawShaderMaterial?(v=["#define SHADER_TYPE "+e.shaderType,"#define SHADER_NAME "+e.shaderName,p].filter(ha).join(`
`),v.length>0&&(v+=`
`),m=["#define SHADER_TYPE "+e.shaderType,"#define SHADER_NAME "+e.shaderName,p].filter(ha).join(`
`),m.length>0&&(m+=`
`)):(v=[nf(e),"#define SHADER_TYPE "+e.shaderType,"#define SHADER_NAME "+e.shaderName,p,e.extensionClipCullDistance?"#define USE_CLIP_DISTANCE":"",e.batching?"#define USE_BATCHING":"",e.batchingColor?"#define USE_BATCHING_COLOR":"",e.instancing?"#define USE_INSTANCING":"",e.instancingColor?"#define USE_INSTANCING_COLOR":"",e.instancingMorph?"#define USE_INSTANCING_MORPH":"",e.useFog&&e.fog?"#define USE_FOG":"",e.useFog&&e.fogExp2?"#define FOG_EXP2":"",e.map?"#define USE_MAP":"",e.envMap?"#define USE_ENVMAP":"",e.envMap?"#define "+h:"",e.lightMap?"#define USE_LIGHTMAP":"",e.aoMap?"#define USE_AOMAP":"",e.bumpMap?"#define USE_BUMPMAP":"",e.normalMap?"#define USE_NORMALMAP":"",e.normalMapObjectSpace?"#define USE_NORMALMAP_OBJECTSPACE":"",e.normalMapTangentSpace?"#define USE_NORMALMAP_TANGENTSPACE":"",e.displacementMap?"#define USE_DISPLACEMENTMAP":"",e.emissiveMap?"#define USE_EMISSIVEMAP":"",e.anisotropy?"#define USE_ANISOTROPY":"",e.anisotropyMap?"#define USE_ANISOTROPYMAP":"",e.clearcoatMap?"#define USE_CLEARCOATMAP":"",e.clearcoatRoughnessMap?"#define USE_CLEARCOAT_ROUGHNESSMAP":"",e.clearcoatNormalMap?"#define USE_CLEARCOAT_NORMALMAP":"",e.diffuseRoughnessMap?"#define USE_DIFFUSE_ROUGHNESSMAP":"",e.iridescenceMap?"#define USE_IRIDESCENCEMAP":"",e.iridescenceThicknessMap?"#define USE_IRIDESCENCE_THICKNESSMAP":"",e.specularMap?"#define USE_SPECULARMAP":"",e.specularColorMap?"#define USE_SPECULAR_COLORMAP":"",e.specularIntensityMap?"#define USE_SPECULAR_INTENSITYMAP":"",e.roughnessMap?"#define USE_ROUGHNESSMAP":"",e.metalnessMap?"#define USE_METALNESSMAP":"",e.alphaMap?"#define USE_ALPHAMAP":"",e.alphaHash?"#define USE_ALPHAHASH":"",e.transmission?"#define USE_TRANSMISSION":"",e.transmissionMap?"#define USE_TRANSMISSIONMAP":"",e.thicknessMap?"#define USE_THICKNESSMAP":"",e.sheenColorMap?"#define USE_SHEEN_COLORMAP":"",e.sheenRoughnessMap?"#define USE_SHEEN_ROUGHNESSMAP":"",e.mapUv?"#define MAP_UV "+e.mapUv:"",e.alphaMapUv?"#define ALPHAMAP_UV "+e.alphaMapUv:"",e.lightMapUv?"#define LIGHTMAP_UV "+e.lightMapUv:"",e.aoMapUv?"#define AOMAP_UV "+e.aoMapUv:"",e.emissiveMapUv?"#define EMISSIVEMAP_UV "+e.emissiveMapUv:"",e.bumpMapUv?"#define BUMPMAP_UV "+e.bumpMapUv:"",e.normalMapUv?"#define NORMALMAP_UV "+e.normalMapUv:"",e.displacementMapUv?"#define DISPLACEMENTMAP_UV "+e.displacementMapUv:"",e.metalnessMapUv?"#define METALNESSMAP_UV "+e.metalnessMapUv:"",e.roughnessMapUv?"#define ROUGHNESSMAP_UV "+e.roughnessMapUv:"",e.anisotropyMapUv?"#define ANISOTROPYMAP_UV "+e.anisotropyMapUv:"",e.clearcoatMapUv?"#define CLEARCOATMAP_UV "+e.clearcoatMapUv:"",e.clearcoatNormalMapUv?"#define CLEARCOAT_NORMALMAP_UV "+e.clearcoatNormalMapUv:"",e.clearcoatRoughnessMapUv?"#define CLEARCOAT_ROUGHNESSMAP_UV "+e.clearcoatRoughnessMapUv:"",e.diffuseRoughnessMapUv?"#define DIFFUSE_ROUGHNESSMAP_UV "+e.diffuseRoughnessMapUv:"",e.iridescenceMapUv?"#define IRIDESCENCEMAP_UV "+e.iridescenceMapUv:"",e.iridescenceThicknessMapUv?"#define IRIDESCENCE_THICKNESSMAP_UV "+e.iridescenceThicknessMapUv:"",e.sheenColorMapUv?"#define SHEEN_COLORMAP_UV "+e.sheenColorMapUv:"",e.sheenRoughnessMapUv?"#define SHEEN_ROUGHNESSMAP_UV "+e.sheenRoughnessMapUv:"",e.specularMapUv?"#define SPECULARMAP_UV "+e.specularMapUv:"",e.specularColorMapUv?"#define SPECULAR_COLORMAP_UV "+e.specularColorMapUv:"",e.specularIntensityMapUv?"#define SPECULAR_INTENSITYMAP_UV "+e.specularIntensityMapUv:"",e.transmissionMapUv?"#define TRANSMISSIONMAP_UV "+e.transmissionMapUv:"",e.thicknessMapUv?"#define THICKNESSMAP_UV "+e.thicknessMapUv:"",e.vertexTangents&&e.flatShading===!1?"#define USE_TANGENT":"",e.vertexNormals?"#define HAS_NORMAL":"",e.vertexColors?"#define USE_COLOR":"",e.vertexAlphas?"#define USE_COLOR_ALPHA":"",e.vertexUv1s?"#define USE_UV1":"",e.vertexUv2s?"#define USE_UV2":"",e.vertexUv3s?"#define USE_UV3":"",e.pointsUvs?"#define USE_POINTS_UV":"",e.flatShading?"#define FLAT_SHADED":"",e.skinning?"#define USE_SKINNING":"",e.morphTargets?"#define USE_MORPHTARGETS":"",e.morphNormals&&e.flatShading===!1?"#define USE_MORPHNORMALS":"",e.morphColors?"#define USE_MORPHCOLORS":"",e.morphTargetsCount>0?"#define MORPHTARGETS_TEXTURE_STRIDE "+e.morphTextureStride:"",e.morphTargetsCount>0?"#define MORPHTARGETS_COUNT "+e.morphTargetsCount:"",e.doubleSided?"#define DOUBLE_SIDED":"",e.flipSided?"#define FLIP_SIDED":"",e.shadowMapEnabled?"#define USE_SHADOWMAP":"",e.shadowMapEnabled?"#define "+l:"",e.sizeAttenuation?"#define USE_SIZEATTENUATION":"",e.logarithmicDepthBuffer?"#define USE_LOGARITHMIC_DEPTH_BUFFER":"",e.reversedDepthBuffer?"#define USE_REVERSED_DEPTH_BUFFER":"","uniform mat4 modelMatrix;","uniform mat4 modelViewMatrix;","uniform mat4 projectionMatrix;","uniform mat4 viewMatrix;","uniform mat3 normalMatrix;","uniform vec3 cameraPosition;","uniform bool isOrthographic;","#ifdef USE_INSTANCING","	attribute mat4 instanceMatrix;","#endif","#ifdef USE_INSTANCING_COLOR","	attribute vec3 instanceColor;","#endif","#ifdef USE_INSTANCING_MORPH","	uniform sampler2D morphTexture;","#endif","attribute vec3 position;","attribute vec3 normal;","attribute vec2 uv;","#ifdef USE_UV1","	attribute vec2 uv1;","#endif","#ifdef USE_UV2","	attribute vec2 uv2;","#endif","#ifdef USE_UV3","	attribute vec2 uv3;","#endif","#ifdef USE_TANGENT","	attribute vec4 tangent;","#endif","#if defined( USE_COLOR_ALPHA )","	attribute vec4 color;","#elif defined( USE_COLOR )","	attribute vec3 color;","#endif","#ifdef USE_SKINNING","	attribute vec4 skinIndex;","	attribute vec4 skinWeight;","#endif",`
`].filter(ha).join(`
`),m=[nf(e),"#define SHADER_TYPE "+e.shaderType,"#define SHADER_NAME "+e.shaderName,p,e.useFog&&e.fog?"#define USE_FOG":"",e.useFog&&e.fogExp2?"#define FOG_EXP2":"",e.alphaToCoverage?"#define ALPHA_TO_COVERAGE":"",e.map?"#define USE_MAP":"",e.matcap?"#define USE_MATCAP":"",e.envMap?"#define USE_ENVMAP":"",e.envMap?"#define "+c:"",e.envMap?"#define "+h:"",e.envMap?"#define "+d:"",e.envMapPMREM?"#define ENVMAP_MAX_LOD "+e.envMapMaxLod+".0":"",e.envMapPMREM?"#define ENVMAP_SIZE "+e.envMapSize+".0":"",e.lightMap?"#define USE_LIGHTMAP":"",e.aoMap?"#define USE_AOMAP":"",e.bumpMap?"#define USE_BUMPMAP":"",e.normalMap?"#define USE_NORMALMAP":"",e.normalMapObjectSpace?"#define USE_NORMALMAP_OBJECTSPACE":"",e.normalMapTangentSpace?"#define USE_NORMALMAP_TANGENTSPACE":"",e.packedNormalMap?"#define USE_PACKED_NORMALMAP":"",e.emissiveMap?"#define USE_EMISSIVEMAP":"",e.anisotropy?"#define USE_ANISOTROPY":"",e.anisotropyMap?"#define USE_ANISOTROPYMAP":"",e.clearcoat?"#define USE_CLEARCOAT":"",e.clearcoatMap?"#define USE_CLEARCOATMAP":"",e.clearcoatRoughnessMap?"#define USE_CLEARCOAT_ROUGHNESSMAP":"",e.clearcoatNormalMap?"#define USE_CLEARCOAT_NORMALMAP":"",e.diffuseRoughness?"#define USE_DIFFUSE_ROUGHNESS":"",e.diffuseRoughnessMap?"#define USE_DIFFUSE_ROUGHNESSMAP":"",e.dispersion?"#define USE_DISPERSION":"",e.retroreflection?"#define USE_RETROREFLECTION":"",e.iridescence?"#define USE_IRIDESCENCE":"",e.iridescenceMap?"#define USE_IRIDESCENCEMAP":"",e.iridescenceThicknessMap?"#define USE_IRIDESCENCE_THICKNESSMAP":"",e.specularMap?"#define USE_SPECULARMAP":"",e.specularColorMap?"#define USE_SPECULAR_COLORMAP":"",e.specularIntensityMap?"#define USE_SPECULAR_INTENSITYMAP":"",e.roughnessMap?"#define USE_ROUGHNESSMAP":"",e.metalnessMap?"#define USE_METALNESSMAP":"",e.alphaMap?"#define USE_ALPHAMAP":"",e.alphaTest?"#define USE_ALPHATEST":"",e.alphaHash?"#define USE_ALPHAHASH":"",e.sheen?"#define USE_SHEEN":"",e.sheenColorMap?"#define USE_SHEEN_COLORMAP":"",e.sheenRoughnessMap?"#define USE_SHEEN_ROUGHNESSMAP":"",e.transmission?"#define USE_TRANSMISSION":"",e.transmissionMap?"#define USE_TRANSMISSIONMAP":"",e.thicknessMap?"#define USE_THICKNESSMAP":"",e.vertexTangents&&e.flatShading===!1?"#define USE_TANGENT":"",e.vertexColors||e.instancingColor?"#define USE_COLOR":"",e.vertexAlphas||e.batchingColor?"#define USE_COLOR_ALPHA":"",e.vertexUv1s?"#define USE_UV1":"",e.vertexUv2s?"#define USE_UV2":"",e.vertexUv3s?"#define USE_UV3":"",e.pointsUvs?"#define USE_POINTS_UV":"",e.gradientMap?"#define USE_GRADIENTMAP":"",e.flatShading?"#define FLAT_SHADED":"",e.doubleSided?"#define DOUBLE_SIDED":"",e.flipSided?"#define FLIP_SIDED":"",e.shadowMapEnabled?"#define USE_SHADOWMAP":"",e.shadowMapEnabled?"#define "+l:"",e.premultipliedAlpha?"#define PREMULTIPLIED_ALPHA":"",e.decodeVideoTexture?"#define DECODE_VIDEO_TEXTURE":"",e.decodeVideoTextureEmissive?"#define DECODE_VIDEO_TEXTURE_EMISSIVE":"",e.logarithmicDepthBuffer?"#define USE_LOGARITHMIC_DEPTH_BUFFER":"",e.reversedDepthBuffer?"#define USE_REVERSED_DEPTH_BUFFER":"","uniform mat4 viewMatrix;","uniform vec3 cameraPosition;","uniform bool isOrthographic;",e.toneMapping!==zn?"#define TONE_MAPPING":"",e.toneMapping!==zn?he.tonemapping_pars_fragment:"",e.toneMapping!==zn?Rx("toneMapping",e.toneMapping):"",e.dithering?"#define DITHERING":"",e.opaque?"#define OPAQUE":"",he.colorspace_pars_fragment,Ex("linearToOutputTexel",e.outputColorSpace),Ix(),e.useDepthPacking?"#define DEPTH_PACKING "+e.depthPacking:"",`
`].filter(ha).join(`
`)),a=Ih(a),a=jd(a,e),a=tf(a,e),o=Ih(o),o=jd(o,e),o=tf(o,e),a=ef(a),o=ef(o),e.isRawShaderMaterial!==!0&&(_=`#version 300 es
`,v=[u,"#define attribute in","#define varying out","#define texture2D texture"].join(`
`)+`
`+v,m=["#define varying in",e.glslVersion===gh?"":"layout(location = 0) out highp vec4 pc_fragColor;",e.glslVersion===gh?"":"#define gl_FragColor pc_fragColor","#define gl_FragDepthEXT gl_FragDepth","#define texture2D texture","#define textureCube texture","#define texture2DProj textureProj","#define texture2DLodEXT textureLod","#define texture2DProjLodEXT textureProjLod","#define textureCubeLodEXT textureLod","#define texture2DGradEXT textureGrad","#define texture2DProjGradEXT textureProjGrad","#define textureCubeGradEXT textureGrad"].join(`
`)+`
`+m);let b=_+v+a,C=_+m+o,T=$d(s,s.VERTEX_SHADER,b),A=$d(s,s.FRAGMENT_SHADER,C);s.attachShader(g,T),s.attachShader(g,A),e.index0AttributeName!==void 0?s.bindAttribLocation(g,0,e.index0AttributeName):e.hasPositionAttribute===!0&&s.bindAttribLocation(g,0,"position"),s.linkProgram(g);function S(P){if(n.debug.checkShaderErrors){let B=s.getProgramInfoLog(g)||"",V=s.getShaderInfoLog(T)||"",F=s.getShaderInfoLog(A)||"",W=B.trim(),q=V.trim(),nt=F.trim(),X=!0,lt=!0;if(s.getProgramParameter(g,s.LINK_STATUS)===!1)if(X=!1,typeof n.debug.onShaderError=="function")n.debug.onShaderError(s,g,T,A);else{let Q=Qd(s,T,"vertex"),rt=Qd(s,A,"fragment");Kt("WebGLProgram: Shader Error "+s.getError()+" - VALIDATE_STATUS "+s.getProgramParameter(g,s.VALIDATE_STATUS)+`

Material Name: `+P.name+`
Material Type: `+P.type+`

Program Info Log: `+W+`
`+Q+`
`+rt)}else W!==""?Jt("WebGLProgram: Program Info Log:",W):(q===""||nt==="")&&(lt=!1);lt&&(P.diagnostics={runnable:X,programLog:W,vertexShader:{log:q,prefix:v},fragmentShader:{log:nt,prefix:m}})}s.deleteShader(T),s.deleteShader(A),x=new ar(s,g),w=Dx(s,g)}let x;this.getUniforms=function(){return x===void 0&&S(this),x};let w;this.getAttributes=function(){return w===void 0&&S(this),w};let N=e.rendererExtensionParallelShaderCompile===!1;return this.isReady=function(){return N===!1&&(N=s.getProgramParameter(g,bx)),N},this.destroy=function(){i.releaseStatesOfProgram(this),s.deleteProgram(g),this.program=void 0},this.type=e.shaderType,this.name=e.shaderName,this.id=Tx++,this.cacheKey=t,this.usedTimes=1,this.program=g,this.vertexShader=T,this.fragmentShader=A,this}var Xx=0,Ph=class{constructor(){this.shaderCache=new Map,this.materialCache=new Map}update(t,e,i){let s=this._getShaderCacheForMaterial(t);return s.has(e)===!1&&(s.add(e),e.usedTimes++),s.has(i)===!1&&(s.add(i),i.usedTimes++),this}remove(t){let e=this.materialCache.get(t);for(let i of e)i.usedTimes--,i.usedTimes===0&&this.shaderCache.delete(i.code);return this.materialCache.delete(t),this}getVertexShaderStage(t){return this._getShaderStage(t.vertexShader)}getFragmentShaderStage(t){return this._getShaderStage(t.fragmentShader)}dispose(){this.shaderCache.clear(),this.materialCache.clear()}_getShaderCacheForMaterial(t){let e=this.materialCache,i=e.get(t);return i===void 0&&(i=new Set,e.set(t,i)),i}_getShaderStage(t){let e=this.shaderCache,i=e.get(t);return i===void 0&&(i=new Lh(t),e.set(t,i)),i}},Lh=class{constructor(t){this.id=Xx++,this.code=t,this.usedTimes=0}};function qx(n){return n===Ki||n===oa||n===la}function Yx(n,t,e,i,s,r){let a=new Lr,o=new Ph,l=new Set,c=[],h=new Map,d=i.logarithmicDepthBuffer,u={MeshDepthMaterial:"depth",MeshDistanceMaterial:"distance",MeshNormalMaterial:"normal",MeshBasicMaterial:"basic",MeshLambertMaterial:"lambert",MeshPhongMaterial:"phong",MeshToonMaterial:"toon",MeshStandardMaterial:"physical",MeshPhysicalMaterial:"physical",MeshMatcapMaterial:"matcap",LineBasicMaterial:"basic",LineDashedMaterial:"dashed",PointsMaterial:"points",ShadowMaterial:"shadow",SpriteMaterial:"sprite"};function p(x){return l.add(x),x===0?"uv":`uv${x}`}function g(x,w,N,P,B,V){let F=P.fog,W=B.geometry,q=x.isMeshStandardMaterial||x.isMeshLambertMaterial||x.isMeshPhongMaterial?P.environment:null,nt=x.isMeshStandardMaterial||x.isMeshLambertMaterial&&!x.envMap||x.isMeshPhongMaterial&&!x.envMap,X=t.get(x.envMap||q,nt),lt=u[x.type],Q=i.precision;x.precision!==null&&(Q=i.getMaxPrecision(x.precision),Q!==x.precision&&Jt("WebGLProgram.getParameters:",x.precision,"not supported, using",Q,"instead."));let rt=W.morphAttributes.position||W.morphAttributes.normal||W.morphAttributes.color,bt=rt!==void 0?rt.length:0,Pt=0;W.morphAttributes.position!==void 0&&(Pt=1),W.morphAttributes.normal!==void 0&&(Pt=2),W.morphAttributes.color!==void 0&&(Pt=3);let Ht,it,Et,Ft;if(lt){let gt=di[lt];Ht=gt.vertexShader,it=gt.fragmentShader}else{Ht=x.vertexShader,it=x.fragmentShader;let gt=o.getVertexShaderStage(x),ee=o.getFragmentShaderStage(x);o.update(x,gt,ee),Et=gt.id,Ft=ee.id}let Wt=n.getRenderTarget(),Mt=n.state.buffers.depth.getReversed(),Gt=B.isInstancedMesh===!0,Ae=B.isBatchedMesh===!0,qt=!!x.map,ne=!!x.matcap,ie=!!X,at=ie&&X.isPMREMTexture===!0,Tt=!!x.aoMap,pt=!!x.lightMap,Nt=!!x.bumpMap&&x.wireframe===!1,St=!!x.normalMap,Yt=!!x.displacementMap,Ut=!!x.emissiveMap,Qt=!!x.metalnessMap,ce=!!x.roughnessMap,le=x.anisotropy>0,O=x.clearcoat>0,Ne=x.diffuseRoughness>0,jt=x.dispersion>0,Se=x.retroreflectivity>0,mt=x.iridescence>0,Ue=x.sheen>0,H=x.transmission>0,ht=le&&!!x.anisotropyMap,E=O&&!!x.clearcoatMap,M=O&&!!x.clearcoatNormalMap,k=O&&!!x.clearcoatRoughnessMap,st=Ne&&!!x.diffuseRoughnessMap,j=mt&&!!x.iridescenceMap,yt=mt&&!!x.iridescenceThicknessMap,vt=Ue&&!!x.sheenColorMap,tt=Ue&&!!x.sheenRoughnessMap,K=!!x.specularMap,_t=!!x.specularColorMap,Ct=!!x.specularIntensityMap,D=H&&!!x.transmissionMap,J=H&&!!x.thicknessMap,ct=!!x.gradientMap,ut=!!x.alphaMap,wt=x.alphaTest>0,Rt=!!x.alphaHash,Xt=!!x.extensions,dt=zn;x.toneMapped&&(Wt===null||Wt.isXRRenderTarget===!0)&&(dt=n.toneMapping);let se=at?X.isCompressedCubeTexture?X.image[0].mipmaps:X.mipmaps:null,kt={shaderID:lt,shaderType:x.type,shaderName:x.name,vertexShader:Ht,fragmentShader:it,defines:x.defines,customVertexShaderID:Et,customFragmentShaderID:Ft,isRawShaderMaterial:x.isRawShaderMaterial===!0,glslVersion:x.glslVersion,precision:Q,batching:Ae,batchingColor:Ae&&B._colorsTexture!==null,instancing:Gt,instancingColor:Gt&&B.instanceColor!==null,instancingMorph:Gt&&B.morphTexture!==null,outputColorSpace:Wt===null?n.outputColorSpace:Wt.isXRRenderTarget===!0?Wt.texture.colorSpace:ye.workingColorSpace,alphaToCoverage:!!x.alphaToCoverage,map:qt,matcap:ne,envMap:ie,envMapMode:ie&&X.mapping,envMapPMREM:at,envMapMaxLod:at?se.length-1:null,envMapSize:at?se[0].width:null,aoMap:Tt,lightMap:pt,bumpMap:Nt,normalMap:St,displacementMap:Yt,emissiveMap:Ut,normalMapObjectSpace:St&&x.normalMapType===yd,normalMapTangentSpace:St&&x.normalMapType===Il,packedNormalMap:St&&x.normalMapType===Il&&qx(x.normalMap.format),metalnessMap:Qt,roughnessMap:ce,anisotropy:le,anisotropyMap:ht,clearcoat:O,clearcoatMap:E,clearcoatNormalMap:M,clearcoatRoughnessMap:k,diffuseRoughness:Ne,diffuseRoughnessMap:st,dispersion:jt,retroreflection:Se,iridescence:mt,iridescenceMap:j,iridescenceThicknessMap:yt,sheen:Ue,sheenColorMap:vt,sheenRoughnessMap:tt,specularMap:K,specularColorMap:_t,specularIntensityMap:Ct,transmission:H,transmissionMap:D,thicknessMap:J,gradientMap:ct,opaque:x.transparent===!1&&x.blending===ir&&x.alphaToCoverage===!1,alphaMap:ut,alphaTest:wt,alphaHash:Rt,combine:x.combine,mapUv:qt&&p(x.map.channel),aoMapUv:Tt&&p(x.aoMap.channel),lightMapUv:pt&&p(x.lightMap.channel),bumpMapUv:Nt&&p(x.bumpMap.channel),normalMapUv:St&&p(x.normalMap.channel),displacementMapUv:Yt&&p(x.displacementMap.channel),emissiveMapUv:Ut&&p(x.emissiveMap.channel),metalnessMapUv:Qt&&p(x.metalnessMap.channel),roughnessMapUv:ce&&p(x.roughnessMap.channel),anisotropyMapUv:ht&&p(x.anisotropyMap.channel),clearcoatMapUv:E&&p(x.clearcoatMap.channel),clearcoatNormalMapUv:M&&p(x.clearcoatNormalMap.channel),clearcoatRoughnessMapUv:k&&p(x.clearcoatRoughnessMap.channel),diffuseRoughnessMapUv:st&&p(x.diffuseRoughnessMap.channel),iridescenceMapUv:j&&p(x.iridescenceMap.channel),iridescenceThicknessMapUv:yt&&p(x.iridescenceThicknessMap.channel),sheenColorMapUv:vt&&p(x.sheenColorMap.channel),sheenRoughnessMapUv:tt&&p(x.sheenRoughnessMap.channel),specularMapUv:K&&p(x.specularMap.channel),specularColorMapUv:_t&&p(x.specularColorMap.channel),specularIntensityMapUv:Ct&&p(x.specularIntensityMap.channel),transmissionMapUv:D&&p(x.transmissionMap.channel),thicknessMapUv:J&&p(x.thicknessMap.channel),alphaMapUv:ut&&p(x.alphaMap.channel),vertexTangents:!!W.attributes.tangent&&(St||le),vertexNormals:!!W.attributes.normal,vertexColors:x.vertexColors,vertexAlphas:x.vertexColors===!0&&!!W.attributes.color&&W.attributes.color.itemSize===4,pointsUvs:B.isPoints===!0&&!!W.attributes.uv&&(qt||ut),fog:!!F,useFog:x.fog===!0,fogExp2:!!F&&F.isFogExp2,flatShading:x.wireframe===!1&&(x.flatShading===!0||W.attributes.normal===void 0&&St===!1&&(x.isMeshLambertMaterial||x.isMeshPhongMaterial||x.isMeshStandardMaterial||x.isMeshPhysicalMaterial)),sizeAttenuation:x.sizeAttenuation===!0,logarithmicDepthBuffer:d,reversedDepthBuffer:Mt,skinning:B.isSkinnedMesh===!0,hasPositionAttribute:W.attributes.position!==void 0,morphTargets:W.morphAttributes.position!==void 0,morphNormals:W.morphAttributes.normal!==void 0,morphColors:W.morphAttributes.color!==void 0,morphTargetsCount:bt,morphTextureStride:Pt,numSunLights:w.sun.length,numDirLights:w.directional.length,numPointLights:w.point.length,numSpotLights:w.spot.length,numSpotLightMaps:w.spotLightMap.length,numRectAreaLights:w.rectArea.length,numHemiLights:w.hemi.length,numSunLightShadows:w.sunShadowMap.length,numDirLightShadows:w.directionalShadowMap.length,numPointLightShadows:w.pointShadowMap.length,numSpotLightShadows:w.spotShadowMap.length,numSpotLightShadowsWithMaps:w.numSpotLightShadowsWithMaps,numLightProbeGrids:V.filter(gt=>gt.texture!==null).length,numClippingPlanes:r.numPlanes,numClipIntersection:r.numIntersection,dithering:x.dithering,shadowMapEnabled:n.shadowMap.enabled&&N.length>0,shadowMapType:n.shadowMap.type,toneMapping:dt,decodeVideoTexture:qt&&x.map.isVideoTexture===!0&&ye.getTransfer(x.map.colorSpace)===Le,decodeVideoTextureEmissive:Ut&&x.emissiveMap.isVideoTexture===!0&&ye.getTransfer(x.emissiveMap.colorSpace)===Le,premultipliedAlpha:x.premultipliedAlpha,doubleSided:x.side===Sn,flipSided:x.side===rn,useDepthPacking:x.depthPacking>=0,depthPacking:x.depthPacking||0,index0AttributeName:x.index0AttributeName,extensionClipCullDistance:Xt&&x.extensions.clipCullDistance===!0&&e.has("WEBGL_clip_cull_distance"),extensionMultiDraw:(Xt&&x.extensions.multiDraw===!0||Ae)&&e.has("WEBGL_multi_draw"),rendererExtensionParallelShaderCompile:e.has("KHR_parallel_shader_compile"),customProgramCacheKey:x.customProgramCacheKey()};return kt.vertexUv1s=l.has(1),kt.vertexUv2s=l.has(2),kt.vertexUv3s=l.has(3),l.clear(),kt}function v(x){let w=[];if(x.shaderID?w.push(x.shaderID):(w.push(x.customVertexShaderID),w.push(x.customFragmentShaderID)),x.defines!==void 0)for(let N in x.defines)w.push(N),w.push(x.defines[N]);return x.isRawShaderMaterial===!1&&(m(w,x),_(w,x)),w.push(x.customProgramCacheKey),w.join()}function m(x,w){x.push(w.precision),x.push(w.outputColorSpace),x.push(w.envMapMode),x.push(w.envMapPMREM),x.push(w.envMapMaxLod),x.push(w.envMapSize),x.push(w.mapUv),x.push(w.alphaMapUv),x.push(w.lightMapUv),x.push(w.aoMapUv),x.push(w.bumpMapUv),x.push(w.normalMapUv),x.push(w.displacementMapUv),x.push(w.emissiveMapUv),x.push(w.metalnessMapUv),x.push(w.roughnessMapUv),x.push(w.anisotropyMapUv),x.push(w.clearcoatMapUv),x.push(w.clearcoatNormalMapUv),x.push(w.clearcoatRoughnessMapUv),x.push(w.diffuseRoughnessMapUv),x.push(w.iridescenceMapUv),x.push(w.iridescenceThicknessMapUv),x.push(w.sheenColorMapUv),x.push(w.sheenRoughnessMapUv),x.push(w.specularMapUv),x.push(w.specularColorMapUv),x.push(w.specularIntensityMapUv),x.push(w.transmissionMapUv),x.push(w.thicknessMapUv),x.push(w.combine),x.push(w.fogExp2),x.push(w.sizeAttenuation),x.push(w.morphTargetsCount),x.push(w.numSunLights),x.push(w.numDirLights),x.push(w.numPointLights),x.push(w.numSpotLights),x.push(w.numSpotLightMaps),x.push(w.numHemiLights),x.push(w.numRectAreaLights),x.push(w.numSunLightShadows),x.push(w.numDirLightShadows),x.push(w.numPointLightShadows),x.push(w.numSpotLightShadows),x.push(w.numSpotLightShadowsWithMaps),x.push(w.numLightProbeGrids),x.push(w.shadowMapType),x.push(w.toneMapping),x.push(w.numClippingPlanes),x.push(w.numClipIntersection),x.push(w.depthPacking)}function _(x,w){a.disableAll(),w.instancing&&a.enable(0),w.instancingColor&&a.enable(1),w.instancingMorph&&a.enable(2),w.matcap&&a.enable(3),w.envMap&&a.enable(4),w.normalMapObjectSpace&&a.enable(5),w.normalMapTangentSpace&&a.enable(6),w.clearcoat&&a.enable(7),w.iridescence&&a.enable(8),w.alphaTest&&a.enable(9),w.vertexColors&&a.enable(10),w.vertexAlphas&&a.enable(11),w.vertexUv1s&&a.enable(12),w.vertexUv2s&&a.enable(13),w.vertexUv3s&&a.enable(14),w.vertexTangents&&a.enable(15),w.anisotropy&&a.enable(16),w.alphaHash&&a.enable(17),w.batching&&a.enable(18),w.dispersion&&a.enable(19),w.retroreflection&&a.enable(24),w.diffuseRoughness&&a.enable(25),w.batchingColor&&a.enable(20),w.gradientMap&&a.enable(21),w.packedNormalMap&&a.enable(22),w.vertexNormals&&a.enable(23),x.push(a.mask),a.disableAll(),w.fog&&a.enable(0),w.useFog&&a.enable(1),w.flatShading&&a.enable(2),w.logarithmicDepthBuffer&&a.enable(3),w.reversedDepthBuffer&&a.enable(4),w.skinning&&a.enable(5),w.morphTargets&&a.enable(6),w.morphNormals&&a.enable(7),w.morphColors&&a.enable(8),w.premultipliedAlpha&&a.enable(9),w.shadowMapEnabled&&a.enable(10),w.doubleSided&&a.enable(11),w.flipSided&&a.enable(12),w.useDepthPacking&&a.enable(13),w.dithering&&a.enable(14),w.transmission&&a.enable(15),w.sheen&&a.enable(16),w.opaque&&a.enable(17),w.pointsUvs&&a.enable(18),w.decodeVideoTexture&&a.enable(19),w.decodeVideoTextureEmissive&&a.enable(20),w.alphaToCoverage&&a.enable(21),w.numLightProbeGrids>0&&a.enable(22),w.hasPositionAttribute&&a.enable(23),x.push(a.mask)}function b(x){let w=u[x.type],N;if(w){let P=di[w];N=Od.clone(P.uniforms)}else N=x.uniforms;return N}function C(x,w){let N=h.get(w);return N!==void 0?++N.usedTimes:(N=new Wx(n,w,x,s),c.push(N),h.set(w,N)),N}function T(x){if(--x.usedTimes===0){let w=c.indexOf(x);c[w]=c[c.length-1],c.pop(),h.delete(x.cacheKey),x.destroy()}}function A(x){o.remove(x)}function S(){o.dispose()}return{getParameters:g,getProgramCacheKey:v,getUniforms:b,acquireProgram:C,releaseProgram:T,releaseShaderCache:A,programs:c,dispose:S}}function Zx(){let n=new WeakMap;function t(a){return n.has(a)}function e(a){let o=n.get(a);return o===void 0&&(o={},n.set(a,o)),o}function i(a){n.delete(a)}function s(a,o,l){n.get(a)[o]=l}function r(){n=new WeakMap}return{has:t,get:e,remove:i,update:s,dispose:r}}function Kx(n,t){return n.groupOrder!==t.groupOrder?n.groupOrder-t.groupOrder:n.renderOrder!==t.renderOrder?n.renderOrder-t.renderOrder:n.material.id!==t.material.id?n.material.id-t.material.id:n.materialVariant!==t.materialVariant?n.materialVariant-t.materialVariant:n.z!==t.z?n.z-t.z:n.id-t.id}function sf(n,t){return n.groupOrder!==t.groupOrder?n.groupOrder-t.groupOrder:n.renderOrder!==t.renderOrder?n.renderOrder-t.renderOrder:n.z!==t.z?t.z-n.z:n.id-t.id}function rf(){let n=[],t=0,e=[],i=[],s=[];function r(){t=0,e.length=0,i.length=0,s.length=0}function a(u){let p=0;return u.isInstancedMesh&&(p+=2),u.isSkinnedMesh&&(p+=1),p}function o(u,p,g,v,m,_){let b=n[t];return b===void 0?(b={id:u.id,object:u,geometry:p,material:g,materialVariant:a(u),groupOrder:v,renderOrder:u.renderOrder,z:m,group:_},n[t]=b):(b.id=u.id,b.object=u,b.geometry=p,b.material=g,b.materialVariant=a(u),b.groupOrder=v,b.renderOrder=u.renderOrder,b.z=m,b.group=_),t++,b}function l(u,p,g,v,m,_,b){b.reversedDepth===!0&&(m=-m);let C=o(u,p,g,v,m,_);g.transmission>0?i.push(C):g.transparent===!0?s.push(C):e.push(C)}function c(u,p,g,v,m,_){let b=o(u,p,g,v,m,_);g.transmission>0?i.unshift(b):g.transparent===!0?s.unshift(b):e.unshift(b)}function h(u,p){e.length>1&&e.sort(u||Kx),i.length>1&&i.sort(p||sf),s.length>1&&s.sort(p||sf)}function d(){for(let u=t,p=n.length;u<p;u++){let g=n[u];if(g.id===null)break;g.id=null,g.object=null,g.geometry=null,g.material=null,g.group=null}}return{opaque:e,transmissive:i,transparent:s,init:r,push:l,unshift:c,finish:d,sort:h}}function $x(){let n=new WeakMap;function t(i,s){let r=n.get(i),a;return r===void 0?(a=new rf,n.set(i,[a])):s>=r.length?(a=new rf,r.push(a)):a=r[s],a}function e(){n=new WeakMap}return{get:t,dispose:e}}function Jx(){let n={};return{get:function(t){if(n[t.id]!==void 0)return n[t.id];let e;switch(t.type){case"SunLight":case"DirectionalLight":e={direction:new U,color:new ae};break;case"SpotLight":e={position:new U,direction:new U,color:new ae,distance:0,coneCos:0,penumbraCos:0,decay:0};break;case"PointLight":e={position:new U,color:new ae,distance:0,decay:0};break;case"HemisphereLight":e={direction:new U,skyColor:new ae,groundColor:new ae};break;case"RectAreaLight":e={color:new ae,position:new U,halfWidth:new U,halfHeight:new U};break}return n[t.id]=e,e}}}function Qx(){let n={};return{get:function(t){if(n[t.id]!==void 0)return n[t.id];let e;switch(t.type){case"SunLight":case"DirectionalLight":e={shadowIntensity:1,shadowBias:0,shadowNormalBias:0,shadowRadius:1,shadowMapSize:new ft};break;case"SpotLight":e={shadowIntensity:1,shadowBias:0,shadowNormalBias:0,shadowRadius:1,shadowMapSize:new ft};break;case"PointLight":e={shadowIntensity:1,shadowBias:0,shadowNormalBias:0,shadowRadius:1,shadowMapSize:new ft,shadowCameraNear:1,shadowCameraFar:1e3};break}return n[t.id]=e,e}}}var jx=0;function tv(n,t){return(t.castShadow?2:0)-(n.castShadow?2:0)+(t.map?1:0)-(n.map?1:0)}function ev(n){let t=new Jx,e=Qx(),i={version:0,hash:{sunLength:-1,directionalLength:-1,pointLength:-1,spotLength:-1,rectAreaLength:-1,hemiLength:-1,numSunShadows:-1,numDirectionalShadows:-1,numPointShadows:-1,numSpotShadows:-1,numSpotMaps:-1},ambient:[0,0,0],sun:[],sunShadow:[],sunShadowMap:[],sunShadowMatrix:[],sunShadowCascade:[],directional:[],directionalShadow:[],directionalShadowMap:[],directionalShadowMatrix:[],spot:[],spotLightMap:[],spotShadow:[],spotShadowMap:[],spotLightMatrix:[],rectArea:[],rectAreaLTC1:null,rectAreaLTC2:null,point:[],pointShadow:[],pointShadowMap:[],pointShadowMatrix:[],hemi:[],numSpotLightShadowsWithMaps:0},s=new U,r=new ge,a=new ge;function o(c){let h=0,d=0,u=0,p=0,g=0,v=0,m=0,_=0,b=0,C=0,T=0,A=0,S=0,x=0,w=0,N=0;c.sort(tv);for(let B=0,V=c.length;B<V;B++){let F=c[B],W=F.color,q=F.intensity,nt=F.distance,X=null;if(F.shadow&&F.shadow.map&&(F.shadow.map.texture.format===Ki?X=F.shadow.map.texture:X=F.shadow.map.depthTexture||F.shadow.map.texture),F.isAmbientLight)h+=W.r*q,d+=W.g*q,u+=W.b*q;else if(F.isSunLight){let lt=t.get(F);if(lt.color.copy(F.color).multiplyScalar(F.intensity),F.castShadow){let Q=F.shadow,rt=e.get(F);rt.shadowIntensity=Q.intensity,rt.shadowBias=Q.bias,rt.shadowNormalBias=Q.normalBias,rt.shadowRadius=Q.radius,rt.shadowMapSize.copy(Q.mapSize).multiply(Q.getFrameExtents()),i.sunShadow[g]=rt,i.sunShadowMap[g]=X;let bt=Q.getViewportCount();for(let Pt=0;Pt<bt;Pt++)i.sunShadowMatrix[v+Pt]=Q.getMatrix(Pt),i.sunShadowCascade[v+Pt]=Q._cascadeData[Pt];v+=bt,g++}i.sun[p]=lt,p++}else if(F.isDirectionalLight){let lt=t.get(F);if(lt.color.copy(F.color).multiplyScalar(F.intensity),F.castShadow){let Q=F.shadow,rt=e.get(F);rt.shadowIntensity=Q.intensity,rt.shadowBias=Q.bias,rt.shadowNormalBias=Q.normalBias,rt.shadowRadius=Q.radius,rt.shadowMapSize=Q.mapSize,i.directionalShadow[m]=rt,i.directionalShadowMap[m]=X,i.directionalShadowMatrix[m]=F.shadow.matrix,A++}i.directional[m]=lt,m++}else if(F.isSpotLight){let lt=t.get(F);lt.position.setFromMatrixPosition(F.matrixWorld),lt.color.copy(W).multiplyScalar(q),lt.distance=nt,lt.coneCos=Math.cos(F.angle),lt.penumbraCos=Math.cos(F.angle*(1-F.penumbra)),lt.decay=F.decay,i.spot[b]=lt;let Q=F.shadow;if(F.map&&(i.spotLightMap[w]=F.map,w++,Q.updateMatrices(F),F.castShadow&&N++),i.spotLightMatrix[b]=Q.matrix,F.castShadow){let rt=e.get(F);rt.shadowIntensity=Q.intensity,rt.shadowBias=Q.bias,rt.shadowNormalBias=Q.normalBias,rt.shadowRadius=Q.radius,rt.shadowMapSize=Q.mapSize,i.spotShadow[b]=rt,i.spotShadowMap[b]=X,x++}b++}else if(F.isRectAreaLight){let lt=t.get(F);lt.color.copy(W).multiplyScalar(q),lt.halfWidth.set(F.width*.5,0,0),lt.halfHeight.set(0,F.height*.5,0),i.rectArea[C]=lt,C++}else if(F.isPointLight){let lt=t.get(F);if(lt.color.copy(F.color).multiplyScalar(F.intensity),lt.distance=F.distance,lt.decay=F.decay,F.castShadow){let Q=F.shadow,rt=e.get(F);rt.shadowIntensity=Q.intensity,rt.shadowBias=Q.bias,rt.shadowNormalBias=Q.normalBias,rt.shadowRadius=Q.radius,rt.shadowMapSize=Q.mapSize,rt.shadowCameraNear=Q.camera.near,rt.shadowCameraFar=Q.camera.far,i.pointShadow[_]=rt,i.pointShadowMap[_]=X,i.pointShadowMatrix[_]=F.shadow.matrix,S++}i.point[_]=lt,_++}else if(F.isHemisphereLight){let lt=t.get(F);lt.skyColor.copy(F.color).multiplyScalar(q),lt.groundColor.copy(F.groundColor).multiplyScalar(q),i.hemi[T]=lt,T++}}C>0&&(n.has("OES_texture_float_linear")===!0?(i.rectAreaLTC1=Dt.LTC_FLOAT_1,i.rectAreaLTC2=Dt.LTC_FLOAT_2):(i.rectAreaLTC1=Dt.LTC_HALF_1,i.rectAreaLTC2=Dt.LTC_HALF_2)),i.ambient[0]=h,i.ambient[1]=d,i.ambient[2]=u;let P=i.hash;(P.sunLength!==p||P.directionalLength!==m||P.pointLength!==_||P.spotLength!==b||P.rectAreaLength!==C||P.hemiLength!==T||P.numSunShadows!==g||P.numDirectionalShadows!==A||P.numPointShadows!==S||P.numSpotShadows!==x||P.numSpotMaps!==w)&&(i.sun.length=p,i.directional.length=m,i.spot.length=b,i.rectArea.length=C,i.point.length=_,i.hemi.length=T,i.sunShadow.length=g,i.sunShadowMap.length=g,i.sunShadowMatrix.length=v,i.sunShadowCascade.length=v,i.directionalShadow.length=A,i.directionalShadowMap.length=A,i.directionalShadowMatrix.length=A,i.pointShadow.length=S,i.pointShadowMap.length=S,i.pointShadowMatrix.length=S,i.spotShadow.length=x,i.spotShadowMap.length=x,i.spotLightMatrix.length=x+w-N,i.spotLightMap.length=w,i.numSpotLightShadowsWithMaps=N,P.sunLength=p,P.directionalLength=m,P.pointLength=_,P.spotLength=b,P.rectAreaLength=C,P.hemiLength=T,P.numSunShadows=g,P.numDirectionalShadows=A,P.numPointShadows=S,P.numSpotShadows=x,P.numSpotMaps=w,i.version=jx++)}function l(c,h){let d=0,u=0,p=0,g=0,v=0,m=0,_=h.matrixWorldInverse;for(let b=0,C=c.length;b<C;b++){let T=c[b];if(T.isSunLight){let A=i.sun[d];A.direction.setFromMatrixPosition(T.matrixWorld),A.direction.transformDirection(_),d++}else if(T.isDirectionalLight){let A=i.directional[u];A.direction.setFromMatrixPosition(T.matrixWorld),s.setFromMatrixPosition(T.target.matrixWorld),A.direction.sub(s),A.direction.transformDirection(_),u++}else if(T.isSpotLight){let A=i.spot[g];A.position.setFromMatrixPosition(T.matrixWorld),A.position.applyMatrix4(_),A.direction.setFromMatrixPosition(T.matrixWorld),s.setFromMatrixPosition(T.target.matrixWorld),A.direction.sub(s),A.direction.transformDirection(_),g++}else if(T.isRectAreaLight){let A=i.rectArea[v];A.position.setFromMatrixPosition(T.matrixWorld),A.position.applyMatrix4(_),a.identity(),r.copy(T.matrixWorld),r.premultiply(_),a.extractRotation(r),A.halfWidth.set(T.width*.5,0,0),A.halfHeight.set(0,T.height*.5,0),A.halfWidth.applyMatrix4(a),A.halfHeight.applyMatrix4(a),v++}else if(T.isPointLight){let A=i.point[p];A.position.setFromMatrixPosition(T.matrixWorld),A.position.applyMatrix4(_),p++}else if(T.isHemisphereLight){let A=i.hemi[m];A.direction.setFromMatrixPosition(T.matrixWorld),A.direction.transformDirection(_),m++}}}return{setup:o,setupView:l,state:i}}function af(n){let t=new ev(n),e=[],i=[],s=[];function r(d){h.camera=d,e.length=0,i.length=0,s.length=0}function a(d){d.isLightProbeGrid?s.push(d):e.push(d)}function o(d){i.push(d)}function l(){t.setup(e),s.sort((d,u)=>d.priority-u.priority||d.id-u.id)}function c(d){t.setupView(e,d)}let h={lightsArray:e,shadowsArray:i,lightProbeGridArray:s,camera:null,lights:t,transmissionRenderTarget:{},textureUnits:0};return{init:r,state:h,setupLights:l,setupLightsView:c,pushLight:a,pushShadow:o}}function nv(n){let t=new WeakMap;function e(s,r=0){let a=t.get(s),o;return a===void 0?(o=new af(n),t.set(s,[o])):r>=a.length?(o=new af(n),a.push(o)):o=a[r],o}function i(){t=new WeakMap}return{get:e,dispose:i}}var iv=`void main() {
	gl_Position = vec4( position, 1.0 );
}`,sv=`uniform sampler2D shadow_pass;
uniform vec2 resolution;
uniform float radius;
void main() {
	const float samples = float( VSM_SAMPLES );
	float mean = 0.0;
	float squared_mean = 0.0;
	float uvStride = samples <= 1.0 ? 0.0 : 2.0 / ( samples - 1.0 );
	float uvStart = samples <= 1.0 ? 0.0 : - 1.0;
	for ( float i = 0.0; i < samples; i ++ ) {
		float uvOffset = uvStart + i * uvStride;
		#ifdef HORIZONTAL_PASS
			vec2 distribution = textureLod( shadow_pass, ( gl_FragCoord.xy + vec2( uvOffset, 0.0 ) * radius ) / resolution, 0.0 ).rg;
			mean += distribution.x;
			squared_mean += distribution.y * distribution.y + distribution.x * distribution.x;
		#else
			float depth = textureLod( shadow_pass, ( gl_FragCoord.xy + vec2( 0.0, uvOffset ) * radius ) / resolution, 0.0 ).r;
			mean += depth;
			squared_mean += depth * depth;
		#endif
	}
	mean = mean / samples;
	squared_mean = squared_mean / samples;
	float std_dev = sqrt( max( 0.0, squared_mean - mean * mean ) );
	gl_FragColor = vec4( mean, std_dev, 0.0, 1.0 );
}`,rv=[new U(1,0,0),new U(-1,0,0),new U(0,1,0),new U(0,-1,0),new U(0,0,1),new U(0,0,-1)],av=[new U(0,-1,0),new U(0,-1,0),new U(0,0,1),new U(0,0,-1),new U(0,-1,0),new U(0,-1,0)],of=new ge,ca=new U,wh=new U;function ov(n,t,e){let i=new Hi,s=new ft,r=new ft,a=new De,o=new js,l=new Lo,c={},h=e.maxTextureSize,d={[Yi]:rn,[rn]:Yi,[Sn]:Sn},u=new mn({defines:{VSM_SAMPLES:8},uniforms:{shadow_pass:{value:null},resolution:{value:new ft},radius:{value:4}},vertexShader:iv,fragmentShader:sv}),p=u.clone();p.defines.HORIZONTAL_PASS=1;let g=new Ye;g.setAttribute("position",new Ke(new Float32Array([-1,-1,.5,3,-1,.5,-1,3,.5]),3));let v=new xe(g,u),m=this;this.enabled=!1,this.autoUpdate=!0,this.needsUpdate=!1,this.type=ls;let _=this.type;this.render=function(S,x,w){if(m.enabled===!1||m.autoUpdate===!1&&m.needsUpdate===!1||S.length===0)return;this.type===Ju&&(Jt("WebGLShadowMap: PCFSoftShadowMap has been removed. Using PCFShadowMap instead."),this.type=ls);let N=n.getRenderTarget(),P=n.getActiveCubeFace(),B=n.getActiveMipmapLevel(),V=n.state;V.setBlending(cs),V.buffers.depth.getReversed()===!0?V.buffers.color.setClear(0,0,0,0):V.buffers.color.setClear(1,1,1,1),V.buffers.depth.setTest(!0),V.setScissorTest(!1);let F=_!==this.type;F&&x.traverse(function(W){W.material&&(Array.isArray(W.material)?W.material.forEach(q=>q.needsUpdate=!0):W.material.needsUpdate=!0)});for(let W=0,q=S.length;W<q;W++){let nt=S[W],X=nt.shadow;if(X===void 0){Jt("WebGLShadowMap:",nt,"has no shadow.");continue}if(X.autoUpdate===!1&&X.needsUpdate===!1)continue;s.copy(X.mapSize);let lt=X.getFrameExtents();s.multiply(lt),r.copy(X.mapSize),(s.x>h||s.y>h)&&(s.x>h&&(r.x=Math.floor(h/lt.x),s.x=r.x*lt.x,X.mapSize.x=r.x),s.y>h&&(r.y=Math.floor(h/lt.y),s.y=r.y*lt.y,X.mapSize.y=r.y));let Q=n.state.buffers.depth.getReversed();if(X.camera._reversedDepth=Q,X.map===null||F===!0){if(X.map!==null&&(X.map.depthTexture!==null&&(X.map.depthTexture.dispose(),X.map.depthTexture=null),X.map.dispose()),this.type===nr){if(nt.isPointLight){Jt("WebGLShadowMap: VSM shadow maps are not supported for PointLights. Use PCF or BasicShadowMap instead.");continue}X.map=new hn(s.x,s.y,{format:Ki,type:Dn,minFilter:vn,magFilter:vn,generateMipmaps:!1}),X.map.texture.name=nt.name+".shadowMap",X.map.depthTexture=new Zn(s.x,s.y,un),X.map.depthTexture.name=nt.name+".shadowMapDepth",X.map.depthTexture.format=ai,X.map.depthTexture.compareFunction=null,X.map.depthTexture.minFilter=Ge,X.map.depthTexture.magFilter=Ge}else nt.isPointLight?(X.map=new ua(s.x),X.map.depthTexture=new Or(s.x,$n)):(X.map=new hn(s.x,s.y),X.map.depthTexture=new Zn(s.x,s.y,$n)),X.map.depthTexture.name=nt.name+".shadowMap",X.map.depthTexture.format=ai,this.type===ls?(X.map.depthTexture.compareFunction=Q?ph:fh,X.map.depthTexture.minFilter=vn,X.map.depthTexture.magFilter=vn):(X.map.depthTexture.compareFunction=null,X.map.depthTexture.minFilter=Ge,X.map.depthTexture.magFilter=Ge);X.camera.updateProjectionMatrix()}X.map.isWebGLCubeRenderTarget!==!0&&(X.map.width!==s.x||X.map.height!==s.y)&&X.map.setSize(s.x,s.y);let rt=X.map.isWebGLCubeRenderTarget?6:X.getViewportCount();nt.isPointLight!==!0&&X.updateMatrices(nt,w);let bt=(X.camera.layers.mask&4294967294)!==0?X.camera.layers:w.layers;for(let Pt=0;Pt<rt;Pt++){let Ht=X.getCamera(Pt);if(nt.isPointLight){let it=X.camera,Et=X.matrix,Ft=nt.distance||it.far;Ft!==it.far&&(it.far=Ft,it.updateProjectionMatrix()),ca.setFromMatrixPosition(nt.matrixWorld),it.position.copy(ca),wh.copy(it.position),wh.add(rv[Pt]),it.up.copy(av[Pt]),it.lookAt(wh),it.updateMatrixWorld(),Et.makeTranslation(-ca.x,-ca.y,-ca.z),of.multiplyMatrices(it.projectionMatrix,it.matrixWorldInverse),X._frustum.setFromProjectionMatrix(of,it.coordinateSystem,it.reversedDepth)}if(X.map.isWebGLCubeRenderTarget)n.setRenderTarget(X.map,Pt),n.clear();else{Pt===0&&(n.setRenderTarget(X.map),n.clear());let it=X.getViewport(Pt);a.set(r.x*it.x,r.y*it.y,r.x*it.z,r.y*it.w),V.viewport(a)}i=X.getFrustum(Pt),T(x,w,Ht,nt,bt,this.type)}X.isPointLightShadow!==!0&&this.type===nr&&b(X,w),X.needsUpdate=!1}_=this.type,m.needsUpdate=!1,n.setRenderTarget(N,P,B)};function b(S,x){let w=t.update(v);u.defines.VSM_SAMPLES!==S.blurSamples&&(u.defines.VSM_SAMPLES=S.blurSamples,p.defines.VSM_SAMPLES=S.blurSamples,u.needsUpdate=!0,p.needsUpdate=!0),S.mapPass===null?S.mapPass=new hn(s.x,s.y,{format:Ki,type:Dn}):(S.mapPass.width!==S.map.width||S.mapPass.height!==S.map.height)&&S.mapPass.setSize(S.map.width,S.map.height),u.uniforms.shadow_pass.value=S.map.depthTexture,u.uniforms.resolution.value.set(S.map.width,S.map.height),u.uniforms.radius.value=S.radius,n.setRenderTarget(S.mapPass),n.clear(),n.renderBufferDirect(x,null,w,u,v,null),p.uniforms.shadow_pass.value=S.mapPass.texture,p.uniforms.resolution.value.set(S.map.width,S.map.height),p.uniforms.radius.value=S.radius,n.setRenderTarget(S.map),n.clear(),n.renderBufferDirect(x,null,w,p,v,null)}function C(S,x,w,N){let P=null,B=w.isPointLight===!0?S.customDistanceMaterial:S.customDepthMaterial;if(B!==void 0)P=B;else if(P=w.isPointLight===!0?l:o,n.localClippingEnabled&&x.clipShadows===!0&&Array.isArray(x.clippingPlanes)&&x.clippingPlanes.length!==0||x.displacementMap&&x.displacementScale!==0||x.alphaMap&&x.alphaTest>0||x.map&&x.alphaTest>0||x.alphaToCoverage===!0){let V=P.uuid,F=x.uuid,W=c[V];W===void 0&&(W={},c[V]=W);let q=W[F];q===void 0&&(q=P.clone(),W[F]=q,x.addEventListener("dispose",A)),P=q}if(P.visible=x.visible,P.wireframe=x.wireframe,N===nr?P.side=x.shadowSide!==null?x.shadowSide:x.side:P.side=x.shadowSide!==null?x.shadowSide:d[x.side],P.alphaMap=x.alphaMap,P.alphaTest=x.alphaToCoverage===!0?.5:x.alphaTest,P.map=x.map,P.clipShadows=x.clipShadows,P.clippingPlanes=x.clippingPlanes,P.clipIntersection=x.clipIntersection,P.displacementMap=x.displacementMap,P.displacementScale=x.displacementScale,P.displacementBias=x.displacementBias,P.wireframeLinewidth=x.wireframeLinewidth,P.linewidth=x.linewidth,w.isPointLight===!0&&P.isMeshDistanceMaterial===!0){let V=n.properties.get(P);V.light=w}return P}function T(S,x,w,N,P,B){if(S.visible===!1)return;if(S.layers.test(P)&&(S.isMesh||S.isLine||S.isPoints)&&(S.castShadow||S.receiveShadow&&B===nr)&&(!S.frustumCulled||S.intersectsFrustum(i))){S.modelViewMatrix.multiplyMatrices(w.matrixWorldInverse,S.matrixWorld);let W=t.update(S),q=S.material;if(Array.isArray(q)){let nt=W.groups;for(let X=0,lt=nt.length;X<lt;X++){let Q=nt[X],rt=q[Q.materialIndex];if(rt&&rt.visible){let bt=C(S,rt,N,B);S.onBeforeShadow(n,S,x,w,W,bt,Q),n.renderBufferDirect(w,null,W,bt,S,Q),S.onAfterShadow(n,S,x,w,W,bt,Q)}}}else if(q.visible){let nt=C(S,q,N,B);S.onBeforeShadow(n,S,x,w,W,nt,null),n.renderBufferDirect(w,null,W,nt,S,null),S.onAfterShadow(n,S,x,w,W,nt,null)}}let F=S.children;for(let W=0,q=F.length;W<q;W++)T(F[W],x,w,N,P,B)}function A(S){S.target.removeEventListener("dispose",A);for(let w in c){let N=c[w],P=S.target.uuid;P in N&&(N[P].dispose(),delete N[P])}}}function lv(n,t){function e(){let D=!1,J=new De,ct=null,ut=new De(0,0,0,0);return{setMask:function(wt){ct!==wt&&!D&&(n.colorMask(wt,wt,wt,wt),ct=wt)},setLocked:function(wt){D=wt},setClear:function(wt,Rt,Xt,dt,se){se===!0&&(wt*=dt,Rt*=dt,Xt*=dt),J.set(wt,Rt,Xt,dt),ut.equals(J)===!1&&(n.clearColor(wt,Rt,Xt,dt),ut.copy(J))},reset:function(){D=!1,ct=null,ut.set(-1,0,0,0)}}}function i(){let D=!1,J=!1,ct=null,ut=null,wt=null;return{setReversed:function(Rt){if(J!==Rt){let Xt=t.get("EXT_clip_control");Rt?Xt.clipControlEXT(Xt.LOWER_LEFT_EXT,Xt.ZERO_TO_ONE_EXT):Xt.clipControlEXT(Xt.LOWER_LEFT_EXT,Xt.NEGATIVE_ONE_TO_ONE_EXT),J=Rt;let dt=wt;wt=null,this.setClear(dt)}},getReversed:function(){return J},setTest:function(Rt){Rt?Mt(n.DEPTH_TEST):Gt(n.DEPTH_TEST)},setMask:function(Rt){ct!==Rt&&!D&&(n.depthMask(Rt),ct=Rt)},setFunc:function(Rt){if(J&&(Rt=Pd[Rt]),ut!==Rt){switch(Rt){case ho:n.depthFunc(n.NEVER);break;case uo:n.depthFunc(n.ALWAYS);break;case fo:n.depthFunc(n.LESS);break;case Os:n.depthFunc(n.LEQUAL);break;case po:n.depthFunc(n.EQUAL);break;case mo:n.depthFunc(n.GEQUAL);break;case go:n.depthFunc(n.GREATER);break;case _o:n.depthFunc(n.NOTEQUAL);break;default:n.depthFunc(n.LEQUAL)}ut=Rt}},setLocked:function(Rt){D=Rt},setClear:function(Rt){wt!==Rt&&(wt=Rt,J&&(Rt=1-Rt),n.clearDepth(Rt))},reset:function(){D=!1,ct=null,ut=null,wt=null,J=!1}}}function s(){let D=!1,J=null,ct=null,ut=null,wt=null,Rt=null,Xt=null,dt=null,se=null;return{setTest:function(kt){D||(kt?Mt(n.STENCIL_TEST):Gt(n.STENCIL_TEST))},setMask:function(kt){J!==kt&&!D&&(n.stencilMask(kt),J=kt)},setFunc:function(kt,gt,ee){(ct!==kt||ut!==gt||wt!==ee)&&(n.stencilFunc(kt,gt,ee),ct=kt,ut=gt,wt=ee)},setOp:function(kt,gt,ee){(Rt!==kt||Xt!==gt||dt!==ee)&&(n.stencilOp(kt,gt,ee),Rt=kt,Xt=gt,dt=ee)},setLocked:function(kt){D=kt},setClear:function(kt){se!==kt&&(n.clearStencil(kt),se=kt)},reset:function(){D=!1,J=null,ct=null,ut=null,wt=null,Rt=null,Xt=null,dt=null,se=null}}}let r=new e,a=new i,o=new s,l={},c=new WeakMap,h={},d={},u={},p=new WeakMap,g=[],v=null,m=!1,_=null,b=null,C=null,T=null,A=null,S=null,x=null,w=new ae(0,0,0),N=0,P=!1,B=null,V=null,F=null,W=null,q=null,nt=n.getParameter(n.MAX_COMBINED_TEXTURE_IMAGE_UNITS),X=!1,lt=0,Q=n.getParameter(n.VERSION);Q.indexOf("WebGL")!==-1?(lt=parseFloat(/^WebGL (\d)/.exec(Q)[1]),X=lt>=1):Q.indexOf("OpenGL ES")!==-1&&(lt=parseFloat(/^OpenGL ES (\d)/.exec(Q)[1]),X=lt>=2);let rt=null,bt={},Pt=n.getParameter(n.SCISSOR_BOX),Ht=n.getParameter(n.VIEWPORT),it=new De().fromArray(Pt),Et=new De().fromArray(Ht);function Ft(D,J,ct,ut){let wt=new Uint8Array(4),Rt=n.createTexture();n.bindTexture(D,Rt),n.texParameteri(D,n.TEXTURE_MIN_FILTER,n.NEAREST),n.texParameteri(D,n.TEXTURE_MAG_FILTER,n.NEAREST);for(let Xt=0;Xt<ct;Xt++)D===n.TEXTURE_3D||D===n.TEXTURE_2D_ARRAY?n.texImage3D(J,0,n.RGBA,1,1,ut,0,n.RGBA,n.UNSIGNED_BYTE,wt):n.texImage2D(J+Xt,0,n.RGBA,1,1,0,n.RGBA,n.UNSIGNED_BYTE,wt);return Rt}let Wt={};Wt[n.TEXTURE_2D]=Ft(n.TEXTURE_2D,n.TEXTURE_2D,1),Wt[n.TEXTURE_CUBE_MAP]=Ft(n.TEXTURE_CUBE_MAP,n.TEXTURE_CUBE_MAP_POSITIVE_X,6),Wt[n.TEXTURE_2D_ARRAY]=Ft(n.TEXTURE_2D_ARRAY,n.TEXTURE_2D_ARRAY,1,1),Wt[n.TEXTURE_3D]=Ft(n.TEXTURE_3D,n.TEXTURE_3D,1,1),r.setClear(0,0,0,1),a.setClear(1),o.setClear(0),Mt(n.DEPTH_TEST),a.setFunc(Os),St(!1),Yt(Wc),Mt(n.CULL_FACE),pt(cs);function Mt(D){h[D]!==!0&&(n.enable(D),h[D]=!0)}function Gt(D){h[D]!==!1&&(n.disable(D),h[D]=!1)}function Ae(D,J){return D===n.FRAMEBUFFER?u[n.DRAW_FRAMEBUFFER]===J&&u[n.READ_FRAMEBUFFER]===J?!1:(n.bindFramebuffer(n.FRAMEBUFFER,J),u[n.DRAW_FRAMEBUFFER]=J,u[n.READ_FRAMEBUFFER]=J,!0):u[D]===J?!1:(n.bindFramebuffer(D,J),u[D]=J,!0)}function qt(D){return D===n.FRAMEBUFFER&&(D=n.DRAW_FRAMEBUFFER),u[D]||null}function ne(D,J){let ct=g,ut=!1;if(D){ct=p.get(J),ct===void 0&&(ct=[],p.set(J,ct));let wt=D.textures;if(ct.length!==wt.length||ct[0]!==n.COLOR_ATTACHMENT0){for(let Rt=0,Xt=wt.length;Rt<Xt;Rt++)ct[Rt]=n.COLOR_ATTACHMENT0+Rt;ct.length=wt.length,ut=!0}}else ct[0]!==n.BACK&&(ct[0]=n.BACK,ut=!0);ut&&n.drawBuffers(ct)}function ie(D){return v!==D?(n.useProgram(D),v=D,!0):!1}let at={[hs]:n.FUNC_ADD,[ju]:n.FUNC_SUBTRACT,[td]:n.FUNC_REVERSE_SUBTRACT};at[ed]=n.MIN,at[nd]=n.MAX;let Tt={[id]:n.ZERO,[sd]:n.ONE,[rd]:n.SRC_COLOR,[Zc]:n.SRC_ALPHA,[ud]:n.SRC_ALPHA_SATURATE,[cd]:n.DST_COLOR,[od]:n.DST_ALPHA,[ad]:n.ONE_MINUS_SRC_COLOR,[Kc]:n.ONE_MINUS_SRC_ALPHA,[hd]:n.ONE_MINUS_DST_COLOR,[ld]:n.ONE_MINUS_DST_ALPHA,[dd]:n.CONSTANT_COLOR,[fd]:n.ONE_MINUS_CONSTANT_COLOR,[pd]:n.CONSTANT_ALPHA,[md]:n.ONE_MINUS_CONSTANT_ALPHA};function pt(D,J,ct,ut,wt,Rt,Xt,dt,se,kt){if(D===cs){m===!0&&(Gt(n.BLEND),m=!1);return}if(m===!1&&(Mt(n.BLEND),m=!0),D!==Qu){if(D!==_||kt!==P){if((b!==hs||A!==hs)&&(n.blendEquation(n.FUNC_ADD),b=hs,A=hs),kt)switch(D){case ir:n.blendFuncSeparate(n.ONE,n.ONE_MINUS_SRC_ALPHA,n.ONE,n.ONE_MINUS_SRC_ALPHA);break;case Xc:n.blendFunc(n.ONE,n.ONE);break;case qc:n.blendFuncSeparate(n.ZERO,n.ONE_MINUS_SRC_COLOR,n.ZERO,n.ONE);break;case Yc:n.blendFuncSeparate(n.DST_COLOR,n.ONE_MINUS_SRC_ALPHA,n.ZERO,n.ONE);break;default:Kt("WebGLState: Invalid blending: ",D);break}else switch(D){case ir:n.blendFuncSeparate(n.SRC_ALPHA,n.ONE_MINUS_SRC_ALPHA,n.ONE,n.ONE_MINUS_SRC_ALPHA);break;case Xc:n.blendFuncSeparate(n.SRC_ALPHA,n.ONE,n.ONE,n.ONE);break;case qc:Kt("WebGLState: SubtractiveBlending requires material.premultipliedAlpha = true");break;case Yc:Kt("WebGLState: MultiplyBlending requires material.premultipliedAlpha = true");break;default:Kt("WebGLState: Invalid blending: ",D);break}C=null,T=null,S=null,x=null,w.set(0,0,0),N=0,_=D,P=kt}return}wt=wt||J,Rt=Rt||ct,Xt=Xt||ut,(J!==b||wt!==A)&&(n.blendEquationSeparate(at[J],at[wt]),b=J,A=wt),(ct!==C||ut!==T||Rt!==S||Xt!==x)&&(n.blendFuncSeparate(Tt[ct],Tt[ut],Tt[Rt],Tt[Xt]),C=ct,T=ut,S=Rt,x=Xt),(dt.equals(w)===!1||se!==N)&&(n.blendColor(dt.r,dt.g,dt.b,se),w.copy(dt),N=se),_=D,P=!1}function Nt(D,J){D.side===Sn?Gt(n.CULL_FACE):Mt(n.CULL_FACE);let ct=D.side===rn;J&&(ct=!ct),St(ct),D.blending===ir&&D.transparent===!1?pt(cs):pt(D.blending,D.blendEquation,D.blendSrc,D.blendDst,D.blendEquationAlpha,D.blendSrcAlpha,D.blendDstAlpha,D.blendColor,D.blendAlpha,D.premultipliedAlpha),a.setFunc(D.depthFunc),a.setTest(D.depthTest),a.setMask(D.depthWrite),r.setMask(D.colorWrite);let ut=D.stencilWrite;o.setTest(ut),ut&&(o.setMask(D.stencilWriteMask),o.setFunc(D.stencilFunc,D.stencilRef,D.stencilFuncMask),o.setOp(D.stencilFail,D.stencilZFail,D.stencilZPass)),Qt(D.polygonOffset,D.polygonOffsetFactor,D.polygonOffsetUnits),D.alphaToCoverage===!0?Mt(n.SAMPLE_ALPHA_TO_COVERAGE):Gt(n.SAMPLE_ALPHA_TO_COVERAGE)}function St(D){B!==D&&(D?n.frontFace(n.CW):n.frontFace(n.CCW),B=D)}function Yt(D){D!==Ku?(Mt(n.CULL_FACE),D!==V&&(D===Wc?n.cullFace(n.BACK):D===$u?n.cullFace(n.FRONT):n.cullFace(n.FRONT_AND_BACK))):Gt(n.CULL_FACE),V=D}function Ut(D){D!==F&&(X&&n.lineWidth(D),F=D)}function Qt(D,J,ct){D?(Mt(n.POLYGON_OFFSET_FILL),(W!==J||q!==ct)&&(W=J,q=ct,a.getReversed()&&(J=-J,ct=-ct),n.polygonOffset(J,ct))):Gt(n.POLYGON_OFFSET_FILL)}function ce(D){D?Mt(n.SCISSOR_TEST):Gt(n.SCISSOR_TEST)}function le(D){D===void 0&&(D=n.TEXTURE0+nt-1),rt!==D&&(n.activeTexture(D),rt=D)}function O(D,J,ct){ct===void 0&&(rt===null?ct=n.TEXTURE0+nt-1:ct=rt);let ut=bt[ct];ut===void 0&&(ut={type:void 0,texture:void 0},bt[ct]=ut),(ut.type!==D||ut.texture!==J)&&(rt!==ct&&(n.activeTexture(ct),rt=ct),n.bindTexture(D,J||Wt[D]),ut.type=D,ut.texture=J)}function Ne(){let D=bt[rt];D!==void 0&&D.type!==void 0&&(n.bindTexture(D.type,null),D.type=void 0,D.texture=void 0)}function jt(){try{n.compressedTexImage2D(...arguments)}catch(D){Kt("WebGLState:",D)}}function Se(){try{n.compressedTexImage3D(...arguments)}catch(D){Kt("WebGLState:",D)}}function mt(){try{n.texSubImage2D(...arguments)}catch(D){Kt("WebGLState:",D)}}function Ue(){try{n.texSubImage3D(...arguments)}catch(D){Kt("WebGLState:",D)}}function H(){try{n.compressedTexSubImage2D(...arguments)}catch(D){Kt("WebGLState:",D)}}function ht(){try{n.compressedTexSubImage3D(...arguments)}catch(D){Kt("WebGLState:",D)}}function E(){try{n.texStorage2D(...arguments)}catch(D){Kt("WebGLState:",D)}}function M(){try{n.texStorage3D(...arguments)}catch(D){Kt("WebGLState:",D)}}function k(){try{n.texImage2D(...arguments)}catch(D){Kt("WebGLState:",D)}}function st(){try{n.texImage3D(...arguments)}catch(D){Kt("WebGLState:",D)}}function j(D){return d[D]!==void 0?d[D]:n.getParameter(D)}function yt(D,J){d[D]!==J&&(n.pixelStorei(D,J),d[D]=J)}function vt(D){it.equals(D)===!1&&(n.scissor(D.x,D.y,D.z,D.w),it.copy(D))}function tt(D){Et.equals(D)===!1&&(n.viewport(D.x,D.y,D.z,D.w),Et.copy(D))}function K(D,J){let ct=c.get(J);ct===void 0&&(ct=new WeakMap,c.set(J,ct));let ut=ct.get(D);ut===void 0&&(ut=n.getUniformBlockIndex(J,D.name),n.uniformBlockBinding(J,ut,ut),ct.set(D,ut))}function _t(D,J,ct){let wt=c.get(J).get(D);l[wt]!==ct&&(n.bindBufferBase(n.UNIFORM_BUFFER,wt,ct),l[wt]=ct)}function Ct(){n.disable(n.BLEND),n.disable(n.CULL_FACE),n.disable(n.DEPTH_TEST),n.disable(n.POLYGON_OFFSET_FILL),n.disable(n.SCISSOR_TEST),n.disable(n.STENCIL_TEST),n.disable(n.SAMPLE_ALPHA_TO_COVERAGE),n.blendEquation(n.FUNC_ADD),n.blendFunc(n.ONE,n.ZERO),n.blendFuncSeparate(n.ONE,n.ZERO,n.ONE,n.ZERO),n.blendColor(0,0,0,0),n.colorMask(!0,!0,!0,!0),n.clearColor(0,0,0,0),n.depthMask(!0),n.depthFunc(n.LESS),a.setReversed(!1),n.clearDepth(1),n.stencilMask(4294967295),n.stencilFunc(n.ALWAYS,0,4294967295),n.stencilOp(n.KEEP,n.KEEP,n.KEEP),n.clearStencil(0),n.cullFace(n.BACK),n.frontFace(n.CCW),n.polygonOffset(0,0),n.activeTexture(n.TEXTURE0),n.bindFramebuffer(n.FRAMEBUFFER,null),n.bindFramebuffer(n.DRAW_FRAMEBUFFER,null),n.bindFramebuffer(n.READ_FRAMEBUFFER,null),n.useProgram(null),n.lineWidth(1),n.scissor(0,0,n.canvas.width,n.canvas.height),n.viewport(0,0,n.canvas.width,n.canvas.height),n.pixelStorei(n.PACK_ALIGNMENT,4),n.pixelStorei(n.UNPACK_ALIGNMENT,4),n.pixelStorei(n.UNPACK_FLIP_Y_WEBGL,!1),n.pixelStorei(n.UNPACK_PREMULTIPLY_ALPHA_WEBGL,!1),n.pixelStorei(n.UNPACK_COLORSPACE_CONVERSION_WEBGL,n.BROWSER_DEFAULT_WEBGL),n.pixelStorei(n.PACK_ROW_LENGTH,0),n.pixelStorei(n.PACK_SKIP_PIXELS,0),n.pixelStorei(n.PACK_SKIP_ROWS,0),n.pixelStorei(n.UNPACK_ROW_LENGTH,0),n.pixelStorei(n.UNPACK_IMAGE_HEIGHT,0),n.pixelStorei(n.UNPACK_SKIP_PIXELS,0),n.pixelStorei(n.UNPACK_SKIP_ROWS,0),n.pixelStorei(n.UNPACK_SKIP_IMAGES,0),h={},d={},rt=null,bt={},u={},l={},p=new WeakMap,g=[],v=null,m=!1,_=null,b=null,C=null,T=null,A=null,S=null,x=null,w=new ae(0,0,0),N=0,P=!1,B=null,V=null,F=null,W=null,q=null,it.set(0,0,n.canvas.width,n.canvas.height),Et.set(0,0,n.canvas.width,n.canvas.height),r.reset(),a.reset(),o.reset()}return{buffers:{color:r,depth:a,stencil:o},enable:Mt,disable:Gt,bindFramebuffer:Ae,getBoundFramebuffer:qt,drawBuffers:ne,useProgram:ie,setBlending:pt,setMaterial:Nt,setFlipSided:St,setCullFace:Yt,setLineWidth:Ut,setPolygonOffset:Qt,setScissorTest:ce,activeTexture:le,bindTexture:O,unbindTexture:Ne,compressedTexImage2D:jt,compressedTexImage3D:Se,texImage2D:k,texImage3D:st,pixelStorei:yt,getParameter:j,updateUBOMapping:K,uniformBlockBinding:_t,texStorage2D:E,texStorage3D:M,texSubImage2D:mt,texSubImage3D:Ue,compressedTexSubImage2D:H,compressedTexSubImage3D:ht,scissor:vt,viewport:tt,reset:Ct}}function cv(n,t,e,i,s,r,a){let o=t.has("WEBGL_multisampled_render_to_texture")?t.get("WEBGL_multisampled_render_to_texture"):null,l=typeof navigator>"u"?!1:/OculusBrowser/g.test(navigator.userAgent),c=new ft,h=new WeakMap,d=new Set,u,p=new WeakMap,g=new Set,v=new FinalizationRegistry(E=>g.delete(E)),m=!1;try{m=typeof OffscreenCanvas<"u"&&new OffscreenCanvas(1,1).getContext("2d")!==null}catch{}function _(E,M){return m?new OffscreenCanvas(E,M):ks("canvas")}function b(E,M,k){let st=1,j=ht(E);if((j.width>k||j.height>k)&&(st=k/Math.max(j.width,j.height)),st<1)if(typeof HTMLImageElement<"u"&&E instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&E instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&E instanceof ImageBitmap||typeof VideoFrame<"u"&&E instanceof VideoFrame){let yt=Math.floor(st*j.width),vt=Math.floor(st*j.height);u===void 0&&(u=_(yt,vt));let tt=M?_(yt,vt):u;return tt.width=yt,tt.height=vt,tt.getContext("2d").drawImage(E,0,0,yt,vt),Jt("WebGLRenderer: Texture has been resized from ("+j.width+"x"+j.height+") to ("+yt+"x"+vt+")."),tt}else return"data"in E&&Jt("WebGLRenderer: Image in DataTexture is too big ("+j.width+"x"+j.height+")."),E;return E}function C(E){return E.type===un&&(t.has("OES_texture_float_linear")===!1||t.has("EXT_color_buffer_float")===!1)?!1:E.generateMipmaps}function T(E){n.generateMipmap(E)}function A(E){return E.isWebGLCubeRenderTarget?n.TEXTURE_CUBE_MAP:E.isWebGL3DRenderTarget?n.TEXTURE_3D:E.isWebGLArrayRenderTarget||E.isCompressedArrayTexture?n.TEXTURE_2D_ARRAY:n.TEXTURE_2D}function S(E,M,k,st,j,yt=!1){if(E!==null){if(n[E]!==void 0)return n[E];Jt("WebGLRenderer: Attempt to use non-existing WebGL internal format '"+E+"'")}let vt;st&&(vt=t.get("EXT_texture_norm16"),vt||Jt("WebGLRenderer: Unable to use normalized textures without EXT_texture_norm16 extension"));let tt=M;if(M===n.RED&&(k===n.FLOAT&&(tt=n.R32F),k===n.HALF_FLOAT&&(tt=n.R16F),k===n.UNSIGNED_BYTE&&(tt=n.R8),k===n.UNSIGNED_SHORT&&vt&&(tt=vt.R16_EXT),k===n.SHORT&&vt&&(tt=vt.R16_SNORM_EXT)),M===n.RED_INTEGER&&(k===n.UNSIGNED_BYTE&&(tt=n.R8UI),k===n.UNSIGNED_SHORT&&(tt=n.R16UI),k===n.UNSIGNED_INT&&(tt=n.R32UI),k===n.BYTE&&(tt=n.R8I),k===n.SHORT&&(tt=n.R16I),k===n.INT&&(tt=n.R32I)),M===n.RG&&(k===n.FLOAT&&(tt=n.RG32F),k===n.HALF_FLOAT&&(tt=n.RG16F),k===n.UNSIGNED_BYTE&&(tt=n.RG8),k===n.UNSIGNED_SHORT&&vt&&(tt=vt.RG16_EXT),k===n.SHORT&&vt&&(tt=vt.RG16_SNORM_EXT)),M===n.RG_INTEGER&&(k===n.UNSIGNED_BYTE&&(tt=n.RG8UI),k===n.UNSIGNED_SHORT&&(tt=n.RG16UI),k===n.UNSIGNED_INT&&(tt=n.RG32UI),k===n.BYTE&&(tt=n.RG8I),k===n.SHORT&&(tt=n.RG16I),k===n.INT&&(tt=n.RG32I)),M===n.RGB_INTEGER&&(k===n.UNSIGNED_BYTE&&(tt=n.RGB8UI),k===n.UNSIGNED_SHORT&&(tt=n.RGB16UI),k===n.UNSIGNED_INT&&(tt=n.RGB32UI),k===n.BYTE&&(tt=n.RGB8I),k===n.SHORT&&(tt=n.RGB16I),k===n.INT&&(tt=n.RGB32I)),M===n.RGBA_INTEGER&&(k===n.UNSIGNED_BYTE&&(tt=n.RGBA8UI),k===n.UNSIGNED_SHORT&&(tt=n.RGBA16UI),k===n.UNSIGNED_INT&&(tt=n.RGBA32UI),k===n.BYTE&&(tt=n.RGBA8I),k===n.SHORT&&(tt=n.RGBA16I),k===n.INT&&(tt=n.RGBA32I)),M===n.RGB&&(k===n.UNSIGNED_SHORT&&vt&&(tt=vt.RGB16_EXT),k===n.SHORT&&vt&&(tt=vt.RGB16_SNORM_EXT),k===n.UNSIGNED_INT_5_9_9_9_REV&&(tt=n.RGB9_E5),k===n.UNSIGNED_INT_10F_11F_11F_REV&&(tt=n.R11F_G11F_B10F)),M===n.RGBA){let K=yt?Ir:ye.getTransfer(j);k===n.FLOAT&&(tt=n.RGBA32F),k===n.HALF_FLOAT&&(tt=n.RGBA16F),k===n.UNSIGNED_BYTE&&(tt=K===Le?n.SRGB8_ALPHA8:n.RGBA8),k===n.UNSIGNED_SHORT&&vt&&(tt=vt.RGBA16_EXT),k===n.SHORT&&vt&&(tt=vt.RGBA16_SNORM_EXT),k===n.UNSIGNED_SHORT_4_4_4_4&&(tt=n.RGBA4),k===n.UNSIGNED_SHORT_5_5_5_1&&(tt=n.RGB5_A1)}return(tt===n.R16F||tt===n.R32F||tt===n.RG16F||tt===n.RG32F||tt===n.RGBA16F||tt===n.RGBA32F)&&t.get("EXT_color_buffer_float"),tt}function x(E,M){let k;return E?M===null||M===$n||M===ds?k=n.DEPTH24_STENCIL8:M===un?k=n.DEPTH32F_STENCIL8:M===sr&&(k=n.DEPTH24_STENCIL8,Jt("DepthTexture: 16 bit depth attachment is not supported with stencil. Using 24-bit attachment.")):M===null||M===$n||M===ds?k=n.DEPTH_COMPONENT24:M===un?k=n.DEPTH_COMPONENT32F:M===sr&&(k=n.DEPTH_COMPONENT16),k}function w(E,M){return C(E)===!0||E.isFramebufferTexture&&E.minFilter!==Ge&&E.minFilter!==vn?Math.log2(Math.max(M.width,M.height))+1:E.mipmaps.length>0?E.mipmaps.length:E.isCompressedTexture&&Array.isArray(E.image)?M.mipmaps.length:1}function N(E){let M=new WeakRef(E);i.get(E).__ref=M,g.add(M),v.register(E,M,M)}function P(E){let M=i.get(E).__ref;M!==void 0&&(g.delete(M),v.unregister(M))}function B(E){F(E.target)}function V(E){W(E.target)}function F(E){E.removeEventListener("dispose",B),P(E),nt(E),E.isVideoTexture&&h.delete(E),E.isHTMLTexture&&d.delete(E)}function W(E){E.removeEventListener("dispose",V),P(E),lt(E)}function q(){for(let E of g){let M=E.deref();M!==void 0&&(M.isRenderTarget===!0?W(M):F(M))}g.clear(),d.clear()}function nt(E){let M=i.get(E);if(M.__webglInit===void 0)return;let k=E.source,st=p.get(k);if(st){let j=st[M.__cacheKey];j.usedTimes--,j.usedTimes===0&&X(E),Object.keys(st).length===0&&p.delete(k)}i.remove(E)}function X(E){let M=i.get(E);n.deleteTexture(M.__webglTexture);let k=E.source,st=p.get(k);delete st[M.__cacheKey],a.memory.textures--}function lt(E){let M=i.get(E);M.__depthDisposeCallback&&M.__depthDisposeCallback();let k=E.depthTexture;if(k&&k.renderTarget===E&&F(k),E.isWebGLCubeRenderTarget)for(let j=0;j<6;j++){if(Array.isArray(M.__webglFramebuffer[j]))for(let yt=0;yt<M.__webglFramebuffer[j].length;yt++)n.deleteFramebuffer(M.__webglFramebuffer[j][yt]);else n.deleteFramebuffer(M.__webglFramebuffer[j]);M.__webglDepthbuffer&&n.deleteRenderbuffer(M.__webglDepthbuffer[j])}else{if(Array.isArray(M.__webglFramebuffer))for(let j=0;j<M.__webglFramebuffer.length;j++)n.deleteFramebuffer(M.__webglFramebuffer[j]);else n.deleteFramebuffer(M.__webglFramebuffer);if(M.__webglDepthbuffer&&n.deleteRenderbuffer(M.__webglDepthbuffer),M.__webglMultisampledFramebuffer&&n.deleteFramebuffer(M.__webglMultisampledFramebuffer),M.__webglColorRenderbuffer)for(let j=0;j<M.__webglColorRenderbuffer.length;j++)M.__webglColorRenderbuffer[j]&&n.deleteRenderbuffer(M.__webglColorRenderbuffer[j]);M.__webglDepthRenderbuffer&&n.deleteRenderbuffer(M.__webglDepthRenderbuffer)}let st=E.textures;for(let j=0,yt=st.length;j<yt;j++){let vt=i.get(st[j]);vt.__webglTexture&&(n.deleteTexture(vt.__webglTexture),a.memory.textures--),i.remove(st[j])}i.remove(E)}let Q=0;function rt(){Q=0}function bt(){return Q}function Pt(E){Q=E}function Ht(){let E=Q;return E>=s.maxTextures&&Jt("WebGLTextures: Trying to use "+(E+1)+" texture units while this GPU supports only "+s.maxTextures),Q+=1,E}function it(E){let M=[];return M.push(E.wrapS),M.push(E.wrapT),M.push(E.wrapR||0),M.push(E.magFilter),M.push(E.minFilter),M.push(E.anisotropy),M.push(E.internalFormat),M.push(E.format),M.push(E.type),M.push(E.generateMipmaps),M.push(E.mipmapsAutoUpdate),M.push(E.premultiplyAlpha),M.push(E.flipY),M.push(E.unpackAlignment),M.push(E.colorSpace),M.join()}function Et(E,M){let k=i.get(E);if(E.isVideoTexture&&Ue(E),E.isRenderTargetTexture===!1&&E.isExternalTexture!==!0&&E.version>0&&k.__version!==E.version){let st=E.image;if(st===null)Jt("WebGLRenderer: Texture marked for update but no image data found.");else if(st.complete===!1)Jt("WebGLRenderer: Texture marked for update but image is incomplete");else{pt(k,E,M);return}}else E.isExternalTexture&&(k.__webglTexture=E.sourceTexture?E.sourceTexture:null);e.bindTexture(n.TEXTURE_2D,k.__webglTexture,n.TEXTURE0+M)}function Ft(E,M){let k=i.get(E);if(E.isRenderTargetTexture===!1&&E.version>0&&k.__version!==E.version){pt(k,E,M);return}else E.isExternalTexture&&(k.__webglTexture=E.sourceTexture?E.sourceTexture:null);e.bindTexture(n.TEXTURE_2D_ARRAY,k.__webglTexture,n.TEXTURE0+M)}function Wt(E,M){let k=i.get(E);if(E.isRenderTargetTexture===!1&&E.version>0&&k.__version!==E.version){pt(k,E,M);return}e.bindTexture(n.TEXTURE_3D,k.__webglTexture,n.TEXTURE0+M)}function Mt(E,M){let k=i.get(E);if(E.version>0&&k.__version!==E.version){Nt(k,E,M);return}e.bindTexture(n.TEXTURE_CUBE_MAP,k.__webglTexture,n.TEXTURE0+M)}let Gt={[Bs]:n.REPEAT,[ii]:n.CLAMP_TO_EDGE,[xo]:n.MIRRORED_REPEAT},Ae={[Ge]:n.NEAREST,[qo]:n.NEAREST_MIPMAP_NEAREST,[rh]:n.NEAREST_MIPMAP_LINEAR,[vn]:n.LINEAR,[xd]:n.LINEAR_MIPMAP_NEAREST,[us]:n.LINEAR_MIPMAP_LINEAR},qt={[Sd]:n.NEVER,[mh]:n.ALWAYS,[bd]:n.LESS,[fh]:n.LEQUAL,[Td]:n.EQUAL,[ph]:n.GEQUAL,[wd]:n.GREATER,[Ad]:n.NOTEQUAL};function ne(E,M){let k=M.magFilter,st=M.minFilter;if(M.type===un&&M.format!==ai&&M.format!==hi&&t.has("OES_texture_float_linear")===!1&&((k!==Ge||st!==Ge&&st!==qo)&&si("WebGLRenderer: Unable to use linear filtering with floating point textures. OES_texture_float_linear not supported on this device. Falling back to nearest filtering."),k=Ge,st=st!==Ge&&st!==vn&&M.mipmaps.length>0?qo:Ge),n.texParameteri(E,n.TEXTURE_WRAP_S,Gt[M.wrapS]),n.texParameteri(E,n.TEXTURE_WRAP_T,Gt[M.wrapT]),(E===n.TEXTURE_3D||E===n.TEXTURE_2D_ARRAY)&&n.texParameteri(E,n.TEXTURE_WRAP_R,Gt[M.wrapR]),n.texParameteri(E,n.TEXTURE_MAG_FILTER,Ae[k]),n.texParameteri(E,n.TEXTURE_MIN_FILTER,Ae[st]),M.compareFunction&&(n.texParameteri(E,n.TEXTURE_COMPARE_MODE,n.COMPARE_REF_TO_TEXTURE),n.texParameteri(E,n.TEXTURE_COMPARE_FUNC,qt[M.compareFunction])),t.has("EXT_texture_filter_anisotropic")===!0){if(M.magFilter===Ge||M.minFilter!==rh&&M.minFilter!==us||M.type===un&&t.has("OES_texture_float_linear")===!1)return;if(M.anisotropy>1||i.get(M).__currentAnisotropy){let j=t.get("EXT_texture_filter_anisotropic");n.texParameterf(E,j.TEXTURE_MAX_ANISOTROPY_EXT,Math.min(M.anisotropy,s.getMaxAnisotropy())),i.get(M).__currentAnisotropy=M.anisotropy}}}function ie(E,M){let k=!1;E.__webglInit===void 0&&(E.__webglInit=!0,M.addEventListener("dispose",B),N(M));let st=M.source,j=p.get(st);j===void 0&&(j={},p.set(st,j));let yt=it(M);if(yt!==E.__cacheKey){j[yt]===void 0&&(j[yt]={texture:n.createTexture(),usedTimes:0},a.memory.textures++,k=!0),j[yt].usedTimes++;let vt=j[E.__cacheKey];vt!==void 0&&(j[E.__cacheKey].usedTimes--,vt.usedTimes===0&&X(M)),E.__cacheKey=yt,E.__webglTexture=j[yt].texture}return k}function at(E,M,k){return Math.floor(Math.floor(E/k)/M)}function Tt(E,M,k,st){let yt=E.updateRanges;if(yt.length===0)e.texSubImage2D(n.TEXTURE_2D,0,0,0,M.width,M.height,k,st,M.data);else{yt.sort((Ct,D)=>Ct.start-D.start);let vt=0;for(let Ct=1;Ct<yt.length;Ct++){let D=yt[vt],J=yt[Ct],ct=D.start+D.count,ut=at(J.start,M.width,4),wt=at(D.start,M.width,4);J.start<=ct+1&&ut===wt&&at(J.start+J.count-1,M.width,4)===ut?D.count=Math.max(D.count,J.start+J.count-D.start):(++vt,yt[vt]=J)}yt.length=vt+1;let tt=e.getParameter(n.UNPACK_ROW_LENGTH),K=e.getParameter(n.UNPACK_SKIP_PIXELS),_t=e.getParameter(n.UNPACK_SKIP_ROWS);e.pixelStorei(n.UNPACK_ROW_LENGTH,M.width);for(let Ct=0,D=yt.length;Ct<D;Ct++){let J=yt[Ct],ct=Math.floor(J.start/4),ut=Math.ceil(J.count/4),wt=ct%M.width,Rt=Math.floor(ct/M.width),Xt=ut,dt=1;e.pixelStorei(n.UNPACK_SKIP_PIXELS,wt),e.pixelStorei(n.UNPACK_SKIP_ROWS,Rt),e.texSubImage2D(n.TEXTURE_2D,0,wt,Rt,Xt,dt,k,st,M.data)}E.clearUpdateRanges(),e.pixelStorei(n.UNPACK_ROW_LENGTH,tt),e.pixelStorei(n.UNPACK_SKIP_PIXELS,K),e.pixelStorei(n.UNPACK_SKIP_ROWS,_t)}}function pt(E,M,k){let st=n.TEXTURE_2D;(M.isDataArrayTexture||M.isCompressedArrayTexture)&&(st=n.TEXTURE_2D_ARRAY),M.isData3DTexture&&(st=n.TEXTURE_3D);let j=ie(E,M),yt=M.source;e.bindTexture(st,E.__webglTexture,n.TEXTURE0+k);let vt=i.get(yt);if(yt.version!==vt.__version||j===!0){if(e.activeTexture(n.TEXTURE0+k),(typeof ImageBitmap<"u"&&M.image instanceof ImageBitmap)===!1){let dt=ye.getPrimaries(ye.workingColorSpace),se=M.colorSpace===Li?null:ye.getPrimaries(M.colorSpace),kt=M.colorSpace===Li||dt===se?n.NONE:n.BROWSER_DEFAULT_WEBGL;e.pixelStorei(n.UNPACK_FLIP_Y_WEBGL,M.flipY),e.pixelStorei(n.UNPACK_PREMULTIPLY_ALPHA_WEBGL,M.premultiplyAlpha),e.pixelStorei(n.UNPACK_COLORSPACE_CONVERSION_WEBGL,kt)}e.pixelStorei(n.UNPACK_ALIGNMENT,M.unpackAlignment);let K=b(M.image,!1,s.maxTextureSize);K=H(M,K);let _t=r.convert(M.format,M.colorSpace),Ct=r.convert(M.type),D=S(M.internalFormat,_t,Ct,M.normalized,M.colorSpace,M.isVideoTexture);ne(st,M);let J,ct=M.mipmaps,ut=M.isVideoTexture!==!0,wt=vt.__version===void 0||j===!0,Rt=yt.dataReady,Xt=w(M,K);if(M.isDepthTexture)D=x(M.format===hi,M.type),wt&&(ut?e.texStorage2D(n.TEXTURE_2D,1,D,K.width,K.height):e.texImage2D(n.TEXTURE_2D,0,D,K.width,K.height,0,_t,Ct,null));else if(M.isDataTexture)if(ct.length>0){ut&&wt&&e.texStorage2D(n.TEXTURE_2D,Xt,D,ct[0].width,ct[0].height);for(let dt=0,se=ct.length;dt<se;dt++)J=ct[dt],ut?Rt&&e.texSubImage2D(n.TEXTURE_2D,dt,0,0,J.width,J.height,_t,Ct,J.data):e.texImage2D(n.TEXTURE_2D,dt,D,J.width,J.height,0,_t,Ct,J.data);M.generateMipmaps=!1}else ut?(wt&&e.texStorage2D(n.TEXTURE_2D,Xt,D,K.width,K.height),Rt&&Tt(M,K,_t,Ct)):e.texImage2D(n.TEXTURE_2D,0,D,K.width,K.height,0,_t,Ct,K.data);else if(M.isCompressedTexture)if(M.isCompressedArrayTexture){ut&&wt&&e.texStorage3D(n.TEXTURE_2D_ARRAY,Xt,D,ct[0].width,ct[0].height,K.depth);for(let dt=0,se=ct.length;dt<se;dt++)if(J=ct[dt],M.format!==Jn)if(_t!==null)if(ut){if(Rt)if(M.layerUpdates.size>0){let kt=bh(J.width,J.height,M.format,M.type);for(let gt of M.layerUpdates){let ee=J.data.subarray(gt*kt/J.data.BYTES_PER_ELEMENT,(gt+1)*kt/J.data.BYTES_PER_ELEMENT);e.compressedTexSubImage3D(n.TEXTURE_2D_ARRAY,dt,0,0,gt,J.width,J.height,1,_t,ee)}}else e.compressedTexSubImage3D(n.TEXTURE_2D_ARRAY,dt,0,0,0,J.width,J.height,K.depth,_t,J.data)}else e.compressedTexImage3D(n.TEXTURE_2D_ARRAY,dt,D,J.width,J.height,K.depth,0,J.data,0,0);else Jt("WebGLRenderer: Attempt to load unsupported compressed texture format in .uploadTexture()");else ut?Rt&&e.texSubImage3D(n.TEXTURE_2D_ARRAY,dt,0,0,0,J.width,J.height,K.depth,_t,Ct,J.data):e.texImage3D(n.TEXTURE_2D_ARRAY,dt,D,J.width,J.height,K.depth,0,_t,Ct,J.data);M.layerUpdates.size>0&&M.clearLayerUpdates()}else{ut&&wt&&e.texStorage2D(n.TEXTURE_2D,Xt,D,ct[0].width,ct[0].height);for(let dt=0,se=ct.length;dt<se;dt++)J=ct[dt],M.format!==Jn?_t!==null?ut?Rt&&e.compressedTexSubImage2D(n.TEXTURE_2D,dt,0,0,J.width,J.height,_t,J.data):e.compressedTexImage2D(n.TEXTURE_2D,dt,D,J.width,J.height,0,J.data):Jt("WebGLRenderer: Attempt to load unsupported compressed texture format in .uploadTexture()"):ut?Rt&&e.texSubImage2D(n.TEXTURE_2D,dt,0,0,J.width,J.height,_t,Ct,J.data):e.texImage2D(n.TEXTURE_2D,dt,D,J.width,J.height,0,_t,Ct,J.data)}else if(M.isDataArrayTexture)if(ut){if(wt&&e.texStorage3D(n.TEXTURE_2D_ARRAY,Xt,D,K.width,K.height,K.depth),Rt)if(M.layerUpdates.size>0){let dt=bh(K.width,K.height,M.format,M.type);for(let se of M.layerUpdates){let kt=K.data.subarray(se*dt/K.data.BYTES_PER_ELEMENT,(se+1)*dt/K.data.BYTES_PER_ELEMENT);e.texSubImage3D(n.TEXTURE_2D_ARRAY,0,0,0,se,K.width,K.height,1,_t,Ct,kt)}M.clearLayerUpdates()}else e.texSubImage3D(n.TEXTURE_2D_ARRAY,0,0,0,0,K.width,K.height,K.depth,_t,Ct,K.data)}else e.texImage3D(n.TEXTURE_2D_ARRAY,0,D,K.width,K.height,K.depth,0,_t,Ct,K.data);else if(M.isData3DTexture)ut?(wt&&e.texStorage3D(n.TEXTURE_3D,Xt,D,K.width,K.height,K.depth),Rt&&e.texSubImage3D(n.TEXTURE_3D,0,0,0,0,K.width,K.height,K.depth,_t,Ct,K.data)):e.texImage3D(n.TEXTURE_3D,0,D,K.width,K.height,K.depth,0,_t,Ct,K.data);else if(M.isFramebufferTexture){if(wt)if(ut)e.texStorage2D(n.TEXTURE_2D,Xt,D,K.width,K.height);else{let dt=K.width,se=K.height;for(let kt=0;kt<Xt;kt++)e.texImage2D(n.TEXTURE_2D,kt,D,dt,se,0,_t,Ct,null),dt>>=1,se>>=1}}else if(M.isHTMLTexture){if(typeof n.texElementSubImage2D=="function"){let dt=n.canvas;if(dt.getAttribute("content")!=="drawable"&&dt.setAttribute("content","drawable"),K.hasAttribute("drawable")||K.setAttribute("drawable",""),K.parentNode!==dt){dt.appendChild(K),d.add(M),dt.onpaint=ee=>{let Re=ee.changedElements;for(let nn of d)Re.includes(nn.image)&&(nn.needsUpdate=!0)},dt.requestPaint();return}let se;try{se=dt.getElementImageDefaultSize(K)}catch(ee){if(ee.name!=="InvalidStateError")throw ee;dt.requestPaint();return}let kt=Math.ceil(se.width),gt=Math.ceil(se.height);if(kt===0||gt===0)return;(wt||E.__width!==kt||E.__height!==gt)&&(e.texImage2D(n.TEXTURE_2D,0,n.RGBA8,kt,gt,0,n.RGBA,n.UNSIGNED_BYTE,null),E.__width=kt,E.__height=gt),n.texElementSubImage2D(n.TEXTURE_2D,0,0,0,K,{width:kt,height:gt}),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_MIN_FILTER,n.LINEAR),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_WRAP_S,n.CLAMP_TO_EDGE),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_WRAP_T,n.CLAMP_TO_EDGE)}}else if(ct.length>0){if(ut&&wt){let dt=ht(ct[0]);e.texStorage2D(n.TEXTURE_2D,Xt,D,dt.width,dt.height)}for(let dt=0,se=ct.length;dt<se;dt++)J=ct[dt],ut?Rt&&e.texSubImage2D(n.TEXTURE_2D,dt,0,0,_t,Ct,J):e.texImage2D(n.TEXTURE_2D,dt,D,_t,Ct,J);M.generateMipmaps=!1}else if(ut){if(wt){let dt=ht(K);e.texStorage2D(n.TEXTURE_2D,Xt,D,dt.width,dt.height)}Rt&&e.texSubImage2D(n.TEXTURE_2D,0,0,0,_t,Ct,K)}else e.texImage2D(n.TEXTURE_2D,0,D,_t,Ct,K);C(M)&&M.mipmapsAutoUpdate===!0&&T(st),vt.__version=yt.version,M.onUpdate&&M.onUpdate(M)}E.__version=M.version}function Nt(E,M,k){if(M.image.length!==6)return;let st=ie(E,M),j=M.source;e.bindTexture(n.TEXTURE_CUBE_MAP,E.__webglTexture,n.TEXTURE0+k);let yt=i.get(j);if(j.version!==yt.__version||st===!0){e.activeTexture(n.TEXTURE0+k);let vt=ye.getPrimaries(ye.workingColorSpace),tt=M.colorSpace===Li?null:ye.getPrimaries(M.colorSpace),K=M.colorSpace===Li||vt===tt?n.NONE:n.BROWSER_DEFAULT_WEBGL;e.pixelStorei(n.UNPACK_FLIP_Y_WEBGL,M.flipY),e.pixelStorei(n.UNPACK_PREMULTIPLY_ALPHA_WEBGL,M.premultiplyAlpha),e.pixelStorei(n.UNPACK_ALIGNMENT,M.unpackAlignment),e.pixelStorei(n.UNPACK_COLORSPACE_CONVERSION_WEBGL,K);let _t=M.isCompressedTexture||M.image[0].isCompressedTexture,Ct=M.image[0]&&M.image[0].isDataTexture,D=[];for(let gt=0;gt<6;gt++)!_t&&!Ct?D[gt]=b(M.image[gt],!0,s.maxCubemapSize):D[gt]=Ct?M.image[gt].image:M.image[gt],D[gt]=H(M,D[gt]);let J=D[0],ct=r.convert(M.format,M.colorSpace),ut=r.convert(M.type),wt=S(M.internalFormat,ct,ut,M.normalized,M.colorSpace),Rt=M.isVideoTexture!==!0,Xt=yt.__version===void 0||st===!0,dt=j.dataReady,se=w(M,J);ne(n.TEXTURE_CUBE_MAP,M);let kt;if(M.isDepthTexture){if(wt=x(M.format===hi,M.type),Xt)if(Rt)e.texStorage2D(n.TEXTURE_CUBE_MAP,1,wt,J.width,J.height);else for(let gt=0;gt<6;gt++)e.texImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,0,wt,J.width,J.height,0,ct,ut,null)}else if(_t){Rt&&Xt&&e.texStorage2D(n.TEXTURE_CUBE_MAP,se,wt,J.width,J.height);for(let gt=0;gt<6;gt++){kt=D[gt].mipmaps;for(let ee=0;ee<kt.length;ee++){let Re=kt[ee];M.format!==Jn?ct!==null?Rt?dt&&e.compressedTexSubImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee,0,0,Re.width,Re.height,ct,Re.data):e.compressedTexImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee,wt,Re.width,Re.height,0,Re.data):Jt("WebGLRenderer: Attempt to load unsupported compressed texture format in .setTextureCube()"):Rt?dt&&e.texSubImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee,0,0,Re.width,Re.height,ct,ut,Re.data):e.texImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee,wt,Re.width,Re.height,0,ct,ut,Re.data)}}}else{if(kt=M.mipmaps,Rt&&Xt){kt.length>0&&se++;let gt=ht(D[0]);e.texStorage2D(n.TEXTURE_CUBE_MAP,se,wt,gt.width,gt.height)}for(let gt=0;gt<6;gt++)if(Ct){Rt?dt&&e.texSubImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,0,0,0,D[gt].width,D[gt].height,ct,ut,D[gt].data):e.texImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,0,wt,D[gt].width,D[gt].height,0,ct,ut,D[gt].data);for(let ee=0;ee<kt.length;ee++){let nn=kt[ee].image[gt].image;Rt?dt&&e.texSubImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee+1,0,0,nn.width,nn.height,ct,ut,nn.data):e.texImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee+1,wt,nn.width,nn.height,0,ct,ut,nn.data)}}else{Rt?dt&&e.texSubImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,0,0,0,ct,ut,D[gt]):e.texImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,0,wt,ct,ut,D[gt]);for(let ee=0;ee<kt.length;ee++){let Re=kt[ee];Rt?dt&&e.texSubImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee+1,0,0,ct,ut,Re.image[gt]):e.texImage2D(n.TEXTURE_CUBE_MAP_POSITIVE_X+gt,ee+1,wt,ct,ut,Re.image[gt])}}}C(M)&&M.mipmapsAutoUpdate===!0&&T(n.TEXTURE_CUBE_MAP),yt.__version=j.version,M.onUpdate&&M.onUpdate(M)}E.__version=M.version}function St(E,M,k,st,j,yt){let vt=r.convert(k.format,k.colorSpace),tt=r.convert(k.type),K=S(k.internalFormat,vt,tt,k.normalized,k.colorSpace),_t=i.get(M),Ct=i.get(k);if(Ct.__renderTarget=M,!_t.__hasExternalTextures){let D=Math.max(1,M.width>>yt),J=Math.max(1,M.height>>yt);j===n.TEXTURE_3D||j===n.TEXTURE_2D_ARRAY?e.texImage3D(j,yt,K,D,J,M.depth,0,vt,tt,null):e.texImage2D(j,yt,K,D,J,0,vt,tt,null)}e.bindFramebuffer(n.FRAMEBUFFER,E),mt(M)?o.framebufferTexture2DMultisampleEXT(n.FRAMEBUFFER,st,j,Ct.__webglTexture,0,Se(M)):(j===n.TEXTURE_2D||j>=n.TEXTURE_CUBE_MAP_POSITIVE_X&&j<=n.TEXTURE_CUBE_MAP_NEGATIVE_Z)&&n.framebufferTexture2D(n.FRAMEBUFFER,st,j,Ct.__webglTexture,yt),e.bindFramebuffer(n.FRAMEBUFFER,null)}function Yt(E,M,k){if(n.bindRenderbuffer(n.RENDERBUFFER,E),M.depthBuffer){let st=M.depthTexture,j=st&&st.isDepthTexture?st.type:null,yt=x(M.stencilBuffer,j),vt=M.stencilBuffer?n.DEPTH_STENCIL_ATTACHMENT:n.DEPTH_ATTACHMENT;mt(M)?o.renderbufferStorageMultisampleEXT(n.RENDERBUFFER,Se(M),yt,M.width,M.height):k?n.renderbufferStorageMultisample(n.RENDERBUFFER,Se(M),yt,M.width,M.height):n.renderbufferStorage(n.RENDERBUFFER,yt,M.width,M.height),n.framebufferRenderbuffer(n.FRAMEBUFFER,vt,n.RENDERBUFFER,E)}else{let st=M.textures;for(let j=0;j<st.length;j++){let yt=st[j],vt=r.convert(yt.format,yt.colorSpace),tt=r.convert(yt.type),K=S(yt.internalFormat,vt,tt,yt.normalized,yt.colorSpace);mt(M)?o.renderbufferStorageMultisampleEXT(n.RENDERBUFFER,Se(M),K,M.width,M.height):k?n.renderbufferStorageMultisample(n.RENDERBUFFER,Se(M),K,M.width,M.height):n.renderbufferStorage(n.RENDERBUFFER,K,M.width,M.height)}}n.bindRenderbuffer(n.RENDERBUFFER,null)}function Ut(E,M,k){let st=M.isWebGLCubeRenderTarget===!0;if(e.bindFramebuffer(n.FRAMEBUFFER,E),!(M.depthTexture&&M.depthTexture.isDepthTexture))throw new Error("THREE.WebGLTextures: renderTarget.depthTexture must be an instance of THREE.DepthTexture.");let j=i.get(M.depthTexture);j.__renderTarget=M;let yt=st?M.depthTexture.image[0]:M.depthTexture.image;(!j.__webglTexture||yt.width!==M.width||yt.height!==M.height)&&(yt.width=M.width,yt.height=M.height,M.depthTexture.needsUpdate=!0),st?Mt(M.depthTexture,0):Et(M.depthTexture,0);let vt=j.__webglTexture,tt=Se(M),K=st?n.TEXTURE_CUBE_MAP_POSITIVE_X+k:n.TEXTURE_2D,_t=M.depthTexture.format===hi?n.DEPTH_STENCIL_ATTACHMENT:n.DEPTH_ATTACHMENT;if(M.depthTexture.format===ai)mt(M)?o.framebufferTexture2DMultisampleEXT(n.FRAMEBUFFER,_t,K,vt,0,tt):n.framebufferTexture2D(n.FRAMEBUFFER,_t,K,vt,0);else if(M.depthTexture.format===hi)mt(M)?o.framebufferTexture2DMultisampleEXT(n.FRAMEBUFFER,_t,K,vt,0,tt):n.framebufferTexture2D(n.FRAMEBUFFER,_t,K,vt,0);else throw new Error("THREE.WebGLTextures: Unknown depthTexture format.")}function Qt(E){let M=i.get(E),k=E.isWebGLCubeRenderTarget===!0;if(M.__boundDepthTexture!==E.depthTexture){let st=E.depthTexture;if(M.__depthDisposeCallback&&M.__depthDisposeCallback(),st){let j=()=>{delete M.__boundDepthTexture,delete M.__depthDisposeCallback,st.removeEventListener("dispose",j)};st.addEventListener("dispose",j),M.__depthDisposeCallback=j}M.__boundDepthTexture=st}if(E.depthTexture&&!M.__autoAllocateDepthBuffer)if(k)for(let st=0;st<6;st++)Ut(M.__webglFramebuffer[st],E,st);else E.texture.mipmaps.length>0?Ut(M.__webglFramebuffer[0],E,0):Ut(M.__webglFramebuffer,E,0);else if(k){M.__webglDepthbuffer=[];for(let st=0;st<6;st++)if(e.bindFramebuffer(n.FRAMEBUFFER,M.__webglFramebuffer[st]),M.__webglDepthbuffer[st]===void 0)M.__webglDepthbuffer[st]=n.createRenderbuffer(),Yt(M.__webglDepthbuffer[st],E,!1);else{let j=E.stencilBuffer?n.DEPTH_STENCIL_ATTACHMENT:n.DEPTH_ATTACHMENT,yt=M.__webglDepthbuffer[st];n.bindRenderbuffer(n.RENDERBUFFER,yt),n.framebufferRenderbuffer(n.FRAMEBUFFER,j,n.RENDERBUFFER,yt)}}else if(E.texture.mipmaps.length>0?e.bindFramebuffer(n.FRAMEBUFFER,M.__webglFramebuffer[0]):e.bindFramebuffer(n.FRAMEBUFFER,M.__webglFramebuffer),M.__webglDepthbuffer===void 0)M.__webglDepthbuffer=n.createRenderbuffer(),Yt(M.__webglDepthbuffer,E,!1);else{let j=E.stencilBuffer?n.DEPTH_STENCIL_ATTACHMENT:n.DEPTH_ATTACHMENT,yt=M.__webglDepthbuffer;n.bindRenderbuffer(n.RENDERBUFFER,yt),n.framebufferRenderbuffer(n.FRAMEBUFFER,j,n.RENDERBUFFER,yt)}e.bindFramebuffer(n.FRAMEBUFFER,null)}function ce(E,M,k){let st=i.get(E);M!==void 0&&St(st.__webglFramebuffer,E,E.texture,n.COLOR_ATTACHMENT0,n.TEXTURE_2D,0),k!==void 0&&Qt(E)}function le(E){let M=E.texture,k=i.get(E),st=i.get(M);E.addEventListener("dispose",V),N(E);let j=E.textures,yt=E.isWebGLCubeRenderTarget===!0,vt=j.length>1;if(vt||(st.__webglTexture===void 0&&(st.__webglTexture=n.createTexture()),st.__version=M.version,a.memory.textures++),yt){k.__webglFramebuffer=[];for(let tt=0;tt<6;tt++)if(M.mipmaps.length>0){k.__webglFramebuffer[tt]=[];for(let K=0;K<M.mipmaps.length;K++)k.__webglFramebuffer[tt][K]=n.createFramebuffer()}else k.__webglFramebuffer[tt]=n.createFramebuffer()}else{if(M.mipmaps.length>0){k.__webglFramebuffer=[];for(let tt=0;tt<M.mipmaps.length;tt++)k.__webglFramebuffer[tt]=n.createFramebuffer()}else k.__webglFramebuffer=n.createFramebuffer();if(vt)for(let tt=0,K=j.length;tt<K;tt++){let _t=i.get(j[tt]);_t.__webglTexture===void 0&&(_t.__webglTexture=n.createTexture(),a.memory.textures++)}if(E.samples>0&&mt(E)===!1){k.__webglMultisampledFramebuffer=n.createFramebuffer(),k.__webglColorRenderbuffer=[],e.bindFramebuffer(n.FRAMEBUFFER,k.__webglMultisampledFramebuffer);for(let tt=0;tt<j.length;tt++){let K=j[tt];k.__webglColorRenderbuffer[tt]=n.createRenderbuffer(),n.bindRenderbuffer(n.RENDERBUFFER,k.__webglColorRenderbuffer[tt]);let _t=r.convert(K.format,K.colorSpace),Ct=r.convert(K.type),D=S(K.internalFormat,_t,Ct,K.normalized,K.colorSpace,E.isXRRenderTarget===!0),J=Se(E);n.renderbufferStorageMultisample(n.RENDERBUFFER,J,D,E.width,E.height),n.framebufferRenderbuffer(n.FRAMEBUFFER,n.COLOR_ATTACHMENT0+tt,n.RENDERBUFFER,k.__webglColorRenderbuffer[tt])}n.bindRenderbuffer(n.RENDERBUFFER,null),E.depthBuffer&&(k.__webglDepthRenderbuffer=n.createRenderbuffer(),Yt(k.__webglDepthRenderbuffer,E,!0)),e.bindFramebuffer(n.FRAMEBUFFER,null)}}if(yt){e.bindTexture(n.TEXTURE_CUBE_MAP,st.__webglTexture),ne(n.TEXTURE_CUBE_MAP,M);for(let tt=0;tt<6;tt++)if(M.mipmaps.length>0)for(let K=0;K<M.mipmaps.length;K++)St(k.__webglFramebuffer[tt][K],E,M,n.COLOR_ATTACHMENT0,n.TEXTURE_CUBE_MAP_POSITIVE_X+tt,K);else St(k.__webglFramebuffer[tt],E,M,n.COLOR_ATTACHMENT0,n.TEXTURE_CUBE_MAP_POSITIVE_X+tt,0);C(M)?T(n.TEXTURE_CUBE_MAP):M.mipmaps.length>0&&n.texParameteri(n.TEXTURE_CUBE_MAP,n.TEXTURE_MAX_LEVEL,M.mipmaps.length-1),e.unbindTexture()}else if(vt){for(let tt=0,K=j.length;tt<K;tt++){let _t=j[tt],Ct=i.get(_t),D=n.TEXTURE_2D;(E.isWebGL3DRenderTarget||E.isWebGLArrayRenderTarget)&&(D=E.isWebGL3DRenderTarget?n.TEXTURE_3D:n.TEXTURE_2D_ARRAY),e.bindTexture(D,Ct.__webglTexture),ne(D,_t),St(k.__webglFramebuffer,E,_t,n.COLOR_ATTACHMENT0+tt,D,0),C(_t)&&T(D)}e.unbindTexture()}else{let tt=n.TEXTURE_2D;if((E.isWebGL3DRenderTarget||E.isWebGLArrayRenderTarget)&&(tt=E.isWebGL3DRenderTarget?n.TEXTURE_3D:n.TEXTURE_2D_ARRAY),e.bindTexture(tt,st.__webglTexture),ne(tt,M),M.mipmaps.length>0)for(let K=0;K<M.mipmaps.length;K++)St(k.__webglFramebuffer[K],E,M,n.COLOR_ATTACHMENT0,tt,K);else St(k.__webglFramebuffer,E,M,n.COLOR_ATTACHMENT0,tt,0);C(M)?T(tt):M.mipmaps.length>0&&n.texParameteri(tt,n.TEXTURE_MAX_LEVEL,M.mipmaps.length-1),e.unbindTexture()}E.depthBuffer&&Qt(E)}function O(E){let M=E.textures;for(let k=0,st=M.length;k<st;k++){let j=M[k];if(C(j)&&j.mipmapsAutoUpdate===!0){let yt=A(E),vt=i.get(j).__webglTexture;e.bindTexture(yt,vt),T(yt),e.unbindTexture()}}}let Ne=[];function jt(E){if(E.samples>0){if(mt(E)===!1){let M=E.textures,k=E.width,st=E.height,j=n.COLOR_BUFFER_BIT,yt=E.stencilBuffer?n.DEPTH_STENCIL_ATTACHMENT:n.DEPTH_ATTACHMENT,vt=i.get(E),tt=M.length>1;if(tt)for(let _t=0;_t<M.length;_t++)e.bindFramebuffer(n.FRAMEBUFFER,vt.__webglMultisampledFramebuffer),n.framebufferRenderbuffer(n.FRAMEBUFFER,n.COLOR_ATTACHMENT0+_t,n.RENDERBUFFER,null),e.bindFramebuffer(n.FRAMEBUFFER,vt.__webglFramebuffer),n.framebufferTexture2D(n.DRAW_FRAMEBUFFER,n.COLOR_ATTACHMENT0+_t,n.TEXTURE_2D,null,0);e.bindFramebuffer(n.READ_FRAMEBUFFER,vt.__webglMultisampledFramebuffer),E.texture.mipmaps.length>0?e.bindFramebuffer(n.DRAW_FRAMEBUFFER,vt.__webglFramebuffer[0]):e.bindFramebuffer(n.DRAW_FRAMEBUFFER,vt.__webglFramebuffer);for(let _t=0;_t<M.length;_t++){if(E.resolveDepthBuffer&&(E.depthBuffer&&(j|=n.DEPTH_BUFFER_BIT),E.stencilBuffer&&E.resolveStencilBuffer&&(j|=n.STENCIL_BUFFER_BIT)),tt){n.framebufferRenderbuffer(n.READ_FRAMEBUFFER,n.COLOR_ATTACHMENT0,n.RENDERBUFFER,vt.__webglColorRenderbuffer[_t]);let Ct=i.get(M[_t]).__webglTexture;n.framebufferTexture2D(n.DRAW_FRAMEBUFFER,n.COLOR_ATTACHMENT0,n.TEXTURE_2D,Ct,0)}n.blitFramebuffer(0,0,k,st,0,0,k,st,j,n.NEAREST),l===!0&&(Ne.length=0,Ne.push(n.COLOR_ATTACHMENT0+_t),E.depthBuffer&&E.storeMultisampledDepthBuffer===!1&&Ne.push(yt),n.invalidateFramebuffer(n.READ_FRAMEBUFFER,Ne))}if(e.bindFramebuffer(n.READ_FRAMEBUFFER,null),e.bindFramebuffer(n.DRAW_FRAMEBUFFER,null),tt)for(let _t=0;_t<M.length;_t++){e.bindFramebuffer(n.FRAMEBUFFER,vt.__webglMultisampledFramebuffer),n.framebufferRenderbuffer(n.FRAMEBUFFER,n.COLOR_ATTACHMENT0+_t,n.RENDERBUFFER,vt.__webglColorRenderbuffer[_t]);let Ct=i.get(M[_t]).__webglTexture;e.bindFramebuffer(n.FRAMEBUFFER,vt.__webglFramebuffer),n.framebufferTexture2D(n.DRAW_FRAMEBUFFER,n.COLOR_ATTACHMENT0+_t,n.TEXTURE_2D,Ct,0)}e.bindFramebuffer(n.DRAW_FRAMEBUFFER,vt.__webglMultisampledFramebuffer)}else if(E.depthBuffer&&E.storeMultisampledDepthBuffer===!1&&l){let M=E.stencilBuffer?n.DEPTH_STENCIL_ATTACHMENT:n.DEPTH_ATTACHMENT;n.invalidateFramebuffer(n.DRAW_FRAMEBUFFER,[M])}}}function Se(E){return Math.min(s.maxSamples,E.samples)}function mt(E){let M=i.get(E);return E.samples>0&&t.has("WEBGL_multisampled_render_to_texture")===!0&&M.__useRenderToTexture!==!1}function Ue(E){let M=a.render.frame;h.get(E)!==M&&(h.set(E,M),E.update())}function H(E,M){let k=E.colorSpace,st=E.format,j=E.type;return E.isCompressedTexture===!0||E.isVideoTexture===!0||k!==Rr&&k!==Li&&(ye.getTransfer(k)===Le?(st!==Jn||j!==bn)&&Jt("WebGLTextures: sRGB encoded textures have to use RGBAFormat and UnsignedByteType."):Kt("WebGLTextures: Unsupported texture color space:",k)),M}function ht(E){return typeof HTMLImageElement<"u"&&E instanceof HTMLImageElement?(c.width=E.naturalWidth||E.width,c.height=E.naturalHeight||E.height):typeof VideoFrame<"u"&&E instanceof VideoFrame?(c.width=E.displayWidth,c.height=E.displayHeight):(c.width=E.width,c.height=E.height),c}this.allocateTextureUnit=Ht,this.resetTextureUnits=rt,this.getTextureUnits=bt,this.setTextureUnits=Pt,this.setTexture2D=Et,this.setTexture2DArray=Ft,this.setTexture3D=Wt,this.setTextureCube=Mt,this.rebindTextures=ce,this.setupRenderTarget=le,this.updateRenderTargetMipmap=O,this.updateMultisampleRenderTarget=jt,this.setupDepthRenderbuffer=Qt,this.setupFrameBufferTexture=St,this.useMultisampledRTT=mt,this.dispose=q}function hv(n,t){function e(i,s=Li){let r,a=ye.getTransfer(s);if(i===bn)return n.UNSIGNED_BYTE;if(i===Zo)return n.UNSIGNED_SHORT_4_4_4_4;if(i===Ko)return n.UNSIGNED_SHORT_5_5_5_1;if(i===lh)return n.UNSIGNED_INT_5_9_9_9_REV;if(i===ch)return n.UNSIGNED_INT_10F_11F_11F_REV;if(i===ah)return n.BYTE;if(i===oh)return n.SHORT;if(i===sr)return n.UNSIGNED_SHORT;if(i===Yo)return n.INT;if(i===$n)return n.UNSIGNED_INT;if(i===un)return n.FLOAT;if(i===Dn)return n.HALF_FLOAT;if(i===hh)return n.ALPHA;if(i===uh)return n.RGB;if(i===Jn)return n.RGBA;if(i===ai)return n.DEPTH_COMPONENT;if(i===hi)return n.DEPTH_STENCIL;if(i===$o)return n.RED;if(i===Jo)return n.RED_INTEGER;if(i===Ki)return n.RG;if(i===Qo)return n.RG_INTEGER;if(i===jo)return n.RGBA_INTEGER;if(i===ia||i===sa||i===ra||i===aa)if(a===Le)if(r=t.get("WEBGL_compressed_texture_s3tc_srgb"),r!==null){if(i===ia)return r.COMPRESSED_SRGB_S3TC_DXT1_EXT;if(i===sa)return r.COMPRESSED_SRGB_ALPHA_S3TC_DXT1_EXT;if(i===ra)return r.COMPRESSED_SRGB_ALPHA_S3TC_DXT3_EXT;if(i===aa)return r.COMPRESSED_SRGB_ALPHA_S3TC_DXT5_EXT}else return null;else if(r=t.get("WEBGL_compressed_texture_s3tc"),r!==null){if(i===ia)return r.COMPRESSED_RGB_S3TC_DXT1_EXT;if(i===sa)return r.COMPRESSED_RGBA_S3TC_DXT1_EXT;if(i===ra)return r.COMPRESSED_RGBA_S3TC_DXT3_EXT;if(i===aa)return r.COMPRESSED_RGBA_S3TC_DXT5_EXT}else return null;if(i===tl||i===el||i===nl||i===il)if(r=t.get("WEBGL_compressed_texture_pvrtc"),r!==null){if(i===tl)return r.COMPRESSED_RGB_PVRTC_4BPPV1_IMG;if(i===el)return r.COMPRESSED_RGB_PVRTC_2BPPV1_IMG;if(i===nl)return r.COMPRESSED_RGBA_PVRTC_4BPPV1_IMG;if(i===il)return r.COMPRESSED_RGBA_PVRTC_2BPPV1_IMG}else return null;if(i===sl||i===rl||i===al||i===ol||i===ll||i===oa||i===cl)if(r=t.get("WEBGL_compressed_texture_etc"),r!==null){if(i===sl||i===rl)return a===Le?r.COMPRESSED_SRGB8_ETC2:r.COMPRESSED_RGB8_ETC2;if(i===al)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ETC2_EAC:r.COMPRESSED_RGBA8_ETC2_EAC;if(i===ol)return r.COMPRESSED_R11_EAC;if(i===ll)return r.COMPRESSED_SIGNED_R11_EAC;if(i===oa)return r.COMPRESSED_RG11_EAC;if(i===cl)return r.COMPRESSED_SIGNED_RG11_EAC}else return null;if(i===hl||i===ul||i===dl||i===fl||i===pl||i===ml||i===gl||i===_l||i===xl||i===vl||i===yl||i===Ml||i===Sl||i===bl)if(r=t.get("WEBGL_compressed_texture_astc"),r!==null){if(i===hl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_4x4_KHR:r.COMPRESSED_RGBA_ASTC_4x4_KHR;if(i===ul)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_5x4_KHR:r.COMPRESSED_RGBA_ASTC_5x4_KHR;if(i===dl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_5x5_KHR:r.COMPRESSED_RGBA_ASTC_5x5_KHR;if(i===fl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_6x5_KHR:r.COMPRESSED_RGBA_ASTC_6x5_KHR;if(i===pl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_6x6_KHR:r.COMPRESSED_RGBA_ASTC_6x6_KHR;if(i===ml)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_8x5_KHR:r.COMPRESSED_RGBA_ASTC_8x5_KHR;if(i===gl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_8x6_KHR:r.COMPRESSED_RGBA_ASTC_8x6_KHR;if(i===_l)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_8x8_KHR:r.COMPRESSED_RGBA_ASTC_8x8_KHR;if(i===xl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x5_KHR:r.COMPRESSED_RGBA_ASTC_10x5_KHR;if(i===vl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x6_KHR:r.COMPRESSED_RGBA_ASTC_10x6_KHR;if(i===yl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x8_KHR:r.COMPRESSED_RGBA_ASTC_10x8_KHR;if(i===Ml)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x10_KHR:r.COMPRESSED_RGBA_ASTC_10x10_KHR;if(i===Sl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_12x10_KHR:r.COMPRESSED_RGBA_ASTC_12x10_KHR;if(i===bl)return a===Le?r.COMPRESSED_SRGB8_ALPHA8_ASTC_12x12_KHR:r.COMPRESSED_RGBA_ASTC_12x12_KHR}else return null;if(i===Tl||i===wl||i===Al)if(r=t.get("EXT_texture_compression_bptc"),r!==null){if(i===Tl)return a===Le?r.COMPRESSED_SRGB_ALPHA_BPTC_UNORM_EXT:r.COMPRESSED_RGBA_BPTC_UNORM_EXT;if(i===wl)return r.COMPRESSED_RGB_BPTC_SIGNED_FLOAT_EXT;if(i===Al)return r.COMPRESSED_RGB_BPTC_UNSIGNED_FLOAT_EXT}else return null;if(i===El||i===Cl||i===la||i===Rl)if(r=t.get("EXT_texture_compression_rgtc"),r!==null){if(i===El)return r.COMPRESSED_RED_RGTC1_EXT;if(i===Cl)return r.COMPRESSED_SIGNED_RED_RGTC1_EXT;if(i===la)return r.COMPRESSED_RED_GREEN_RGTC2_EXT;if(i===Rl)return r.COMPRESSED_SIGNED_RED_GREEN_RGTC2_EXT}else return null;return i===ds?n.UNSIGNED_INT_24_8:n[i]!==void 0?n[i]:null}return{convert:e}}var uv=`
void main() {

	gl_Position = vec4( position, 1.0 );

}`,dv=`
uniform sampler2DArray depthColor;
uniform float depthWidth;
uniform float depthHeight;

void main() {

	vec2 coord = vec2( gl_FragCoord.x / depthWidth, gl_FragCoord.y / depthHeight );

	if ( coord.x >= 1.0 ) {

		gl_FragDepth = texture( depthColor, vec3( coord.x - 1.0, coord.y, 1 ) ).r;

	} else {

		gl_FragDepth = texture( depthColor, vec3( coord.x, coord.y, 0 ) ).r;

	}

}`,Dh=class{constructor(){this.texture=null,this.mesh=null,this.depthNear=0,this.depthFar=0}init(t,e){if(this.texture===null){let i=new Br(t.texture);(t.depthNear!==e.depthNear||t.depthFar!==e.depthFar)&&(this.depthNear=t.depthNear,this.depthFar=t.depthFar),this.texture=i}}getMesh(t){if(this.texture!==null&&this.mesh===null){let e=t.cameras[0].viewport,i=new mn({vertexShader:uv,fragmentShader:dv,uniforms:{depthColor:{value:this.texture},depthWidth:{value:e.z},depthHeight:{value:e.w}}});this.mesh=new xe(new as(20,20),i)}return this.mesh}reset(){this.texture=null,this.mesh=null}getDepthTexture(){return this.texture}},Nh=class extends oi{constructor(t,e){super();let i=this,s=null,r=1,a=null,o="local-floor",l=1,c=null,h=null,d=null,u=null,p=null,g=null,v=typeof XRWebGLBinding<"u",m=new Dh,_={},b=e.getContextAttributes(),C=null,T=null,A=[],S=[],x=new ft,w=null,N=null,P=new xn;P.viewport=new De;let B=new xn;B.viewport=new De;let V=[P,B],F=new Xo,W=null,q=null;this.cameraAutoUpdate=!0,this.enabled=!1,this.isPresenting=!1,this.getController=function(it){let Et=A[it];return Et===void 0&&(Et=new Hs,A[it]=Et),Et.getTargetRaySpace()},this.getControllerGrip=function(it){let Et=A[it];return Et===void 0&&(Et=new Hs,A[it]=Et),Et.getGripSpace()},this.getHand=function(it){let Et=A[it];return Et===void 0&&(Et=new Hs,A[it]=Et),Et.getHandSpace()};function nt(it){let Et=S.indexOf(it.inputSource);if(Et===-1)return;let Ft=A[Et];Ft!==void 0&&(Ft.update(it.inputSource,it.frame,c||a),Ft.dispatchEvent({type:it.type,data:it.inputSource}))}function X(){s.removeEventListener("select",nt),s.removeEventListener("selectstart",nt),s.removeEventListener("selectend",nt),s.removeEventListener("squeeze",nt),s.removeEventListener("squeezestart",nt),s.removeEventListener("squeezeend",nt),s.removeEventListener("end",X),s.removeEventListener("inputsourceschange",lt);for(let it=0;it<A.length;it++){let Et=S[it];Et!==null&&(S[it]=null,A[it].disconnect(Et))}W=null,q=null,m.reset();for(let it in _)delete _[it];if(t.setRenderTarget(C),p=null,u=null,d=null,s=null,T=null,Ht.stop(),i.isPresenting=!1,t.setPixelRatio(w),t.setSize(x.width,x.height,!1),N!==null){let it=N.camera;it.fov=N.fov,it.zoom=N.zoom,it.updateProjectionMatrix(),N=null}i.dispatchEvent({type:"sessionend"})}this.setFramebufferScaleFactor=function(it){r=it,i.isPresenting===!0&&Jt("WebXRManager: Cannot change framebuffer scale while presenting.")},this.setReferenceSpaceType=function(it){o=it,i.isPresenting===!0&&Jt("WebXRManager: Cannot change reference space type while presenting.")},this.getReferenceSpace=function(){return c||a},this.setReferenceSpace=function(it){c=it},this.getBaseLayer=function(){return u!==null?u:p},this.getBinding=function(){return d===null&&v&&(d=new XRWebGLBinding(s,e)),d},this.getFrame=function(){return g},this.getSession=function(){return s},this.setSession=async function(it){if(s=it,s!==null){if(C=t.getRenderTarget(),s.addEventListener("select",nt),s.addEventListener("selectstart",nt),s.addEventListener("selectend",nt),s.addEventListener("squeeze",nt),s.addEventListener("squeezestart",nt),s.addEventListener("squeezeend",nt),s.addEventListener("end",X),s.addEventListener("inputsourceschange",lt),b.xrCompatible!==!0&&await e.makeXRCompatible(),w=t.getPixelRatio(),t.getSize(x),v&&"createProjectionLayer"in XRWebGLBinding.prototype){let Ft=null,Wt=null,Mt=null;b.depth&&(Mt=b.stencil?e.DEPTH24_STENCIL8:e.DEPTH_COMPONENT24,Ft=b.stencil?hi:ai,Wt=b.stencil?ds:$n);let Gt={colorFormat:e.RGBA8,depthFormat:Mt,scaleFactor:r};d=this.getBinding(),u=d.createProjectionLayer(Gt),s.updateRenderState({layers:[u]}),t.setPixelRatio(1),t.setSize(u.textureWidth,u.textureHeight,!1),T=new hn(u.textureWidth,u.textureHeight,{format:Jn,type:bn,depthTexture:new Zn(u.textureWidth,u.textureHeight,Wt,void 0,void 0,void 0,void 0,void 0,void 0,Ft),stencilBuffer:b.stencil,colorSpace:t.outputColorSpace,samples:b.antialias?4:0,resolveDepthBuffer:u.ignoreDepthValues===!1,resolveStencilBuffer:u.ignoreDepthValues===!1,storeMultisampledDepthBuffer:u.ignoreDepthValues===!1,storeMultisampledStencilBuffer:u.ignoreDepthValues===!1})}else{let Ft={antialias:b.antialias,alpha:!0,depth:b.depth,stencil:b.stencil,framebufferScaleFactor:r};p=new XRWebGLLayer(s,e,Ft),s.updateRenderState({baseLayer:p}),t.setPixelRatio(1),t.setSize(p.framebufferWidth,p.framebufferHeight,!1),T=new hn(p.framebufferWidth,p.framebufferHeight,{format:Jn,type:bn,colorSpace:t.outputColorSpace,stencilBuffer:b.stencil,resolveDepthBuffer:p.ignoreDepthValues===!1,resolveStencilBuffer:p.ignoreDepthValues===!1,storeMultisampledDepthBuffer:p.ignoreDepthValues===!1,storeMultisampledStencilBuffer:p.ignoreDepthValues===!1})}T.isXRRenderTarget=!0,this.setFoveation(l),c=null,a=await s.requestReferenceSpace(o),Ht.setContext(s),Ht.start(),i.isPresenting=!0,i.dispatchEvent({type:"sessionstart"})}},this.getEnvironmentBlendMode=function(){if(s!==null)return s.environmentBlendMode},this.getDepthTexture=function(){return m.getDepthTexture()};function lt(it){for(let Et=0;Et<it.removed.length;Et++){let Ft=it.removed[Et],Wt=S.indexOf(Ft);Wt>=0&&(S[Wt]=null,A[Wt].disconnect(Ft))}for(let Et=0;Et<it.added.length;Et++){let Ft=it.added[Et],Wt=S.indexOf(Ft);if(Wt===-1){for(let Gt=0;Gt<A.length;Gt++)if(Gt>=S.length){S.push(Ft),Wt=Gt;break}else if(S[Gt]===null){S[Gt]=Ft,Wt=Gt;break}if(Wt===-1)break}let Mt=A[Wt];Mt&&Mt.connect(Ft)}}function Q(it,Et){Et===null?it.matrixWorld.copy(it.matrix):it.matrixWorld.multiplyMatrices(Et.matrixWorld,it.matrix),it.matrixWorldInverse.copy(it.matrixWorld).invert()}this.updateCamera=function(it){if(s===null)return;let Et=it.near,Ft=it.far;m.texture!==null&&(m.depthNear>0&&(Et=m.depthNear),m.depthFar>0&&(Ft=m.depthFar)),F.near=B.near=P.near=Et,F.far=B.far=P.far=Ft,(W!==F.near||q!==F.far)&&(s.updateRenderState({depthNear:F.near,depthFar:F.far}),W=F.near,q=F.far),F.layers.mask=it.layers.mask|6,P.layers.mask=F.layers.mask&-5,B.layers.mask=F.layers.mask&-3;let Wt=it.parent,Mt=F.cameras;Q(F,Wt);for(let Gt=0;Gt<Mt.length;Gt++)Q(Mt[Gt],Wt);F.projectionMatrix.copy(P.projectionMatrix),F.projectionMatrixInverse.copy(P.projectionMatrixInverse),N===null&&it.isPerspectiveCamera&&(N={camera:it,fov:it.fov,zoom:it.zoom}),rt(it,F,Wt)};function rt(it,Et,Ft){Ft===null?it.matrix.copy(Et.matrixWorld):(it.matrix.copy(Ft.matrixWorld),it.matrix.invert(),it.matrix.multiply(Et.matrixWorld)),it.matrix.decompose(it.position,it.quaternion,it.scale),it.updateMatrixWorld(!0),it.projectionMatrix.copy(Et.projectionMatrix),it.projectionMatrixInverse.copy(Et.projectionMatrixInverse),it.isPerspectiveCamera&&(it.fov=yo*2*Math.atan(1/it.projectionMatrix.elements[5]),it.zoom=1)}this.getCamera=function(){return F},this.getFoveation=function(){if(!(u===null&&p===null))return l},this.setFoveation=function(it){l=it,u!==null&&(u.fixedFoveation=it),p!==null&&p.fixedFoveation!==void 0&&(p.fixedFoveation=it)},this.hasDepthSensing=function(){return m.texture!==null},this.getDepthSensingMesh=function(){return m.getMesh(F)},this.getCameraTexture=function(it){return _[it]};let bt=null;function Pt(it,Et){if(h=Et.getViewerPose(c||a),g=Et,h!==null){let Ft=h.views;p!==null&&(t.setRenderTargetFramebuffer(T,p.framebuffer),t.setRenderTarget(T));let Wt=!1;Ft.length!==F.cameras.length&&(F.cameras.length=0,Wt=!0);for(let qt=0;qt<Ft.length;qt++){let ne=Ft[qt],ie=null;if(p!==null)ie=p.getViewport(ne);else{let Tt=d.getViewSubImage(u,ne);ie=Tt.viewport,qt===0&&(t.setRenderTargetTextures(T,Tt.colorTexture,Tt.depthStencilTexture),t.setRenderTarget(T))}let at=V[qt];at===void 0&&(at=new xn,at.layers.enable(qt),at.viewport=new De,V[qt]=at),at.matrix.fromArray(ne.transform.matrix),at.matrix.decompose(at.position,at.quaternion,at.scale),at.projectionMatrix.fromArray(ne.projectionMatrix),at.projectionMatrixInverse.copy(at.projectionMatrix).invert(),at.viewport.set(ie.x,ie.y,ie.width,ie.height),qt===0&&(F.matrix.copy(at.matrix),F.matrix.decompose(F.position,F.quaternion,F.scale)),Wt===!0&&F.cameras.push(at)}let Mt=s.enabledFeatures;if(Mt&&Mt.includes("depth-sensing")&&s.depthUsage=="gpu-optimized"&&v){d=i.getBinding();let qt=d.getDepthInformation(Ft[0]);qt&&qt.isValid&&qt.texture&&m.init(qt,s.renderState)}if(Mt&&Mt.includes("camera-access")&&v){t.state.unbindTexture(),d=i.getBinding();for(let qt=0;qt<Ft.length;qt++){let ne=Ft[qt].camera;if(ne){let ie=_[ne];ie||(ie=new Br,_[ne]=ie);let at=d.getCameraImage(ne);ie.sourceTexture=at}}}}for(let Ft=0;Ft<A.length;Ft++){let Wt=S[Ft],Mt=A[Ft];Wt!==null&&Mt!==void 0&&Mt.update(Wt,Et,c||a)}bt&&bt(it,Et),Et.detectedPlanes&&i.dispatchEvent({type:"planesdetected",data:Et}),g=null}let Ht=new lf;Ht.setAnimationLoop(Pt),this.setAnimationLoop=function(it){bt=it},this.dispose=function(){}}},fv=new ge,xf=new re;xf.set(-1,0,0,0,1,0,0,0,1);function pv(n,t){function e(m,_){m.matrixAutoUpdate===!0&&m.updateMatrix(),_.value.copy(m.matrix)}function i(m,_){_.color.getRGB(m.fogColor.value,yh(n)),_.isFog?(m.fogNear.value=_.near,m.fogFar.value=_.far):_.isFogExp2&&(m.fogDensity.value=_.density)}function s(m,_,b,C,T){_.isNodeMaterial?_.uniformsNeedUpdate=!1:_.isMeshBasicMaterial?r(m,_):_.isMeshLambertMaterial?(r(m,_),_.envMap&&(m.envMapIntensity.value=_.envMapIntensity)):_.isMeshToonMaterial?(r(m,_),d(m,_)):_.isMeshPhongMaterial?(r(m,_),h(m,_),_.envMap&&(m.envMapIntensity.value=_.envMapIntensity)):_.isMeshStandardMaterial?(r(m,_),u(m,_),_.isMeshPhysicalMaterial&&p(m,_,T)):_.isMeshMatcapMaterial?(r(m,_),g(m,_)):_.isMeshDepthMaterial?r(m,_):_.isMeshDistanceMaterial?(r(m,_),v(m,_)):_.isMeshNormalMaterial?r(m,_):_.isLineBasicMaterial?(a(m,_),_.isLineDashedMaterial&&o(m,_)):_.isPointsMaterial?l(m,_,b,C):_.isSpriteMaterial?c(m,_):_.isShadowMaterial?(m.color.value.copy(_.color),m.opacity.value=_.opacity):_.isShaderMaterial&&(_.uniformsNeedUpdate=!1)}function r(m,_){m.opacity.value=_.opacity,_.color&&m.diffuse.value.copy(_.color),_.emissive&&m.emissive.value.copy(_.emissive).multiplyScalar(_.emissiveIntensity),_.map&&(m.map.value=_.map,e(_.map,m.mapTransform)),_.alphaMap&&(m.alphaMap.value=_.alphaMap,e(_.alphaMap,m.alphaMapTransform)),_.bumpMap&&(m.bumpMap.value=_.bumpMap,e(_.bumpMap,m.bumpMapTransform),m.bumpScale.value=_.bumpScale,_.side===rn&&(m.bumpScale.value*=-1)),_.normalMap&&(m.normalMap.value=_.normalMap,e(_.normalMap,m.normalMapTransform),m.normalScale.value.copy(_.normalScale),_.side===rn&&m.normalScale.value.negate()),_.displacementMap&&(m.displacementMap.value=_.displacementMap,e(_.displacementMap,m.displacementMapTransform),m.displacementScale.value=_.displacementScale,m.displacementBias.value=_.displacementBias),_.emissiveMap&&(m.emissiveMap.value=_.emissiveMap,e(_.emissiveMap,m.emissiveMapTransform)),_.specularMap&&(m.specularMap.value=_.specularMap,e(_.specularMap,m.specularMapTransform)),_.alphaTest>0&&(m.alphaTest.value=_.alphaTest);let b=t.get(_),C=b.envMap,T=b.envMapRotation;C&&(m.envMap.value=C,m.envMapRotation.value.setFromMatrix4(fv.makeRotationFromEuler(T)).transpose(),C.isCubeTexture&&C.isRenderTargetTexture===!1&&m.envMapRotation.value.premultiply(xf),m.reflectivity.value=_.reflectivity,m.ior.value=_.ior,m.refractionRatio.value=_.refractionRatio),_.lightMap&&(m.lightMap.value=_.lightMap,m.lightMapIntensity.value=_.lightMapIntensity,e(_.lightMap,m.lightMapTransform)),_.aoMap&&(m.aoMap.value=_.aoMap,m.aoMapIntensity.value=_.aoMapIntensity,e(_.aoMap,m.aoMapTransform))}function a(m,_){m.diffuse.value.copy(_.color),m.opacity.value=_.opacity,_.map&&(m.map.value=_.map,e(_.map,m.mapTransform))}function o(m,_){m.dashSize.value=_.dashSize,m.totalSize.value=_.dashSize+_.gapSize,m.scale.value=_.scale}function l(m,_,b,C){m.diffuse.value.copy(_.color),m.opacity.value=_.opacity,m.size.value=_.size*b,m.scale.value=C*.5,_.map&&(m.map.value=_.map,e(_.map,m.uvTransform)),_.alphaMap&&(m.alphaMap.value=_.alphaMap,e(_.alphaMap,m.alphaMapTransform)),_.alphaTest>0&&(m.alphaTest.value=_.alphaTest)}function c(m,_){m.diffuse.value.copy(_.color),m.opacity.value=_.opacity,m.rotation.value=_.rotation,_.map&&(m.map.value=_.map,e(_.map,m.mapTransform)),_.alphaMap&&(m.alphaMap.value=_.alphaMap,e(_.alphaMap,m.alphaMapTransform)),_.alphaTest>0&&(m.alphaTest.value=_.alphaTest)}function h(m,_){m.specular.value.copy(_.specular),m.shininess.value=Math.max(_.shininess,1e-4)}function d(m,_){_.gradientMap&&(m.gradientMap.value=_.gradientMap)}function u(m,_){m.metalness.value=_.metalness,_.metalnessMap&&(m.metalnessMap.value=_.metalnessMap,e(_.metalnessMap,m.metalnessMapTransform)),m.roughness.value=_.roughness,_.roughnessMap&&(m.roughnessMap.value=_.roughnessMap,e(_.roughnessMap,m.roughnessMapTransform)),_.envMap&&(m.envMapIntensity.value=_.envMapIntensity)}function p(m,_,b){m.ior.value=_.ior,_.diffuseRoughness>0&&(m.diffuseRoughness.value=_.diffuseRoughness,_.diffuseRoughnessMap&&(m.diffuseRoughnessMap.value=_.diffuseRoughnessMap,e(_.diffuseRoughnessMap,m.diffuseRoughnessMapTransform))),_.sheen>0&&(m.sheenColor.value.copy(_.sheenColor).multiplyScalar(_.sheen),m.sheenRoughness.value=_.sheenRoughness,_.sheenColorMap&&(m.sheenColorMap.value=_.sheenColorMap,e(_.sheenColorMap,m.sheenColorMapTransform)),_.sheenRoughnessMap&&(m.sheenRoughnessMap.value=_.sheenRoughnessMap,e(_.sheenRoughnessMap,m.sheenRoughnessMapTransform))),_.clearcoat>0&&(m.clearcoat.value=_.clearcoat,m.clearcoatRoughness.value=_.clearcoatRoughness,_.clearcoatMap&&(m.clearcoatMap.value=_.clearcoatMap,e(_.clearcoatMap,m.clearcoatMapTransform)),_.clearcoatRoughnessMap&&(m.clearcoatRoughnessMap.value=_.clearcoatRoughnessMap,e(_.clearcoatRoughnessMap,m.clearcoatRoughnessMapTransform)),_.clearcoatNormalMap&&(m.clearcoatNormalMap.value=_.clearcoatNormalMap,e(_.clearcoatNormalMap,m.clearcoatNormalMapTransform),m.clearcoatNormalScale.value.copy(_.clearcoatNormalScale),_.side===rn&&m.clearcoatNormalScale.value.negate())),_.dispersion>0&&(m.dispersion.value=_.dispersion),_.retroreflectivity>0&&(m.retroreflectivity.value=_.retroreflectivity),_.iridescence>0&&(m.iridescence.value=_.iridescence,m.iridescenceIOR.value=_.iridescenceIOR,m.iridescenceThicknessMinimum.value=_.iridescenceThicknessMinimum,m.iridescenceThicknessMaximum.value=_.iridescenceThicknessMaximum,_.iridescenceMap&&(m.iridescenceMap.value=_.iridescenceMap,e(_.iridescenceMap,m.iridescenceMapTransform)),_.iridescenceThicknessMap&&(m.iridescenceThicknessMap.value=_.iridescenceThicknessMap,e(_.iridescenceThicknessMap,m.iridescenceThicknessMapTransform))),_.transmission>0&&(m.transmission.value=_.transmission,m.transmissionSamplerMap.value=b.texture,m.transmissionSamplerSize.value.set(b.width,b.height),_.transmissionMap&&(m.transmissionMap.value=_.transmissionMap,e(_.transmissionMap,m.transmissionMapTransform)),m.thickness.value=_.thickness,_.thicknessMap&&(m.thicknessMap.value=_.thicknessMap,e(_.thicknessMap,m.thicknessMapTransform)),m.attenuationDistance.value=_.attenuationDistance,m.attenuationColor.value.copy(_.attenuationColor)),_.anisotropy>0&&(m.anisotropyVector.value.set(_.anisotropy*Math.cos(_.anisotropyRotation),_.anisotropy*Math.sin(_.anisotropyRotation)),_.anisotropyMap&&(m.anisotropyMap.value=_.anisotropyMap,e(_.anisotropyMap,m.anisotropyMapTransform))),m.specularIntensity.value=_.specularIntensity,m.specularColor.value.copy(_.specularColor),_.specularColorMap&&(m.specularColorMap.value=_.specularColorMap,e(_.specularColorMap,m.specularColorMapTransform)),_.specularIntensityMap&&(m.specularIntensityMap.value=_.specularIntensityMap,e(_.specularIntensityMap,m.specularIntensityMapTransform))}function g(m,_){_.matcap&&(m.matcap.value=_.matcap)}function v(m,_){let b=t.get(_).light;m.referencePosition.value.setFromMatrixPosition(b.matrixWorld),m.nearDistance.value=b.shadow.camera.near,m.farDistance.value=b.shadow.camera.far}return{refreshFogUniforms:i,refreshMaterialUniforms:s}}function mv(n,t,e,i){let s={},r={};function a(b,C){let T=C.program;i.uniformBlockBinding(b,T,s[b.id])}function o(b,C){let T=s[b.id];T===void 0&&(g(b),T=l(b),s[b.id]=T,b.addEventListener("dispose",m));let A=C.program;i.updateUBOMapping(b,A);let S=t.render.frame;r[b.id]!==S&&(c(b),r[b.id]=S)}function l(b){let C=n.createBuffer(),T=b.__size,A=b.usage;return n.bindBuffer(n.UNIFORM_BUFFER,C),n.bufferData(n.UNIFORM_BUFFER,T,A),n.bindBuffer(n.UNIFORM_BUFFER,null),C}function c(b){let C=s[b.id],T=b.uniforms,A=b.__cache;n.bindBuffer(n.UNIFORM_BUFFER,C);for(let S=0,x=T.length;S<x;S++){let w=T[S];if(Array.isArray(w))for(let N=0,P=w.length;N<P;N++)h(w[N],S,N,A);else h(w,S,0,A)}n.bindBuffer(n.UNIFORM_BUFFER,null)}function h(b,C,T,A){if(u(b,C,T,A)===!0){let S=b.__offset,x=b.value;if(Array.isArray(x)){let w=0;for(let N=0;N<x.length;N++){let P=x[N],B=v(P,!0);d(P,b.__data,w),w+=B.storage/Float32Array.BYTES_PER_ELEMENT}}else d(x,b.__data,0);n.bufferSubData(n.UNIFORM_BUFFER,S,b.__data)}}function d(b,C,T){typeof b=="number"||typeof b=="boolean"?C[T]=b:b.isMatrix3?(C[T]=b.elements[0],C[T+1]=b.elements[1],C[T+2]=b.elements[2],C[T+3]=0,C[T+4]=b.elements[3],C[T+5]=b.elements[4],C[T+6]=b.elements[5],C[T+7]=0,C[T+8]=b.elements[6],C[T+9]=b.elements[7],C[T+10]=b.elements[8],C[T+11]=0):ArrayBuffer.isView(b)?C.set(b.subarray(0,C.length-T),T):b.toArray(C,T)}function u(b,C,T,A){let S=b.value,x=C+"_"+T;if(Array.isArray(S)){A[x]===void 0&&(A[x]=[]);let w=A[x],N=!1;for(let P=0;P<S.length;P++)p(S[P],w,P)===!0&&(N=!0);return N}return p(S,A,x)}function p(b,C,T){if(C[T]===void 0)return typeof b=="number"||typeof b=="boolean"?C[T]=b:ArrayBuffer.isView(b)?C[T]=b.slice():C[T]=b.clone(),!0;{let A=C[T];if(typeof b=="number"||typeof b=="boolean"){if(A!==b)return C[T]=b,!0}else{if(ArrayBuffer.isView(b))return!0;if(A.equals(b)===!1)return A.copy(b),!0}}return!1}function g(b){let C=b.uniforms,T=0,A=16;for(let x=0,w=C.length;x<w;x++){let N=Array.isArray(C[x])?C[x]:[C[x]];for(let P=0,B=N.length;P<B;P++){let V=N[P],F=Array.isArray(V.value)?V.value:[V.value],W=Array.isArray(C[x])||Array.isArray(V.value),q=T;for(let X=0,lt=F.length;X<lt;X++){let Q=F[X],rt=v(Q,W),bt=T%A,Pt=bt%rt.boundary,Ht=bt+Pt;T+=Pt,Ht!==0&&A-Ht<rt.storage&&(T+=A-Ht),X===0&&(q=T),T+=rt.storage}let nt=V.type==="int"?Int32Array:V.type==="uint"?Uint32Array:Float32Array;V.__data=new nt((T-q)/Float32Array.BYTES_PER_ELEMENT),V.__offset=q}}let S=T%A;return S>0&&(T+=A-S),b.__size=T,b.__cache={},this}function v(b,C){let T={boundary:0,storage:0};return typeof b=="number"||typeof b=="boolean"?(T.boundary=4,T.storage=4):b.isVector2?(T.boundary=8,T.storage=8):b.isVector3||b.isColor?(T.boundary=16,T.storage=12):b.isVector4?(T.boundary=16,T.storage=16):b.isMatrix3?(T.boundary=16,T.storage=48):b.isMatrix4?(T.boundary=16,T.storage=64):b.isTexture?Jt("WebGLRenderer: Texture samplers can not be part of an uniforms group."):ArrayBuffer.isView(b)?(T.boundary=16,T.storage=b.byteLength):Jt("WebGLRenderer: Unsupported uniform value type.",b),C===!0&&(T.boundary=16,T.storage=Math.ceil(T.storage/16)*16),T}function m(b){let C=b.target;C.removeEventListener("dispose",m),n.deleteBuffer(s[C.id]),delete s[C.id],delete r[C.id]}function _(){for(let b in s)n.deleteBuffer(s[b]);s={},r={}}return{bind:a,update:o,dispose:_}}var gv=new Uint16Array([12469,15057,12620,14925,13266,14620,13807,14376,14323,13990,14545,13625,14713,13328,14840,12882,14931,12528,14996,12233,15039,11829,15066,11525,15080,11295,15085,10976,15082,10705,15073,10495,13880,14564,13898,14542,13977,14430,14158,14124,14393,13732,14556,13410,14702,12996,14814,12596,14891,12291,14937,11834,14957,11489,14958,11194,14943,10803,14921,10506,14893,10278,14858,9960,14484,14039,14487,14025,14499,13941,14524,13740,14574,13468,14654,13106,14743,12678,14818,12344,14867,11893,14889,11509,14893,11180,14881,10751,14852,10428,14812,10128,14765,9754,14712,9466,14764,13480,14764,13475,14766,13440,14766,13347,14769,13070,14786,12713,14816,12387,14844,11957,14860,11549,14868,11215,14855,10751,14825,10403,14782,10044,14729,9651,14666,9352,14599,9029,14967,12835,14966,12831,14963,12804,14954,12723,14936,12564,14917,12347,14900,11958,14886,11569,14878,11247,14859,10765,14828,10401,14784,10011,14727,9600,14660,9289,14586,8893,14508,8533,15111,12234,15110,12234,15104,12216,15092,12156,15067,12010,15028,11776,14981,11500,14942,11205,14902,10752,14861,10393,14812,9991,14752,9570,14682,9252,14603,8808,14519,8445,14431,8145,15209,11449,15208,11451,15202,11451,15190,11438,15163,11384,15117,11274,15055,10979,14994,10648,14932,10343,14871,9936,14803,9532,14729,9218,14645,8742,14556,8381,14461,8020,14365,7603,15273,10603,15272,10607,15267,10619,15256,10631,15231,10614,15182,10535,15118,10389,15042,10167,14963,9787,14883,9447,14800,9115,14710,8665,14615,8318,14514,7911,14411,7507,14279,7198,15314,9675,15313,9683,15309,9712,15298,9759,15277,9797,15229,9773,15166,9668,15084,9487,14995,9274,14898,8910,14800,8539,14697,8234,14590,7790,14479,7409,14367,7067,14178,6621,15337,8619,15337,8631,15333,8677,15325,8769,15305,8871,15264,8940,15202,8909,15119,8775,15022,8565,14916,8328,14804,8009,14688,7614,14569,7287,14448,6888,14321,6483,14088,6171,15350,7402,15350,7419,15347,7480,15340,7613,15322,7804,15287,7973,15229,8057,15148,8012,15046,7846,14933,7611,14810,7357,14682,7069,14552,6656,14421,6316,14251,5948,14007,5528,15356,5942,15356,5977,15353,6119,15348,6294,15332,6551,15302,6824,15249,7044,15171,7122,15070,7050,14949,6861,14818,6611,14679,6349,14538,6067,14398,5651,14189,5311,13935,4958,15359,4123,15359,4153,15356,4296,15353,4646,15338,5160,15311,5508,15263,5829,15188,6042,15088,6094,14966,6001,14826,5796,14678,5543,14527,5287,14377,4985,14133,4586,13869,4257,15360,1563,15360,1642,15358,2076,15354,2636,15341,3350,15317,4019,15273,4429,15203,4732,15105,4911,14981,4932,14836,4818,14679,4621,14517,4386,14359,4156,14083,3795,13808,3437,15360,122,15360,137,15358,285,15355,636,15344,1274,15322,2177,15281,2765,15215,3223,15120,3451,14995,3569,14846,3567,14681,3466,14511,3305,14344,3121,14037,2800,13753,2467,15360,0,15360,1,15359,21,15355,89,15346,253,15325,479,15287,796,15225,1148,15133,1492,15008,1749,14856,1882,14685,1886,14506,1783,14324,1608,13996,1398,13702,1183]),ui=null;function _v(){return ui===null&&(ui=new Ur(gv,16,16,Ki,Dn),ui.name="DFG_LUT",ui.minFilter=vn,ui.magFilter=vn,ui.wrapS=ii,ui.wrapT=ii,ui.generateMipmaps=!1,ui.needsUpdate=!0),ui}var Fl=class{constructor(t={}){let{canvas:e=Cd(),context:i=null,depth:s=!0,stencil:r=!1,alpha:a=!1,antialias:o=!1,premultipliedAlpha:l=!0,preserveDrawingBuffer:c=!1,powerPreference:h="default",failIfMajorPerformanceCaveat:d=!1,reversedDepthBuffer:u=!1,outputBufferType:p=bn}=t;this.isWebGLRenderer=!0;let g;if(i!==null){if(typeof WebGLRenderingContext<"u"&&i instanceof WebGLRenderingContext)throw new Error("THREE.WebGLRenderer: WebGL 1 is not supported since r163.");g=i.getContextAttributes().alpha}else g=a;let v=p,m=new Set([jo,Qo,Jo]),_=new Set([bn,$n,sr,ds,Zo,Ko]),b=new Uint32Array(4),C=new Int32Array(4),T={textures:[],min:[],max:[],resolution:[],intensity:[]},A=null,S=null,x=[],w=[],N=null;this.domElement=e,this.debug={checkShaderErrors:!0,diagnostics:{keywords:!1},onShaderError:null},this.autoClear=!0,this.autoClearColor=!0,this.autoClearDepth=!0,this.autoClearStencil=!0,this.sortObjects=!0,this.clippingPlanes=[],this.localClippingEnabled=!1,this.toneMapping=zn,this.toneMappingExposure=1,this.transmissionResolutionScale=1;let P=this,B=!1,V=null,F=null,W=null,q=null;this._outputColorSpace=qe;let nt=0,X=0,lt=null,Q=-1,rt=null,bt=new De,Pt=new De,Ht=null,it=new ae(0),Et=0,Ft=e.width,Wt=e.height,Mt=1,Gt=null,Ae=null,qt=new De(0,0,Ft,Wt),ne=new De(0,0,Ft,Wt),ie=!1,at=new Hi,Tt=new wo,pt=!1,Nt=!1,St=new ge,Yt=new U,Ut=new De,Qt={background:null,fog:null,environment:null,overrideMaterial:null,isScene:!0},ce=!1;function le(){return lt===null?Mt:1}let O=i;function Ne(f,y){return e.getContext(f,y)}let jt,Se,mt,Ue,H,ht,E,M,k,st,j,yt,vt,tt,K,_t,Ct,D,J,ct,ut,wt,Rt;try{let f={alpha:!0,depth:s,stencil:r,antialias:o,premultipliedAlpha:l,preserveDrawingBuffer:c,powerPreference:h,failIfMajorPerformanceCaveat:d};if("setAttribute"in e&&e.setAttribute("data-engine",`three.js r${"188"}`),e.addEventListener("webglcontextlost",se,!1),e.addEventListener("webglcontextrestored",kt,!1),e.addEventListener("webglcontextcreationerror",gt,!1),O===null){let y="webgl2";if(O=Ne(y,f),O===null)throw Ne(y)?new Error("THREE.WebGLRenderer: Error creating WebGL context with your selected attributes."):new Error("THREE.WebGLRenderer: Error creating WebGL context.")}Xt()}catch(f){throw e.removeEventListener("webglcontextlost",se,!1),e.removeEventListener("webglcontextrestored",kt,!1),e.removeEventListener("webglcontextcreationerror",gt,!1),Kt("WebGLRenderer: "+f.message),f}function Xt(){jt=new C_(O),jt.init(),ut=new hv(O,jt),Se=new __(O,jt,t,ut),mt=new lv(O,jt),Se.reversedDepthBuffer&&u&&mt.buffers.depth.setReversed(!0),F=O.createFramebuffer(),W=O.createFramebuffer(),q=O.createFramebuffer(),Ue=new P_(O),H=new Zx,ht=new cv(O,jt,mt,H,Se,ut,Ue),E=new E_(P),M=new Im(O),wt=new m_(O,M),k=new R_(O,M,Ue,wt),st=new D_(O,k,M,wt,Ue),D=new L_(O,Se,ht),K=new x_(H),j=new Yx(P,E,jt,Se,wt,K),yt=new pv(P,H),vt=new $x,tt=new nv(jt),Ct=new p_(P,E,mt,st,g,l),_t=new ov(P,st,Se),Rt=new mv(O,Ue,Se,mt),J=new g_(O,jt,Ue),ct=new I_(O,jt,Ue),Ue.programs=j.programs,P.capabilities=Se,P.extensions=jt,P.properties=H,P.renderLists=vt,P.shadowMap=_t,P.state=mt,P.info=Ue}v!==bn&&(N=new U_(v,e.width,e.height,o,s,r));let dt=new Nh(P,O);this.xr=dt,this.getContext=function(){return O},this.getContextAttributes=function(){return O.getContextAttributes()},this.forceContextLoss=function(){let f=jt.get("WEBGL_lose_context");f&&f.loseContext()},this.forceContextRestore=function(){let f=jt.get("WEBGL_lose_context");f&&f.restoreContext()},this.getPixelRatio=function(){return Mt},this.setPixelRatio=function(f){f===void 0||f===Mt||(Mt=f,this.setSize(Ft,Wt,!1))},this.getSize=function(f){return f.set(Ft,Wt)},this.setSize=function(f,y,I=!0){if(dt.isPresenting){Jt("WebGLRenderer: Can't change size while VR device is presenting.");return}Ft=f,Wt=y,e.width=Math.floor(f*Mt),e.height=Math.floor(y*Mt),I===!0&&(e.style.width=f+"px",e.style.height=y+"px"),N!==null&&N.setSize(e.width,e.height),this.setViewport(0,0,f,y)},this.getDrawingBufferSize=function(f){return f.set(Ft*Mt,Wt*Mt).floor()},this.setDrawingBufferSize=function(f,y,I){Ft=f,Wt=y,Mt=I,e.width=Math.floor(f*I),e.height=Math.floor(y*I),N!==null&&N.setSize(e.width,e.height),this.setViewport(0,0,f,y)},this.setEffects=function(f){if(v===bn){Kt("WebGLRenderer: setEffects() requires outputBufferType set to HalfFloatType or FloatType.");return}if(f){for(let y=0;y<f.length;y++)if(f[y].isOutputPass===!0){Jt("WebGLRenderer: OutputPass is not needed in setEffects(). Tone mapping and color space conversion are applied automatically.");break}}N.setEffects(f||[])},this.getCurrentViewport=function(f){return f.copy(bt)},this.getViewport=function(f){return f.copy(qt)},this.setViewport=function(f,y,I,L){f.isVector4?qt.set(f.x,f.y,f.z,f.w):qt.set(f,y,I,L),mt.viewport(bt.copy(qt).multiplyScalar(le()).round())},this.getScissor=function(f){return f.copy(ne)},this.setScissor=function(f,y,I,L){f.isVector4?ne.set(f.x,f.y,f.z,f.w):ne.set(f,y,I,L),mt.scissor(Pt.copy(ne).multiplyScalar(le()).round())},this.getScissorTest=function(){return ie},this.setScissorTest=function(f){mt.setScissorTest(ie=f)},this.setOpaqueSort=function(f){Gt=f},this.setTransparentSort=function(f){Ae=f},this.getClearColor=function(f){return f.copy(Ct.getClearColor())},this.setClearColor=function(){Ct.setClearColor(...arguments)},this.getClearAlpha=function(){return Ct.getClearAlpha()},this.setClearAlpha=function(){Ct.setClearAlpha(...arguments)},this.clear=function(f=!0,y=!0,I=!0){let L=0;if(f){let R=!1;if(lt!==null){let Y=lt.texture.format;R=m.has(Y)}if(R){let Y=lt.texture.type,$=_.has(Y),et=Ct.getClearColor(),Z=Ct.getClearAlpha(),ot=et.r,xt=et.g,Lt=et.b;$?(b[0]=ot,b[1]=xt,b[2]=Lt,b[3]=Z,O.clearBufferuiv(O.COLOR,0,b)):(C[0]=ot,C[1]=xt,C[2]=Lt,C[3]=Z,O.clearBufferiv(O.COLOR,0,C))}else L|=O.COLOR_BUFFER_BIT}y&&(L|=O.DEPTH_BUFFER_BIT,this.state.buffers.depth.setMask(!0)),I&&(L|=O.STENCIL_BUFFER_BIT,this.state.buffers.stencil.setMask(4294967295)),L!==0&&O.clear(L)},this.clearColor=function(){this.clear(!0,!1,!1)},this.clearDepth=function(){this.clear(!1,!0,!1)},this.clearStencil=function(){this.clear(!1,!1,!0)},this.setNodesHandler=function(f){f.setRenderer(this),V=f},this.dispose=function(){e.removeEventListener("webglcontextlost",se,!1),e.removeEventListener("webglcontextrestored",kt,!1),e.removeEventListener("webglcontextcreationerror",gt,!1),N!==null&&N.dispose(),Ct.dispose(),vt.dispose(),tt.dispose(),ht.dispose(),H.dispose(),E.dispose(),st.dispose(),k.dispose(),wt.dispose(),Rt.dispose(),j.dispose(),dt.dispose(),dt.removeEventListener("sessionstart",Ca),dt.removeEventListener("sessionend",Tn),wn.stop()};function se(f){f.preventDefault(),_h("WebGLRenderer: Context Lost."),B=!0}function kt(){_h("WebGLRenderer: Context Restored."),B=!1;let f=Ue.autoReset,y=_t.enabled,I=_t.autoUpdate,L=_t.needsUpdate,R=_t.type;Xt(),Ue.autoReset=f,_t.enabled=y,_t.autoUpdate=I,_t.needsUpdate=L,_t.type=R}function gt(f){Kt("WebGLRenderer: A WebGL context could not be created. Reason: ",f.statusMessage)}function ee(f){let y=f.target;y.removeEventListener("dispose",ee),Re(y)}function Re(f){nn(f),H.remove(f)}function nn(f){let y=H.get(f).programs;y!==void 0&&(y.forEach(function(I){j.releaseProgram(I)}),(f.isShaderMaterial||f.isNodeMaterial)&&j.releaseShaderCache(f))}this.renderBufferDirect=function(f,y,I,L,R,Y){y===null&&(y=Qt);let $=R.isMesh&&R.matrixWorld.determinantAffine()<0,et=sc(f,y,I,L,R);mt.setMaterial(L,$);let Z=I.index,ot=1;if(L.wireframe===!0){if(Z=k.getWireframeAttribute(I),Z===void 0)return;ot=2}let xt=I.drawRange,Lt=I.attributes.position,It=xt.start*ot,Vt=(xt.start+xt.count)*ot;Y!==null&&(It=Math.max(It,Y.start*ot),Vt=Math.min(Vt,(Y.start+Y.count)*ot)),Z!==null?(It=Math.max(It,0),Vt=Math.min(Vt,Z.count)):Lt!=null&&(It=Math.max(It,0),Vt=Math.min(Vt,Lt.count));let me=Vt-It;if(me<0||me===1/0)return;wt.setup(R,L,et,I,Z);let Ee,Ie=J;if(Z!==null&&(Ee=M.get(Z),Ie=ct,Ie.setIndex(Ee)),R.isMesh)L.wireframe===!0?(mt.setLineWidth(L.wireframeLinewidth*le()),Ie.setMode(O.LINES)):Ie.setMode(O.TRIANGLES);else if(R.isLine){let We=L.linewidth;We===void 0&&(We=1),mt.setLineWidth(We*le()),R.isLineSegments?Ie.setMode(O.LINES):R.isLineLoop?Ie.setMode(O.LINE_LOOP):Ie.setMode(O.LINE_STRIP)}else R.isPoints?Ie.setMode(O.POINTS):R.isSprite&&Ie.setMode(O.TRIANGLES);if(R.isBatchedMesh)if(jt.get("WEBGL_multi_draw"))Ie.renderMultiDraw(R._multiDrawStarts,R._multiDrawCounts,R._multiDrawCount);else{let We=R._multiDrawStarts,Ot=R._multiDrawCounts,Ve=R._multiDrawCount,_e=Z?M.get(Z).bytesPerElement:1,Mn=H.get(L).currentProgram.getUniforms();for(let Xe=0;Xe<Ve;Xe++)Mn.setValue(O,"_gl_DrawID",Xe),Ie.render(We[Xe]/_e,Ot[Xe])}else if(R.isInstancedMesh)Ie.renderInstances(It,me,R.count);else if(I.isInstancedBufferGeometry){let We=I._maxInstanceCount!==void 0?I._maxInstanceCount:1/0,Ot=Math.min(I.instanceCount,We);Ie.renderInstances(It,me,Ot)}else Ie.render(It,me)};function _n(f,y,I,L){V!==null&&f.isNodeMaterial&&V.setObject(L,f),pt===!0&&K.setState(f,I,!1),f.transparent===!0&&f.side===Sn&&f.forceSinglePass===!1?(f.side=rn,f.needsUpdate=!0,Qi(f,y,L),f.side=Yi,f.needsUpdate=!0,Qi(f,y,L),f.side=Sn):Qi(f,y,L)}this.compile=function(f,y,I=null){I===null&&(I=f),V!==null&&V.renderStart(f,y,I),S=tt.get(I),S.init(y),w.push(S),I.traverseVisible(function(R){R.isLight&&R.layers.test(y.layers)&&(S.pushLight(R),R.castShadow&&S.pushShadow(R))}),f!==I&&f.traverseVisible(function(R){R.isLight&&R.layers.test(y.layers)&&(S.pushLight(R),R.castShadow&&S.pushShadow(R))}),S.setupLights(),V!==null&&V.updateLights(S.state.lightsArray),Nt=this.localClippingEnabled,pt=K.init(this.clippingPlanes,Nt),pt===!0&&K.setGlobalState(this.clippingPlanes,y),V!==null&&_t.render(S.state.shadowsArray,I,y);let L=new Set;return f.traverse(function(R){if(!(R.isMesh||R.isPoints||R.isLine||R.isSprite))return;let Y=R.material;if(Y)if(Array.isArray(Y))for(let $=0;$<Y.length;$++){let et=Y[$];_n(et,I,y,R),L.add(et)}else _n(Y,I,y,R),L.add(Y)}),S=w.pop(),V!==null&&V.renderEnd(),L},this.compileAsync=function(f,y,I=null){let L=this.compile(f,y,I);return new Promise(R=>{function Y(){if(L.forEach(function($){let Z=H.get($).currentProgram;(Z===void 0||Z.isReady())&&L.delete($)}),L.size===0){R(f);return}setTimeout(Y,10)}jt.get("KHR_parallel_shader_compile")!==null?Y():setTimeout(Y,10)})};let Ui=null;function nc(f){Ui&&Ui(f)}function Ca(){wn.stop()}function Tn(){wn.start()}let wn=new lf;wn.setAnimationLoop(nc),typeof self<"u"&&wn.setContext(self),this.setAnimationLoop=function(f){Ui=f,dt.setAnimationLoop(f),f===null?wn.stop():wn.start()},dt.addEventListener("sessionstart",Ca),dt.addEventListener("sessionend",Tn),this.render=function(f,y){if(y!==void 0&&y.isCamera!==!0){Kt("WebGLRenderer.render: camera is not an instance of THREE.Camera.");return}if(B===!0)return;V!==null&&V.renderStart(f,y);let I=dt.enabled===!0&&dt.isPresenting===!0,L=N!==null&&(lt===null||I)&&N.begin(P,lt);if(f.matrixWorldAutoUpdate===!0&&f.updateMatrixWorld(),y.parent===null&&y.matrixWorldAutoUpdate===!0&&y.updateMatrixWorld(),dt.enabled===!0&&dt.isPresenting===!0&&(N===null||N.isCompositing()===!1)&&(dt.cameraAutoUpdate===!0&&dt.updateCamera(y),y=dt.getCamera()),f.isScene===!0&&f.onBeforeRender(P,f,y,lt),S=tt.get(f,w.length),S.init(y),S.state.textureUnits=ht.getTextureUnits(),w.push(S),St.multiplyMatrices(y.projectionMatrix,y.matrixWorldInverse),y.isArrayCamera?Tt.setFromArrayCamera(y):at.setFromProjectionMatrix(St,On,y.reversedDepth),Nt=this.localClippingEnabled,pt=K.init(this.clippingPlanes,Nt),A=vt.get(f,x.length),A.init(),x.push(A),this.info.render.frame++,dt.enabled===!0&&dt.isPresenting===!0){let $=P.xr.getDepthSensingMesh();$!==null&&gr($,y,-1/0,P.sortObjects)}gr(f,y,0,P.sortObjects),A.finish(),V!==null&&V.updateLights(S.state.lightsArray),P.sortObjects===!0&&A.sort(Gt,Ae),ce=dt.enabled===!1||dt.isPresenting===!1||dt.hasDepthSensing()===!1,ce&&Ct.addToRenderList(A,f),this.info.autoReset===!0&&this.info.reset(),pt===!0&&K.beginShadows();let R=S.state.shadowsArray;if(_t.render(R,f,y),pt===!0&&K.endShadows(),(L&&N.hasRenderPass())===!1){let $=A.opaque,et=A.transmissive;if(S.setupLights(),y.isArrayCamera){let Z=y.cameras;if(et.length>0)for(let ot=0,xt=Z.length;ot<xt;ot++){let Lt=Z[ot];Ia($,et,f,Lt)}ce&&Ct.render(f);for(let ot=0,xt=Z.length;ot<xt;ot++){let Lt=Z[ot];Ra(A,f,Lt,Lt.viewport)}}else et.length>0&&Ia($,et,f,y),ce&&Ct.render(f),Ra(A,f,y)}lt!==null&&X===0&&(ht.updateMultisampleRenderTarget(lt),ht.updateRenderTargetMipmap(lt)),L&&N.end(P),f.isScene===!0&&f.onAfterRender(P,f,y),wt.resetDefaultState(),Q=-1,rt=null,w.pop(),w.length>0?(S=w[w.length-1],ht.setTextureUnits(S.state.textureUnits),pt===!0&&K.setGlobalState(P.clippingPlanes,S.state.camera)):S=null,x.pop(),x.length>0?A=x[x.length-1]:A=null,V!==null&&V.renderEnd()};function gr(f,y,I,L){if(f.visible===!1)return;if(f.layers.test(y.layers)){if(f.isGroup)I=f.renderOrder;else if(f.isLOD)f.autoUpdate===!0&&f.update(y);else if(f.isLight)S.pushLight(f),f.castShadow&&S.pushShadow(f);else if(f.isSprite){let $=y.isArrayCamera?Tt:at;if(!f.frustumCulled||f.intersectsFrustum($)){L&&Ut.setFromMatrixPosition(f.matrixWorld).applyMatrix4(St);let et=st.update(f),Z=f.material;Z.visible&&A.push(f,et,Z,I,Ut.z,null,y)}}else if(f.isMesh||f.isLine||f.isPoints){let $=y.isArrayCamera?Tt:at;if(!f.frustumCulled||f.intersectsFrustum($)){let et=st.update(f),Z=f.material;if(L&&(f.boundingSphere!==void 0?(f.boundingSphere===null&&f.computeBoundingSphere(),Ut.copy(f.boundingSphere.center)):(et.boundingSphere===null&&et.computeBoundingSphere(),Ut.copy(et.boundingSphere.center)),Ut.applyMatrix4(f.matrixWorld).applyMatrix4(St)),Array.isArray(Z)){let ot=et.groups;for(let xt=0,Lt=ot.length;xt<Lt;xt++){let It=ot[xt],Vt=Z[It.materialIndex];Vt&&Vt.visible&&A.push(f,et,Vt,I,Ut.z,It,y)}}else Z.visible&&A.push(f,et,Z,I,Ut.z,null,y)}}}let Y=f.children;for(let $=0,et=Y.length;$<et;$++)gr(Y[$],y,I,L)}function Ra(f,y,I,L){let{opaque:R,transmissive:Y,transparent:$}=f;S.setupLightsView(I),pt===!0&&K.setGlobalState(P.clippingPlanes,I),L&&mt.viewport(bt.copy(L)),R.length>0&&ys(R,y,I),Y.length>0&&ys(Y,y,I),$.length>0&&ys($,y,I),mt.buffers.depth.setTest(!0),mt.buffers.depth.setMask(!0),mt.buffers.color.setMask(!0),mt.setPolygonOffset(!1)}function Ia(f,y,I,L){if((I.isScene===!0?I.overrideMaterial:null)!==null)return;if(S.state.transmissionRenderTarget[L.id]===void 0){let It=jt.has("EXT_color_buffer_half_float")||jt.has("EXT_color_buffer_float");S.state.transmissionRenderTarget[L.id]=new hn(1,1,{generateMipmaps:!0,type:It?Dn:bn,minFilter:us,samples:Math.max(4,Se.samples),stencilBuffer:r,resolveDepthBuffer:!1,resolveStencilBuffer:!1,storeMultisampledDepthBuffer:!1,storeMultisampledStencilBuffer:!1,colorSpace:ye.workingColorSpace})}let Y=S.state.transmissionRenderTarget[L.id],$=L.viewport||bt;Y.setSize($.z*P.transmissionResolutionScale,$.w*P.transmissionResolutionScale);let et=P.getRenderTarget(),Z=P.getActiveCubeFace(),ot=P.getActiveMipmapLevel();P.setRenderTarget(Y),P.getClearColor(it),Et=P.getClearAlpha(),Et<1&&P.setClearColor(16777215,.5),P.clear(),ce&&Ct.render(I);let xt=P.toneMapping;P.toneMapping=zn;let Lt=L.viewport;if(L.viewport!==void 0&&(L.viewport=void 0),S.setupLightsView(L),pt===!0&&K.setGlobalState(P.clippingPlanes,L),ys(f,I,L),ht.updateMultisampleRenderTarget(Y),ht.updateRenderTargetMipmap(Y),jt.has("WEBGL_multisampled_render_to_texture")===!1){let It=!1;for(let Vt=0,me=y.length;Vt<me;Vt++){let Ee=y[Vt],{object:Ie,geometry:We,material:Ot,group:Ve}=Ee;if(Ot.side===Sn&&Ie.layers.test(L.layers)){let _e=Ot.side;Ot.side=rn,Ot.needsUpdate=!0,Pa(Ie,I,L,We,Ot,Ve),Ot.side=_e,Ot.needsUpdate=!0,It=!0}}It===!0&&(ht.updateMultisampleRenderTarget(Y),ht.updateRenderTargetMipmap(Y))}P.setRenderTarget(et,Z,ot),P.setClearColor(it,Et),Lt!==void 0&&(L.viewport=Lt),P.toneMapping=xt}function ys(f,y,I){let L=y.isScene===!0?y.overrideMaterial:null;for(let R=0,Y=f.length;R<Y;R++){let $=f[R],{object:et,geometry:Z,group:ot}=$,xt=$.material;xt.allowOverride===!0&&L!==null&&(xt=L),et.layers.test(I.layers)&&Pa(et,y,I,Z,xt,ot)}}function Pa(f,y,I,L,R,Y){V!==null&&R.isNodeMaterial&&V.setObject(f,R),f.onBeforeRender(P,y,I,L,R,Y),f.modelViewMatrix.multiplyMatrices(I.matrixWorldInverse,f.matrixWorld),f.normalMatrix.getNormalMatrix(f.modelViewMatrix),R.onBeforeRender(P,y,I,L,f,Y),R.transparent===!0&&R.side===Sn&&R.forceSinglePass===!1?(R.side=rn,R.needsUpdate=!0,P.renderBufferDirect(I,y,L,R,f,Y),R.side=Yi,R.needsUpdate=!0,P.renderBufferDirect(I,y,L,R,f,Y),R.side=Sn):P.renderBufferDirect(I,y,L,R,f,Y),f.onAfterRender(P,y,I,L,R,Y)}function _r(f){let y=0;for(let I of f)I.texture!==null&&y++;return y}function Qi(f,y,I){y.isScene!==!0&&(y=Qt);let L=H.get(f),R=S.state.lights,Y=S.state.shadowsArray,$=R.state.version,et=j.getParameters(f,R.state,Y,y,I,S.state.lightProbeGridArray),Z=j.getProgramCacheKey(et),ot=L.programs;L.environment=f.isMeshStandardMaterial||f.isMeshLambertMaterial||f.isMeshPhongMaterial?y.environment:null,L.fog=y.fog;let xt=f.isMeshStandardMaterial||f.isMeshLambertMaterial&&!f.envMap||f.isMeshPhongMaterial&&!f.envMap;L.envMap=E.get(f.envMap||L.environment,xt),L.envMapRotation=L.environment!==null&&f.envMap===null?y.environmentRotation:f.envMapRotation,ot===void 0&&(f.addEventListener("dispose",ee),ot=new Map,L.programs=ot,L.programVariants=new Map);let Lt=ot.get(Z);if(Lt!==void 0){if(L.currentProgram===Lt&&L.lightsStateVersion===$)return xr(f,et),Lt}else et.uniforms=j.getUniforms(f),V!==null&&f.isNodeMaterial&&V.build(f,I,et),f.onBeforeCompile(et,P),Lt=j.acquireProgram(et,Z),ot.set(Z,Lt),L.uniforms=et.uniforms;let It=L.uniforms;return(!f.isShaderMaterial&&!f.isRawShaderMaterial||f.clipping===!0)&&(It.clippingPlanes=K.uniform),xr(f,et),L.needsLights=ac(f),L.lightsStateVersion=$,L.needsLights&&(It.ambientLightColor.value=R.state.ambient,It.sunLights.value=R.state.sun,It.sunLightShadows.value=R.state.sunShadow,It.directionalLights.value=R.state.directional,It.directionalLightShadows.value=R.state.directionalShadow,It.spotLights.value=R.state.spot,It.spotLightShadows.value=R.state.spotShadow,It.rectAreaLights.value=R.state.rectArea,It.ltc_1.value=R.state.rectAreaLTC1,It.ltc_2.value=R.state.rectAreaLTC2,It.pointLights.value=R.state.point,It.pointLightShadows.value=R.state.pointShadow,It.hemisphereLights.value=R.state.hemi,It.sunShadowMatrix.value=R.state.sunShadowMatrix,It.sunShadowCascade.value=R.state.sunShadowCascade,It.directionalShadowMatrix.value=R.state.directionalShadowMatrix,It.spotLightMatrix.value=R.state.spotLightMatrix,It.spotLightMap.value=R.state.spotLightMap,It.pointShadowMatrix.value=R.state.pointShadowMatrix),L.numLightProbeGrids=_r(S.state.lightProbeGridArray),L.currentProgram=Lt,L.uniformsList=null,Lt}function ic(f,y,I,L,R){let Y=H.get(f),$=Y.currentProgram.id+","+L+","+R,et=Y.programVariants.get($);return et===void 0?(et=Qi(f,y,I),Y.programVariants.set($,et)):(Y.currentProgram=et,Y.uniformsList=null,Y.outputColorSpace=L,Y.toneMapping=R),et}function vi(f){if(f.uniformsList===null){let y=f.currentProgram.getUniforms();f.uniformsList=ar.seqWithValue(y.seq,f.uniforms)}return f.uniformsList}function xr(f,y){let I=H.get(f);I.outputColorSpace=y.outputColorSpace,I.batching=y.batching,I.batchingColor=y.batchingColor,I.instancing=y.instancing,I.instancingColor=y.instancingColor,I.instancingMorph=y.instancingMorph,I.skinning=y.skinning,I.morphTargets=y.morphTargets,I.morphNormals=y.morphNormals,I.morphColors=y.morphColors,I.morphTargetsCount=y.morphTargetsCount,I.numClippingPlanes=y.numClippingPlanes,I.numIntersection=y.numClipIntersection,I.vertexAlphas=y.vertexAlphas,I.vertexTangents=y.vertexTangents,I.toneMapping=y.toneMapping}function sc(f,y,I,L,R){y.isScene!==!0&&(y=Qt),ht.resetTextureUnits();let Y=y.fog,$=L.isMeshStandardMaterial||L.isMeshLambertMaterial||L.isMeshPhongMaterial?y.environment:null,et=lt===null?P.outputColorSpace:lt.isXRRenderTarget===!0?lt.texture.colorSpace:ye.workingColorSpace,Z=L.isMeshStandardMaterial||L.isMeshLambertMaterial&&!L.envMap||L.isMeshPhongMaterial&&!L.envMap,ot=E.get(L.envMap||$,Z),xt=L.vertexColors===!0&&!!I.attributes.color&&I.attributes.color.itemSize===4,Lt=!!I.attributes.tangent&&(!!L.normalMap||L.anisotropy>0),It=!!I.morphAttributes.position,Vt=!!I.morphAttributes.normal,me=!!I.morphAttributes.color,Ee=zn;L.toneMapped&&(lt===null||lt.isXRRenderTarget===!0)&&(Ee=P.toneMapping);let Ie=I.morphAttributes.position||I.morphAttributes.normal||I.morphAttributes.color,We=Ie!==void 0?Ie.length:0,Ot=H.get(L),Ve=S.state.lights;if(pt===!0&&(Nt===!0||f!==rt)){let Fe=f===rt&&L.id===Q;K.setState(L,f,Fe)}let _e=!1,Mn=!1;L.version===Ot.__version?Ot.needsLights&&Ot.lightsStateVersion!==Ve.state.version||R.isBatchedMesh&&Ot.batching===!1||!R.isBatchedMesh&&Ot.batching===!0||R.isBatchedMesh&&Ot.batchingColor===!0&&R._colorsTexture===null||R.isBatchedMesh&&Ot.batchingColor===!1&&R._colorsTexture!==null||R.isInstancedMesh&&Ot.instancing===!1||!R.isInstancedMesh&&Ot.instancing===!0||R.isSkinnedMesh&&Ot.skinning===!1||!R.isSkinnedMesh&&Ot.skinning===!0||R.isInstancedMesh&&Ot.instancingColor===!0&&R.instanceColor===null||R.isInstancedMesh&&Ot.instancingColor===!1&&R.instanceColor!==null||R.isInstancedMesh&&Ot.instancingMorph===!0&&R.morphTexture===null||R.isInstancedMesh&&Ot.instancingMorph===!1&&R.morphTexture!==null||Ot.envMap!==ot||L.fog===!0&&Ot.fog!==Y||Ot.numClippingPlanes!==void 0&&(Ot.numClippingPlanes!==K.numPlanes||Ot.numIntersection!==K.numIntersection)||Ot.vertexAlphas!==xt||Ot.vertexTangents!==Lt||Ot.morphTargets!==It||Ot.morphNormals!==Vt||Ot.morphColors!==me||Ot.morphTargetsCount!==We||Ot.numLightProbeGrids!==_r(S.state.lightProbeGridArray)?_e=!0:(Ot.outputColorSpace!==et||Ot.toneMapping!==Ee)&&(Mn=!0):(_e=!0,Ot.__version=L.version);let Xe=Ot.currentProgram;(_e===!0||Mn===!0)&&(Xe=Mn===!0?ic(L,y,R,et,Ee):Qi(L,y,R),V&&L.isNodeMaterial&&V.onUpdateProgram(L,Xe,Ot));let yi=!1,ze=!1,jn=!1,we=Xe.getUniforms(),sn=Ot.uniforms;if(mt.useProgram(Xe.program)&&(yi=!0,ze=!0,jn=!0),L.id!==Q&&(Q=L.id,ze=!0),yi||rt!==f){mt.buffers.depth.getReversed()&&f.reversedDepth!==!0&&(f._reversedDepth=!0,f.updateProjectionMatrix()),we.setValue(O,"projectionMatrix",f.projectionMatrix),we.setValue(O,"viewMatrix",f.matrixWorldInverse);let Je=we.map.cameraPosition;Je!==void 0&&Je.setValue(O,Yt.setFromMatrixPosition(f.matrixWorld)),Se.logarithmicDepthBuffer&&we.setValue(O,"logDepthBufFC",2/(Math.log(f.far+1)/Math.LN2)),(L.isMeshPhongMaterial||L.isMeshToonMaterial||L.isMeshLambertMaterial||L.isMeshBasicMaterial||L.isMeshStandardMaterial||L.isShaderMaterial)&&we.setValue(O,"isOrthographic",f.isOrthographicCamera===!0),rt!==f&&(rt=f,ze=!0,jn=!0)}if(Ot.needsLights&&(Ve.state.sunShadowMap.length>0&&we.setValue(O,"sunShadowMap",Ve.state.sunShadowMap,ht),Ve.state.directionalShadowMap.length>0&&we.setValue(O,"directionalShadowMap",Ve.state.directionalShadowMap,ht),Ve.state.spotShadowMap.length>0&&we.setValue(O,"spotShadowMap",Ve.state.spotShadowMap,ht),Ve.state.pointShadowMap.length>0&&we.setValue(O,"pointShadowMap",Ve.state.pointShadowMap,ht)),R.isSkinnedMesh){we.setOptional(O,R,"bindMatrix"),we.setOptional(O,R,"bindMatrixInverse");let Fe=R.skeleton;Fe&&(Fe.boneTexture===null&&Fe.computeBoneTexture(),we.setValue(O,"boneTexture",Fe.boneTexture,ht))}R.isBatchedMesh&&(we.setOptional(O,R,"batchingTexture"),we.setValue(O,"batchingTexture",R._matricesTexture,ht),we.setOptional(O,R,"batchingIdTexture"),we.setValue(O,"batchingIdTexture",R._indirectTexture,ht),we.setOptional(O,R,"batchingColorTexture"),R._colorsTexture!==null&&we.setValue(O,"batchingColorTexture",R._colorsTexture,ht));let Vn=I.morphAttributes;if((Vn.position!==void 0||Vn.normal!==void 0||Vn.color!==void 0)&&D.update(R,I,Xe),(ze||Ot.receiveShadow!==R.receiveShadow)&&(Ot.receiveShadow=R.receiveShadow,we.setValue(O,"receiveShadow",R.receiveShadow)),(L.isMeshStandardMaterial||L.isMeshLambertMaterial||L.isMeshPhongMaterial)&&L.envMap===null&&y.environment!==null&&(sn.envMapIntensity.value=y.environmentIntensity),sn.dfgLUT!==void 0&&(sn.dfgLUT.value=_v()),ze){if(we.setValue(O,"toneMappingExposure",P.toneMappingExposure),Ot.needsLights&&rc(sn,jn),Y&&L.fog===!0&&yt.refreshFogUniforms(sn,Y),yt.refreshMaterialUniforms(sn,L,Mt,Wt,S.state.transmissionRenderTarget[f.id]),Ot.needsLights&&Ot.numLightProbeGrids>0){let Fe=T,Je=0;for(let ti of S.state.lightProbeGridArray)ti.texture!==null&&(Fe.textures[Je]=ti.texture,Fe.min[Je]=ti.boundingBox.min,Fe.max[Je]=ti.boundingBox.max,Fe.resolution[Je]=ti.resolution,Fe.intensity[Je]=ti.intensity,Je++);for(let ti in Fe)Fe[ti].length=Je;sn.probesSH.value=Fe.textures,sn.probesMin.value=Fe.min,sn.probesMax.value=Fe.max,sn.probesResolution.value=Fe.resolution,sn.probesIntensity.value=Fe.intensity}ar.upload(O,vi(Ot),sn,ht)}if(L.isShaderMaterial&&L.uniformsNeedUpdate===!0&&(ar.upload(O,vi(Ot),sn,ht),L.uniformsNeedUpdate=!1),L.isSpriteMaterial&&we.setValue(O,"center",R.center),we.setValue(O,"modelViewMatrix",R.modelViewMatrix),we.setValue(O,"normalMatrix",R.normalMatrix),we.setValue(O,"modelMatrix",R.matrixWorld),L.uniformsGroups!==void 0){let Fe=L.uniformsGroups;for(let Je=0,ti=Fe.length;Je<ti;Je++){let fu=Fe[Je];Rt.update(fu,Xe),Rt.bind(fu,Xe)}}return Xe}function rc(f,y){f.ambientLightColor.needsUpdate=y,f.sunLights.needsUpdate=y,f.sunLightShadows.needsUpdate=y,f.directionalLights.needsUpdate=y,f.directionalLightShadows.needsUpdate=y,f.pointLights.needsUpdate=y,f.pointLightShadows.needsUpdate=y,f.spotLights.needsUpdate=y,f.spotLightShadows.needsUpdate=y,f.rectAreaLights.needsUpdate=y,f.hemisphereLights.needsUpdate=y}function ac(f){return f.isMeshLambertMaterial||f.isMeshToonMaterial||f.isMeshPhongMaterial||f.isMeshStandardMaterial||f.isShadowMaterial||f.isShaderMaterial&&f.lights===!0}this.getActiveCubeFace=function(){return nt},this.getActiveMipmapLevel=function(){return X},this.getRenderTarget=function(){return lt},this.setRenderTargetTextures=function(f,y,I){let L=H.get(f);L.__autoAllocateDepthBuffer=f.resolveDepthBuffer===!1,L.__autoAllocateDepthBuffer===!1&&(L.__useRenderToTexture=!1),H.get(f.texture).__webglTexture=y,H.get(f.depthTexture).__webglTexture=L.__autoAllocateDepthBuffer?void 0:I,L.__hasExternalTextures=!0},this.setRenderTargetFramebuffer=function(f,y){let I=H.get(f);I.__webglFramebuffer=y,I.__useDefaultFramebuffer=y===void 0},this.setRenderTarget=function(f,y=0,I=0){lt=f,nt=y,X=I;let L=null,R=!1,Y=!1;if(f){let et=H.get(f);if(et.__useDefaultFramebuffer!==void 0){mt.bindFramebuffer(O.FRAMEBUFFER,et.__webglFramebuffer),bt.copy(f.viewport),Pt.copy(f.scissor),Ht=f.scissorTest,mt.viewport(bt),mt.scissor(Pt),mt.setScissorTest(Ht),Q=-1;return}else if(et.__webglFramebuffer===void 0)ht.setupRenderTarget(f);else if(et.__hasExternalTextures)ht.rebindTextures(f,H.get(f.texture).__webglTexture,H.get(f.depthTexture).__webglTexture);else if(f.depthBuffer){let xt=f.depthTexture;if(et.__boundDepthTexture!==xt){if(xt!==null&&H.has(xt)&&(f.width!==xt.image.width||f.height!==xt.image.height))throw new Error("THREE.WebGLRenderer: Attached DepthTexture is initialized to the incorrect size.");ht.setupDepthRenderbuffer(f)}}let Z=f.texture;(Z.isData3DTexture||Z.isDataArrayTexture||Z.isCompressedArrayTexture)&&(Y=!0);let ot=H.get(f).__webglFramebuffer;f.isWebGLCubeRenderTarget?(Array.isArray(ot[y])?L=ot[y][I]:L=ot[y],R=!0):f.samples>0&&ht.useMultisampledRTT(f)===!1?L=H.get(f).__webglMultisampledFramebuffer:Array.isArray(ot)?L=ot[I]:L=ot,bt.copy(f.viewport),Pt.copy(f.scissor),Ht=f.scissorTest}else bt.copy(qt).multiplyScalar(Mt).round(),Pt.copy(ne).multiplyScalar(Mt).round(),Ht=ie;if(I!==0&&(L=F),mt.bindFramebuffer(O.FRAMEBUFFER,L)&&mt.drawBuffers(f,L),mt.viewport(bt),mt.scissor(Pt),mt.setScissorTest(Ht),R){let et=H.get(f.texture);O.framebufferTexture2D(O.FRAMEBUFFER,O.COLOR_ATTACHMENT0,O.TEXTURE_CUBE_MAP_POSITIVE_X+y,et.__webglTexture,I)}else if(Y){let et=y;for(let Z=0;Z<f.textures.length;Z++){let ot=H.get(f.textures[Z]);O.framebufferTextureLayer(O.FRAMEBUFFER,O.COLOR_ATTACHMENT0+Z,ot.__webglTexture,I,et)}}else if(f!==null&&I!==0){let et=H.get(f.texture);O.framebufferTexture2D(O.FRAMEBUFFER,O.COLOR_ATTACHMENT0,O.TEXTURE_2D,et.__webglTexture,I)}Q=-1};function La(f){let y=H.get(f);return(y.__readFormat!==f.format||y.__readType!==f.type)&&(y.__readFormat=f.format,y.__readType=f.type,y.__formatReadable=Se.textureFormatReadable(f.format),y.__typeReadable=Se.textureTypeReadable(f.type)),y}this.readRenderTargetPixels=function(f,y,I,L,R,Y,$,et=0){if(!(f&&f.isWebGLRenderTarget)){Kt("WebGLRenderer.readRenderTargetPixels: renderTarget is not THREE.WebGLRenderTarget.");return}let Z=H.get(f).__webglFramebuffer;if(f.isWebGLCubeRenderTarget&&$!==void 0&&(Z=Z[$]),Array.isArray(Z)&&(Z=Z[0]),Z){let ot=mt.getBoundFramebuffer(O.READ_FRAMEBUFFER);mt.bindFramebuffer(O.READ_FRAMEBUFFER,Z);try{let xt=f.textures[et],Lt=xt.format,It=xt.type;f.textures.length>1&&O.readBuffer(O.COLOR_ATTACHMENT0+et);let Vt=La(xt);if(Vt.__formatReadable===!1){Kt("WebGLRenderer.readRenderTargetPixels: renderTarget is not in RGBA or implementation defined format.");return}if(Vt.__typeReadable===!1){Kt("WebGLRenderer.readRenderTargetPixels: renderTarget is not in UnsignedByteType or implementation defined type.");return}y>=0&&y<=f.width-L&&I>=0&&I<=f.height-R&&O.readPixels(y,I,L,R,ut.convert(Lt),ut.convert(It),Y)}finally{mt.bindFramebuffer(O.READ_FRAMEBUFFER,ot)}}},this.readRenderTargetPixelsAsync=async function(f,y,I,L,R,Y,$,et=0){if(!(f&&f.isWebGLRenderTarget))throw new Error("THREE.WebGLRenderer.readRenderTargetPixels: renderTarget is not THREE.WebGLRenderTarget.");let Z=H.get(f).__webglFramebuffer;if(f.isWebGLCubeRenderTarget&&$!==void 0&&(Z=Z[$]),Array.isArray(Z)&&(Z=Z[0]),Z)if(y>=0&&y<=f.width-L&&I>=0&&I<=f.height-R){let ot=mt.getBoundFramebuffer(O.READ_FRAMEBUFFER);mt.bindFramebuffer(O.READ_FRAMEBUFFER,Z);let xt=f.textures[et],Lt=xt.format,It=xt.type;f.textures.length>1&&O.readBuffer(O.COLOR_ATTACHMENT0+et);let Vt=La(xt);if(Vt.__formatReadable===!1)throw new Error("THREE.WebGLRenderer.readRenderTargetPixelsAsync: renderTarget is not in RGBA or implementation defined format.");if(Vt.__typeReadable===!1)throw new Error("THREE.WebGLRenderer.readRenderTargetPixelsAsync: renderTarget is not in UnsignedByteType or implementation defined type.");let me=O.createBuffer();O.bindBuffer(O.PIXEL_PACK_BUFFER,me),O.bufferData(O.PIXEL_PACK_BUFFER,Y.byteLength,O.STREAM_READ),O.readPixels(y,I,L,R,ut.convert(Lt),ut.convert(It),0),O.bindBuffer(O.PIXEL_PACK_BUFFER,null),mt.bindFramebuffer(O.READ_FRAMEBUFFER,ot);let Ee=O.fenceSync(O.SYNC_GPU_COMMANDS_COMPLETE,0);return O.flush(),await Id(O,Ee,4),O.bindBuffer(O.PIXEL_PACK_BUFFER,me),O.getBufferSubData(O.PIXEL_PACK_BUFFER,0,Y),O.bindBuffer(O.PIXEL_PACK_BUFFER,null),O.deleteBuffer(me),O.deleteSync(Ee),Y}else throw new Error("THREE.WebGLRenderer.readRenderTargetPixelsAsync: requested read bounds are out of range.")},this.copyFramebufferToTexture=function(f,y=null,I=0){let L=Math.pow(2,-I),R=Math.floor(f.image.width*L),Y=Math.floor(f.image.height*L),$=y!==null?y.x:0,et=y!==null?y.y:0;ht.setTexture2D(f,0),mt.activeTexture(O.TEXTURE0),O.copyTexSubImage2D(O.TEXTURE_2D,I,0,0,$,et,R,Y),mt.unbindTexture()},this.copyTextureToTexture=function(f,y,I=null,L=null,R=0,Y=0){let $,et,Z,ot,xt,Lt,It,Vt,me,Ee=f.isCompressedTexture?f.mipmaps[Y]:f.image;if(I!==null)$=I.max.x-I.min.x,et=I.max.y-I.min.y,Z=I.isBox3?I.max.z-I.min.z:1,ot=I.min.x,xt=I.min.y,Lt=I.isBox3?I.min.z:0;else{let we=Math.pow(2,-R);$=Math.floor(f.width*we),et=Math.floor(f.height*we),f.isDataArrayTexture?Z=Ee.depth:f.isData3DTexture?Z=Math.floor(Ee.depth*we):Z=1,ot=0,xt=0,Lt=0}L!==null?(It=L.x,Vt=L.y,me=L.z):(It=0,Vt=0,me=0);let Ie=ut.convert(y.format),We=ut.convert(y.type),Ot;y.isData3DTexture?(ht.setTexture3D(y,0),Ot=O.TEXTURE_3D):y.isDataArrayTexture||y.isCompressedArrayTexture?(ht.setTexture2DArray(y,0),Ot=O.TEXTURE_2D_ARRAY):(ht.setTexture2D(y,0),Ot=O.TEXTURE_2D),mt.activeTexture(O.TEXTURE0),mt.pixelStorei(O.UNPACK_FLIP_Y_WEBGL,y.flipY),mt.pixelStorei(O.UNPACK_PREMULTIPLY_ALPHA_WEBGL,y.premultiplyAlpha),mt.pixelStorei(O.UNPACK_ALIGNMENT,y.unpackAlignment);let Ve=mt.getParameter(O.UNPACK_ROW_LENGTH),_e=mt.getParameter(O.UNPACK_IMAGE_HEIGHT),Mn=mt.getParameter(O.UNPACK_SKIP_PIXELS),Xe=mt.getParameter(O.UNPACK_SKIP_ROWS),yi=mt.getParameter(O.UNPACK_SKIP_IMAGES);mt.pixelStorei(O.UNPACK_ROW_LENGTH,Ee.width),mt.pixelStorei(O.UNPACK_IMAGE_HEIGHT,Ee.height),mt.pixelStorei(O.UNPACK_SKIP_PIXELS,ot),mt.pixelStorei(O.UNPACK_SKIP_ROWS,xt),mt.pixelStorei(O.UNPACK_SKIP_IMAGES,Lt);let ze=f.isDataArrayTexture||f.isData3DTexture,jn=y.isDataArrayTexture||y.isData3DTexture;if(f.isDepthTexture){let we=H.get(f),sn=H.get(y),Vn=H.get(we.__renderTarget),Fe=H.get(sn.__renderTarget);mt.bindFramebuffer(O.READ_FRAMEBUFFER,Vn.__webglFramebuffer),mt.bindFramebuffer(O.DRAW_FRAMEBUFFER,Fe.__webglFramebuffer);for(let Je=0;Je<Z;Je++)ze&&(O.framebufferTextureLayer(O.READ_FRAMEBUFFER,O.COLOR_ATTACHMENT0,H.get(f).__webglTexture,R,Lt+Je),O.framebufferTextureLayer(O.DRAW_FRAMEBUFFER,O.COLOR_ATTACHMENT0,H.get(y).__webglTexture,Y,me+Je)),O.blitFramebuffer(ot,xt,ot+$,xt+et,It,Vt,It+$,Vt+et,O.DEPTH_BUFFER_BIT,O.NEAREST);mt.bindFramebuffer(O.READ_FRAMEBUFFER,null),mt.bindFramebuffer(O.DRAW_FRAMEBUFFER,null)}else if(R!==0||f.isRenderTargetTexture||H.has(f)){let we=H.get(f),sn=H.get(y);mt.bindFramebuffer(O.READ_FRAMEBUFFER,W),mt.bindFramebuffer(O.DRAW_FRAMEBUFFER,q);for(let Vn=0;Vn<Z;Vn++)ze?O.framebufferTextureLayer(O.READ_FRAMEBUFFER,O.COLOR_ATTACHMENT0,we.__webglTexture,R,Lt+Vn):O.framebufferTexture2D(O.READ_FRAMEBUFFER,O.COLOR_ATTACHMENT0,O.TEXTURE_2D,we.__webglTexture,R),jn?O.framebufferTextureLayer(O.DRAW_FRAMEBUFFER,O.COLOR_ATTACHMENT0,sn.__webglTexture,Y,me+Vn):O.framebufferTexture2D(O.DRAW_FRAMEBUFFER,O.COLOR_ATTACHMENT0,O.TEXTURE_2D,sn.__webglTexture,Y),R!==0?O.blitFramebuffer(ot,xt,ot+$,xt+et,It,Vt,It+$,Vt+et,O.COLOR_BUFFER_BIT,O.NEAREST):jn?O.copyTexSubImage3D(Ot,Y,It,Vt,me+Vn,ot,xt,$,et):O.copyTexSubImage2D(Ot,Y,It,Vt,ot,xt,$,et);mt.bindFramebuffer(O.READ_FRAMEBUFFER,null),mt.bindFramebuffer(O.DRAW_FRAMEBUFFER,null)}else jn?f.isDataTexture||f.isData3DTexture?O.texSubImage3D(Ot,Y,It,Vt,me,$,et,Z,Ie,We,Ee.data):y.isCompressedArrayTexture?O.compressedTexSubImage3D(Ot,Y,It,Vt,me,Ee.width,Ee.height,Z,Ie,Ee.data):O.texSubImage3D(Ot,Y,It,Vt,me,$,et,Z,Ie,We,Ee):f.isDataTexture?O.texSubImage2D(O.TEXTURE_2D,Y,It,Vt,$,et,Ie,We,Ee.data):f.isCompressedTexture?O.compressedTexSubImage2D(O.TEXTURE_2D,Y,It,Vt,Ee.width,Ee.height,Ie,Ee.data):O.texSubImage2D(O.TEXTURE_2D,Y,It,Vt,$,et,Ie,We,Ee);mt.pixelStorei(O.UNPACK_ROW_LENGTH,Ve),mt.pixelStorei(O.UNPACK_IMAGE_HEIGHT,_e),mt.pixelStorei(O.UNPACK_SKIP_PIXELS,Mn),mt.pixelStorei(O.UNPACK_SKIP_ROWS,Xe),mt.pixelStorei(O.UNPACK_SKIP_IMAGES,yi),Y===0&&y.generateMipmaps===!0&&y.mipmapsAutoUpdate===!0&&O.generateMipmap(Ot),mt.unbindTexture()},this.initRenderTarget=function(f){H.get(f).__webglFramebuffer===void 0&&ht.setupRenderTarget(f)},this.initTexture=function(f){f.isCubeTexture?ht.setTextureCube(f,0):f.isData3DTexture?ht.setTexture3D(f,0):f.isDataArrayTexture||f.isCompressedArrayTexture?ht.setTexture2DArray(f,0):ht.setTexture2D(f,0),mt.unbindTexture()},this.resetState=function(){nt=0,X=0,lt=null,mt.reset(),wt.reset()},typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}get coordinateSystem(){return On}get outputColorSpace(){return this._outputColorSpace}set outputColorSpace(t){this._outputColorSpace=t;let e=this.getContext();e.drawingBufferColorSpace=ye._getDrawingBufferColorSpace(t),e.unpackColorSpace=ye._getUnpackColorSpace()}};var fa=new U;function kn(n,t,e,i,s,r){let a=2*Math.PI*s/4,o=Math.max(r-2*s,0),l=Math.PI/4;fa.copy(t),fa[i]=0,fa.normalize();let c=.5*a/(a+o),h=1-fa.angleTo(n)/l;return Math.sign(fa[e])===1?h*c:o/(a+o)+c+c*(1-h)}var zl=class n extends In{constructor(t=1,e=1,i=1,s=2,r=.1){let a=s*2+1;if(r=Math.min(t/2,e/2,i/2,r),super(1,1,1,a,a,a),this.type="RoundedBoxGeometry",this.parameters={width:t,height:e,depth:i,segments:s,radius:r},a===1)return;let o=this.toNonIndexed();this.index=null,this.attributes.position=o.attributes.position,this.attributes.normal=o.attributes.normal,this.attributes.uv=o.attributes.uv;let l=new U,c=new U,h=new U(t,e,i).divideScalar(2).subScalar(r),d=this.attributes.position.array,u=this.attributes.normal.array,p=this.attributes.uv.array,g=d.length/6,v=new U,m=.5/a;for(let _=0,b=0;_<d.length;_+=3,b+=2)switch(l.fromArray(d,_),c.copy(l),c.x-=Math.sign(c.x)*m,c.y-=Math.sign(c.y)*m,c.z-=Math.sign(c.z)*m,c.normalize(),d[_+0]=h.x*Math.sign(l.x)+c.x*r,d[_+1]=h.y*Math.sign(l.y)+c.y*r,d[_+2]=h.z*Math.sign(l.z)+c.z*r,u[_+0]=c.x,u[_+1]=c.y,u[_+2]=c.z,Math.floor(_/g)){case 0:v.set(1,0,0),p[b+0]=kn(v,c,"z","y",r,i),p[b+1]=1-kn(v,c,"y","z",r,e);break;case 1:v.set(-1,0,0),p[b+0]=1-kn(v,c,"z","y",r,i),p[b+1]=1-kn(v,c,"y","z",r,e);break;case 2:v.set(0,1,0),p[b+0]=1-kn(v,c,"x","z",r,t),p[b+1]=kn(v,c,"z","x",r,i);break;case 3:v.set(0,-1,0),p[b+0]=1-kn(v,c,"x","z",r,t),p[b+1]=1-kn(v,c,"z","x",r,i);break;case 4:v.set(0,0,1),p[b+0]=1-kn(v,c,"x","y",r,t),p[b+1]=1-kn(v,c,"y","x",r,e);break;case 5:v.set(0,0,-1),p[b+0]=kn(v,c,"x","y",r,t),p[b+1]=1-kn(v,c,"y","x",r,e);break}}static fromJSON(t){return new n(t.width,t.height,t.depth,t.segments,t.radius)}};function Uh(n,t=!1){let e=n[0].index!==null,i=new Set(Object.keys(n[0].attributes)),s=new Set(Object.keys(n[0].morphAttributes)),r={},a={},o=n[0].morphTargetsRelative,l=new Ye;l.morphTargetsRelative=o;let c=0;for(let h=0;h<n.length;++h){let d=n[h],u=0,p=0;if(e!==(d.index!==null))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". All geometries must have compatible attributes; make sure index attribute exists among all geometries, or in none of them."),null;for(let g in d.attributes){if(!i.has(g))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+'. All geometries must have compatible attributes; make sure "'+g+'" attribute exists among all geometries, or in none of them.'),null;r[g]===void 0&&(r[g]=[]),r[g].push(d.attributes[g]),u++}if(u!==i.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". Make sure all geometries have the same number of attributes."),null;if(o!==d.morphTargetsRelative)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". .morphTargetsRelative must be consistent throughout all geometries."),null;for(let g in d.morphAttributes){if(!s.has(g))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+".  .morphAttributes must be consistent throughout all geometries."),null;if(d.morphAttributes[g].length!==n[0].morphAttributes[g].length)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+'. All geometries must have the same number of morph targets for the "'+g+'" morph attribute.'),null;a[g]===void 0&&(a[g]=[]),a[g].push(d.morphAttributes[g]),p++}if(p!==s.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". Make sure all geometries have the same number of morph attributes."),null;if(t){let g;if(e)g=d.index.count;else if(d.attributes.position!==void 0)g=d.attributes.position.count;else return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". The geometry must have either an index or a position attribute"),null;l.addGroup(c,g,h),c+=g}}if(e){let h=0,d=[];for(let u=0;u<n.length;++u){let p=n[u].index;for(let g=0;g<p.count;++g)d.push(p.getX(g)+h);h+=n[u].attributes.position.count}l.setIndex(d)}for(let h in r){let d=vf(r[h]);if(!d)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+h+" attribute."),null;l.setAttribute(h,d)}for(let h in a){let d=a[h][0].length;if(d!==0){l.morphAttributes=l.morphAttributes||{},l.morphAttributes[h]=[];for(let u=0;u<d;++u){let p=[];for(let v=0;v<a[h].length;++v)p.push(a[h][v][u]);let g=vf(p);if(!g)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+h+" morphAttribute."),null;l.morphAttributes[h].push(g)}}}return l}function vf(n){let t,e,i,s=-1,r=0;for(let c=0;c<n.length;++c){let h=n[c];if(t===void 0&&(t=h.array.constructor),t!==h.array.constructor)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.array must be of consistent array types across matching attributes."),null;if(e===void 0&&(e=h.itemSize),e!==h.itemSize)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.itemSize must be consistent across matching attributes."),null;if(i===void 0&&(i=h.normalized),i!==h.normalized)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.normalized must be consistent across matching attributes."),null;let d=h.isInterleavedBufferAttribute?un:h.gpuType;if(s===-1&&(s=d),s!==d)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.gpuType must be consistent across matching attributes."),null;r+=h.count*e}let a=new t(r),o=new Ke(a,e,i),l=0;for(let c=0;c<n.length;++c){let h=n[c];if(h.isInterleavedBufferAttribute){let d=l/e;for(let u=0,p=h.count;u<p;u++)for(let g=0;g<e;g++){let v=h.getComponent(u,g);o.setComponent(u+d,g,v)}}else a.set(h.array,l);l+=h.count*e}return s!==void 0&&(o.gpuType=s),o}var xv=new Float64Array(1),Z1=new Int32Array(xv.buffer);var He=(n,t,e,i=.5,s=0,r={})=>new ci({color:new ae().setRGB(n/255,t/255,e/255,qe),roughness:i,metalness:s,...r}),G={vang:He(242,168,24,.38),vangDam:He(214,140,14,.45),den:He(38,40,43,.6),xam:He(98,102,106,.5,.3),xamNhat:He(168,172,176,.45,.3),cao:He(30,31,33,.92),kinh:He(36,52,62,.06,.5),trang:He(236,238,238,.35),xanh:He(28,92,168,.35),do:He(196,44,34,.42),cam:He(238,106,24,.42),thep:He(196,200,204,.22,.95),dat:He(118,88,60,.95),den2:He(255,240,205,.2,0,{emissive:5588002}),denDo:He(190,20,16,.3),dam:He(52,82,124,.42,.2),go:He(196,152,92,.8),ong:He(186,190,194,.4,.75),xanhLa:He(52,132,72,.5),beTong:He(150,148,142,.9),dam2:He(120,72,46,.7,.3),vanEp:He(174,142,106,.85)};var At=(n,t,e,i,s,r,a,o,l=.04,c=0)=>{let h=new zl(e,i,s,1,Math.min(l,e*.45,i*.45,s*.45)),d=new xe(h,t);return d.position.set(r,a,o),d.rotation.z=c,n.add(d),d},Bt=(n,t,e,i,s,r=8)=>{let a=new U(...e),o=new U(...i),l=a.distanceTo(o),c=new xe(new Kn(s,s,l,r),t);return c.position.copy(a).add(o).multiplyScalar(.5),c.quaternion.setFromUnitVectors(new U(0,1,0),o.clone().sub(a).normalize()),n.add(c),c},an=(n,t,e,i,s=0,r=.03)=>{let a=new li(e.map(c=>new ft(c[0],c[1]))),o=new Js(a,{depth:Math.max(.01,i-2*r),bevelEnabled:r>0,bevelThickness:r,bevelSize:r,bevelOffset:-r,bevelSegments:1,curveSegments:10});o.translate(0,0,-i/2+r+s);let l=new xe(o,t);return n.add(l),l},ve=(n,t=0,e=0,i=0)=>{let s=new Ce;return s.position.set(t,e,i),n.add(s),s};function tn(n){n.updateMatrixWorld(!0);let t=e=>{let i=e.children.slice(),s=new Map;for(let r of i)if(r.isMesh&&!r.isInstancedMesh&&!r.userData.rieng){r.updateMatrix();let a=r.geometry.clone().applyMatrix4(r.matrix);a.index&&(a=a.toNonIndexed());for(let o of Object.keys(a.attributes))o!="position"&&o!="normal"&&a.deleteAttribute(o);s.has(r.material)||s.set(r.material,[]),s.get(r.material).push(a),e.remove(r)}else r.isMesh||t(r);for(let[r,a]of s){let o=new xe(Uh(a),r);o.castShadow=o.receiveShadow=!0,e.add(o)}};return t(n),n}var yf=[],pa=new U,ma=new U,vv=new U(0,1,0);function $i(n,t,e,i,s,r,a,o){let l=new xe(new Kn(r,r,1,8),a);l.castShadow=!0,n.add(l);let c=null;o&&(c=new xe(new Kn(o,o,1,8),G.vangDam),c.castShadow=!0,n.add(c)),yf.push({A:t,a:new U(...e),B:i,b:new U(...s),c:l,d:c})}function Mf(){for(let n of yf){let t=r=>{for(;r;){if(!r.visible)return!1;r=r.parent}return!0},e=t(n.A)&&t(n.B);if(n.c.visible=e,n.d&&(n.d.visible=e),!e)continue;pa.copy(n.a).applyMatrix4(n.A.matrixWorld),ma.copy(n.b).applyMatrix4(n.B.matrixWorld);let i=pa.distanceTo(ma),s=new Bn().setFromUnitVectors(vv,ma.clone().sub(pa).normalize());n.c.position.copy(pa).lerp(ma,.5),n.c.scale.y=i,n.c.quaternion.copy(s),n.d&&(n.d.position.copy(pa).lerp(ma,.27),n.d.scale.y=i*.54,n.d.quaternion.copy(s))}}function Fh(n,t,e,i,s){let r=ve(n,0,0,s),a=e/2,o=new li;o.absarc(t/2-a,a,a,-Math.PI/2,Math.PI/2),o.absarc(-t/2+a,a,a,Math.PI/2,Math.PI*1.5);let l=new Js(o,{depth:i,bevelEnabled:!1,curveSegments:10}).translate(0,0,-i/2);r.add(new xe(l,G.den));let c=2*(t-2*a)+2*Math.PI*a,h=Math.round(c/.22);for(let d=0;d<h;d++){let u=d/h*c,p,g,v,m=t-2*a;u<m?(p=-t/2+a+u,g=0,v=0):(u-=m)<Math.PI*a?(v=u/a,p=t/2-a+Math.sin(v)*a,g=a-Math.cos(v)*a):(u-=Math.PI*a)<m?(p=t/2-a-u,g=e,v=0):(u-=m,v=u/a,p=-t/2+a-Math.sin(v)*a,g=a+Math.cos(v)*a),At(r,G.cao,.12,.07,i+.06,p,g,0,.01,v)}for(let d of[-1,1]){an(r,G.xam,[[-t/2+a,a-.22],[t/2-a,a-.22],[t/2-a,a+.16],[-t/2+a,a+.16]],.06,d*(i/2+.02),.01);for(let p of[-t/2+a,t/2-a])Bt(r,G.vangDam,[p,a,d*(i/2-.05)],[p,a,d*(i/2+.05)],a*.66,18);let u=Math.floor((t-2*a)/.6);for(let p=1;p<u;p++)Bt(r,G.xam,[-t/2+a+p*(t-2*a)/u,.2,d*(i/2-.05)],[-t/2+a+p*(t-2*a)/u,.2,d*(i/2+.04)],.14,12)}}function ga(n,t,e,i,s,r,a,o){let l=ve(n,t,e,i);an(l,G.kinh,[[.04,.1],[s-.05,.1],[s-.05,r*.55],[s-.28,r-.07],[.04,r-.07]],a-.06,0,.02),an(l,o,[[0,0],[s,0],[s,.32],[0,.32]],a,0,.03),At(l,o,s-.2,.1,a+.06,s/2-.12,r,0,.04);for(let c of[-1,1]){let h=c*(a/2-.03);Bt(l,o,[.05,.2,h],[.05,r,h],.05,6),Bt(l,o,[s*.48,.2,h],[s*.48,r,h],.045,6),Bt(l,o,[s-.04,.3,h],[s-.04,r*.55,h],.045,6),Bt(l,o,[s-.04,r*.55,h],[s-.28,r,h],.045,6)}return At(l,G.den2,.08,.12,.2,s-.3,r+.1,a/2-.2),At(l,G.den2,.08,.12,.2,s-.3,r+.1,-a/2+.2),l}function Oh(n,t,e,i=.52,s=.32,r=1){for(let a=0;a<r;a++){let o=e-Math.sign(e)*a*(s+.03),l=new Qs([[i*.56,-s/2],[i*.94,-s/2],[i,-s/2+.05],[i,s/2-.05],[i*.94,s/2],[i*.56,s/2]].map(d=>new ft(...d)),24).rotateX(Math.PI/2),c=new xe(l,G.cao);c.position.set(t,i,o),n.add(c);let h=new xe(new Kn(i*.57,i*.57,s*.7,18).rotateX(Math.PI/2),G.xamNhat);if(h.position.set(t,i,o),n.add(h),!a){let d=new xe(new Kn(i*.2,i*.26,.12,12).rotateX(Math.PI/2),G.xam);d.position.set(t,i,o+Math.sign(e)*s*.38),n.add(d)}}}function Bh(n,t,e=8.4,i=[2.9,-1.3,-2.65]){At(n,G.den,e,.28,.85,-.2,.98,0);for(let r of i)for(let a of[-1,1])Oh(n,r,a*1.08,.52,.3,r>1?1:2);for(let r of i)Bt(n,G.xam,[r,.52,-1],[r,.52,1],.09);let s=ve(n,2.05,.75,0);an(s,t,[[0,.25],[.35,.25],[.42,.6],[1.25,.62],[1.42,.28],[1.98,.28],[2.02,1.35],[1.78,2.5],[1.62,2.62],[0,2.62]],2.44,0,.05),an(s,G.kinh,[[1.95,1.42],[2.035,1.42],[1.815,2.42],[1.73,2.42]],2.1,0,.01);for(let r of[-1,1])an(s,G.kinh,[[.5,1.42],[1.72,1.42],[1.5,2.32],[.5,2.32]],.05,r*1.215,.01),At(s,G.den,.12,.55,.22,1.95,1.75,r*1.42),Bt(s,G.den,[1.9,2.1,r*1.2],[1.95,2,r*1.4],.03,6),At(s,G.den2,.06,.2,.36,2.02,.62,r*.88),At(s,G.den,.9,.1,.4,.9,.72,r*1.12);At(s,G.den,.05,.55,1.5,2.02,1,0);for(let r=0;r<4;r++)At(s,G.xamNhat,.04,.05,1.4,2.05,.82+r*.13,0,.01);At(s,G.den,.26,.34,2.44,1.95,.2,0,.06),At(s,t,1.1,.12,2.1,.75,2.72,0);for(let r of[-1,1])Bt(n,G.xamNhat,[.55,.72,r*.85],[1.55,.72,r*.85],.3,16),At(n,G.denDo,.05,.14,.3,-4.42,1,r*.95);return s}function Sf(n){let t=new Ce;for(let l of[-1,1])Fh(t,4.5,.98,.6,l*1.2);At(t,G.xam,2.2,.35,2,0,.72,0),Bt(t,G.den,[0,.8,0],[0,1.15,0],.72,24);let e=ve(t,0,1.12,0);At(e,G.den,4,.18,2.6,-.55,.1,0);let i=At(e,G.vang,2.6,1.15,2.75,-1.35,.78,0,.14);an(e,G.vangDam,[[-3.05,.15],[-2.45,.15],[-2.45,1.3],[-2.85,1.3],[-3.05,1]],2.75,0,.09),At(e,G.vang,1.5,.95,1.05,.65,.66,-.82,.1);for(let l=0;l<6;l++)for(let c of[-1,1])At(e,G.den,.75,.05,.03,-1.55,.55+l*.11,c*1.385,.01);At(e,G.den,1.1,.12,1.3,-1.6,1.42,0),Bt(e,G.den,[-2,1.3,-.8],[-2,2.05,-.8],.07);for(let[l,c]of[[-.1,-1.3],[-2.4,-1.3],[-2.4,1.3],[-.6,1.3]])Bt(e,G.xam,[l,1.3,c],[l,1.85,c],.025,6);Bt(e,G.xam,[-.1,1.85,-1.3],[-2.4,1.85,-1.3],.025,6),Bt(e,G.xam,[-2.4,1.85,-1.3],[-2.4,1.85,1.3],.025,6),Bt(e,G.xam,[-2.4,1.85,1.3],[-.6,1.85,1.3],.025,6),ga(e,-.15,.2,.86,1.65,1.75,1.02,G.vang);let s=ve(e,.55,.6,0);an(s,G.vang,[[-.18,-.2],[.25,-.28],[2.9,.62],[5.75,-.2],[5.9,.02],[5.75,.2],[3.2,1.2],[2.3,1.2],[-.1,.22]],.62,0,.05);let r=ve(s,5.72,0,0);an(r,G.vang,[[-.75,.12],[-.65,.42],[.3,.36],[2.85,.14],[2.95,-.02],[2.8,-.14],[.1,-.24],[-.2,-.12]],.42,0,.04);let a=ve(r,2.82,0,0);an(a,G.den,[[-.1,-.1],[.1,-.42],[.25,-.45],[.3,-.38],[.2,-.1],[.35,.35],[.8,.62],[1.25,.42],[1.5,-.3],[1.56,-.28],[1.42,.55],[.85,.82],[.25,.55],[-.08,.15]],1.3,0,.02);for(let l of[-1,1])an(a,G.den,[[0,-.05],[.25,-.42],[1.5,-.3],[1.25,.42],[.8,.62],[.35,.35]],.05,l*.62,.01);for(let l=0;l<5;l++)At(a,G.xamNhat,.32,.07,.13,1.62,-.34,-.52+l*.26,.02);let o=ve(a);an(o,G.dat,[[.2,-.5],[.7,-.68],[1.4,-.45],[1.25,.35],[.8,.55],[.35,.3]],1.16,0,.1),tn(t);for(let l of[-1,1])$i(n,e,[.95,.35,l*.42],s,[2.5,.55,l*.42],.07,G.thep,.12);return $i(n,s,[2.5,1.2,0],r,[-.66,.3,0],.075,G.thep,.12),$i(n,r,[.35,.38,0],a,[.1,.38,0],.06,G.thep,.1),{g:t,t:e,b:s,c:r,d:a,dat:o,dat_(l){e.rotation.y=l.q,s.rotation.z=l.a,r.rotation.z=l.b,a.rotation.z=l.c,o.visible=l.f>.5}}}function zh(n,t=G.xanh){let e=new Ce;Bh(e,t);let i=ve(e,-4.15,1.25,0),s=2.46;At(i,G.vangDam,5.9,.14,s,2.95,.1,0);for(let l of[-1,1]){an(i,G.vangDam,[[.15,.1],[5.9,.1],[5.9,1.55],[0,1.55]],.09,l*(s/2-.05),.01);for(let c=0;c<7;c++)At(i,G.vangDam,.12,1.4,.12,.35+c*.88,.85,l*(s/2+.02),.02);At(i,G.vangDam,6,.14,.2,2.95,1.55,l*(s/2),.03)}At(i,G.vangDam,.1,1.75,s,5.88,.98,0),At(i,G.vangDam,1,.08,s,6.35,1.88,0),At(i,G.vangDam,.1,1.35,s,.05,.85,0,.02);let r=ve(i,2.95,.2,0),a=new Ii(1,20,10,0,Math.PI*2,0,Math.PI/2),o=a.attributes.position;for(let l=0;l<o.count;l++){let c=.88+.2*Math.abs(Math.sin(o.getX(l)*9+o.getZ(l)*7));o.setY(l,o.getY(l)*c)}return a.computeVertexNormals(),a.scale(2.75,.8,1.1),a.translate(0,1.15,0),r.add(new xe(a,G.dat)),At(r,G.dat,5.6,1.15,2.2,0,.6,0,.02),tn(e),{g:e,t:i,dat:r,day(l){r.visible=l>.02,r.scale.y=Math.max(.02,l)}}}function bf(n){let t=new Ce;Bh(t,G.trang,9);let e=ve(t,-1.5,2.35,0);e.rotation.z=.2;let i=ve(e),s=[[0,-2.95],[.62,-2.95],[.75,-2.7],[1.2,-.9],[1.24,.3],[.95,1.75],[.55,2.25],[0,2.25]].map(o=>new ft(...o)),r=new Qs(s,28).rotateZ(-Math.PI/2);i.add(new xe(r,G.trang));let a=o=>{o=-0+o;let l=[[-2.7,.75],[-.9,1.2],[.3,1.24],[1.75,.95],[2.2,.58]];for(let c=0;c<4;c++)if(o<=l[c+1][0]){let h=(o-l[c][0])/(l[c+1][0]-l[c][0]);return l[c][1]+(l[c+1][1]-l[c][1])*h}return .55};for(let o=0;o<2;o++){let l=[];for(let c=0;c<=40;c++){let h=-2.6+4.7*c/40,d=a(h)+.015,u=c*.28+o*Math.PI;l.push(new U(h,d*Math.cos(u),d*Math.sin(u)))}i.add(new xe(new $r(new Ks(l),80,.085,5),G.xanh))}for(let o of[-1,1])an(t,G.xam,[[-4.4,1.1],[-3.4,1.1],[-3.7,2.4],[-4.1,2.4]],.1,o*.7,.01),At(t,G.xam,.5,1.3,.12,1,1.75,o*.6);return an(t,G.trang,[[-4.75,2.75],[-3.95,2.6],[-3.9,3.5],[-5,3.6]],1.1,0,.03),an(t,G.xamNhat,[[-4.5,2.3],[-4.3,2.4],[-5.5,1.35],[-5.65,1.45]],.5,0,.02),Bt(t,G.trang,[.95,1.6,.75],[.95,2.7,.75],.28,14),tn(t),{g:t,quay(o){i.rotation.x=o}}}function Tf(n){let t=new Ce;Bh(t,G.trang,10.5,[2.9,-1.2,-2.5,-3.8]),At(t,G.do,5.2,.55,2.3,-1.8,1.5,0,.06),an(t,G.xam,[[-5.6,1],[-4.7,1],[-4.5,1.8],[-5.8,1.8]],1.7,0,.04);for(let o of[-1,1])for(let l of[1.2,-3.4])At(t,G.do,.32,.34,2.2,l,1.15,o*2.1),Bt(t,G.xamNhat,[l,.08,o*3.1],[l,1.2,o*3.1],.09),At(t,G.go,.8,.12,.8,l,.06,o*3.1);let e=ve(t,1.1,1.8,0);Bt(e,G.do,[0,0,0],[0,1.1,0],.42,18);let i=[10,9,8.5,8],s=[],r=ve(e,0,1.1,0);for(let o=0;o<4;o++){let l=.52-.08*o,c=i[o];if(an(r,o%2?G.trang:G.do,[[-.2,-l/2],[c,-l*.32],[c+.15,0],[c,l*.32],[-.2,l/2]],.42-.06*o,o%2?.42:0,.03),Bt(r,G.xamNhat,[0,l/2+.1,.28],[c,l/2+.05,.28],.065),s.push(r),o<3)r=ve(r,c,0,0);else{let h=ve(r,c,0,0);s.push(h)}}let a=ve(s[4]);return Bt(a,G.cao,[0,0,0],[0,-3.6,0],.075),tn(t),{g:t,t:e,k:s,voi:a,toi(o,l,c){e.rotation.y=o;let h=(g,v)=>{let m=0,_=0,b=g;for(let C=0;C<4;C++)m+=i[C]*Math.cos(b),_+=i[C]*Math.sin(b),b-=v;return[m,_]},d=.9,u=1.2;for(let g=0;g<40;g++){let[v,m]=h(u,d),_=Math.hypot(v,m),b=Math.hypot(l,c);d+=(_-b)*.03,d=Math.min(1.5,Math.max(.02,d));let[C,T]=h(u,d);u+=Math.atan2(c,l)-Math.atan2(T,C)}let p=0;s[0].rotation.z=u;for(let g=1;g<4;g++)s[g].rotation.z=-d;a.rotation.z=-(u-3*d)}}}function yv(n,t,e,i,s,r,a=.055){for(let l of[-1,1])for(let c of[-1,1])Bt(n,t,[0,l*s*.12,c*i*.25],[1.8,l*s/2,c*i/2],a,6),Bt(n,t,[1.8,l*s/2,c*i/2],[e-1.8,l*s/2,c*i/2],a,6),Bt(n,t,[e-1.8,l*s/2,c*i/2],[e,l*s*.15,c*i*.3],a,6);let o=Math.round((e-3.6)/r);for(let l=0;l<o;l++){let c=1.8+l*(e-3.6)/o,h=1.8+(l+1)*(e-3.6)/o,d=l%2?1:-1;for(let u of[-1,1])Bt(n,t,[c,d*s/2,u*i/2],[h,-d*s/2,u*i/2],a*.55,5),Bt(n,t,[c,u*s/2,d*i/2],[h,u*s/2,-d*i/2],a*.55,5)}}var fi=38;function wf(n,t=G.vang){let e=new Ce;for(let d of[-1,1])Fh(e,7.2,1.15,.95,d*2.35);At(e,G.xam,3,.5,4,0,.95,0),Bt(e,G.den,[0,1.1,0],[0,1.6,0],1.15,28);let i=ve(e,0,1.6,0);At(i,G.den,7,.25,3,-1.3,.12,0),At(i,t,3.9,1.7,2.9,-1.9,1.1,0,.12);for(let d=0;d<7;d++)for(let u of[-1,1])At(i,G.den,1.2,.06,.03,-2.2,.75+d*.14,u*1.46,.01);for(let d=0;d<4;d++)At(i,G.xam,1.25,.52,3.9,-4.65,.45+d*.55,0,.06);ga(i,.35,.25,1.55,1.9,1.9,1.1,t),Bt(i,G.xam,[-.2,1.35,-.9],[-.2,1.35,.9],.42,18);let s=ve(i,1.35,.7,0);yv(s,t,fi,1.5,1.5,1.7),Bt(s,G.den,[fi,-.1,-.5],[fi,-.1,.5],.36,16);let r=ve(i,-1.2,1.9,0);for(let d of[-1,1])Bt(r,t,[1.2,-.5,d*.9],[-1.6,4.4,d*.55],.12),Bt(r,t,[-1.6,-.3,d*.9],[-1.6,4.4,d*.55],.1);Bt(r,G.den,[-1.6,4.4,-.7],[-1.6,4.4,.7],.2,12);let a=new Ce;n.add(a),At(a,G.vang,.34,.75,.5,0,.4,0,.08),Bt(a,G.den,[0,.45,-.28],[0,.45,.28],.34,14);let o=new xe(new Kr(.2,.055,6,14,4.4),G.den);o.position.y=-.2,a.add(o);let l=ve(a),c=.6,h=8.5;At(l,G.dam,h,.045,.3,0,-3.2,0,.01),At(l,G.dam,h,.045,.3,0,-3.2-c,0,.01),At(l,G.dam,h,c,.03,0,-3.2-c/2,0,.01);for(let d of[-1,1])Bt(l,G.den,[0,-.3,0],[d*2.8,-3.15,0],.035,5);tn(e),tn(a);for(let d of[-1,1])$i(n,r,[-1.6,4.4,d*.5],s,[fi-.4,.2,d*.4],.045,G.den);return $i(n,s,[fi,-.35,-.12],a,[0,.7,-.12],.035,G.den),$i(n,s,[fi,-.35,.12],a,[0,.7,.12],.035,G.den),{g:e,t:i,c:s,mc:a,tai:l,an(d){e.visible=a.visible=d},ha(d){s.rotation.z=.05+d},toi(d,u,p,g,v){i.rotation.y=d,s.rotation.z=Math.acos(Math.min(.97,Math.max(.12,(u-1.35)/fi))),e.updateMatrixWorld(!0);let m=new U(fi+.1,-.35,0).applyMatrix4(s.matrixWorld);a.position.set(m.x,p,m.z),a.rotation.y=v,l.visible=g}}}function Af(n){let t=new Ce;At(t,G.cam,2.6,.55,1.7,0,.72,0,.08);for(let c of[-1,1])for(let h of[-1,1])Oh(t,c*1.15,h*1,.45,.34);let e=ve(t,0,1.05,0);At(e,G.cam,2.4,.75,1.6,-.6,.4,0,.1),At(e,G.den,.7,.8,1.7,-1.75,.42,0,.08);let i=7,s=8,r=ve(e,-1.1,.85,0);At(r,G.cam,i,.36,.32,i/2,0,0);let a=ve(r,i,0,0);At(a,G.trang,s,.28,.24,s/2,0,.3);let o=ve(a,s,0,.3),l=ve(o);At(l,G.xam,1,.08,2,.65,-.2,0);for(let c of[.35,.9])for(let h of[-1,1])Bt(l,G.cam,[.15,c,h],[1.15,c,h],.03,6),Bt(l,G.cam,[.65+h*.5,c,-1],[.65+h*.5,c,1],.03,6);for(let c of[.15,1.15])for(let h of[-1,0,1])Bt(l,G.cam,[c,-.2,h],[c,.9,h],.03,6);return tn(t),$i(n,e,[.4,.5,0],r,[3,-.15,0],.07,G.thep,.11),{g:t,ro:l,toi(c,h,d){e.rotation.y=c,r.rotation.z=h,a.rotation.z=d,l.rotation.z=-h-d}}}function Ef(n){let t=new Ce,e=[],i=ve(t,1.7,.75,0);Bt(i,G.xamNhat,[0,0,-1.05],[0,0,1.05],.75,32);for(let s of[-1,1])At(t,G.vang,2,.22,.14,1.4,.8,s*1.18);At(t,G.vang,.25,.4,2.4,.55,.85,0),At(t,G.vang,2.3,.95,1.5,-1.55,1.25,0,.12);for(let s of[-1,1])Oh(t,-1.5,s*.95,.72,.55);return ga(t,-.75,1,0,1.4,1.75,1.5,G.vang),tn(t),{g:t,trong:i}}function Cf(n=5,t=3,e=9){let i=new Ce;for(let s=0;s<t;s++)for(let r=0;r<n;r++){let a=(r-(n-1)/2)*.5,o=.25+s*.55;At(i,G.dam,e,.05,.36,0,o,a,.01),At(i,G.dam,e,.05,.36,0,o+.42,a,.01),At(i,G.dam,e,.42,.04,0,o+.21,a,.01)}for(let s of[-3,0,3])for(let r=0;r<t;r++)At(i,G.go,.16,.12,n*.5+.3,s,.14+r*.55,0,.01);return tn(i)}function Rf(){let n=new Ce;for(let t=0;t<9;t++)At(n,t%2?G.trang:G.xamNhat,7,.09,1.15,0,.22+t*.1,0,.01);for(let t of[-2.4,0,2.4])At(n,G.go,.16,.14,1.3,t,.1,0,.01);return tn(n)}function If(n){let t=(r,a,o)=>new ae().setRGB(r/255,a/255,o/255,qe),e=[],i=(r,a,o,l,c,h=0,d=0)=>{r=r.index?r.toNonIndexed():r,r.rotateZ(h),r.rotateX(d),r.translate(o,l,c),r.deleteAttribute("uv");let u=r.attributes.position.count,p=new Float32Array(u*3);for(let g=0;g<u;g++)p.set([a.r,a.g,a.b],g*3);r.setAttribute("color",new Ke(p,3)),e.push(r)},s=t(42,52,78);return i(new Ri(.085,.62,2,7),s,.07,.42,.1,.1),i(new Ri(.085,.62,2,7),s,-.07,.42,-.1,-.1),i(new Ri(.17,.36,3,9),n,0,1.12,0),i(new Kn(.18,.18,.06,10),t(236,238,220),0,1.12,0),i(new Ri(.055,.5,2,6),n,.14,1.14,.22,.5),i(new Ri(.055,.5,2,6),n,.12,1.14,-.22,.4),i(new Ii(.11,10,8),t(206,160,126),0,1.56,0),i(new Ii(.14,12,6,0,Math.PI*2,0,Math.PI/2),t(246,206,40),0,1.6,0),i(new Kn(.17,.17,.02,12),t(246,206,40),.03,1.61,0),Uh(e)}function Pf(n){let t=new Ce;for(let o of[-1,1])Fh(t,5.2,1.05,.8,o*1.6);At(t,G.xam,2.6,.4,2.8,0,.8,0);let e=ve(t,0,1.15,0);At(e,G.den,5.6,.22,2.8,-.6,.1,0),At(e,G.do,3.2,1.45,2.7,-1.7,.95,0,.12);for(let o=0;o<6;o++)for(let l of[-1,1])At(e,G.den,1,.06,.03,-1.9,.6+o*.13,l*1.36,.01);ga(e,.1,.2,.95,1.7,1.8,1.05,G.do),At(e,G.xam,1.1,1.5,2.9,-3.7,.95,0,.08);let i=ve(e,3.4,-.9,0),s=17;for(let o of[-.38,.38])for(let l of[-.38,.38])Bt(i,G.do,[o,0,l],[o,s,l],.07,6);for(let o=0;o<15;o++){let l=o*s/15,c=(o+1)*s/15,h=o%2?.38:-.38;for(let d of[-.38,.38])Bt(i,G.do,[h,l,d],[-h,c,d],.035,5),Bt(i,G.do,[d,l,h],[d,c,-h],.035,5)}At(i,G.den,1.7,.35,1,.3,s+.1,0);for(let o of[-1,1])Bt(e,G.xamNhat,[-1.6,1.4,o*.9],[3.1,10.5,o*.3],.09);let r=ve(i,.85,0,0);At(r,G.beTong,.4,9,.4,0,4.5,0,.02);let a=ve(i,.85,0,0);return At(a,G.vang,.85,1.7,.85,0,.85,0,.08),At(a,G.den,1,.3,1,0,.1,0),tn(t),{g:t,coc:r,bua:a,ep(o){let l=o<.85?-(o/.85)*8.4:0;r.visible=o<.85,r.position.y=l+.9,a.position.y=o<.85?l+9.9:1.5+(o-.85)/.15*8.4}}}function Lf(){let i=new Ce;for(let r of[0,1.2]){Bt(i,G.ong,[0,0,r],[0,1.9,r],.045,6);for(let a of[1,1.9])Bt(i,G.ong,[0,a,r],[2.4,a,r],.032,5)}Bt(i,G.ong,[0,1.9,0],[0,1.9,1.2],.032,5),Bt(i,G.vang,[0,0,1.2],[2.4,1.9,1.2],.03,5);let s=new Ce;return At(s,G.go,2.4,.07,1.2-.12,2.4/2,1.9-.02,1.2/2,.01),At(s,G.vang,2.4,.17,.03,2.4/2,1.9+.1,1.2+.02,.005),tn(i),tn(s),[...i.children,...s.children].map(r=>[r.geometry,r.material])}function Df(n,t=38,e=55){let i=new Ce;At(i,G.beTong,5,.9,5,0,.45,0);let s=ve(i,0,.9,0);for(let u of[-.9,.9])for(let p of[-.9,.9])Bt(s,G.vang,[u,0,p],[u,t,p],.1,6);let r=20;for(let u=0;u<r;u++){let p=u*t/r,g=(u+1)*t/r,v=u%2?.9:-.9;for(let m of[-.9,.9])Bt(s,G.vang,[v,p,m],[-v,g,m],.05,5),Bt(s,G.vang,[m,p,v],[m,g,-v],.05,5),Bt(s,G.vang,[-.9,g,m],[.9,g,m],.045,5),Bt(s,G.vang,[m,g,-.9],[m,g,.9],.045,5)}let a=ve(i,0,.9+t,0);Bt(a,G.den,[0,0,0],[0,.8,0],1.25,24),At(a,G.vang,2,1,2,0,1.2,0),ga(a,.7,.5,1.75,1.7,1.9,1.3,G.trang);for(let u of[-.6,.6])for(let p of[-.6,.6])Bt(a,G.vang,[u,1.6,p],[0,9,0],.09,6);let o=ve(a,.8,2,0);for(let u of[-.65,.65])Bt(o,G.vang,[0,0,u],[e,0,u],.08,6);Bt(o,G.vang,[0,1.4,0],[e-1.5,1.2,0],.08,6);let l=30;for(let u=0;u<l;u++){let p=u*e/l,g=(u+1)*e/l;for(let v of[-.65,.65])Bt(o,G.vang,[p,0,v],[(p+g)/2,1.35,0],.04,5),Bt(o,G.vang,[(p+g)/2,1.35,0],[g,0,v],.04,5);Bt(o,G.vang,[p,0,u%2?.65:-.65],[g,0,u%2?-.65:.65],.035,5)}for(let u of[-.6,.6])Bt(a,G.vang,[-.8,2,u],[-15,2,u],.1,6);At(a,G.xam,3,2.4,1.5,-13.6,1.2,0,.06),At(a,G.xamNhat,2.2,1.2,1.2,-9.5,2.7,0,.06),At(a,G.xam,14,.06,1.2,-8,2.05,0,.01),Bt(a,G.den,[0,9,0],[e*.36,3.4,0],.05),Bt(a,G.den,[0,9,0],[e*.76,3.3,0],.05),Bt(a,G.den,[0,9,0],[-14,2.2,0],.06);let c=ve(a,20,1.85,0);At(c,G.den,1.5,.3,1.3,0,0,0);let h=new Ce;n.add(h),At(h,G.vang,.34,.7,.5,0,.4,0,.08),Bt(h,G.den,[0,.4,-.25],[0,.4,.25],.3,14);let d=[ve(h),ve(h)];for(let u=0;u<9;u++)Bt(d[0],G.dam2,[-4,-2.6+.07*(u%3),-.2+.05*u],[4,-2.6+.07*(u%3),-.2+.05*u],.035,5);for(let u=0;u<8;u++)At(d[1],G.vanEp,2.5,.05,1.25,0,-2.9+u*.075,0,.005);for(let u of d)for(let p of[-1,1])Bt(u,G.den,[0,-.1,0],[p*(u==d[0]?2.6:1),-2.5,0],.03,5);tn(i),tn(h);for(let u of[-.15,.15])$i(n,c,[0,-.1,u],h,[0,.6,u],.035,G.den);return{g:i,m:s,t:a,mc:h,H:t,moc(u){s.scale.y=Math.max(.01,u),a.position.y=.9+t*u},an(u){i.visible=h.visible=u},toi(u,p,g,v,m){a.rotation.y=u,c.position.x=Math.min(e-1,Math.max(4,p)),i.updateMatrixWorld(!0);let _=new U().setFromMatrixPosition(c.matrixWorld);h.position.set(_.x,g,_.z),h.rotation.y=m,d[0].visible=v==1,d[1].visible=v==2}}}var be=(n,t=0,e=1)=>Math.min(e,Math.max(t,n)),$t=(n,t,e)=>be((n-t)/(e-t)),ue=n=>n*n*(3-2*n),oe=(n,t,e)=>n+(t-n)*e;function kl(n,t){let e=t.length;if(e===1)return t[0][1];let i=0;for(;i<e-2&&n>t[i+1][0];)i++;let s=v=>t[Math.max(0,Math.min(e-1,v))],[r,a,o,l]=[s(i-1),s(i),s(i+1),s(i+2)],c=o[0]-a[0],h=be((n-a[0])/c),d=h*h,u=d*h,p=i===0?(o[1]-a[1])/c:(o[1]-r[1])/(o[0]-r[0]),g=i===e-2?(o[1]-a[1])/c:(l[1]-a[1])/(l[0]-a[0]);return(2*u-3*d+1)*a[1]+(u-2*d+h)*c*p+(-2*u+3*d)*o[1]+(u-d)*c*g}function Qn(n){let t=[0];for(let s=1;s<n.length;s++)t.push(t[s-1]+Math.hypot(n[s][0]-n[s-1][0],n[s][1]-n[s-1][1]));let e=t[t.length-1],i=s=>{let r=1;for(;r<n.length-1&&s>t[r];)r++;let a=t[r]>t[r-1]?(s-t[r-1])/(t[r]-t[r-1]):0;return[oe(n[r-1][0],n[r][0],a),oe(n[r-1][1],n[r][1],a)]};return s=>{let r=s*e,a=Math.min(6,Math.max(.01,r),Math.max(.01,e-r)),o=0,l=0;for(let d of[-1,-.5,0,.5,1]){let u=i(r+d*a);o+=u[0]/5,l+=u[1]/5}let c=i(r-a),h=i(r+a);return[o,l,Math.atan2(-(h[1]-c[1]),h[0]-c[0])]}}var _a=(n,t,e)=>1-Math.pow(1-$t(n,t,e),1.55),hr=(n,t,e)=>Math.pow($t(n,t,e),1.55),on=(n,t)=>{n.g.position.x=t[0],n.g.position.z=t[1],n.g.rotation.y=t[2]},Nf=n=>{let t=Math.sin(n*127.1+3.7)*43758.5;return t-Math.floor(t)};function Uf(n,t,e,i){let{x0:s,x1:r,z0:a,z1:o,yd:l,yh:c,ex:h,cot:d,san:u,coc:p,TV:g}=t,{d:v}=e,m=r-s,_=o-a,b=(a+o)/2,C=(s+r)/2,T=f=>(f.g.position.y=l,n.add(f.g),f),A=s-38,S=r+11,x=a-180,w=(f,y,I,L,R,Y,$,et=0)=>{let Z=Qn(et?[[A,x],[A,I+et],[y-14,I+et],[y-5,I],[y,I]]:[[A,x],[A,I],[y,I]]),ot=Qn(et?[[y,I],[y+5,I],[y+14,I+et],[Math.max(S,y+16),I+et],[Math.max(S,y+16),x]]:[[y,I],[S,I],[S,x]]);return xt=>{let Lt=xt>L&&xt<$;return f.an?f.an(Lt):f.g.visible=Lt,Lt?(xt<R?on(f,Z(_a(xt,L,R))):xt>Y?on(f,ot(hr(xt,Y,$))):on(f,[y,I,0]),xt>=R&&xt<=Y):!1}},N=_>28?[1,-1]:[1],P=f=>Array.from({length:f},(y,I)=>s+m*(f-I-.5)/f),B=(f,y)=>N.length===1?oe(o-2,a+2,y):f>0?oe(o-3,b+2,y):oe(a+3,b-2,y),V=p.length?be(Math.round(_/22),1,3):0,F=Array.from({length:V},(f,y)=>o-_*(y+.5)/V),W=F.map(()=>T(Pf(n))),q=new Vi(new In(.42,1.3,.42),G.beTong,p.length||1);q.count=p.length,q.castShadow=!0,n.add(q);let nt=-10.4,X=-6,lt=be(Math.round(m/8),4,14),Q=(f,y)=>{let I=$t(y,nt,X)*lt+f*.33,L=Math.floor(I),R=I-L;return[oe(s+3,r-5,be((L+ue(be((R-.72)/.28)))/lt)),be(R/.72)]},rt=be(Math.round((_+2*h)/16),1,5),bt=(_+2*h)/rt,Pt=s-h,Ht=r+h,it=[],Et=[],Ft=[];for(let f=0;f<rt;f++){let y=new xe(new In(1,1,1),t.dat);y.receiveShadow=y.castShadow=!0,n.add(y),it.push(y),Et.push(T(Sf(n))),Ft.push(T(zh(n,f%2?G.do:G.xanh)))}let Wt=-5.6,Mt=-.3,Gt=(f,y)=>oe(Pt,Ht,Math.pow($t(y,Wt+f*.12,Mt-(rt-1-f)*.12),.92)),Ae=[[0,0,.02,-1.02,-.35,0],[.2,0,-.03,-1.35,-.75,0],[.38,0,.06,-1.95,-1.5,1],[.5,0,.62,-1.75,-1.45,1],[.68,1.75,.72,-1.35,-1.4,1],[.78,1.75,.74,-1.1,-.1,0],[.9,.4,.45,-.95,-.2,0],[1,0,.02,-1.02,-.35,0]],qt=(f,y)=>{let I=0;for(;I<Ae.length-2&&f>Ae[I+1][0];)I++;let L=Ae[I],R=Ae[I+1],Y=ue($t(f,L[0],R[0]));y.dat_({q:oe(L[1],R[1],Y),a:oe(L[2],R[2],Y),b:oe(L[3],R[3],Y),c:oe(L[4],R[4],Y),f:Y<.5?L[5]:R[5]})},ne={q:0,a:.75,b:-2.1,c:-1.3,f:0},ie=i&&u.length>0,at=be(Math.ceil(m/110),1,3),Tt=Math.max(24,t.cao+19),pt=be(Math.hypot(m/2/at,_*.55)+8,28,60),Nt=ie?N.flatMap(f=>P(at).map(y=>({x:y,z:f>0?o+7.6:a-7.4,b:f}))).map((f,y)=>{let I=T(Df(n,Tt,pt));return on(I,[f.x,f.z,0]),{...f,c:I,i:y,ds:new Map}}):[],St=[];ie&&(e.cot.forEach((f,y)=>St.push([f.thep,f.thep+1.5,(y?u[y-1][1]:0)+.2,1])),e.san.forEach((f,y)=>{let I=f.mai?t.caoCot:u[y][1];St.push([f.lap[0],f.lap[1],I,2]),f.thep&&St.push([f.thep[0],f.thep[1],I,1])}),St.push([17.2+v,19+v,t.cao-2.5,1],[19+v,21.6+v,t.cao-1.5,2]));let Yt=be(Math.round(m/48),1,4),Ut=ie?[]:N.flatMap(f=>P(Yt).map(y=>({x:y,z:f>0?o+9.8:a-9.8,b:f}))).map((f,y)=>{let I=T(wf(n,G.vang)),L=g.filter($=>Math.abs($.c.x-f.x)<Math.max(27,m/Yt/2)&&Math.hypot($.c.x-f.x,$.c.z-f.z)<35),R=(L.length?L:g).slice().sort(($,et)=>$.xong-et.xong),Y=[f.x-(m<40?11:16),f.z];return{...f,c:I,i:y,ds:R,pile:Y,nho:new Map,di:w(I,f.x,f.z,4.1+y%4*.15,5.7,21.6+v+y%4*.12,24+v,7.5*f.b)}}),Qt=(f,y,I)=>{if(!f.nho.has(y)){let L=f.ds[0],R=1e9;for(let Y of f.ds)Math.abs(Y.xong-I)<R&&([R,L]=[Math.abs(Y.xong-I),Y]);f.nho.set(y,L)}return f.nho.get(y)},ce=Ut.map(f=>[Cf(),Rf()].map(y=>(y.position.set(f.pile[0],l,f.pile[1]),n.add(y),y))),le=ie?[]:N.flatMap(f=>(m>50?[s+m*.48,r-3]:[s+m*.55]).map(y=>[y-(f>0?0:Math.min(40,m*.4)),f>0?o+4.4:a-4.4,f])).map(([f,y,I],L)=>{let R=T(Af(n));return{m:R,i:L,p:I,dv:w(R,f,y,6.3+L*.15,7.8,16.2+v+L*.1,18+v)}}),O=Math.min(23,m/Yt/2-2),Ne=ie?at*(m>50?2:1):Yt,jt=i?e.cotCuoi+3.5:4.75,Se=N.flatMap(f=>P(Ne).map(y=>({x:ie?Ne===at?y+Math.min(15,m*.3):y:y+O,z:f>0?o+8.5:a-8.7,b:f}))).map((f,y)=>{let I=T(Tf(n)),L=T(bf(n)),R=y%4*.12;return{...f,m:I,t:L,i:y,dv:w(I,f.x,f.z,-1.5+R,.5,jt+R,jt+1.8+R,ie?0:7.5*f.b),dt:w(L,f.x-11,f.z,-1.3+R,.7,jt-.2+R,jt+1.6+R,ie?0:7.5*f.b)}}),mt=[[.6,4.6,c+2.2]];i&&e.cot.forEach((f,y)=>{let I=y?u[y-1][1]:0,L=y<u.length?u[y][0]:t.caoCot;mt.push([f.do_,f.do_+1.1,Math.max(3,I+(L-I)*.5)]);let R=e.san[y];R&&mt.push([...R.do_,(R.mai?t.caoCot:u[y][1])+3.4])}),mt.sort((f,y)=>f[0]-y[0]);let Ue=f=>{let y=mt[0][2];for(let I=1;I<mt.length;I++)y=oe(y,mt[I][2],ue($t(f,mt[I][0]-.6,mt[I][0])));return y},H=(f,y)=>f.children.map(I=>{let L=new Vi(I.geometry,I.material,y);return L.castShadow=L.receiveShadow=!0,L.frustumCulled=!1,n.add(L),L}),ht=[],E=[],M=[],k=[],st=3,j=3;if(i&&e.san.length){let f=Math.max(1,Math.floor(m/3)),y=Math.max(1,Math.floor(_/3));st=m/f,j=_/y;let I=new Ce,L=new Ce,R=new Ce,Y=new Ce,$=new Ce;for(let Z of[.25,.75])for(let ot of[.25,.75])Bt(I,G.ong,[Z*st,0,ot*j],[Z*st,1,ot*j],.05,6);for(let Z of[.33,.7])Bt(L,G.ong,[0,Z,.25*j],[st,Z,.25*j],.03,5),Bt(L,G.ong,[.25*st,Z,0],[.25*st,Z,j],.03,5);At(R,G.vanEp,st-.03,.03,j-.03,st/2,-.02,j/2,.004);for(let Z of[.15,.5,.85])At(R,G.go,st,.12,.09,st/2,-.1,j*Z,.01);for(let Z=0;Z<12;Z++)At(Y,G.dam2,st,.025,.025,st/2,.06,(Z+.5)*j/12,.004),At(Y,G.dam2,.025,.025,j,(Z+.5)*st/12,.085,j/2,.004);At($,G.vanEp,2.95,.85,.05,1.5,-.32,0,.01);for(let Z of[.3,1.5,2.7])At($,G.go,.09,.95,.1,Z,-.32,.07,.01);for(let Z of[I,L,R,Y,$])tn(Z);for(let Z=0;Z<f;Z++)for(let ot=0;ot<y;ot++)M.push([s+Z*st,a+ot*j,1-(Z+.5)/f,Z]);let et=(Z,ot,xt,Lt)=>{let It=Math.floor(Lt/3);for(let Vt=0;Vt<It;Vt++){let me=Z+Math.cos(xt)*Vt*Lt/It,Ee=ot-Math.sin(xt)*Vt*Lt/It;k.push([me,Ee,xt,1-be((me-s)/m)])}};et(s,o+.08,0,m),et(r+.08,o,Math.PI/2,_),et(r,a-.08,Math.PI,m),et(s-.08,a,-Math.PI/2,_),e.san.forEach((Z,ot)=>{let xt=M.length;ht.push({...Z,y0:ot?u[ot-1][1]:l,y:Z.mai?t.caoCot-.25:u[ot][0],c:H(I,xt),g:H(L,xt),v:H(R,xt),t:Z.thep?H(Y,xt):[],b:H($,k.length)})})}let yt=.9;if(i&&d.length){let f=new Ce,y=new Ce;for(let I of[-.4,0,.4])for(let L of[-.4,0,.4])(I||L)&&Bt(f,G.dam2,[I,0,L],[I,1,L],.035,5);for(let I=0;I<14;I++)for(let L of[-.42,.42])At(f,G.dam2,.86,.005,.04,0,I/14,L,.001),At(f,G.dam2,.04,.005,.86,L,I/14,0,.001);At(y,G.vanEp,1.12,1,1.12,0,.5,0,.01);for(let I=0;I<6;I++)At(y,G.xam,1.3,.018,1.3,0,.08+I*.16,0,.002);tn(f),tn(y),e.cot.forEach((I,L)=>E.push({...I,y0:L?u[L-1][1]:-.3,y1:L<u.length?u[L][0]-.5:null,l:H(f,d.length),k:H(y,d.length)}))}let vt=t.sanTruoc,tt=(vt>22?[0,1]:[0]).map(()=>T(Ef(n))),K=T(zh(n,G.xanh)),_t=s-Math.min(14.5,vt*.6),Ct=[],D=2.4,J=1.9,ct=Math.max(2,Math.floor((t.caoTuong-l-.6)/J)),ut=(f,y)=>{if(!i)return 17.6+v+y*2.2+(f-l)/J*(1.8/ct);let I=0;for(;I<u.length&&f>u[I][1]-1;)I++;let L=e.cot[Math.min(I,e.cot.length-1)].thep,R=I?u[I-1][1]:l;return L+(I?.6:1.5)+y*1.5+be((f-R)/6)*.5},wt=(f,y,I,L,R,Y,$)=>{let et=Math.floor(R/D);for(let Z=0;Z<et;Z++)for(let ot=0;ot<ct;ot++){let xt=f+I*Z*D,Lt=y+L*Z*D,It=l+.05+ot*J,Vt=1-be((xt-s)/m);Ct.push({x:xt,z:Lt,y:It,dx:I,dz:L,nx:Y,nz:$,t:ot,dung:ut(It,Vt),thao:25+v+Vt*2.1+(ct-1-ot)*1.6/ct})}},Rt=.75;wt(r+Rt,o,0,-1,_,1,0),wt(s,o+Rt,1,0,m,0,1),wt(r,a-Rt,-1,0,m,0,-1),wt(s-1.35,a,0,1,_,-1,0);let Xt=Lf().map(([f,y])=>{let I=new Vi(f,y,Ct.length);return I.castShadow=I.receiveShadow=!0,I.frustumCulled=!1,n.add(I),I}),dt=new U(0,1,0),se=Ct.map(f=>{let y=new U(f.dx,0,f.dz),I=new U(f.nx,0,f.nz);return y.clone().cross(dt).dot(I)>0?new ge().makeBasis(y,dt,I).setPosition(f.x,f.y,f.z):new ge().makeBasis(y.negate(),dt,I).setPosition(f.x+f.dx*D,f.y,f.z+f.dz*D)}),kt=Math.min(...Ct.map(f=>f.dung))-.1,gt=(()=>{let f=7;return()=>(f=f*16807%2147483647)/2147483647})(),ee=[],Re=(f,y,I,L,R,Y=1.2)=>ee.push({x:f,z:y,y:I,a:L+gt()*.5,b:R-gt()*.5,p:gt()*6.3,bk:Y*(.5+gt()),v:.5+gt()}),nn=be(m*_/5400,.3,2),_n=(f,y)=>{for(let I=0;I<Math.ceil(f*nn);I++)y(I/Math.ceil(f*nn))},Ui=()=>[oe(s+3,r-3,gt()),oe(a+3,o-3,gt())];_n(14,()=>Re(...Ui(),l,-9.8,-5.6)),_n(34,f=>Re(oe(s,r,gt()),oe(a,o,gt()),c+.05,.1+.2*f,4.9,2)),_n(14,()=>Re(oe(s,r,gt()),gt()<.5?o+5.3:a-5.2,l,5,17+v,2)),_n(22,()=>Re(oe(s-Math.min(26,vt),s-5,gt()),oe(a,o,gt()),l+.02,23.5+v,29+v,3)),i?e.san.forEach((f,y)=>{let I=f.mai?t.caoCot-.2:u[y][0]+.03;_n(34,()=>Re(...Ui(),I,f.lap[1]-.3,f.do_[1]-.1,2)),f.mai||_n(20,()=>Re(...Ui(),u[y][1],f.do_[1],f.do_[1]+1.1,2))}):u.length&&_n(26,()=>Re(...Ui(),u[u.length-1][1]+.02,15.6+v+gt(),18.2+v,2)),_n(60,()=>{let f=Ct[Math.floor(gt()*Ct.length)];!f||f.t>ct-2||ee.push({x:f.x+f.dx*1.2+f.nx*.6,z:f.z+f.dz*1.2+f.nz*.6,y:f.y+J+.03,a:f.dung+1,b:f.thao-.7,p:gt()*6.3,bk:0,dx:f.dx,dz:f.dz,v:1+gt()})});let nc=new ci({vertexColors:!0,roughness:.7}),Ca=[15229980,14209056,2780352].map((f,y)=>{let I=ee.filter((R,Y)=>Y%3===y),L=new Vi(If(new ae(f)),nc,I.length);return L.castShadow=!0,L.frustumCulled=!1,n.add(L),[L,I]}),Tn=new ge,wn=new ge().makeScale(0,0,0),gr=new ge,Ra=new ge;function Ia(f){W.forEach((y,I)=>{let[L,R]=Q(I,f);y.g.visible=f<-4,f<X?on(y,[L,F[I],0]):on(y,Qn([[r-5,F[I]],[S,F[I]],[S,x]])(hr(f,X,-4))),y.ep(f<X?R:.999)}),!(f>1&&!q.visible)&&(q.visible=f<1,p.forEach((y,I)=>{let L=be(Math.floor((o-y.z)/_*V),0,V-1),R=be(Math.floor((o+h-y.z)/bt),0,rt-1);q.setMatrixAt(I,Q(L,f)[0]+3.6>y.x&&Gt(R,f)<y.x&&f<0?Tn.makeTranslation(y.x,l-.1,y.z):wn)}),q.instanceMatrix.needsUpdate=!0)}function ys(f,y){for(let I=0;I<rt;I++){let L=o+h-bt*(I+.5),R=Gt(I,f),Y=it[I],$=Et[I],et=Ft[I];Y.visible=Ht-R>.05,Y.scale.set(Math.max(.01,Ht-R),l-c,bt),Y.position.set((R+Ht)/2,(l+c)/2,L);let Z=f>-7.4&&f<2.4;if($.g.visible=et.g.visible=Z,!Z)continue;let ot=L-2.2,xt=L+3.6;if(f<Wt){let Lt=_a(f,-7.4+I*.1,Wt);$.g.visible=f>-7.4+I*.1,on($,Lt<.985?Qn([[A,x],[A,ot],[Pt+4.7,ot]])(Lt):[Pt+4.7,ot,oe(0,Math.PI,$t(Lt,.985,1))]),$.dat_(ne),on(et,Qn([[A,x],[A,xt],[Pt+5.5,xt]])(_a(f,-7+I*.1,Wt+.1))),et.day(0)}else if(R<Ht-.1)on($,[R+4.7,ot,Math.PI]),qt((y/1.35+I*.27)%1,$),on(et,[R+6.2,xt,0]),et.day($t((f-Wt)%2.65,.1,2.5));else{let Lt=Mt-(rt-1-I)*.12,It=hr(f,Lt+.15+I*.15,2.3);on($,It<=0?[Ht+4.7,ot,Math.PI]:Qn([[Ht+4.7,ot],[S+.01,ot],[S,x]])(It)),$.dat_(ne),on(et,Qn([[Ht+6.2,xt],[S+3,xt],[S+3,x]])(hr(f,Lt+I*.15,2))),et.day(1)}}}function Pa(f,y){let I=mt[0];for(let $ of mt)f>$[0]-.5&&(I=$);let L=oe(r,s,$t(f,I[0],I[1])),R=ue($t(f,.45,1.1))*(1-ue($t(f,jt-.35,jt+.05))),Y=Ue(f);for(let $ of Se){let et=$.dv(f);$.t.quay(y*2.2),$.dt(f)&&($.t.g.rotation.y=Math.PI);let Z=B($.b,.5+.5*Math.sin(y*2+$.i)),ot=be(L,$.x-24,$.x+24)-($.x+1.1),xt=Z-$.z;if(et&&R>0)$.m.toi(Math.atan2(-xt,ot)*R,oe(9,Math.min(34,Math.hypot(ot,xt)),R),oe(2,Y,R)),$.m.voi.visible=!0;else{$.m.toi(0,1.5,.35),$.m.k[0].rotation.z=2.95;for(let Lt of[1,2,3])$.m.k[Lt].rotation.z=Lt%2?-Math.PI+.02:Math.PI-.02;$.m.voi.visible=!1}}}function _r(f,y,I,L,R,Y,$,et,Z){if(f<Z[0])return[y,I,oe(Y+4,Y,ue(f/Z[0])),!1];if(f<Z[1])return[y,I,oe(Y,$,ue((f-Z[0])/(Z[1]-Z[0]))),!0];if(f<Z[2]){let xt=ue((f-Z[1])/(Z[2]-Z[1]));return[oe(y,L,xt),oe(I,R,xt),$,!0]}if(f<.72)return[L,R,oe($,et,ue((f-Z[2])/(.72-Z[2]))),!0];let ot=ue((f-.72)/.28);return[oe(L,y,ot),oe(R,I,ot),oe(et,Y+4,ot)+Math.sin(ot*Math.PI)*6,!1]}function Qi(f,y){let L=24+v;for(let R of Ut){let Y=R.di(f);if(f<4.1||f>L)continue;let $=ue($t(f,5.5,6.3))*(1-ue($t(f,21+v,21.7+v)));if(!Y||$<.999){R.c.t.rotation.y=0,R.c.ha($*.95),R.c.mc.visible=$>.6,R.c.tai.visible=!1,R.c.g.updateMatrixWorld(!0);let ze=new U(fi,-.3,0).applyMatrix4(R.c.c.matrixWorld);R.c.mc.position.set(ze.x,ze.y-6,ze.z);continue}if(!R.ds.length)continue;let et=R.i%4*.27,Z=y/3.1+et,ot=Math.floor(Z),xt=Z-ot,Lt=Qt(R,ot,f+((ot+.72-et)*3.1-y)*.86),It=(ze,jn)=>[Math.atan2(-(jn-R.z),ze-R.x),be(Math.hypot(ze-R.x,jn-R.z),9.5,34)],[Vt,me]=It(...R.pile),[Ee,Ie]=It(Lt.c.x,Lt.c.z),We=ze=>{for(;ze*R.b<-1.2;)ze+=2*Math.PI*R.b;for(;ze*R.b>Math.PI+.3;)ze-=2*Math.PI*R.b;return ze},Ot=Lt.dinh+4.3,Ve=Math.min(26+Math.max(0,t.cao-19),Math.max(23,Ot+2)),[_e,Mn,Xe,yi]=_r(xt,We(Vt),me,We(Ee),Ie,l+4.6,Ve,Math.min(Ve,Ot),[.1,.22,.55]);R.c.toi(_e,Mn,Xe,yi,oe(0,Lt.doc?0:Math.PI/2,ue($t(xt,.22,.55))))}ce.forEach(([R,Y])=>{let $=ue($t(f,5.4,6))*(1-$t(f,14.6+v,15.2+v)),et=ue($t(f,15+v,15.6+v))*(1-$t(f,20.6+v,21.2+v));R.visible=$>.01,Y.visible=et>.01,R.scale.set(1,Math.max(.01,$),1),Y.scale.set(1,Math.max(.01,et),1)});for(let R of le){let Y=R.dv(f)?ue($t(f,7.8,8.5))*(1-ue($t(f,15.4+v,16.1+v))):0;R.m.toi(R.p*(Math.PI/2+.5*Math.sin(y*.5+R.i))*Y,oe(.05,.95+.25*Math.sin(y*.7+R.i*2),Y),oe(-.05,-.75+.35*Math.sin(y*.6+R.i),Y))}}function ic(f,y){let L=21.7+v;for(let R of Nt){let Y=f>4.2&&f<23.4+v;if(R.c.an(Y),!Y)continue;let $=ue($t(f,4.2,5.4))*(1-ue($t(f,22+v,23.4+v)));if(R.c.moc($),R.c.mc.visible=$>.95,f<5.5||f>L){R.c.toi(0,18,R.c.H*$*.75,0,0);continue}let et=R.i%2*.5+R.i*.13,Z=y/2.7+et,ot=Math.floor(Z),xt=Z-ot;if(!R.ds.has(ot)){let Ve=be(f+((ot+.72-et)*2.7-y)*.86,5.4,21.6+v),_e=St.filter(ze=>Ve>=ze[0]&&Ve<=ze[1]),Mn=_e.length?_e[Math.floor(Nf(ot+R.i*50)*_e.length)]:St[0],Xe=be(oe(r-3,s+3,$t(Ve,Mn[0],Mn[1])),R.x-m/at/2-6,R.x+m/at/2+6),yi=B(R.b,Nf(ot*3+R.i));R.ds.set(ot,{q:Math.atan2(-(yi-R.z),Xe-R.x),r:Math.min(pt-1,Math.hypot(Xe-R.x,yi-R.z)),y:Mn[2]+3.4,l:Mn[3]})}let Lt=R.ds.get(ot),It=R.b*Math.PI*.93,Vt=Lt.q;for(;Vt*R.b<-.6;)Vt+=2*Math.PI*R.b;for(;Vt*R.b>Math.PI+.6;)Vt-=2*Math.PI*R.b;let[me,Ee,Ie,We]=_r(xt,It,16,Vt,Lt.r,l+4.4,Math.min(R.c.H-6,Math.max(t.cao+6,Lt.y+5)),Lt.y,[.1,.24,.54]),Ot=ue($t(f,5.5,6))*(1-ue($t(f,21.2+v,L)));R.c.toi(me*Ot,oe(18,Ee,Ot),oe(R.c.H*.75,Math.min(Ie,R.c.H-3),Ot),We?Lt.l:0,.5*R.i)}}let vi=(f,y,I,L,R,Y,$,et,Z)=>{I&&(Tn.makeScale($,et,Z),Tn.setPosition(L,R,Y));for(let ot of f)ot.setMatrixAt(y,I?Tn:wn)},xr=(f,y)=>{for(let I of f)for(let L of I)L.visible=y,L.instanceMatrix.needsUpdate=!0};function sc(f){for(let y of ht){let I=f>y.lap[0]-.1&&f<y.thao[1]+.1;if(xr([y.c,y.g,y.v,y.t,y.b],I),!I)continue;let L=y.y-.16-y.y0;M.forEach(([R,Y,$,et],Z)=>{let ot=me=>me[0]+(me[1]-me[0]-.25)*$,xt=ue($t(f,ot(y.lap),ot(y.lap)+.25)),Lt=1-ue($t(f,ot(y.thao),ot(y.thao)+.25)),It=!(y.mai&&et%3);vi(y.c,Z,xt>.01&&Lt>.01&&It,R,y.y0,Y,1,Math.max(.01,L*xt*Lt),1),vi(y.g,Z,xt>.6&&Lt>.6&&It,R,y.y0,Y,1,L,1);let Vt=ue($t(f,ot(y.lap)+.2,ot(y.lap)+.4));if(vi(y.v,Z,Vt>.01&&Lt>.6&&It,R,y.y+(1-Vt)*1.5,Y,1,1,1),y.thep){let me=ue($t(f,ot(y.thep),ot(y.thep)+.2));vi(y.t,Z,me>.01&&f<y.do_[1]+.1,R,y.y+(1-me),Y,1,1,1)}}),k.forEach(([R,Y,$,et],Z)=>{let ot=f>y.lap[0]+.35+(y.lap[1]-y.lap[0]-.3)*et&&f<y.do_[1]+.2+et*.5;ot&&(Tn.makeRotationY($),Tn.setPosition(R,y.y+.12,Y));for(let xt of y.b)xt.setMatrixAt(Z,ot?Tn:wn)})}for(let y of E){let I=f>y.thep-.1&&f<y.thao+yt+.4;xr([y.l,y.k],I),I&&d.forEach((L,R)=>{let Y=L.u*yt,$=y.y1??L.dinh-.7,et=ue($t(f,y.thep+Y,y.thep+Y+.2)),Z=ue($t(f,y.van+Y,y.van+Y+.2));vi(y.l,R,et>.01&&f<y.do_+Y+.5,L.x,y.y0+(1-et)*2,L.z,L.bx*.86,$-y.y0+(y.y1===null?1:1.6),L.bz*.86),vi(y.k,R,Z>.01&&f<=y.thao+Y,L.x,y.y0+(1-Z)*2.5,L.z,L.bx,$-y.y0,L.bz)})}}function rc(f){let y=f-v,I=b,L=Math.max(3,_*.43);tt.forEach((ot,xt)=>{let Lt=y>23.4&&y<30;if(ot.g.visible=Lt,!Lt)return;let It=s-Math.min(10,vt*.45)-xt*9,Vt=me=>I+(xt?-1:1)*L*Math.cos((me-24.6)*1.7);y<24.6?on(ot,Qn([[A,x],[A,Vt(24.6)],[It,Vt(24.6)]])(_a(y,23.4+xt*.1,24.6))):y<28.2?on(ot,[It,Vt(y),Math.PI/2]):on(ot,Qn([[It,Vt(28.2)],[A,Vt(28.2)],[A,x]])(hr(y,28.2,30))),ot.trong.rotation.z=-ot.g.position.z/.75});let R=y>23.6&&y<29.6;if(K.g.visible=R,!R)return;let Y=25,$=27.4,et=o+8,Z=a+9;y<Y?on(K,Qn([[A,x],[A,et],[_t,et]])(_a(y,23.6,Y))):y<$?on(K,[_t,oe(et,Z,$t(y,Y+.3,$)),oe(0,Math.PI/2,ue($t(y,Y,Y+.3)))]):on(K,Qn([[_t,Z],[_t,Z-22],[A,Z-22],[A,x]])(hr(y,$,29.6))),K.t.rotation.z=.75*ue($t(y,Y+.3,Y+.8))*(1-ue($t(y,$-.5,$))),K.day(1-$t(y,Y+.6,$-.4))}function ac(f){let y=f>kt&&f<29.5+v;for(let I of Xt)I.visible=y;if(y){Ct.forEach((I,L)=>{let R=$t(f,I.dung,I.dung+.35),Y=$t(f,I.thao,I.thao+.3),$=wn;if(R>0&&Y<1){let et=ue(R)*(1-ue(Y));$=gr.copy(se[L]),$.elements[13]+=(1-et)*1.4,$.multiply(Ra.makeScale(1,Math.max(.02,et),1))}for(let et of Xt)et.setMatrixAt(L,$)});for(let I of Xt)I.instanceMatrix.needsUpdate=!0}}function La(f,y){for(let[I,L]of Ca)L.forEach((R,Y)=>{if(f<R.a||f>R.b)return I.setMatrixAt(Y,wn);let $=y*R.v*.6+R.p,{x:et,z:Z}=R;R.bk?(et+=Math.cos($)*R.bk,Z+=Math.sin($*.83)*R.bk):(et+=R.dx*Math.sin($)*1.1,Z+=R.dz*Math.sin($)*1.1),Tn.makeRotationY($*1.3+R.p),Tn.setPosition(et,R.y,Z),I.setMatrixAt(Y,Tn)}),I.instanceMatrix.needsUpdate=!0}return(f,y)=>{Ia(f),ys(f,y),Pa(f,y),Qi(f,y),ic(f,y),sc(f),rc(f),ac(f),La(f,y),n.updateMatrixWorld(!0),Mf()}}var Ff=4.3;function Of(n){let t=n.soTang,e=5.5+Ff*(t-1),i=n.btct?e-14.1:t>1?2.2*(t-3):-2.6,s=n.coc?-10:-5.75,r=42+i,a=[],o=[];if(n.btct)for(let A=0;A<t;A++){let S=5.5+Ff*A;a.push({thep:S,van:S+.45,do_:S+.85,thao:S+1.55}),A<t-1?o.push({lap:[S+1.6,S+3],thep:[S+2.6,S+3.8],do_:[S+3.6,S+4.9],thao:[Math.min(S+9.2,e+3.6),Math.min(S+10.4,e+4.5)]}):n.keoThep||o.push({mai:!0,lap:[S+1.1,S+2.4],thep:null,do_:[S+2.1,S+3.4],thao:[S+4.3,S+5.2]})}let l=(A,S)=>[A+i,S+i],c=(A,S,...x)=>[A+i,S+i,...x],h={Cọc:0,Móng:[.6,4.6,1,0],"Chân cột, bu lông neo":[3.6,6.4,0,.6],Cột:n.btct?[6.5,16,4,0]:[5.8,9,0,6],"Cột phụ":n.btct?[e+.6,e+2.4,1,0]:[6.2,9.2,0,5],"Dầm cầu trục":c(9.5,12.5,0,5),"Kèo, dầm mái":n.btct?n.keoThep?[e+1.8,e+3.4,0,6]:[e+2.1,e+3.4,3,0]:c(10,13.6,0,7),Giằng:n.btct?c(17.4,18.6,0,3):c(11.8,14.6,0,2),"Xà gồ":n.btct?c(17.8,19.4,0,4):c(12.4,16.6,0,4),"Kết cấu khác":n.btct?c(17.6,19,0,3):c(12,14,0,3),Nền:n.btct?c(16.4,18.6,3,0):c(14.8,17.4,3,0),"Dốc xe":c(16,18.4,1,0),"Cầu thang":n.btct?c(16.4,18.4,1,0):c(15.6,17.8,1,0),"Tường bao":n.btct?c(18.6,20.4,1,0):c(17,19.4,1,0),"Tường ngăn":c(17,20,1,0),"Vách WC":c(17.6,20,1,0),"Panel tường":c(19.4,24,1,0),"Tôn tường":c(19.4,24,1,0),Cửa:c(22,25.8,0,"ngoai"),"Ốp mặt ngoài":c(23,27.6,0,"ngoai"),"Mái hiên":c(26.4,28.4,0,"ngoai"),"Tôn mái":n.btct?c(19,21.8,0,6):c(17,20.6,0,6),"Cửa trời":c(19.6,21,0,3),"Nóc gió":n.btct?c(20.4,22,0,4):c(19.2,21.4,0,4),"Thoát nước mái":c(24,26,0,2),"Thang lên mái":c(27.6,29,0,"ngoai"),Sân:c(27.6,30.2,2,9),"Ram dốc, tam cấp":c(28.4,29.8,0,-.4),"Cảnh quan":c(28.4,31.6,2,140),"Hàng rào, nhà bảo vệ":c(28.6,32,1,0,"ra"),xe:c(30.6,32.4,0,2),"*":c(27,29,0,3)},d=(A,S)=>S===0&&n.btct?A==="Sàn"?[e+2.6,e+4.2,3,0]:[e+1.8,e+3.2,3,0]:S===0?A==="Sàn"?c(13,15.4,3,0):c(10.6,13.2,0,4):n.btct?[...o[S-2].do_,3,0]:A==="Sàn"?c(13.6,16.6,3,0):[7.6,12.4+i,0,5,"cao"],u=n.coMua===!1?[]:[[-4.2,-2.2],...o.filter(A=>A.thep).map(A=>[A.thep[0]-.4,A.thep[1]-.2]),l(22.4,24.8)];u.length>1&&!(n.btct&&t>1)&&u.splice(1,0,n.btct?l(17.4,18.8):l(11.4,13.6));let p=A=>{let S={mua:0,may:0,uot:0};for(let[x,w]of u)S.mua=Math.max(S.mua,ue($t(A,x,x+.35))*(1-ue($t(A,w-.35,w)))),S.may=Math.max(S.may,ue($t(A,x-.7,x+.1))*(1-ue($t(A,w-.2,w+.7)))),S.uot=Math.max(S.uot,ue($t(A,x+.1,x+.8))*(1-ue($t(A,w+.2,w+2.2))));return S},g=Sv(n,{d:i,dau:s,cot:a,san:o,D:l,cotCuoi:e}),v=n.tienDo.tongNgay,m=[[s,1]];for(let A of[...g].sort((S,x)=>S.o[0]-x.o[0])){let S=m[m.length-1];A.o[0]>S[0]+.3&&A.a>S[1]&&m.push([A.o[0],A.a])}m.push([36+i,v]);let _=A=>{for(let S=1;S<m.length;S++){let[x,w]=m[S-1],[N,P]=m[S];if(A<=N)return w+(P-w)*be((A-x)/(N-x))}return v},b=[[0,s]],C=(A,S)=>b.push([b[b.length-1][0]+A,S]);n.coc&&C(4.6,-5.5),C(n.coc?6:6.4,0),C(6,5),C((11.6+i)*1.165,16.6+i),C(5,21+i),C(10.5,30+i),C(13.5,r);let T=b[b.length-1][0];return{troi:p,khoiCong:n.tienDo.khoiCong,d:i,dau:s,cuoi:r,cotCuoi:e,cot:a,san:o,hien:h,hienSan:d,viec:g,tongNgay:v,ngay:_,dai:T,gio:A=>kl(A,b)}}function Sv(n,{d:t,dau:e,cot:i,san:s,D:r,cotCuoi:a}){let o=[],l=n.tienDo.viec,c=(h,d,u,p)=>{let g=l.filter(v=>u.includes(v.ma)&&(p===void 0||v.tang===0||v.tang===p));g.length&&o.push({ten:h,o:d,a:Math.min(...g.map(v=>v.a)),b:Math.max(...g.map(v=>v.b))})};return n.coc&&c("Ép cọc",[e+.1,-6],["COC_EP"]),c("Đào đất móng",[-5.7,-.2],["DAO"]),c("Bê tông móng, giằng móng",[.4,4.7],["LOT","MONG","GIANG"]),c("Lấp đất móng",[4.7,6],["LAP"]),n.btct?(i.forEach((h,d)=>c(i.length>1?`Cột bê tông tầng ${d+1}`:"Cột bê tông",[h.thep,h.thao+.95],["COT_CT","COT_BT"],d+1)),s.forEach((h,d)=>{h.mai?(c("Cốp pha dầm mái",h.lap,["DS_VK"],d+2),c(i.length>1?"Đổ bê tông dầm mái":"Dầm mái bê tông",h.do_,i.length>1?["SAN","DAM_BT"]:["DAM_BT"],d+2)):(c(`Cốp pha sàn tầng ${d+2}`,h.lap,["DS_VK"],d+2),c(`Cốt thép sàn tầng ${d+2}`,h.thep,["DS_CT"],d+2),c(`Đổ bê tông sàn tầng ${d+2}`,h.do_,["SAN"],d+2))}),n.keoThep&&c("Lắp kèo thép",[a+1.8,a+3.4],["LD_KEO"]),c("Lắp giằng, xà gồ mái",r(17.4,19.4),["LD_GIANG","LD_XG"]),c("Lợp mái, nóc gió",r(19,22),["MAI"])):(c("Lắp cột thép",[6,9],["LD_COT"]),n.soTang>1&&c("Lắp dầm sàn thép",[8,12.4+t],["LD_DAM"]),c("Lắp kèo, xà gồ",r(10.4,16.6),["LD_KEO","LD_GIANG","LD_XG"]),n.soTang>1?c("Sàn các tầng, cầu thang",r(13.6,17.4),["SAN","THANG"]):n.vanPhong&&c("Khung, sàn văn phòng",r(10.6,15.4),["COT_BT","DAM_BT","SAN","THANG"]),c("Lợp mái, nóc gió",r(17,21.4),["MAI"]),c("Lắp dàn giáo ngoài",r(17.8,20.4),["GIAO_LAP"])),c("Lắp tường bao che",r(19.6,24),["VACH"]),l.some(h=>h.ma==="MATTIEN")?c("Vách kính, mặt tiền",r(n.btct?23:22.4,27.6),["MATTIEN"]):c("Lắp cửa",r(22.4,27),["CUA"]),c("Tháo dàn giáo",r(25.2,28.8),["GIAO_THAO"]),c("Sân đường, hàng rào",r(27.8,32),["NGOAI"]),c("Hoàn thiện, nghiệm thu",r(32,36),["VESINH","CHAYTHU","BANGIAO"]),o}var kh=`float h21(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
float vn(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h21(i),h21(i+vec2(1,0)),f.x),mix(h21(i+vec2(0,1)),h21(i+vec2(1,1)),f.x),f.y);}
float fbm(vec2 p){float a=.5,v=0.;for(int i=0;i<5;i++){v+=a*vn(p);p=p*2.03+17.1;a*=.5;}return v;}`,Gh=new ae().setRGB(.66,.79,.92),bv=new ae().setRGB(.4,.45,.5),Gl=8;function Bf(n,t){return new xe(new Ii(1500,48,24),new mn({side:rn,depthWrite:!1,fog:!1,uniforms:{sd:{value:n.clone()},hz:{value:Gh.clone()},may:{value:0}},vertexShader:"varying vec3 d;void main(){d=position;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}",fragmentShader:kh+`varying vec3 d;uniform vec3 sd,hz;uniform float may;void main(){vec3 v=normalize(d);float h=max(${t?"abs(v.y)*1.5+.05":"v.y"},0.);vec3 c=mix(hz,${t?"vec3(.17,.30,.44)":"vec3(.07,.24,.64)"},1.-exp(-h*6.));
 vec2 q=v.xz/(h+.16);float f=fbm(q*.9+3.);float m=smoothstep(.47,.70,f)*smoothstep(.0,.10,h);float l=fbm(q*.9+3.+sd.xz*.12);vec3 cl=mix(vec3(1.18),vec3(.80,.85,.92),clamp((l-.45)*2.2,0.,1.));c=mix(c,cl,m*.82);c=mix(c,hz*mix(.72,1.05,l)*mix(1.,.8,h),may*.94);
 float g=max(dot(v,sd),0.);c+=vec3(1.,.86,.62)*(pow(g,14.)*.22+pow(g,400.)*2.5)*(1.-may);gl_FragColor=vec4(c,1.);}`}))}function Tv(n){let t=[],e=(s,r)=>{let a=new Float32Array(s.length);for(let o=0;o<s.length;o+=3)for(let l=0;l<3;l++)a[o+l]=r[l]+s[o]*r[3+l]+s[o+1]*r[6+l]+s[o+2]*r[9+l];return a},i=s=>{if(t[s])return t[s];let r=n.khuon[s],a=r.khoi.map(o=>[o[0],Float32Array.from(o.slice(1))]);for(let o of r.con)for(let[l,c]of i(o[0]))a.push([l,e(c,o.slice(1))]);return t[s]=a};return{lay:i,nhan:e}}async function zf(n,t){let e=new Ci,i={uT:{value:0}},s={value:0},{lay:r,nhan:a}=Tv(t),o=t.raTien[0]||0,l=-(t.raTien[1]||0),c=Math.hypot(o,l)||1,h=-(o/c)||(c===1&&!o&&!l?1:0),d=-(l/c)||0,u=H=>{for(let ht=0;ht<H.length;ht+=3){let E=H[ht]/1e3,M=H[ht+2]/1e3,k=-H[ht+1]/1e3;H[ht]=E*h+k*d,H[ht+1]=M,H[ht+2]=-E*d+k*h}return H},p=t.banSao.map(H=>{let ht=r(H[0]).map(([k,st])=>[k,u(a(st,H.slice(3)))]),E=new Rn,M=new U;for(let[,k]of ht)for(let st=0;st<k.length;st+=3)E.expandByPoint(M.set(k[st],k[st+1],k[st+2]));return{nhan:H[1],ten:H[2],hinh:ht,h:E}});t.khuon=t.banSao=null;let g=H=>p.filter(H).reduce((ht,E)=>ht.union(E.h),new Rn),v=g(H=>/^(Cột|Panel tường|Tôn tường|Tường bao|Tôn mái|Ốp mặt ngoài)$/.test(H.nhan)),m=g(H=>H.nhan==="Nền");m.isEmpty()&&(m=v.clone());let _=g(H=>H.nhan==="Móng"),b=g(H=>/^Hàng rào/.test(H.nhan)&&H.h.min.y<9),C=g(H=>/^(Panel tường|Tôn tường|Tường bao)$/.test(H.nhan)),T=p.filter(H=>H.nhan==="Cột"&&/^Cột (biên|giữa)/.test(H.ten)),A=m.getCenter(new U),S=m.getSize(new U),x=Math.max(1,Math.hypot(S.x,S.z)/108),w=b.isEmpty()?[m.min.x-15,m.min.z-15,m.max.x+15,m.max.z+15]:[b.min.x,b.min.z,b.max.x,b.max.z],N=t.san.map(H=>H/1e3),P=H=>{if(!N.length)return 0;let ht=0;return N.forEach((E,M)=>{Math.abs(H.h.max.y-E)<Math.abs(H.h.max.y-N[ht])&&(ht=M)}),ht+2},B=N.map((H,ht)=>{let E=p.filter(M=>M.nhan==="Sàn"&&P(M)===ht+2).map(M=>M.h.min.y);return[E.length?Math.max(H-.6,Math.min(...E)):H-.15,H]}),V=t.btct,F=p.find(H=>H.nhan==="Kèo, dầm mái"),W=!F||!/bê tông/i.test(t.vatLieu[F.hinh[0][0]].ten),q=p.filter(H=>H.nhan==="Cọc").map(H=>H.h.getCenter(new U)),nt=Of({btct:V,keoThep:W,soTang:N.length+1,coc:q.length>0,vanPhong:!N.length&&p.some(H=>H.nhan==="Sàn"),coMua:t.coMua,tienDo:t.tienDo}),X=nt.cot.map((H,ht)=>new U(ht?B[ht-1][0]-.3:-5,ht<B.length?B[ht][0]-.3:99,H.do_+.05));for(;X.length<Gl;)X.push(new U(0,0,1e6));i.uCot={value:X.slice(0,Gl)},i.uC={value:new De(A.x,A.z,S.x/2,S.z/2)},i.uL={value:new ft(1/S.x,-m.min.x/S.x)};let lt=H=>(H.onBeforeCompile=ht=>{Object.assign(ht.uniforms,i),ht.vertexShader=ht.vertexShader.replace("#include <common>",`#include <common>
uniform float uT;uniform vec3 uCot[${Gl}];attribute vec4 aD;attribute vec3 aK;varying vec3 vK;varying vec3 vP;`).replace("#include <begin_vertex>",`#include <begin_vertex>
 {float t=(uT-aD.w)/aK.x;vK=vec3(aK.y,clamp(t,0.,1.),aK.z);vP=position;float p=clamp(t,0.,1.);p=1.-pow(1.-p,3.);
 if(t<=0.)transformed=vec3(0.,-300.,0.);else if(aK.y==4.){float lv=-5.;for(int j=0;j<${Gl};j++){float q=clamp((uT-uCot[j].z-aK.z*.9)/.45,0.,1.);if(q>0.)lv=max(lv,q>=1.?uCot[j].y:mix(uCot[j].x,min(uCot[j].y,uCot[j].x+14.),q));}transformed.y=min(position.y,lv);}else if(aK.y==1.)transformed.y=mix(aK.z,position.y,p);else if(aK.y==0.)transformed+=aD.xyz*(1.-p);}`),ht.fragmentShader=ht.fragmentShader.replace("#include <common>",`#include <common>
varying vec3 vK;varying vec3 vP;uniform vec4 uC;uniform vec2 uL;`).replace(/void main\(\) \{/,"void main() {if(vK.x==2.){vec2 q=vP.xz-uC.xy;float e=length(max(abs(q)-uC.zw,0.));if(e>vK.y*vK.z)discard;}if(vK.x==3.){if(1.-(vP.x*uL.x+uL.y)>vK.y*1.02)discard;}"),H.userData.them&&H.userData.them(ht)},H.customProgramCacheKey=()=>"dung"+(H.userData.khoa||""),H),Q=[],rt=[],bt=t.vatLieu.map(()=>[]);for(let H of p){if(H.nhan==="Cọc")continue;let ht=H.h.getCenter(new U),E=H.nhan==="Cột"&&!T.includes(H),M=nt.hien[E?"Cột phụ":H.nhan]??nt.hien["*"];H.nhan==="Cảnh quan"&&/^(Xe|Người)/.test(H.ten)&&(M=nt.hien.xe),(H.nhan==="Sàn"||H.nhan==="Dầm sàn")&&(M=nt.hienSan(H.nhan,P(H)));let[k,st,j,yt,vt]=M,tt=be(1-(ht.x-m.min.x)/S.x);vt==="ra"&&(tt=Math.min(1,Math.hypot(Math.max(Math.abs(ht.x-A.x)-S.x/2,0),Math.max(Math.abs(ht.z-A.z)-S.z/2,0))/45)),vt==="cao"&&(tt=.35*tt+.65*be((ht.y-v.min.y)/(v.max.y-v.min.y)));let K=j>=2?st-k:Math.min(1.1,st-k),_t=j>=2?k:k+(st-k-K)*tt,Ct=[0,0,0],D=0;if(j===0)if(yt==="ngoai"){let J=[[ht.x-v.min.x,-3,0],[v.max.x-ht.x,3,0],[ht.z-v.min.z,0,-3],[v.max.z-ht.z,0,3]].sort((ct,ut)=>ct[0]-ut[0])[0];Ct=[J[1],0,J[2]]}else Ct=[0,yt,0];else j===1?D=H.h.min.y:j===2?D=yt*x:j===4&&(D=tt);/^(Cột|Dầm sàn|Kèo, dầm mái|Xà gồ|Tôn mái)$/.test(H.nhan)&&Q.push({c:ht,xong:_t+K*.7,dinh:H.h.max.y,doc:H.h.max.x-H.h.min.x>H.h.max.z-H.h.min.z}),V&&T.includes(H)&&rt.push({x:ht.x,z:ht.z,bx:H.h.max.x-H.h.min.x,bz:H.h.max.z-H.h.min.z,u:tt,dinh:H.h.max.y});for(let[J,ct]of H.hinh)bt[J].push([ct,[...Ct,_t],[K,j,D]])}let Pt=new U(-.95,1.02,.85).normalize(),Ht=Bf(Pt),it=new Ci;it.add(Ht,new xe(new zr(1400,40).rotateX(-Math.PI/2).translate(0,-3,0),new qs({color:9278596})));let Et=new or(n);e.environment=Et.fromScene(it,0,1,3e3).texture,e.environmentIntensity=.62;let Ft=new Ci;Ft.add(Bf(Pt,!0));let Wt=Et.fromScene(Ft,0,1,3e3).texture;Ht.scale.setScalar(x),e.add(Ht),e.fog=new Dr(Gh,300*x,1250*x);let Mt=new ta(16773334,4.1);Mt.target.position.copy(A),Mt.castShadow=!0;let Gt=Math.max(S.x,S.z)*.5+48;Object.assign(Mt.shadow.camera,{left:-Gt,right:Gt,top:Gt,bottom:-Gt,near:20,far:300+2*Gt}),Mt.shadow.mapSize.setScalar(Math.min(5120,n.capabilities.maxTextureSize)),Mt.shadow.bias=-25e-5,Mt.shadow.normalBias=.06,Mt.shadow.radius=2.2,e.add(Mt,Mt.target);let Ae=(H,ht)=>{let E=new U(-Math.cos(H)*Math.cos(ht),Math.sin(ht),Math.sin(H)*Math.cos(ht));Ht.material.uniforms.sd.value.copy(E),Mt.position.copy(A).addScaledVector(E,130+Gt)},qt=new Qr,ne={};for(let H of new Set(["co",...t.vatLieu.map(ht=>ht.van).filter(Boolean)])){let ht=await qt.loadAsync(`van/${H}.jpg`);ht.wrapS=ht.wrapT=Bs,ht.colorSpace=qe,ht.anisotropy=8,ne[H]=ht}let ie=0;t.vatLieu.forEach((H,ht)=>{let E=bt[ht];if(!E.length)return;let M=E.reduce((D,J)=>D+J[0].length/3,0);ie+=M/3;let k=new Float32Array(M*3),st=new Int8Array(M*3),j=new Float32Array(M*4),yt=new Float32Array(M*3),vt=0;for(let[D,J,ct]of E){k.set(D,vt*3);for(let ut=0;ut<D.length;ut+=9){let wt=D[ut+3]-D[ut],Rt=D[ut+4]-D[ut+1],Xt=D[ut+5]-D[ut+2],dt=D[ut+6]-D[ut],se=D[ut+7]-D[ut+1],kt=D[ut+8]-D[ut+2],gt=Rt*kt-Xt*se,ee=Xt*dt-wt*kt,Re=wt*se-Rt*dt,nn=127/(Math.hypot(gt,ee,Re)||1);for(let _n=0;_n<3;_n++)st.set([gt*nn,ee*nn,Re*nn],vt*3+ut+_n*3)}for(let ut=0;ut<D.length/3;ut++,vt++)j.set(J,vt*4),yt.set(ct,vt*3)}E.length=0;let tt=new Ye;tt.setAttribute("position",new Ke(k,3)),tt.setAttribute("normal",new Ke(st,3,!0)),tt.setAttribute("aD",new Ke(j,4)),tt.setAttribute("aK",new Ke(yt,3));let K=new ci({color:new ae().setRGB(H.mau[0]/255,H.mau[1]/255,H.mau[2]/255,qe),roughness:H.nham,metalness:H.kim*.7,side:Sn}),_t=H.duc;if(/kính/i.test(H.ten)&&!/đố|khung/i.test(H.ten)&&(Object.assign(K,{envMap:Wt,roughness:.04,metalness:0,envMapIntensity:2.2}),/phản quang/.test(H.ten)?(K.color.setRGB(.4,.5,.56),Object.assign(K,{metalness:.92,envMapIntensity:1.05,roughness:.03}),_t=.93):/tối/.test(H.ten)&&(K.color.setRGB(.2,.27,.33),Object.assign(K,{metalness:.9,envMapIntensity:1}))),_t<1&&Object.assign(K,{transparent:!0,opacity:_t,depthWrite:!1}),H.van){K.userData.khoa=H.van,H.van==="co"?K.color.setRGB(.86,.8,.86):K.color.setRGB(1,1,1);let D=(H.coVan/1e3).toFixed(2),J=(H.coVan/270).toFixed(2);K.userData.them=ct=>{ct.uniforms.van={value:ne[H.van]},ct.fragmentShader=ct.fragmentShader.replace("#include <common>",kh+`
#include <common>
uniform sampler2D van;`).replace("#include <color_fragment>",`{vec3 nn=abs(normalize(cross(dFdx(vP),dFdy(vP))));vec2 u=nn.y>.6?vP.xz:nn.x>.6?vP.zy:vP.xy;vec3 a=texture2D(van,u/${D}).rgb;vec3 b=texture2D(van,u.yx/${J}+.37).rgb;diffuseColor.rgb*=mix(a,b,.4)*mix(.86,1.12,fbm(u*.12));}`)}}let Ct=new xe(tt,lt(K));Ct.frustumCulled=!1,Ct.receiveShadow=!0,Ct.castShadow=_t>.8,Ct.customDepthMaterial=lt(new js({depthPacking:dh,side:Sn})),K.transparent&&(Ct.renderOrder=5),e.add(Ct)});let{min:at,max:Tt}=m,pt=at.x,Nt=Tt.x,St=at.z,Yt=Tt.z,Ut=2.4,Qt=Math.min(-.3,t.cotNgoai/1e3-.22),ce=Math.min(Qt-.8,(_.isEmpty()?Qt-1:_.min.y)-.06),le=1400*x,O=new li([[-le,-le],[le,-le],[le,le],[-le,le]].map(H=>new ft(H[0]+A.x,H[1]+A.z)));O.holes.push(new ss([[pt-Ut,St-Ut],[pt-Ut,Yt+Ut],[Nt+Ut,Yt+Ut],[Nt+Ut,St-Ut]].map(H=>new ft(H[0],H[1]))));let Ne=(H,ht)=>{let E=new ci({roughness:.95,side:Sn});return E.onBeforeCompile=M=>{M.uniforms.van={value:ne.co},M.uniforms.uot=s,M.uniforms.lo={value:new De(...w)},M.uniforms.dg={value:new U(pt-38,Nt+12.5,Yt+15)},M.vertexShader=M.vertexShader.replace("#include <common>",`#include <common>
varying vec3 vP;`).replace("#include <begin_vertex>",`#include <begin_vertex>
vP=(modelMatrix*vec4(position,1.)).xyz;`),M.fragmentShader=M.fragmentShader.replace("#include <common>",kh+`
#include <common>
varying vec3 vP;uniform sampler2D van;uniform vec4 lo;uniform vec3 dg;uniform float uot;`).replace("#include <roughnessmap_fragment>",`#include <roughnessmap_fragment>
{float vu=smoothstep(.5,.66,fbm(vP.xz*.34+9.));vu*=smoothstep(1.02,1.2,diffuseColor.r/max(diffuseColor.g,.001));diffuseColor.rgb*=1.-uot*(.2+.2*vu);roughnessFactor=mix(roughnessFactor,mix(.75,.34,vu),uot);}`).replace("#include <color_fragment>","{vec3 d=mix(vec3(.30,.215,.14),vec3(.42,.32,.22),fbm(vP.xz*.35))*mix(.8,1.12,fbm(vP.xz*2.3+vP.y));"+ht+"}")},E.customProgramCacheKey=()=>H,E},jt=new xe(new Zr(O).rotateX(Math.PI/2).translate(0,Qt,0),Ne("datCo","vec2 q=vP.xz;float e=max(max(lo.x-q.x,q.x-lo.z),max(lo.y-q.y,q.y-lo.w));vec3 co=texture2D(van,q/2.5).rgb;float xa=smoothstep(15.,70.,e);co=mix(mix(co,vec3(.205,.275,.105),.35),vec3(.20,.27,.11),xa);co=mix(co,vec3(.36,.36,.19),smoothstep(.45,.75,fbm(q*.011+4.))*.55)*mix(.70,1.2,fbm(q*.045))*mix(.88,1.1,fbm(q*.5));float g=min(abs(q.x-dg.x)-4.5,abs(q.x-dg.y)-5.);g=max(g,q.y-dg.z);g+=fbm(q*.5)*3.-1.5;co=mix(d*.95,co,smoothstep(-.6,1.6,g));diffuseColor.rgb=mix(d,co,smoothstep(-1.,2.5,e+fbm(q*.4)*3.-1.5));"));jt.receiveShadow=!0,e.add(jt);let Se=new xe(new In(Nt-pt+2*Ut,Qt-ce,Yt-St+2*Ut).translate(A.x,(Qt+ce)/2,A.z),Ne("ho","diffuseColor.rgb=d*.92;"));Se.receiveShadow=!0,Se.material.side=rn,e.add(Se);let mt=Uf(e,{x0:pt,x1:Nt,z0:St,z1:Yt,yd:Qt,yh:ce,ex:Ut,TV:Q,cot:rt,san:B,coc:q,dat:Ne("lop","diffuseColor.rgb=d*.95;"),cao:v.max.y,caoTuong:C.isEmpty()?v.max.y:Math.min(C.max.y,v.max.y),caoCot:rt.length?Math.min(...rt.map(H=>H.dinh)):v.max.y,sanTruoc:Math.max(8,pt-w[0])},nt,V),Ue=(H,ht)=>{mt(H,ht),i.uT.value=H;let E=nt.troi(H);Ht.material.uniforms.may.value=E.may,Ht.material.uniforms.hz.value.lerpColors(Gh,bv,E.may),e.fog.color.copy(Ht.material.uniforms.hz.value),e.fog.far=oe(1250,760,E.may)*x,Mt.intensity=oe(4.1,.9,E.may),e.environmentIntensity=oe(.62,.95,E.may),s.value=E.uot;let M=be((H-4.7)/1.2),k=M*M*(3-2*M);Se.scale.y=Math.max(1e-4,1-k),Se.position.y=(Qt-.012)*k};return{s:e,L:nt,hop:v,lo:w,nen:m,thap:V&&B.length>0,dat:Ue,datNang:Ae,soTamGiac:ie}}var xa=Math.PI/180,kf=30,Vh="varying vec2 v;void main(){v=uv;gl_Position=vec4(position.xy,0.,1.);}";function Gf(n,t,e){let{d:i,cuoi:s}=n.L,r=t<=5?t:t>=21+i?t-i:5+(t-5)*16/(16+i),a=(...P)=>kl(r,P),o=a([-10,16],[-5.5,26],[0,44],[6,82],[16,165],[24,238],[31,304],[36,322],[42,334])*xa,l=a([-10,17],[-5.5,22],[0,28],[8,24],[16,21],[24,19],[31,15.5],[36,11.5],[42,8])*xa,c=a([0,.84],[16,.84],[28,.8],[34,.82],[42,.9]),h=a([0,-1.5],[18,-1],[30,-.2],[42,-.2]),d=Math.max(0,a([0,0],[26,0],[33,1],[42,.8])),u=Math.max(0,n.thap?a([4,0],[7,17],[21,17],[23.4,0]):a([4,0],[7,13],[20,13],[23,0])),p=Math.max(0,a([-10,1],[-6,.72],[-3,.38],[.6,0]));n.datNang(a([-10,-35],[0,-15],[8,45],[16,110],[24,185],[31,262],[36,305],[42,322])*xa,a([-10,34],[0,38],[14,52],[28,46],[42,36])*xa);let{hop:g,lo:v,nen:m}=n,_=new U(-Math.cos(o)*Math.cos(l),Math.sin(l),Math.sin(o)*Math.cos(l)),b=[];for(let P of[g.min.x,g.max.x])for(let B of[h,g.max.y])for(let V of[g.min.z,g.max.z])b.push(new U(P,B,V));let C=g.getCenter(new U);if(u>0&&b.push(C.clone().setY(g.max.y+u)),d>0)for(let P of[-1,1])b.push(new U(g.min.x-(g.min.x-v[0])*d,0,C.z+P*be((g.max.z-g.min.z)*.45,13,26)));let T=_.clone().negate(),A=T.clone().cross(new U(0,1,0)).normalize(),S=A.clone().cross(T),x=Math.tan(kf*xa/2),w=x*e,N=60;for(let P=0;P<30;P++){let B=9,V=-9,F=9,W=-9,q=C.clone().addScaledVector(_,N);for(let nt of b){let X=nt.clone().sub(q),lt=Math.max(1,X.dot(T)),Q=X.dot(A)/lt/w,rt=X.dot(S)/lt/x;B=Math.min(B,Q),V=Math.max(V,Q),F=Math.min(F,rt),W=Math.max(W,rt)}C.addScaledVector(A,(B+V)/2*w*N).addScaledVector(S,(F+W)/2*x*N),N*=1+(Math.max((V-B)/2/c,(W-F)/2/(c*.86))-1)*.7}return d>0&&(N=Math.max(N,oe(N,(C.x-v[0]+36)/Math.max(.3,-_.x),$t(r,31,37)))),p>0&&(N+=(Math.min(N,58)-N)*p,C.lerp(new U(m.min.x+Math.min(14,(m.max.x-m.min.x)/2),2,m.max.z-Math.min(17,(m.max.z-m.min.z)/2)),p)),{mat:C.clone().addScaledVector(_,N),dich:C}}function Vf(n,t,e){n.setPixelRatio(1),n.setSize(t,e,!1);let i=new hn(t,e,{type:Dn,samples:4});i.depthTexture=new Zn(t,e,un);let s=new hn(t>>1,e>>1),r=new hn(t>>1,e>>1),a=new Ci,o=new os(-1,1,1,-1,0,1),l=new xe(new as(2,2));a.add(l);let c=new mn({vertexShader:Vh,depthTest:!1,uniforms:{d:{value:i.depthTexture},iP:{value:new ge},P:{value:new ge},px:{value:new ft(1/t,1/e)}},fragmentShader:`varying vec2 v;uniform sampler2D d;uniform mat4 iP,P;uniform vec2 px;
 vec3 vp(vec2 u){float z=texture2D(d,u).r;vec4 q=iP*vec4(vec3(u,z)*2.-1.,1.);return q.xyz/q.w;}
 void main(){float z=texture2D(d,v).r;if(z>.99999){gl_FragColor=vec4(1.);return;}vec3 p=vp(v);vec3 dx1=vp(v+vec2(px.x,0.))-p,dx2=p-vp(v-vec2(px.x,0.)),dy1=vp(v+vec2(0.,px.y))-p,dy2=p-vp(v-vec2(0.,px.y));vec3 dx=abs(dx1.z)<abs(dx2.z)?dx1:dx2,dy=abs(dy1.z)<abs(dy2.z)?dy1:dy2;vec3 n=normalize(cross(dx,dy));
 float r0=fract(52.9829189*fract(dot(gl_FragCoord.xy,vec2(.06711056,.00583715))))*6.2831;float o=0.;const float R=2.6;float sc=R*P[1][1]*.5/-p.z;
 for(int i=0;i<11;i++){float a=(float(i)+.5)/11.;float g=r0+float(i)*2.39996;vec2 u=v+vec2(cos(g)*px.x/px.y,sin(g))*sc*sqrt(a);vec3 q=vp(u)-p;float l=length(q);o+=max(dot(q,n)/(l+.001)-.06,0.)*smoothstep(R*1.6,0.,l);}
 gl_FragColor=vec4(vec3(clamp(1.-o/11.*2.1,0.,1.)),1.);}`}),h=new mn({vertexShader:Vh,depthTest:!1,uniforms:{a:{value:s.texture},px:{value:new ft(2/t,2/e)}},fragmentShader:"varying vec2 v;uniform sampler2D a;uniform vec2 px;void main(){float s=0.;for(int i=-2;i<2;i++)for(int j=-2;j<2;j++)s+=texture2D(a,v+(vec2(i,j)+.5)*px).r;gl_FragColor=vec4(vec3(s/16.),1.);}"}),d=new mn({vertexShader:Vh,depthTest:!1,uniforms:{c:{value:i.texture},a:{value:r.texture},mo:{value:1},mua:{value:0},t:{value:0},tl:{value:t/e}},fragmentShader:`varying vec2 v;uniform sampler2D c,a;uniform float mo,mua,t,tl;
 float hs(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
 float giot(vec2 u,float n,float v){u.x+=u.y*.07;u*=vec2(n,n*.09);float c=floor(u.x);u.y+=t*v+hs(vec2(c,n))*17.;vec2 i=vec2(c,floor(u.y)),f=fract(u);float k=hs(i+n);return step(.45,k)*smoothstep(.16,.0,abs(f.x-.2-.6*hs(i.yx+n)))*smoothstep(.0,.55,f.y)*smoothstep(1.,.8,f.y);}
 vec3 aces(vec3 x){x*=.62;return clamp((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0.,1.);}
 void main(){vec3 k=texture2D(c,v).rgb*mix(1.,texture2D(a,v).r,.8)*.92;k*=vec3(1.035,1.,.955);k=aces(k*1.35);float l=dot(k,vec3(.3,.59,.11));k=mix(vec3(l),k,1.16);k=pow(k,vec3(1./2.2));if(mua>0.){vec2 w=vec2(v.x*tl,v.y);float g=giot(w,58.,5.5)*.30+giot(w+3.1,105.,7.5)*.24+giot(w+7.7,170.,10.)*.18;k=mix(k,vec3(.70,.74,.78),(g+.09)*mua);}vec2 q=v-.5;k*=1.-dot(q,q)*.22;gl_FragColor=vec4(k*mo,1.);}`}),u=new xn(kf,t/e,.8,4e3),p=(g,v)=>{l.material=g,n.setRenderTarget(v),n.render(a,o)};return(g,v,m,_,b)=>{u.far=Math.max(2600,1600*Math.max(1,g.s.fog.near/300)+v.mat.distanceTo(v.dich)*1.2),u.position.copy(v.mat),u.lookAt(v.dich),u.updateProjectionMatrix(),u.updateMatrixWorld(),n.setRenderTarget(i),n.render(g.s,u),n.shadowMap.autoUpdate=!1,c.uniforms.iP.value.copy(u.projectionMatrixInverse),c.uniforms.P.value.copy(u.projectionMatrix),p(c,s),p(h,r),d.uniforms.mo.value=be(m),d.uniforms.mua.value=_,d.uniforms.t.value=b,p(d,null),n.shadowMap.autoUpdate=!0}}var Hf="rgba(12,24,38,.8)",wv="#4dbe48",Av="rgb(62,80,97)",Wf="rgb(170,190,206)",Vl="rgb(200,214,226)",Hh=(n,t)=>`${t} ${n}px Inter, "Segoe UI", Roboto, "Noto Sans", Arial, sans-serif`,Ev=["Chủ nhật","Thứ Hai","Thứ Ba","Thứ Tư","Thứ Năm","Thứ Sáu","Thứ Bảy"];function Cv(n,t){let e=new Date(n+"T00:00:00Z");e.setUTCDate(e.getUTCDate()+t-1);let i=s=>String(s).padStart(2,"0");return`${Ev[e.getUTCDay()]} ${i(e.getUTCDate())}/${i(e.getUTCMonth()+1)}/${e.getUTCFullYear()}`}function Rv(n,t,e,i){n.save(),n.translate(t,e);let s=n.globalAlpha;n.globalAlpha=s*(1-i),n.fillStyle=n.strokeStyle="#ffc83d",n.lineWidth=4,n.lineCap="round",n.beginPath(),n.arc(0,0,13,0,7),n.fill(),n.beginPath();for(let r=0;r<8;r++){let a=Math.cos(r*Math.PI/4),o=Math.sin(r*Math.PI/4);n.moveTo(a*20,o*20),n.lineTo(a*26,o*26)}n.stroke(),n.globalAlpha=s*i,n.fillStyle="#d5e0ea";for(let[r,a,o]of[[-12,0,11],[3,-8,15],[17,1,10]])n.beginPath(),n.arc(r,a,o,0,7),n.fill();n.fillRect(-12,0,29,11),n.strokeStyle="#6fb7f2",n.beginPath();for(let r of[-10,2,14])n.moveTo(r,18),n.lineTo(r-4,27);n.stroke(),n.restore()}function Xf(n,t,e,i,s){if(s<=0)return;let r=(v,m,_,b,C,T)=>{n.fillStyle=T,n.beginPath(),n.roundRect(v,m,_-v,b-m,C),n.fill()},a=(v,m,_,b,C,T,A)=>(n.font=Hh(b,C),n.fillStyle=T,A?n.fillText(v,m,_,A):n.fillText(v,m,_),n.measureText(v).width),o=(v,m,_)=>{r(72,v,456,v+m,m/2,Av),r(72,v,72+Math.max(m,384*_),v+m,m/2,wv)};n.save(),n.scale(t/1080,t/1080),n.globalAlpha=be(s),n.textBaseline="alphabetic";let l=e.ngay(i),c=l>=e.tongNgay-.01,h=c?e.tongNgay:Math.floor(l),d=e.troi(i),u=(v,m,_)=>{n.font=Hh(19,500),a(v,456-n.measureText(v).width,m,19,500,_)};r(48,44,480,236,14,Hf),a("CÒN LẠI (DỰ KIẾN)",72,79,19,600,Wf);let p=a(String(e.tongNgay-h),72,148,62,700,"#fff");a("ngày",84+p,148,25,600,Vl),Rv(n,424,90,d.may),u(d.mua>.4?"Mưa":d.may>.5?"Nhiều mây":"Nắng",150,Vl),a(Cv(e.khoiCong,h),72,192,22,600,"#fff"),u(`Ngày ${h}/${e.tongNgay}`,192,Vl),o(212,8,l/e.tongNgay);let g=e.viec.filter(v=>v.o[0]<=i&&i<v.o[1]).slice(-3);r(48,248,480,314+Math.max(1,g.length)*62,14,Hf),a(g.length?"ĐANG THI CÔNG":c?"HOÀN THÀNH":"CHUẨN BỊ",72,285,19,600,Wf),g.length||a(c?"Bàn giao công trình":"Tập kết máy, vật tư",72,332,30,700,"#fff"),g.forEach((v,m)=>{let _=298+m*62,b=be((i-v.o[0])/(v.o[1]-v.o[0])),C=`${Math.floor(b*100)}%`;n.font=Hh(21,500);let T=n.measureText(C).width;a(C,456-T,_+24,21,500,Vl),a(v.ten,72,_+24,25,600,"#fff",384-T-14),o(_+38,7,b)}),n.restore()}var tu=(n,t,e)=>{if(!t.has(n))throw TypeError("Cannot "+e)},z=(n,t,e)=>(tu(n,t,"read from private field"),e?e.call(n):t.get(n)),de=(n,t,e)=>{if(t.has(n))throw TypeError("Cannot add the same private member more than once");t instanceof WeakSet?t.add(n):t.set(n,e)},cn=(n,t,e,i)=>(tu(n,t,"write to private field"),i?i.call(n,e):t.set(n,e),e),Iv=(n,t,e,i)=>({set _(s){cn(n,t,s,e)},get _(){return z(n,t,i)}}),Me=(n,t,e)=>(tu(n,t,"access private method"),e),Te=new Uint8Array(8),_i=new DataView(Te.buffer),en=n=>[(n%256+256)%256],Pe=n=>(_i.setUint16(0,n,!1),[Te[0],Te[1]]),Pv=n=>(_i.setInt16(0,n,!1),[Te[0],Te[1]]),Yf=n=>(_i.setUint32(0,n,!1),[Te[1],Te[2],Te[3]]),zt=n=>(_i.setUint32(0,n,!1),[Te[0],Te[1],Te[2],Te[3]]),Lv=n=>(_i.setInt32(0,n,!1),[Te[0],Te[1],Te[2],Te[3]]),vs=n=>(_i.setUint32(0,Math.floor(n/2**32),!1),_i.setUint32(4,n,!1),[Te[0],Te[1],Te[2],Te[3],Te[4],Te[5],Te[6],Te[7]]),eu=n=>(_i.setInt16(0,2**8*n,!1),[Te[0],Te[1]]),mi=n=>(_i.setInt32(0,2**16*n,!1),[Te[0],Te[1],Te[2],Te[3]]),Wh=n=>(_i.setInt32(0,2**30*n,!1),[Te[0],Te[1],Te[2],Te[3]]),Gn=(n,t=!1)=>{let e=Array(n.length).fill(null).map((i,s)=>n.charCodeAt(s));return t&&e.push(0),e},Zl=n=>n&&n[n.length-1],nu=n=>{let t;for(let e of n)(!t||e.presentationTimestamp>t.presentationTimestamp)&&(t=e);return t},gi=(n,t,e=!0)=>{let i=n*t;return e?Math.round(i):i},Zf=n=>{let t=n*(Math.PI/180),e=Math.cos(t),i=Math.sin(t);return[e,i,0,-i,e,0,0,0,1]},Kf=Zf(0),$f=n=>[mi(n[0]),mi(n[1]),Wh(n[2]),mi(n[3]),mi(n[4]),Wh(n[5]),mi(n[6]),mi(n[7]),Wh(n[8])],Ma=n=>!n||typeof n!="object"?n:Array.isArray(n)?n.map(Ma):Object.fromEntries(Object.entries(n).map(([t,e])=>[t,Ma(e)])),pr=n=>n>=0&&n<2**32,$e=(n,t,e)=>({type:n,contents:t&&new Uint8Array(t.flat(10)),children:e}),Be=(n,t,e,i,s)=>$e(n,[en(t),Yf(e),i??[]],s),Dv=n=>{let t=512;return n.fragmented?$e("ftyp",[Gn("iso5"),zt(t),Gn("iso5"),Gn("iso6"),Gn("mp41")]):$e("ftyp",[Gn("isom"),zt(t),Gn("isom"),n.holdsAvc?Gn("avc1"):[],Gn("mp41")])},Xh=n=>({type:"mdat",largeSize:n}),Nv=n=>({type:"free",size:n}),Hl=(n,t,e=!1)=>$e("moov",null,[Uv(t,n),...n.map(i=>Fv(i,t)),e?fy(n):null]),Uv=(n,t)=>{let e=gi(Math.max(0,...t.filter(a=>a.samples.length>0).map(a=>{let o=nu(a.samples);return o.presentationTimestamp+o.duration})),Zh),i=Math.max(...t.map(a=>a.id))+1,s=!pr(n)||!pr(e),r=s?vs:zt;return Be("mvhd",+s,0,[r(n),r(n),zt(Zh),r(e),mi(1),eu(1),Array(10).fill(0),$f(Kf),Array(24).fill(0),zt(i)])},Fv=(n,t)=>$e("trak",null,[Ov(n,t),Bv(n,t)]),Ov=(n,t)=>{let e=nu(n.samples),i=gi(e?e.presentationTimestamp+e.duration:0,Zh),s=!pr(t)||!pr(i),r=s?vs:zt,a;return n.info.type==="video"?a=typeof n.info.rotation=="number"?Zf(n.info.rotation):n.info.rotation:a=Kf,Be("tkhd",+s,3,[r(t),r(t),zt(n.id),zt(0),r(i),Array(8).fill(0),Pe(0),Pe(0),eu(n.info.type==="audio"?1:0),Pe(0),$f(a),mi(n.info.type==="video"?n.info.width:0),mi(n.info.type==="video"?n.info.height:0)])},Bv=(n,t)=>$e("mdia",null,[zv(n,t),kv(n.info.type==="video"?"vide":"soun"),Gv(n)]),zv=(n,t)=>{let e=nu(n.samples),i=gi(e?e.presentationTimestamp+e.duration:0,n.timescale),s=!pr(t)||!pr(i),r=s?vs:zt;return Be("mdhd",+s,0,[r(t),r(t),zt(n.timescale),r(i),Pe(21956),Pe(0)])},kv=n=>Be("hdlr",0,0,[Gn("mhlr"),Gn(n),zt(0),zt(0),zt(0),Gn("mp4-muxer-hdlr",!0)]),Gv=n=>$e("minf",null,[n.info.type==="video"?Vv():Hv(),Wv(),Yv(n)]),Vv=()=>Be("vmhd",0,1,[Pe(0),Pe(0),Pe(0),Pe(0)]),Hv=()=>Be("smhd",0,0,[Pe(0),Pe(0)]),Wv=()=>$e("dinf",null,[Xv()]),Xv=()=>Be("dref",0,0,[zt(1)],[qv()]),qv=()=>Be("url ",0,1),Yv=n=>{let t=n.compositionTimeOffsetTable.length>1||n.compositionTimeOffsetTable.some(e=>e.sampleCompositionTimeOffset!==0);return $e("stbl",null,[Zv(n),oy(n),ly(n),cy(n),hy(n),uy(n),t?dy(n):null])},Zv=n=>Be("stsd",0,0,[zt(1)],[n.info.type==="video"?Kv(by[n.info.codec],n):sy(wy[n.info.codec],n)]),Kv=(n,t)=>$e(n,[Array(6).fill(0),Pe(1),Pe(0),Pe(0),Array(12).fill(0),Pe(t.info.width),Pe(t.info.height),zt(4718592),zt(4718592),zt(0),Pe(1),Array(32).fill(0),Pe(24),Pv(65535)],[Ty[t.info.codec](t),t.info.decoderConfig.colorSpace?jv(t):null]),$v={bt709:1,bt470bg:5,smpte170m:6},Jv={bt709:1,smpte170m:6,"iec61966-2-1":13},Qv={rgb:0,bt709:1,bt470bg:5,smpte170m:6},jv=n=>$e("colr",[Gn("nclx"),Pe($v[n.info.decoderConfig.colorSpace.primaries]),Pe(Jv[n.info.decoderConfig.colorSpace.transfer]),Pe(Qv[n.info.decoderConfig.colorSpace.matrix]),en((n.info.decoderConfig.colorSpace.fullRange?1:0)<<7)]),ty=n=>n.info.decoderConfig&&$e("avcC",[...new Uint8Array(n.info.decoderConfig.description)]),ey=n=>n.info.decoderConfig&&$e("hvcC",[...new Uint8Array(n.info.decoderConfig.description)]),ny=n=>{if(!n.info.decoderConfig)return null;let t=n.info.decoderConfig;if(!t.colorSpace)throw new Error("'colorSpace' is required in the decoder config for VP9.");let e=t.codec.split("."),i=Number(e[1]),s=Number(e[2]),o=(Number(e[3])<<4)+(0<<1)+Number(t.colorSpace.fullRange);return Be("vpcC",1,0,[en(i),en(s),en(o),en(2),en(2),en(2),Pe(0)])},iy=()=>{let e=(1<<7)+1;return $e("av1C",[e,0,0,0])},sy=(n,t)=>$e(n,[Array(6).fill(0),Pe(1),Pe(0),Pe(0),zt(0),Pe(t.info.numberOfChannels),Pe(16),Pe(0),Pe(0),mi(t.info.sampleRate)],[Ay[t.info.codec](t)]),ry=n=>{let t=new Uint8Array(n.info.decoderConfig.description);return Be("esds",0,0,[zt(58753152),en(32+t.byteLength),Pe(1),en(0),zt(75530368),en(18+t.byteLength),en(64),en(21),Yf(0),zt(130071),zt(130071),zt(92307584),en(t.byteLength),...t,zt(109084800),en(1),en(2)])},ay=n=>{let t=3840,e=0,i=n.info.decoderConfig?.description;if(i){if(i.byteLength<18)throw new TypeError("Invalid decoder description provided for Opus; must be at least 18 bytes long.");let s=ArrayBuffer.isView(i)?new DataView(i.buffer,i.byteOffset,i.byteLength):new DataView(i);t=s.getUint16(10,!0),e=s.getInt16(14,!0)}return $e("dOps",[en(0),en(n.info.numberOfChannels),Pe(t),zt(n.info.sampleRate),eu(e),en(0)])},oy=n=>Be("stts",0,0,[zt(n.timeToSampleTable.length),n.timeToSampleTable.map(t=>[zt(t.sampleCount),zt(t.sampleDelta)])]),ly=n=>{if(n.samples.every(e=>e.type==="key"))return null;let t=[...n.samples.entries()].filter(([,e])=>e.type==="key");return Be("stss",0,0,[zt(t.length),t.map(([e])=>zt(e+1))])},cy=n=>Be("stsc",0,0,[zt(n.compactlyCodedChunkTable.length),n.compactlyCodedChunkTable.map(t=>[zt(t.firstChunk),zt(t.samplesPerChunk),zt(1)])]),hy=n=>Be("stsz",0,0,[zt(0),zt(n.samples.length),n.samples.map(t=>zt(t.size))]),uy=n=>n.finalizedChunks.length>0&&Zl(n.finalizedChunks).offset>=2**32?Be("co64",0,0,[zt(n.finalizedChunks.length),n.finalizedChunks.map(t=>vs(t.offset))]):Be("stco",0,0,[zt(n.finalizedChunks.length),n.finalizedChunks.map(t=>zt(t.offset))]),dy=n=>Be("ctts",0,0,[zt(n.compositionTimeOffsetTable.length),n.compositionTimeOffsetTable.map(t=>[zt(t.sampleCount),zt(t.sampleCompositionTimeOffset)])]),fy=n=>$e("mvex",null,n.map(py)),py=n=>Be("trex",0,0,[zt(n.id),zt(1),zt(0),zt(0),zt(0)]),qf=(n,t)=>$e("moof",null,[my(n),...t.map(gy)]),my=n=>Be("mfhd",0,0,[zt(n)]),Jf=n=>{let t=0,e=0,i=0,s=0,r=n.type==="delta";return e|=+r,r?t|=1:t|=2,t<<24|e<<16|i<<8|s},gy=n=>$e("traf",null,[_y(n),xy(n),vy(n)]),_y=n=>{let t=0;t|=8,t|=16,t|=32,t|=131072;let e=n.currentChunk.samples[1]??n.currentChunk.samples[0],i={duration:e.timescaleUnitsToNextSample,size:e.size,flags:Jf(e)};return Be("tfhd",0,t,[zt(n.id),zt(i.duration),zt(i.size),zt(i.flags)])},xy=n=>Be("tfdt",1,0,[vs(gi(n.currentChunk.startTimestamp,n.timescale))]),vy=n=>{let t=n.currentChunk.samples.map(v=>v.timescaleUnitsToNextSample),e=n.currentChunk.samples.map(v=>v.size),i=n.currentChunk.samples.map(Jf),s=n.currentChunk.samples.map(v=>gi(v.presentationTimestamp-v.decodeTimestamp,n.timescale)),r=new Set(t),a=new Set(e),o=new Set(i),l=new Set(s),c=o.size===2&&i[0]!==i[1],h=r.size>1,d=a.size>1,u=!c&&o.size>1,p=l.size>1||[...l].some(v=>v!==0),g=0;return g|=1,g|=4*+c,g|=256*+h,g|=512*+d,g|=1024*+u,g|=2048*+p,Be("trun",1,g,[zt(n.currentChunk.samples.length),zt(n.currentChunk.offset-n.currentChunk.moofOffset||0),c?zt(i[0]):[],n.currentChunk.samples.map((v,m)=>[h?zt(t[m]):[],d?zt(e[m]):[],u?zt(i[m]):[],p?Lv(s[m]):[]])])},yy=n=>$e("mfra",null,[...n.map(My),Sy()]),My=(n,t)=>Be("tfra",1,0,[zt(n.id),zt(63),zt(n.finalizedChunks.length),n.finalizedChunks.map(i=>[vs(gi(i.startTimestamp,n.timescale)),vs(i.moofOffset),zt(t+1),zt(1),zt(1)])]),Sy=()=>Be("mfro",0,0,[zt(0)]),by={avc:"avc1",hevc:"hvc1",vp9:"vp09",av1:"av01"},Ty={avc:ty,hevc:ey,vp9:ny,av1:iy},wy={aac:"mp4a",opus:"Opus"},Ay={aac:ry,opus:ay};var tc=class{},iu=class extends tc{constructor(){super(...arguments),this.buffer=null}},Qf=class extends tc{constructor(n){if(super(),this.options=n,typeof n!="object")throw new TypeError("StreamTarget requires an options object to be passed to its constructor.");if(n.onData){if(typeof n.onData!="function")throw new TypeError("options.onData, when provided, must be a function.");if(n.onData.length<2)throw new TypeError("options.onData, when provided, must be a function that takes in at least two arguments (data and position). Ignoring the position argument, which specifies the byte offset at which the data is to be written, can lead to broken outputs.")}if(n.chunked!==void 0&&typeof n.chunked!="boolean")throw new TypeError("options.chunked, when provided, must be a boolean.");if(n.chunkSize!==void 0&&(!Number.isInteger(n.chunkSize)||n.chunkSize<1024))throw new TypeError("options.chunkSize, when provided, must be an integer and not smaller than 1024.")}},Ey=class extends tc{constructor(n,t){if(super(),this.stream=n,this.options=t,!(n instanceof FileSystemWritableFileStream))throw new TypeError("FileSystemWritableFileStreamTarget requires a FileSystemWritableFileStream instance.");if(t!==void 0&&typeof t!="object")throw new TypeError("FileSystemWritableFileStreamTarget's options, when provided, must be an object.");if(t&&t.chunkSize!==void 0&&(!Number.isInteger(t.chunkSize)||t.chunkSize<=0))throw new TypeError("options.chunkSize, when provided, must be a positive integer")}},ps,ur,jf=class{constructor(){this.pos=0,de(this,ps,new Uint8Array(8)),de(this,ur,new DataView(z(this,ps).buffer)),this.offsets=new WeakMap}seek(n){this.pos=n}writeU32(n){z(this,ur).setUint32(0,n,!1),this.write(z(this,ps).subarray(0,4))}writeU64(n){z(this,ur).setUint32(0,Math.floor(n/2**32),!1),z(this,ur).setUint32(4,n,!1),this.write(z(this,ps).subarray(0,8))}writeAscii(n){for(let t=0;t<n.length;t++)z(this,ur).setUint8(t%8,n.charCodeAt(t)),t%8===7&&this.write(z(this,ps));n.length%8!==0&&this.write(z(this,ps).subarray(0,n.length%8))}writeBox(n){if(this.offsets.set(n,this.pos),n.contents&&!n.children)this.writeBoxHeader(n,n.size??n.contents.byteLength+8),this.write(n.contents);else{let t=this.pos;if(this.writeBoxHeader(n,0),n.contents&&this.write(n.contents),n.children)for(let s of n.children)s&&this.writeBox(s);let e=this.pos,i=n.size??e-t;this.seek(t),this.writeBoxHeader(n,i),this.seek(e)}}writeBoxHeader(n,t){this.writeU32(n.largeSize?1:t),this.writeAscii(n.type),n.largeSize&&this.writeU64(t)}measureBoxHeader(n){return 8+(n.largeSize?8:0)}patchBox(n){let t=this.pos;this.seek(this.offsets.get(n)),this.writeBox(n),this.seek(t)}measureBox(n){if(n.contents&&!n.children)return this.measureBoxHeader(n)+n.contents.byteLength;{let t=this.measureBoxHeader(n);if(n.contents&&(t+=n.contents.byteLength),n.children)for(let e of n.children)e&&(t+=this.measureBox(e));return t}}};ps=new WeakMap;ur=new WeakMap;var Wl,xs,Aa,va,Xl,qh,Cy=class extends jf{constructor(n){super(),de(this,Xl),de(this,Wl,void 0),de(this,xs,new ArrayBuffer(2**16)),de(this,Aa,new Uint8Array(z(this,xs))),de(this,va,0),cn(this,Wl,n)}write(n){Me(this,Xl,qh).call(this,this.pos+n.byteLength),z(this,Aa).set(n,this.pos),this.pos+=n.byteLength,cn(this,va,Math.max(z(this,va),this.pos))}finalize(){Me(this,Xl,qh).call(this,this.pos),z(this,Wl).buffer=z(this,xs).slice(0,Math.max(z(this,va),this.pos))}};Wl=new WeakMap;xs=new WeakMap;Aa=new WeakMap;va=new WeakMap;Xl=new WeakSet;qh=function(n){let t=z(this,xs).byteLength;for(;t<n;)t*=2;if(t===z(this,xs).byteLength)return;let e=new ArrayBuffer(t),i=new Uint8Array(e);i.set(z(this,Aa),0),cn(this,xs,e),cn(this,Aa,i)};var Ry=2**24,Iy=2,Sa,ms,ya,Ni,Un,Kl,Yh,su,tp,ru,ep,ba,$l,au=class extends jf{constructor(n){super(),de(this,Kl),de(this,su),de(this,ru),de(this,ba),de(this,Sa,void 0),de(this,ms,[]),de(this,ya,void 0),de(this,Ni,void 0),de(this,Un,[]),cn(this,Sa,n),cn(this,ya,n.options?.chunked??!1),cn(this,Ni,n.options?.chunkSize??Ry)}write(n){z(this,ms).push({data:n.slice(),start:this.pos}),this.pos+=n.byteLength}flush(){if(z(this,ms).length===0)return;let n=[],t=[...z(this,ms)].sort((e,i)=>e.start-i.start);n.push({start:t[0].start,size:t[0].data.byteLength});for(let e=1;e<t.length;e++){let i=n[n.length-1],s=t[e];s.start<=i.start+i.size?i.size=Math.max(i.size,s.start+s.data.byteLength-i.start):n.push({start:s.start,size:s.data.byteLength})}for(let e of n){e.data=new Uint8Array(e.size);for(let i of z(this,ms))e.start<=i.start&&i.start<e.start+e.size&&e.data.set(i.data,i.start-e.start);z(this,ya)?(Me(this,Kl,Yh).call(this,e.data,e.start),Me(this,ba,$l).call(this)):z(this,Sa).options.onData?.(e.data,e.start)}z(this,ms).length=0}finalize(){z(this,ya)&&Me(this,ba,$l).call(this,!0)}};Sa=new WeakMap;ms=new WeakMap;ya=new WeakMap;Ni=new WeakMap;Un=new WeakMap;Kl=new WeakSet;Yh=function(n,t){let e=z(this,Un).findIndex(o=>o.start<=t&&t<o.start+z(this,Ni));e===-1&&(e=Me(this,ru,ep).call(this,t));let i=z(this,Un)[e],s=t-i.start,r=n.subarray(0,Math.min(z(this,Ni)-s,n.byteLength));i.data.set(r,s);let a={start:s,end:s+r.byteLength};if(Me(this,su,tp).call(this,i,a),i.written[0].start===0&&i.written[0].end===z(this,Ni)&&(i.shouldFlush=!0),z(this,Un).length>Iy){for(let o=0;o<z(this,Un).length-1;o++)z(this,Un)[o].shouldFlush=!0;Me(this,ba,$l).call(this)}r.byteLength<n.byteLength&&Me(this,Kl,Yh).call(this,n.subarray(r.byteLength),t+r.byteLength)};su=new WeakSet;tp=function(n,t){let e=0,i=n.written.length-1,s=-1;for(;e<=i;){let r=Math.floor(e+(i-e+1)/2);n.written[r].start<=t.start?(e=r+1,s=r):i=r-1}for(n.written.splice(s+1,0,t),(s===-1||n.written[s].end<t.start)&&s++;s<n.written.length-1&&n.written[s].end>=n.written[s+1].start;)n.written[s].end=Math.max(n.written[s].end,n.written[s+1].end),n.written.splice(s+1,1)};ru=new WeakSet;ep=function(n){let e={start:Math.floor(n/z(this,Ni))*z(this,Ni),data:new Uint8Array(z(this,Ni)),written:[],shouldFlush:!1};return z(this,Un).push(e),z(this,Un).sort((i,s)=>i.start-s.start),z(this,Un).indexOf(e)};ba=new WeakSet;$l=function(n=!1){for(let t=0;t<z(this,Un).length;t++){let e=z(this,Un)[t];if(!(!e.shouldFlush&&!n)){for(let i of e.written)z(this,Sa).options.onData?.(e.data.subarray(i.start,i.end),e.start+i.start);z(this,Un).splice(t--,1)}}};var Py=class extends au{constructor(n){super(new Qf({onData:(t,e)=>n.stream.write({type:"write",data:t,position:e}),chunked:!0,chunkSize:n.options?.chunkSize}))}},Zh=1e3,Ly=["avc","hevc","vp9","av1"],Dy=["aac","opus"],Ny=2082844800,Uy=["strict","offset","cross-track-offset"],Zt,te,Jl,Nn,dn,ln,dr,fr,ou,gs,_s,Ta,Kh,np,$h,ip,lu,sp,Jh,rp,cu,ap,ql,Qh,pi,Di,hu,op,wa,Ql,jl,uu,mr,Ea,Yl,jh,lp=class{constructor(n){if(de(this,Kh),de(this,$h),de(this,lu),de(this,Jh),de(this,cu),de(this,ql),de(this,pi),de(this,hu),de(this,wa),de(this,jl),de(this,mr),de(this,Yl),de(this,Zt,void 0),de(this,te,void 0),de(this,Jl,void 0),de(this,Nn,void 0),de(this,dn,null),de(this,ln,null),de(this,dr,Math.floor(Date.now()/1e3)+Ny),de(this,fr,[]),de(this,ou,1),de(this,gs,[]),de(this,_s,[]),de(this,Ta,!1),Me(this,Kh,np).call(this,n),n.video=Ma(n.video),n.audio=Ma(n.audio),n.fastStart=Ma(n.fastStart),this.target=n.target,cn(this,Zt,{firstTimestampBehavior:"strict",...n}),n.target instanceof iu)cn(this,te,new Cy(n.target));else if(n.target instanceof Qf)cn(this,te,new au(n.target));else if(n.target instanceof Ey)cn(this,te,new Py(n.target));else throw new Error(`Invalid target: ${n.target}`);Me(this,Jh,rp).call(this),Me(this,$h,ip).call(this)}addVideoChunk(n,t,e,i){if(!(n instanceof EncodedVideoChunk))throw new TypeError("addVideoChunk's first argument (sample) must be of type EncodedVideoChunk.");if(t&&typeof t!="object")throw new TypeError("addVideoChunk's second argument (meta), when provided, must be an object.");if(e!==void 0&&(!Number.isFinite(e)||e<0))throw new TypeError("addVideoChunk's third argument (timestamp), when provided, must be a non-negative real number.");if(i!==void 0&&!Number.isFinite(i))throw new TypeError("addVideoChunk's fourth argument (compositionTimeOffset), when provided, must be a real number.");let s=new Uint8Array(n.byteLength);n.copyTo(s),this.addVideoChunkRaw(s,n.type,e??n.timestamp,n.duration,t,i)}addVideoChunkRaw(n,t,e,i,s,r){if(!(n instanceof Uint8Array))throw new TypeError("addVideoChunkRaw's first argument (data) must be an instance of Uint8Array.");if(t!=="key"&&t!=="delta")throw new TypeError("addVideoChunkRaw's second argument (type) must be either 'key' or 'delta'.");if(!Number.isFinite(e)||e<0)throw new TypeError("addVideoChunkRaw's third argument (timestamp) must be a non-negative real number.");if(!Number.isFinite(i)||i<0)throw new TypeError("addVideoChunkRaw's fourth argument (duration) must be a non-negative real number.");if(s&&typeof s!="object")throw new TypeError("addVideoChunkRaw's fifth argument (meta), when provided, must be an object.");if(r!==void 0&&!Number.isFinite(r))throw new TypeError("addVideoChunkRaw's sixth argument (compositionTimeOffset), when provided, must be a real number.");if(Me(this,Yl,jh).call(this),!z(this,Zt).video)throw new Error("No video track declared.");if(typeof z(this,Zt).fastStart=="object"&&z(this,dn).samples.length===z(this,Zt).fastStart.expectedVideoChunks)throw new Error(`Cannot add more video chunks than specified in 'fastStart' (${z(this,Zt).fastStart.expectedVideoChunks}).`);let a=Me(this,ql,Qh).call(this,z(this,dn),n,t,e,i,s,r);if(z(this,Zt).fastStart==="fragmented"&&z(this,ln)){for(;z(this,_s).length>0&&z(this,_s)[0].decodeTimestamp<=a.decodeTimestamp;){let o=z(this,_s).shift();Me(this,pi,Di).call(this,z(this,ln),o)}a.decodeTimestamp<=z(this,ln).lastDecodeTimestamp?Me(this,pi,Di).call(this,z(this,dn),a):z(this,gs).push(a)}else Me(this,pi,Di).call(this,z(this,dn),a)}addAudioChunk(n,t,e){if(!(n instanceof EncodedAudioChunk))throw new TypeError("addAudioChunk's first argument (sample) must be of type EncodedAudioChunk.");if(t&&typeof t!="object")throw new TypeError("addAudioChunk's second argument (meta), when provided, must be an object.");if(e!==void 0&&(!Number.isFinite(e)||e<0))throw new TypeError("addAudioChunk's third argument (timestamp), when provided, must be a non-negative real number.");let i=new Uint8Array(n.byteLength);n.copyTo(i),this.addAudioChunkRaw(i,n.type,e??n.timestamp,n.duration,t)}addAudioChunkRaw(n,t,e,i,s){if(!(n instanceof Uint8Array))throw new TypeError("addAudioChunkRaw's first argument (data) must be an instance of Uint8Array.");if(t!=="key"&&t!=="delta")throw new TypeError("addAudioChunkRaw's second argument (type) must be either 'key' or 'delta'.");if(!Number.isFinite(e)||e<0)throw new TypeError("addAudioChunkRaw's third argument (timestamp) must be a non-negative real number.");if(!Number.isFinite(i)||i<0)throw new TypeError("addAudioChunkRaw's fourth argument (duration) must be a non-negative real number.");if(s&&typeof s!="object")throw new TypeError("addAudioChunkRaw's fifth argument (meta), when provided, must be an object.");if(Me(this,Yl,jh).call(this),!z(this,Zt).audio)throw new Error("No audio track declared.");if(typeof z(this,Zt).fastStart=="object"&&z(this,ln).samples.length===z(this,Zt).fastStart.expectedAudioChunks)throw new Error(`Cannot add more audio chunks than specified in 'fastStart' (${z(this,Zt).fastStart.expectedAudioChunks}).`);let r=Me(this,ql,Qh).call(this,z(this,ln),n,t,e,i,s);if(z(this,Zt).fastStart==="fragmented"&&z(this,dn)){for(;z(this,gs).length>0&&z(this,gs)[0].decodeTimestamp<=r.decodeTimestamp;){let a=z(this,gs).shift();Me(this,pi,Di).call(this,z(this,dn),a)}r.decodeTimestamp<=z(this,dn).lastDecodeTimestamp?Me(this,pi,Di).call(this,z(this,ln),r):z(this,_s).push(r)}else Me(this,pi,Di).call(this,z(this,ln),r)}finalize(){if(z(this,Ta))throw new Error("Cannot finalize a muxer more than once.");if(z(this,Zt).fastStart==="fragmented"){for(let t of z(this,gs))Me(this,pi,Di).call(this,z(this,dn),t);for(let t of z(this,_s))Me(this,pi,Di).call(this,z(this,ln),t);Me(this,jl,uu).call(this,!1)}else z(this,dn)&&Me(this,wa,Ql).call(this,z(this,dn)),z(this,ln)&&Me(this,wa,Ql).call(this,z(this,ln));let n=[z(this,dn),z(this,ln)].filter(Boolean);if(z(this,Zt).fastStart==="in-memory"){let t;for(let i=0;i<2;i++){let s=Hl(n,z(this,dr)),r=z(this,te).measureBox(s);t=z(this,te).measureBox(z(this,Nn));let a=z(this,te).pos+r+t;for(let o of z(this,fr)){o.offset=a;for(let{data:l}of o.samples)a+=l.byteLength,t+=l.byteLength}if(a<2**32)break;t>=2**32&&(z(this,Nn).largeSize=!0)}let e=Hl(n,z(this,dr));z(this,te).writeBox(e),z(this,Nn).size=t,z(this,te).writeBox(z(this,Nn));for(let i of z(this,fr))for(let s of i.samples)z(this,te).write(s.data),s.data=null}else if(z(this,Zt).fastStart==="fragmented"){let t=z(this,te).pos,e=yy(n);z(this,te).writeBox(e);let i=z(this,te).pos-t;z(this,te).seek(z(this,te).pos-4),z(this,te).writeU32(i)}else{let t=z(this,te).offsets.get(z(this,Nn)),e=z(this,te).pos-t;z(this,Nn).size=e,z(this,Nn).largeSize=e>=2**32,z(this,te).patchBox(z(this,Nn));let i=Hl(n,z(this,dr));if(typeof z(this,Zt).fastStart=="object"){z(this,te).seek(z(this,Jl)),z(this,te).writeBox(i);let s=t-z(this,te).pos;z(this,te).writeBox(Nv(s))}else z(this,te).writeBox(i)}Me(this,mr,Ea).call(this),z(this,te).finalize(),cn(this,Ta,!0)}};Zt=new WeakMap;te=new WeakMap;Jl=new WeakMap;Nn=new WeakMap;dn=new WeakMap;ln=new WeakMap;dr=new WeakMap;fr=new WeakMap;ou=new WeakMap;gs=new WeakMap;_s=new WeakMap;Ta=new WeakMap;Kh=new WeakSet;np=function(n){if(typeof n!="object")throw new TypeError("The muxer requires an options object to be passed to its constructor.");if(!(n.target instanceof tc))throw new TypeError("The target must be provided and an instance of Target.");if(n.video){if(!Ly.includes(n.video.codec))throw new TypeError(`Unsupported video codec: ${n.video.codec}`);if(!Number.isInteger(n.video.width)||n.video.width<=0)throw new TypeError(`Invalid video width: ${n.video.width}. Must be a positive integer.`);if(!Number.isInteger(n.video.height)||n.video.height<=0)throw new TypeError(`Invalid video height: ${n.video.height}. Must be a positive integer.`);let t=n.video.rotation;if(typeof t=="number"&&![0,90,180,270].includes(t))throw new TypeError(`Invalid video rotation: ${t}. Has to be 0, 90, 180 or 270.`);if(Array.isArray(t)&&(t.length!==9||t.some(e=>typeof e!="number")))throw new TypeError(`Invalid video transformation matrix: ${t.join()}`);if(n.video.frameRate!==void 0&&(!Number.isInteger(n.video.frameRate)||n.video.frameRate<=0))throw new TypeError(`Invalid video frame rate: ${n.video.frameRate}. Must be a positive integer.`)}if(n.audio){if(!Dy.includes(n.audio.codec))throw new TypeError(`Unsupported audio codec: ${n.audio.codec}`);if(!Number.isInteger(n.audio.numberOfChannels)||n.audio.numberOfChannels<=0)throw new TypeError(`Invalid number of audio channels: ${n.audio.numberOfChannels}. Must be a positive integer.`);if(!Number.isInteger(n.audio.sampleRate)||n.audio.sampleRate<=0)throw new TypeError(`Invalid audio sample rate: ${n.audio.sampleRate}. Must be a positive integer.`)}if(n.firstTimestampBehavior&&!Uy.includes(n.firstTimestampBehavior))throw new TypeError(`Invalid first timestamp behavior: ${n.firstTimestampBehavior}`);if(typeof n.fastStart=="object"){if(n.video){if(n.fastStart.expectedVideoChunks===void 0)throw new TypeError("'fastStart' is an object but is missing property 'expectedVideoChunks'.");if(!Number.isInteger(n.fastStart.expectedVideoChunks)||n.fastStart.expectedVideoChunks<0)throw new TypeError("'expectedVideoChunks' must be a non-negative integer.")}if(n.audio){if(n.fastStart.expectedAudioChunks===void 0)throw new TypeError("'fastStart' is an object but is missing property 'expectedAudioChunks'.");if(!Number.isInteger(n.fastStart.expectedAudioChunks)||n.fastStart.expectedAudioChunks<0)throw new TypeError("'expectedAudioChunks' must be a non-negative integer.")}}else if(![!1,"in-memory","fragmented"].includes(n.fastStart))throw new TypeError("'fastStart' option must be false, 'in-memory', 'fragmented' or an object.");if(n.minFragmentDuration!==void 0&&(!Number.isFinite(n.minFragmentDuration)||n.minFragmentDuration<0))throw new TypeError("'minFragmentDuration' must be a non-negative number.")};$h=new WeakSet;ip=function(){if(z(this,te).writeBox(Dv({holdsAvc:z(this,Zt).video?.codec==="avc",fragmented:z(this,Zt).fastStart==="fragmented"})),cn(this,Jl,z(this,te).pos),z(this,Zt).fastStart==="in-memory")cn(this,Nn,Xh(!1));else if(z(this,Zt).fastStart!=="fragmented"){if(typeof z(this,Zt).fastStart=="object"){let n=Me(this,lu,sp).call(this);z(this,te).seek(z(this,te).pos+n)}cn(this,Nn,Xh(!0)),z(this,te).writeBox(z(this,Nn))}Me(this,mr,Ea).call(this)};lu=new WeakSet;sp=function(){if(typeof z(this,Zt).fastStart!="object")return;let n=0,t=[z(this,Zt).fastStart.expectedVideoChunks,z(this,Zt).fastStart.expectedAudioChunks];for(let e of t)e&&(n+=8*Math.ceil(2/3*e),n+=4*e,n+=12*Math.ceil(2/3*e),n+=4*e,n+=8*e);return n+=4096,n};Jh=new WeakSet;rp=function(){if(z(this,Zt).video&&cn(this,dn,{id:1,info:{type:"video",codec:z(this,Zt).video.codec,width:z(this,Zt).video.width,height:z(this,Zt).video.height,rotation:z(this,Zt).video.rotation??0,decoderConfig:null},timescale:z(this,Zt).video.frameRate??57600,samples:[],finalizedChunks:[],currentChunk:null,firstDecodeTimestamp:void 0,lastDecodeTimestamp:-1,timeToSampleTable:[],compositionTimeOffsetTable:[],lastTimescaleUnits:null,lastSample:null,compactlyCodedChunkTable:[]}),z(this,Zt).audio&&(cn(this,ln,{id:z(this,Zt).video?2:1,info:{type:"audio",codec:z(this,Zt).audio.codec,numberOfChannels:z(this,Zt).audio.numberOfChannels,sampleRate:z(this,Zt).audio.sampleRate,decoderConfig:null},timescale:z(this,Zt).audio.sampleRate,samples:[],finalizedChunks:[],currentChunk:null,firstDecodeTimestamp:void 0,lastDecodeTimestamp:-1,timeToSampleTable:[],compositionTimeOffsetTable:[],lastTimescaleUnits:null,lastSample:null,compactlyCodedChunkTable:[]}),z(this,Zt).audio.codec==="aac")){let n=Me(this,cu,ap).call(this,2,z(this,Zt).audio.sampleRate,z(this,Zt).audio.numberOfChannels);z(this,ln).info.decoderConfig={codec:z(this,Zt).audio.codec,description:n,numberOfChannels:z(this,Zt).audio.numberOfChannels,sampleRate:z(this,Zt).audio.sampleRate}}};cu=new WeakSet;ap=function(n,t,e){let s=[96e3,88200,64e3,48e3,44100,32e3,24e3,22050,16e3,12e3,11025,8e3,7350].indexOf(t),r=e,a="";a+=n.toString(2).padStart(5,"0"),a+=s.toString(2).padStart(4,"0"),s===15&&(a+=t.toString(2).padStart(24,"0")),a+=r.toString(2).padStart(4,"0");let o=Math.ceil(a.length/8)*8;a=a.padEnd(o,"0");let l=new Uint8Array(a.length/8);for(let c=0;c<a.length;c+=8)l[c/8]=parseInt(a.slice(c,c+8),2);return l};ql=new WeakSet;Qh=function(n,t,e,i,s,r,a){let o=i/1e6,l=(i-(a??0))/1e6,c=s/1e6,h=Me(this,hu,op).call(this,o,l,n);return o=h.presentationTimestamp,l=h.decodeTimestamp,r?.decoderConfig&&(n.info.decoderConfig===null?n.info.decoderConfig=r.decoderConfig:Object.assign(n.info.decoderConfig,r.decoderConfig)),{presentationTimestamp:o,decodeTimestamp:l,duration:c,data:t,size:t.byteLength,type:e,timescaleUnitsToNextSample:gi(c,n.timescale)}};pi=new WeakSet;Di=function(n,t){z(this,Zt).fastStart!=="fragmented"&&n.samples.push(t);let e=gi(t.presentationTimestamp-t.decodeTimestamp,n.timescale);if(n.lastTimescaleUnits!==null){let s=gi(t.decodeTimestamp,n.timescale,!1),r=Math.round(s-n.lastTimescaleUnits);if(n.lastTimescaleUnits+=r,n.lastSample.timescaleUnitsToNextSample=r,z(this,Zt).fastStart!=="fragmented"){let a=Zl(n.timeToSampleTable);a.sampleCount===1?(a.sampleDelta=r,a.sampleCount++):a.sampleDelta===r?a.sampleCount++:(a.sampleCount--,n.timeToSampleTable.push({sampleCount:2,sampleDelta:r}));let o=Zl(n.compositionTimeOffsetTable);o.sampleCompositionTimeOffset===e?o.sampleCount++:n.compositionTimeOffsetTable.push({sampleCount:1,sampleCompositionTimeOffset:e})}}else n.lastTimescaleUnits=0,z(this,Zt).fastStart!=="fragmented"&&(n.timeToSampleTable.push({sampleCount:1,sampleDelta:gi(t.duration,n.timescale)}),n.compositionTimeOffsetTable.push({sampleCount:1,sampleCompositionTimeOffset:e}));n.lastSample=t;let i=!1;if(!n.currentChunk)i=!0;else{let s=t.presentationTimestamp-n.currentChunk.startTimestamp;if(z(this,Zt).fastStart==="fragmented"){let r=z(this,dn)??z(this,ln),a=z(this,Zt).minFragmentDuration??1;n===r&&t.type==="key"&&s>=a&&(i=!0,Me(this,jl,uu).call(this))}else i=s>=.5}i&&(n.currentChunk&&Me(this,wa,Ql).call(this,n),n.currentChunk={startTimestamp:t.presentationTimestamp,samples:[]}),n.currentChunk.samples.push(t)};hu=new WeakSet;op=function(n,t,e){let i=z(this,Zt).firstTimestampBehavior==="strict",s=e.lastDecodeTimestamp===-1;if(i&&s&&t!==0)throw new Error(`The first chunk for your media track must have a timestamp of 0 (received DTS=${t}).Non-zero first timestamps are often caused by directly piping frames or audio data from a MediaStreamTrack into the encoder. Their timestamps are typically relative to the age of thedocument, which is probably what you want.

If you want to offset all timestamps of a track such that the first one is zero, set firstTimestampBehavior: 'offset' in the options.
`);if(z(this,Zt).firstTimestampBehavior==="offset"||z(this,Zt).firstTimestampBehavior==="cross-track-offset"){e.firstDecodeTimestamp===void 0&&(e.firstDecodeTimestamp=t);let a;z(this,Zt).firstTimestampBehavior==="offset"?a=e.firstDecodeTimestamp:a=Math.min(z(this,dn)?.firstDecodeTimestamp??1/0,z(this,ln)?.firstDecodeTimestamp??1/0),t-=a,n-=a}if(t<e.lastDecodeTimestamp)throw new Error(`Timestamps must be monotonically increasing (DTS went from ${e.lastDecodeTimestamp*1e6} to ${t*1e6}).`);return e.lastDecodeTimestamp=t,{presentationTimestamp:n,decodeTimestamp:t}};wa=new WeakSet;Ql=function(n){if(z(this,Zt).fastStart==="fragmented")throw new Error("Can't finalize individual chunks if 'fastStart' is set to 'fragmented'.");if(n.currentChunk){if(n.finalizedChunks.push(n.currentChunk),z(this,fr).push(n.currentChunk),(n.compactlyCodedChunkTable.length===0||Zl(n.compactlyCodedChunkTable).samplesPerChunk!==n.currentChunk.samples.length)&&n.compactlyCodedChunkTable.push({firstChunk:n.finalizedChunks.length,samplesPerChunk:n.currentChunk.samples.length}),z(this,Zt).fastStart==="in-memory"){n.currentChunk.offset=0;return}n.currentChunk.offset=z(this,te).pos;for(let t of n.currentChunk.samples)z(this,te).write(t.data),t.data=null;Me(this,mr,Ea).call(this)}};jl=new WeakSet;uu=function(n=!0){if(z(this,Zt).fastStart!=="fragmented")throw new Error("Can't finalize a fragment unless 'fastStart' is set to 'fragmented'.");let t=[z(this,dn),z(this,ln)].filter(o=>o&&o.currentChunk);if(t.length===0)return;let e=Iv(this,ou)._++;if(e===1){let o=Hl(t,z(this,dr),!0);z(this,te).writeBox(o)}let i=z(this,te).pos,s=qf(e,t);z(this,te).writeBox(s);{let o=Xh(!1),l=0;for(let h of t)for(let d of h.currentChunk.samples)l+=d.size;let c=z(this,te).measureBox(o)+l;c>=2**32&&(o.largeSize=!0,c=z(this,te).measureBox(o)+l),o.size=c,z(this,te).writeBox(o)}for(let o of t){o.currentChunk.offset=z(this,te).pos,o.currentChunk.moofOffset=i;for(let l of o.currentChunk.samples)z(this,te).write(l.data),l.data=null}let r=z(this,te).pos;z(this,te).seek(z(this,te).offsets.get(s));let a=qf(e,t);z(this,te).writeBox(a),z(this,te).seek(r);for(let o of t)o.finalizedChunks.push(o.currentChunk),z(this,fr).push(o.currentChunk),o.currentChunk=null;n&&Me(this,mr,Ea).call(this)};mr=new WeakSet;Ea=function(){z(this,te)instanceof au&&z(this,te).flush()};Yl=new WeakSet;jh=function(){if(z(this,Ta))throw new Error("Cannot add new video or audio chunks after the file has been finalized.")};var Fy=[["avc1.640033","avc"],["avc1.640028","avc"],["avc1.4d0028","avc"],["avc1.42002a","avc"],["vp09.00.41.08","vp9"]];async function cp(n,t,e){if(!("VideoEncoder"in window))throw new Error("Trình duyệt này không ghi được video. Cập nhật Google Chrome lên bản mới rồi xuất lại.");let i=null;for(let[l,c]of Fy){let h={codec:l,width:n,height:t,framerate:e,bitrate:Math.round(n*t*e/5.2),latencyMode:"quality"};if(c==="avc"&&(h.avc={format:"avc"}),(await VideoEncoder.isConfigSupported(h).catch(()=>null))?.supported){i=[h,c];break}}if(!i)throw new Error("Máy này không có bộ mã hoá video cho Chrome. Cập nhật Google Chrome lên bản mới rồi xuất lại.");let s=new iu,r=new lp({target:s,video:{codec:i[1],width:n,height:t,frameRate:e},fastStart:"in-memory"}),a=null,o=new VideoEncoder({output:(l,c)=>r.addVideoChunk(l,c),error:l=>a=l});return o.configure(i[0]),{async them(l,c){if(a)throw a;let h=new VideoFrame(l,{timestamp:Math.round(c*1e6/e),duration:Math.round(1e6/e)});for(o.encode(h,{keyFrame:c%(e*2)===0}),h.close();o.encodeQueueSize>6&&!a;)await new Promise(d=>o.addEventListener("dequeue",d,{once:!0}))},async xong(){if(await o.flush(),a)throw a;return r.finalize(),new Blob([s.buffer],{type:"video/mp4"})}}}var ec=30,xi=n=>document.getElementById(n),Ji=(n,t="")=>{xi("chu").textContent=n,xi("phu").textContent=t},du=(n,t="")=>fetch(n,{method:"POST",body:t}),Oy=()=>new Promise(n=>{let t=new MessageChannel;t.port1.onmessage=()=>{t.port1.close(),n()},t.port2.postMessage(0)});async function By(n){let t=new Fl({antialias:!1,preserveDrawingBuffer:!0,powerPreference:"high-performance"});t.shadowMap.enabled=!0,t.shadowMap.type=ls,t.toneMapping=zn,t.outputColorSpace=qe;let{rong:e,cao:i,coChu:s,giay:r}=n,a=await zf(t,n),o=Vf(t,e,i),l=xi("hinh");l.width=e,l.height=i;let c=l.getContext("2d",{alpha:!1}),h=a.L.dai/r;return{N:a,cv:l,soKhung:Math.round(r*ec),ve(d){let u=d/ec,p=a.L.gio(u*h);if(a.dat(p,u*h),o(a,Gf(a,p,e/i),Math.min(1,(u+1/ec)/.6,(r-u)/.9),a.L.troi(p).mua,u),t.getContext().isContextLost())throw new Error("Card màn hình ngừng giữa chừng. Đóng bớt chương trình rồi xuất lại.");c.drawImage(t.domElement,0,0),s&&Xf(c,i,a.L,p,Math.min(u/.8,1-$t(p,38.5+a.L.d,39.6+a.L.d)))}}}var zy=n=>n<60?`${Math.max(1,Math.round(n))} giây`:`${Math.round(n/60)} phút`;async function ky(){Ji("Đang dựng cảnh…");let n=await(await fetch("canh.json")).json();document.title=`Video thi công - ${n.ten}`,xi("ten").textContent=n.ten;let t=await By(n);if(window.phim=t,new URLSearchParams(location.search).has("dung"))return Ji("Đã dựng xong cảnh.");let e=await cp(n.rong,n.cao,ec),i=performance.now(),s=-1;for(let r=0;r<t.soKhung;r++){t.ve(r),await e.them(t.cv,r),await Oy();let a=Math.floor((r+1)*100/t.soKhung);if(a!==s){s=a,xi("thanh").style.width=a+"%";let o=(performance.now()-i)/1e3/(r+1)*(t.soKhung-r-1);Ji(`Đang quay ${a}%`,r>45?`Còn khoảng ${zy(o)}`:""),du("tien-do?"+a).catch(()=>{})}}Ji("Đang ghi tệp…"),Gy(await e.xong(),n.ten)}async function Gy(n,t){let e=URL.createObjectURL(n);xi("xem").src=e,document.body.classList.add("xong");let i=xi("tai");i.href=e,i.download=`${t||"nha_xuong"} - thi cong.mp4`;let s=async()=>{try{let r=await du("video",n);if(r.ok)return xi("lai").hidden=!0,Ji("Đã lưu video",await r.text());Ji("Chưa lưu được video",await r.text()||"Đóng tệp video cũ nếu đang mở, rồi bấm Lưu lại.")}catch{Ji("Phần mềm đã đóng nên chưa lưu được video","Bấm Tải về để lưu vào thư mục Tải xuống.")}xi("lai").hidden=!1};xi("lai").onclick=s,await s()}ky().catch(n=>{console.error(n);let t=n?.message||String(n);Ji("Không quay được video",t),document.body.classList.add("loi"),du("loi",t).catch(()=>{})});})();
