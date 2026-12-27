(()=>{/**
 * @license
 * Copyright 2010-2026 Three.js Authors
 * SPDX-License-Identifier: MIT
 */var mp=0,mu=1,gp=2;var Qs=1,xp=2,jr=3,Bi=0,Tn=1,cn=2,er=0,Qr=1,gu=2,xu=3,_u=4,_p=5;var tr=100,vp=101,yp=102,Mp=103,Sp=104,bp=200,Tp=201,wp=202,Ap=203,vu=204,yu=205,Ep=206,Cp=207,Rp=208,Ip=209,Pp=210,Lp=211,Np=212,Dp=213,Up=214,Cc=0,Rc=1,Ic=2,Er=3,Pc=4,Lc=5,Nc=6,Dc=7,Mu=0,Op=1,Fp=2,li=0,Su=1,bu=2,Tu=3,wu=4,Au=5,Eu=6,Cu=7,eu="attached",Bp="detached",Ru=300,ms=301,Cs=302,pa=303,ma=304,Li=1e3,oi=1001,Cr=1002,jt=1003,eo=1004;var ga=1005;var mn=1006,nl=1007;var zi=1008;var $n=1009,Iu=1010,Pu=1011,to=1012,il=1013,Ti=1014,wn=1015,ti=1016,sl=1017,rl=1018,nr=1020,Lu=35902,Nu=35899,Du=1021,Uu=1022,hi=1023,Ni=1026,ki=1027,ol=1028,al=1029,Rs=1030,cl=1031;var ll=1033,xa=33776,_a=33777,va=33778,ya=33779,hl=35840,ul=35841,fl=35842,dl=35843,pl=36196,ml=37492,gl=37496,xl=37488,_l=37489,Ma=37490,vl=37491,yl=37808,Ml=37809,Sl=37810,bl=37811,Tl=37812,wl=37813,Al=37814,El=37815,Cl=37816,Rl=37817,Il=37818,Pl=37819,Ll=37820,Nl=37821,Dl=36492,Ul=36494,Ol=36495,Fl=36283,Bl=36284,Sa=36285,zl=36286;var Ws=2300,Xs=2301,Ac=2302,tu=2303,nu=2400,iu=2401,su=2402,zp=2500;var Ou=0,ba=1,no=2,kp=3200,Fu=3201;var kl=0,Gp=1,gs="",Yt="srgb",Hn="srgb-linear",Do="linear",Kt="srgb";var Ec=7680;var Vp=519,Hp=512,Wp=513,Xp=514,Bu=515,qp=516,Kp=517,zu=518,ku=519,Gu=35044;var Vu="300 es",ai=2e3,Rr=2001;function Y0(i){for(let e=i.length-1;e>=0;--e)if(i[e]>=65535)return!0;return!1}var Z0={Int8Array,Uint8Array,Uint8ClampedArray,Int16Array,Uint16Array,Int32Array,Uint32Array,Float32Array,Float64Array};typeof Float16Array<"u"&&(Z0.Float16Array=Float16Array);function $0(i){return ArrayBuffer.isView(i)&&!(i instanceof DataView)}function Ir(i){return document.createElementNS("http://www.w3.org/1999/xhtml",i)}function Yp(){let i=Ir("canvas");return i.style.display="block",i}var yd={},Pr=null;function Uo(...i){let e="THREE."+i.shift();Pr?Pr("log",e,...i):console.log(e,...i)}function Zp(i){let e=i[0];if(typeof e=="string"&&e.startsWith("TSL:")){let t=i[1];t&&t.isStackTrace?i[0]+=" "+t.getLocation():i[1]='Stack trace not available. Enable "THREE.Node.captureStackTrace" to capture stack traces.'}return i}function ut(...i){i=Zp(i);let e="THREE."+i.shift();if(Pr)Pr("warn",e,...i);else{let t=i[0];t&&t.isStackTrace?console.warn(t.getError(e)):console.warn(e,...i)}}function _t(...i){i=Zp(i);let e="THREE."+i.shift();if(Pr)Pr("error",e,...i);else{let t=i[0];t&&t.isStackTrace?console.error(t.getError(e)):console.error(e,...i)}}function ci(...i){let e=i.join(" ");e in yd||(yd[e]=!0,ut(...i))}function $p(i,e,t){return new Promise(function(n,s){function r(){switch(i.clientWaitSync(e,i.SYNC_FLUSH_COMMANDS_BIT,0)){case i.WAIT_FAILED:s();break;case i.TIMEOUT_EXPIRED:setTimeout(r,t);break;default:n()}}setTimeout(r,t)})}var Jp={[Cc]:Cc,[Ic]:Nc,[Pc]:Pc,[Er]:Lc,[Rc]:Rc,[Nc]:Ic,[Dc]:Dc,[Lc]:Er},Di=class{addEventListener(e,t){this._listeners===void 0&&(this._listeners={});let n=this._listeners;n[e]===void 0&&(n[e]=[]),n[e].indexOf(t)===-1&&n[e].push(t)}hasEventListener(e,t){let n=this._listeners;return n===void 0?!1:n[e]!==void 0&&n[e].indexOf(t)!==-1}removeEventListener(e,t){let n=this._listeners;if(n===void 0)return;let s=n[e];if(s!==void 0){let r=s.indexOf(t);r!==-1&&s.splice(r,1)}}dispatchEvent(e){let t=this._listeners;if(t===void 0)return;let n=t[e.type];if(n!==void 0){e.target=this;let s=n.slice(0);for(let r=0,o=s.length;r<o;r++)s[r].call(this,e);e.target=null}}},On=["00","01","02","03","04","05","06","07","08","09","0a","0b","0c","0d","0e","0f","10","11","12","13","14","15","16","17","18","19","1a","1b","1c","1d","1e","1f","20","21","22","23","24","25","26","27","28","29","2a","2b","2c","2d","2e","2f","30","31","32","33","34","35","36","37","38","39","3a","3b","3c","3d","3e","3f","40","41","42","43","44","45","46","47","48","49","4a","4b","4c","4d","4e","4f","50","51","52","53","54","55","56","57","58","59","5a","5b","5c","5d","5e","5f","60","61","62","63","64","65","66","67","68","69","6a","6b","6c","6d","6e","6f","70","71","72","73","74","75","76","77","78","79","7a","7b","7c","7d","7e","7f","80","81","82","83","84","85","86","87","88","89","8a","8b","8c","8d","8e","8f","90","91","92","93","94","95","96","97","98","99","9a","9b","9c","9d","9e","9f","a0","a1","a2","a3","a4","a5","a6","a7","a8","a9","aa","ab","ac","ad","ae","af","b0","b1","b2","b3","b4","b5","b6","b7","b8","b9","ba","bb","bc","bd","be","bf","c0","c1","c2","c3","c4","c5","c6","c7","c8","c9","ca","cb","cc","cd","ce","cf","d0","d1","d2","d3","d4","d5","d6","d7","d8","d9","da","db","dc","dd","de","df","e0","e1","e2","e3","e4","e5","e6","e7","e8","e9","ea","eb","ec","ed","ee","ef","f0","f1","f2","f3","f4","f5","f6","f7","f8","f9","fa","fb","fc","fd","fe","ff"],Md=1234567,Io=Math.PI/180,qs=180/Math.PI;function wi(){let i=Math.random()*4294967295|0,e=Math.random()*4294967295|0,t=Math.random()*4294967295|0,n=Math.random()*4294967295|0;return(On[i&255]+On[i>>8&255]+On[i>>16&255]+On[i>>24&255]+"-"+On[e&255]+On[e>>8&255]+"-"+On[e>>16&15|64]+On[e>>24&255]+"-"+On[t&63|128]+On[t>>8&255]+"-"+On[t>>16&255]+On[t>>24&255]+On[n&255]+On[n>>8&255]+On[n>>16&255]+On[n>>24&255]).toLowerCase()}function Pt(i,e,t){return Math.max(e,Math.min(t,i))}function Hu(i,e){return(i%e+e)%e}function J0(i,e,t,n,s){return n+(i-e)*(s-n)/(t-e)}function j0(i,e,t){return i!==e?(t-i)/(e-i):0}function Po(i,e,t){return(1-t)*i+t*e}function Q0(i,e,t,n){return Po(i,e,1-Math.exp(-t*n))}function eg(i,e=1){return e-Math.abs(Hu(i,e*2)-e)}function tg(i,e,t){return i<=e?0:i>=t?1:(i=(i-e)/(t-e),i*i*(3-2*i))}function ng(i,e,t){return i<=e?0:i>=t?1:(i=(i-e)/(t-e),i*i*i*(i*(i*6-15)+10))}function ig(i,e){return i+Math.floor(Math.random()*(e-i+1))}function sg(i,e){return i+Math.random()*(e-i)}function rg(i){return i*(.5-Math.random())}function og(i){i!==void 0&&(Md=i);let e=Md+=1831565813;return e=Math.imul(e^e>>>15,e|1),e^=e+Math.imul(e^e>>>7,e|61),((e^e>>>14)>>>0)/4294967296}function ag(i){return i*Io}function cg(i){return i*qs}function lg(i){return i>0&&Number.isInteger(i)&&2**Math.round(Math.log2(i))===i}function hg(i){return Math.pow(2,Math.ceil(Math.log2(i)))}function Ta(i){return Math.pow(2,Math.floor(Math.log2(i)))}function ug(i,e,t,n,s){let r=Math.cos,o=Math.sin,a=r(t/2),c=o(t/2),l=r((e+n)/2),h=o((e+n)/2),f=r((e-n)/2),u=o((e-n)/2),d=r((n-e)/2),p=o((n-e)/2);switch(s){case"XYX":i.set(a*h,c*f,c*u,a*l);break;case"YZY":i.set(c*u,a*h,c*f,a*l);break;case"ZXZ":i.set(c*f,c*u,a*h,a*l);break;case"XZX":i.set(a*h,c*p,c*d,a*l);break;case"YXY":i.set(c*d,a*h,c*p,a*l);break;case"ZYZ":i.set(c*p,c*d,a*h,a*l);break;default:ut("MathUtils: .setQuaternionFromProperEuler() encountered an unknown order: "+s)}}function Gl(i){switch(i.constructor){case Uint32Array:return 4294967295;case Uint16Array:return 65535;case Uint8Array:case Uint8ClampedArray:return 255;case Int32Array:return 2147483647;case Int16Array:return 32767;case Int8Array:return 127;default:return}}function Wu(i,e){if(e.constructor===Float32Array||typeof Float16Array<"u"&&e.constructor===Float16Array)return i;let t=Gl(e);if(t===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.max(i/t,-1)}function Xu(i,e){if(e.constructor===Float32Array||typeof Float16Array<"u"&&e.constructor===Float16Array)return i;let t=Gl(e);if(t===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.round(i*t)}var Vl={DEG2RAD:Io,RAD2DEG:qs,generateUUID:wi,clamp:Pt,euclideanModulo:Hu,mapLinear:J0,inverseLerp:j0,lerp:Po,damp:Q0,pingpong:eg,smoothstep:tg,smootherstep:ng,randInt:ig,randFloat:sg,randFloatSpread:rg,seededRandom:og,degToRad:ag,radToDeg:cg,isPowerOfTwo:lg,ceilPowerOfTwo:hg,floorPowerOfTwo:Ta,setQuaternionFromProperEuler:ug,normalize:Xu,denormalize:Wu},ye=class{static{this.prototype.isVector2=!0}constructor(e=0,t=0){this.x=e,this.y=t}get width(){return this.x}set width(e){this.x=e}get height(){return this.y}set height(e){this.y=e}set(e,t){return this.x=e,this.y=t,this}setScalar(e){return this.x=e,this.y=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;default:throw new Error("THREE.Vector2: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;default:throw new Error("THREE.Vector2: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y)}copy(e){return this.x=e.x,this.y=e.y,this}add(e){return this.x+=e.x,this.y+=e.y,this}addScalar(e){return this.x+=e,this.y+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this}subScalar(e){return this.x-=e,this.y-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this}multiply(e){return this.x*=e.x,this.y*=e.y,this}multiplyScalar(e){return this.x*=e,this.y*=e,this}divide(e){return this.x/=e.x,this.y/=e.y,this}divideScalar(e){return this.multiplyScalar(1/e)}applyMatrix3(e){let t=this.x,n=this.y,s=e.elements;return this.x=s[0]*t+s[3]*n+s[6],this.y=s[1]*t+s[4]*n+s[7],this}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this}clamp(e,t){return this.x=Pt(this.x,e.x,t.x),this.y=Pt(this.y,e.y,t.y),this}clampScalar(e,t){return this.x=Pt(this.x,e,t),this.y=Pt(this.y,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Pt(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this}negate(){return this.x=-this.x,this.y=-this.y,this}dot(e){return this.x*e.x+this.y*e.y}cross(e){return this.x*e.y-this.y*e.x}lengthSq(){return this.x*this.x+this.y*this.y}length(){return Math.sqrt(this.x*this.x+this.y*this.y)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)}normalize(){return this.divideScalar(this.length()||1)}angle(){return Math.atan2(-this.y,-this.x)+Math.PI}angleTo(e){let t=Math.sqrt(this.lengthSq()*e.lengthSq());if(t===0)return Math.PI/2;let n=this.dot(e)/t;return Math.acos(Pt(n,-1,1))}distanceTo(e){return Math.sqrt(this.distanceToSquared(e))}distanceToSquared(e){let t=this.x-e.x,n=this.y-e.y;return t*t+n*n}manhattanDistanceTo(e){return Math.abs(this.x-e.x)+Math.abs(this.y-e.y)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this}equals(e){return e.x===this.x&&e.y===this.y}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this}rotateAround(e,t){let n=Math.cos(t),s=Math.sin(t),r=this.x-e.x,o=this.y-e.y;return this.x=r*n-o*s+e.x,this.y=r*s+o*n+e.y,this}random(){return this.x=Math.random(),this.y=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y}},In=class{constructor(e=0,t=0,n=0,s=1){this.isQuaternion=!0,this._x=e,this._y=t,this._z=n,this._w=s}static slerpFlat(e,t,n,s,r,o,a){let c=n[s+0],l=n[s+1],h=n[s+2],f=n[s+3],u=r[o+0],d=r[o+1],p=r[o+2],_=r[o+3];if(f!==_||c!==u||l!==d||h!==p){let g=c*u+l*d+h*p+f*_;g<0&&(u=-u,d=-d,p=-p,_=-_,g=-g);let m=1-a;if(g<.9995){let v=Math.acos(g),M=Math.sin(v);m=Math.sin(m*v)/M,a=Math.sin(a*v)/M,c=c*m+u*a,l=l*m+d*a,h=h*m+p*a,f=f*m+_*a}else{c=c*m+u*a,l=l*m+d*a,h=h*m+p*a,f=f*m+_*a;let v=1/Math.sqrt(c*c+l*l+h*h+f*f);c*=v,l*=v,h*=v,f*=v}}e[t]=c,e[t+1]=l,e[t+2]=h,e[t+3]=f}static multiplyQuaternionsFlat(e,t,n,s,r,o){let a=n[s],c=n[s+1],l=n[s+2],h=n[s+3],f=r[o],u=r[o+1],d=r[o+2],p=r[o+3];return e[t]=a*p+h*f+c*d-l*u,e[t+1]=c*p+h*u+l*f-a*d,e[t+2]=l*p+h*d+a*u-c*f,e[t+3]=h*p-a*f-c*u-l*d,e}get x(){return this._x}set x(e){this._x=e,this._onChangeCallback()}get y(){return this._y}set y(e){this._y=e,this._onChangeCallback()}get z(){return this._z}set z(e){this._z=e,this._onChangeCallback()}get w(){return this._w}set w(e){this._w=e,this._onChangeCallback()}set(e,t,n,s){return this._x=e,this._y=t,this._z=n,this._w=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._w)}copy(e){return this._x=e.x,this._y=e.y,this._z=e.z,this._w=e.w,this._onChangeCallback(),this}setFromEuler(e,t=!0){let n=e._x,s=e._y,r=e._z,o=e._order,a=Math.cos,c=Math.sin,l=a(n/2),h=a(s/2),f=a(r/2),u=c(n/2),d=c(s/2),p=c(r/2);switch(o){case"XYZ":this._x=u*h*f+l*d*p,this._y=l*d*f-u*h*p,this._z=l*h*p+u*d*f,this._w=l*h*f-u*d*p;break;case"YXZ":this._x=u*h*f+l*d*p,this._y=l*d*f-u*h*p,this._z=l*h*p-u*d*f,this._w=l*h*f+u*d*p;break;case"ZXY":this._x=u*h*f-l*d*p,this._y=l*d*f+u*h*p,this._z=l*h*p+u*d*f,this._w=l*h*f-u*d*p;break;case"ZYX":this._x=u*h*f-l*d*p,this._y=l*d*f+u*h*p,this._z=l*h*p-u*d*f,this._w=l*h*f+u*d*p;break;case"YZX":this._x=u*h*f+l*d*p,this._y=l*d*f+u*h*p,this._z=l*h*p-u*d*f,this._w=l*h*f-u*d*p;break;case"XZY":this._x=u*h*f-l*d*p,this._y=l*d*f-u*h*p,this._z=l*h*p+u*d*f,this._w=l*h*f+u*d*p;break;default:ut("Quaternion: .setFromEuler() encountered an unknown order: "+o)}return t===!0&&this._onChangeCallback(),this}setFromAxisAngle(e,t){let n=t/2,s=Math.sin(n);return this._x=e.x*s,this._y=e.y*s,this._z=e.z*s,this._w=Math.cos(n),this._onChangeCallback(),this}setFromRotationMatrix(e){let t=e.elements,n=t[0],s=t[4],r=t[8],o=t[1],a=t[5],c=t[9],l=t[2],h=t[6],f=t[10],u=n+a+f;if(u>0){let d=.5/Math.sqrt(u+1);this._w=.25/d,this._x=(h-c)*d,this._y=(r-l)*d,this._z=(o-s)*d}else if(n>a&&n>f){let d=2*Math.sqrt(1+n-a-f);this._w=(h-c)/d,this._x=.25*d,this._y=(s+o)/d,this._z=(r+l)/d}else if(a>f){let d=2*Math.sqrt(1+a-n-f);this._w=(r-l)/d,this._x=(s+o)/d,this._y=.25*d,this._z=(c+h)/d}else{let d=2*Math.sqrt(1+f-n-a);this._w=(o-s)/d,this._x=(r+l)/d,this._y=(c+h)/d,this._z=.25*d}return this._onChangeCallback(),this}setFromUnitVectors(e,t){let n=e.dot(t)+1;return n<1e-8?(n=0,Math.abs(e.x)>Math.abs(e.z)?(this._x=-e.y,this._y=e.x,this._z=0,this._w=n):(this._x=0,this._y=-e.z,this._z=e.y,this._w=n)):(this._x=e.y*t.z-e.z*t.y,this._y=e.z*t.x-e.x*t.z,this._z=e.x*t.y-e.y*t.x,this._w=n),this.normalize()}angleTo(e){return 2*Math.acos(Math.abs(Pt(this.dot(e),-1,1)))}rotateTowards(e,t){let n=this.angleTo(e);if(n===0)return this;let s=Math.min(1,t/n);return this.slerp(e,s),this}identity(){return this.set(0,0,0,1)}invert(){return this.conjugate()}conjugate(){return this._x*=-1,this._y*=-1,this._z*=-1,this._onChangeCallback(),this}dot(e){return this._x*e._x+this._y*e._y+this._z*e._z+this._w*e._w}lengthSq(){return this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w}length(){return Math.sqrt(this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w)}normalize(){let e=this.length();return e===0?(this._x=0,this._y=0,this._z=0,this._w=1):(e=1/e,this._x=this._x*e,this._y=this._y*e,this._z=this._z*e,this._w=this._w*e),this._onChangeCallback(),this}multiply(e){return this.multiplyQuaternions(this,e)}premultiply(e){return this.multiplyQuaternions(e,this)}multiplyQuaternions(e,t){let n=e._x,s=e._y,r=e._z,o=e._w,a=t._x,c=t._y,l=t._z,h=t._w;return this._x=n*h+o*a+s*l-r*c,this._y=s*h+o*c+r*a-n*l,this._z=r*h+o*l+n*c-s*a,this._w=o*h-n*a-s*c-r*l,this._onChangeCallback(),this}slerp(e,t){let n=e._x,s=e._y,r=e._z,o=e._w,a=this.dot(e);a<0&&(n=-n,s=-s,r=-r,o=-o,a=-a);let c=1-t;if(a<.9995){let l=Math.acos(a),h=Math.sin(l);c=Math.sin(c*l)/h,t=Math.sin(t*l)/h,this._x=this._x*c+n*t,this._y=this._y*c+s*t,this._z=this._z*c+r*t,this._w=this._w*c+o*t,this._onChangeCallback()}else this._x=this._x*c+n*t,this._y=this._y*c+s*t,this._z=this._z*c+r*t,this._w=this._w*c+o*t,this.normalize();return this}slerpQuaternions(e,t,n){return this.copy(e).slerp(t,n)}random(){let e=2*Math.PI*Math.random(),t=2*Math.PI*Math.random(),n=Math.random(),s=Math.sqrt(1-n),r=Math.sqrt(n);return this.set(s*Math.sin(e),s*Math.cos(e),r*Math.sin(t),r*Math.cos(t))}equals(e){return e._x===this._x&&e._y===this._y&&e._z===this._z&&e._w===this._w}fromArray(e,t=0){return this._x=e[t],this._y=e[t+1],this._z=e[t+2],this._w=e[t+3],this._onChangeCallback(),this}toArray(e=[],t=0){return e[t]=this._x,e[t+1]=this._y,e[t+2]=this._z,e[t+3]=this._w,e}fromBufferAttribute(e,t){return this._x=e.getX(t),this._y=e.getY(t),this._z=e.getZ(t),this._w=e.getW(t),this._onChangeCallback(),this}toJSON(){return this.toArray()}_onChange(e){return this._onChangeCallback=e,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._w}},P=class{static{this.prototype.isVector3=!0}constructor(e=0,t=0,n=0){this.x=e,this.y=t,this.z=n}set(e,t,n){return n===void 0&&(n=this.z),this.x=e,this.y=t,this.z=n,this}setScalar(e){return this.x=e,this.y=e,this.z=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setZ(e){return this.z=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;case 2:this.z=t;break;default:throw new Error("THREE.Vector3: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;case 2:return this.z;default:throw new Error("THREE.Vector3: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y,this.z)}copy(e){return this.x=e.x,this.y=e.y,this.z=e.z,this}add(e){return this.x+=e.x,this.y+=e.y,this.z+=e.z,this}addScalar(e){return this.x+=e,this.y+=e,this.z+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this.z=e.z+t.z,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this.z+=e.z*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this.z-=e.z,this}subScalar(e){return this.x-=e,this.y-=e,this.z-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this.z=e.z-t.z,this}multiply(e){return this.x*=e.x,this.y*=e.y,this.z*=e.z,this}multiplyScalar(e){return this.x*=e,this.y*=e,this.z*=e,this}multiplyVectors(e,t){return this.x=e.x*t.x,this.y=e.y*t.y,this.z=e.z*t.z,this}applyEuler(e){return this.applyQuaternion(Sd.setFromEuler(e))}applyAxisAngle(e,t){return this.applyQuaternion(Sd.setFromAxisAngle(e,t))}applyMatrix3(e){let t=this.x,n=this.y,s=this.z,r=e.elements;return this.x=r[0]*t+r[3]*n+r[6]*s,this.y=r[1]*t+r[4]*n+r[7]*s,this.z=r[2]*t+r[5]*n+r[8]*s,this}applyNormalMatrix(e){return this.applyMatrix3(e).normalize()}applyMatrix4(e){let t=this.x,n=this.y,s=this.z,r=e.elements,o=1/(r[3]*t+r[7]*n+r[11]*s+r[15]);return this.x=(r[0]*t+r[4]*n+r[8]*s+r[12])*o,this.y=(r[1]*t+r[5]*n+r[9]*s+r[13])*o,this.z=(r[2]*t+r[6]*n+r[10]*s+r[14])*o,this}applyQuaternion(e){let t=this.x,n=this.y,s=this.z,r=e.x,o=e.y,a=e.z,c=e.w,l=2*(o*s-a*n),h=2*(a*t-r*s),f=2*(r*n-o*t);return this.x=t+c*l+o*f-a*h,this.y=n+c*h+a*l-r*f,this.z=s+c*f+r*h-o*l,this}project(e){return this.applyMatrix4(e.matrixWorldInverse).applyMatrix4(e.projectionMatrix)}unproject(e){return this.applyMatrix4(e.projectionMatrixInverse).applyMatrix4(e.matrixWorld)}transformDirection(e){let t=this.x,n=this.y,s=this.z,r=e.elements;return this.x=r[0]*t+r[4]*n+r[8]*s,this.y=r[1]*t+r[5]*n+r[9]*s,this.z=r[2]*t+r[6]*n+r[10]*s,this.normalize()}divide(e){return this.x/=e.x,this.y/=e.y,this.z/=e.z,this}divideScalar(e){return this.multiplyScalar(1/e)}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this.z=Math.min(this.z,e.z),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this.z=Math.max(this.z,e.z),this}clamp(e,t){return this.x=Pt(this.x,e.x,t.x),this.y=Pt(this.y,e.y,t.y),this.z=Pt(this.z,e.z,t.z),this}clampScalar(e,t){return this.x=Pt(this.x,e,t),this.y=Pt(this.y,e,t),this.z=Pt(this.z,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Pt(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this}dot(e){return this.x*e.x+this.y*e.y+this.z*e.z}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)}normalize(){return this.divideScalar(this.length()||1)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this.z+=(e.z-this.z)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this.z=e.z+(t.z-e.z)*n,this}cross(e){return this.crossVectors(this,e)}crossVectors(e,t){let n=e.x,s=e.y,r=e.z,o=t.x,a=t.y,c=t.z;return this.x=s*c-r*a,this.y=r*o-n*c,this.z=n*a-s*o,this}projectOnVector(e){let t=e.lengthSq();if(t===0)return this.set(0,0,0);let n=e.dot(this)/t;return this.copy(e).multiplyScalar(n)}projectOnPlane(e){return wh.copy(this).projectOnVector(e),this.sub(wh)}reflect(e){return this.sub(wh.copy(e).multiplyScalar(2*this.dot(e)))}angleTo(e){let t=Math.sqrt(this.lengthSq()*e.lengthSq());if(t===0)return Math.PI/2;let n=this.dot(e)/t;return Math.acos(Pt(n,-1,1))}distanceTo(e){return Math.sqrt(this.distanceToSquared(e))}distanceToSquared(e){let t=this.x-e.x,n=this.y-e.y,s=this.z-e.z;return t*t+n*n+s*s}manhattanDistanceTo(e){return Math.abs(this.x-e.x)+Math.abs(this.y-e.y)+Math.abs(this.z-e.z)}setFromSpherical(e){return this.setFromSphericalCoords(e.radius,e.phi,e.theta)}setFromSphericalCoords(e,t,n){let s=Math.sin(t)*e;return this.x=s*Math.sin(n),this.y=Math.cos(t)*e,this.z=s*Math.cos(n),this}setFromCylindrical(e){return this.setFromCylindricalCoords(e.radius,e.theta,e.y)}setFromCylindricalCoords(e,t,n){return this.x=e*Math.sin(t),this.y=n,this.z=e*Math.cos(t),this}setFromMatrixPosition(e){let t=e.elements;return this.x=t[12],this.y=t[13],this.z=t[14],this}setFromMatrixScale(e){let t=this.setFromMatrixColumn(e,0).length(),n=this.setFromMatrixColumn(e,1).length(),s=this.setFromMatrixColumn(e,2).length();return this.x=t,this.y=n,this.z=s,this}setFromMatrixColumn(e,t){return this.fromArray(e.elements,t*4)}setFromMatrix3Column(e,t){return this.fromArray(e.elements,t*3)}setFromEuler(e){return this.x=e._x,this.y=e._y,this.z=e._z,this}setFromColor(e){return this.x=e.r,this.y=e.g,this.z=e.b,this}equals(e){return e.x===this.x&&e.y===this.y&&e.z===this.z}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this.z=e[t+2],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e[t+2]=this.z,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this.z=e.getZ(t),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this}randomDirection(){let e=Math.random()*Math.PI*2,t=Math.random()*2-1,n=Math.sqrt(1-t*t);return this.x=n*Math.cos(e),this.y=t,this.z=n*Math.sin(e),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z}},wh=new P,Sd=new In,Tt=class{static{this.prototype.isMatrix3=!0}constructor(e,t,n,s,r,o,a,c,l){this.elements=[1,0,0,0,1,0,0,0,1],e!==void 0&&this.set(e,t,n,s,r,o,a,c,l)}set(e,t,n,s,r,o,a,c,l){let h=this.elements;return h[0]=e,h[1]=s,h[2]=a,h[3]=t,h[4]=r,h[5]=c,h[6]=n,h[7]=o,h[8]=l,this}identity(){return this.set(1,0,0,0,1,0,0,0,1),this}copy(e){let t=this.elements,n=e.elements;return t[0]=n[0],t[1]=n[1],t[2]=n[2],t[3]=n[3],t[4]=n[4],t[5]=n[5],t[6]=n[6],t[7]=n[7],t[8]=n[8],this}extractBasis(e,t,n){return e.setFromMatrix3Column(this,0),t.setFromMatrix3Column(this,1),n.setFromMatrix3Column(this,2),this}setFromMatrix4(e){let t=e.elements;return this.set(t[0],t[4],t[8],t[1],t[5],t[9],t[2],t[6],t[10]),this}multiply(e){return this.multiplyMatrices(this,e)}premultiply(e){return this.multiplyMatrices(e,this)}multiplyMatrices(e,t){let n=e.elements,s=t.elements,r=this.elements,o=n[0],a=n[3],c=n[6],l=n[1],h=n[4],f=n[7],u=n[2],d=n[5],p=n[8],_=s[0],g=s[3],m=s[6],v=s[1],M=s[4],y=s[7],A=s[2],S=s[5],x=s[8];return r[0]=o*_+a*v+c*A,r[3]=o*g+a*M+c*S,r[6]=o*m+a*y+c*x,r[1]=l*_+h*v+f*A,r[4]=l*g+h*M+f*S,r[7]=l*m+h*y+f*x,r[2]=u*_+d*v+p*A,r[5]=u*g+d*M+p*S,r[8]=u*m+d*y+p*x,this}multiplyScalar(e){let t=this.elements;return t[0]*=e,t[3]*=e,t[6]*=e,t[1]*=e,t[4]*=e,t[7]*=e,t[2]*=e,t[5]*=e,t[8]*=e,this}determinant(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],c=e[6],l=e[7],h=e[8];return t*o*h-t*a*l-n*r*h+n*a*c+s*r*l-s*o*c}invert(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],c=e[6],l=e[7],h=e[8],f=h*o-a*l,u=a*c-h*r,d=l*r-o*c,p=t*f+n*u+s*d;if(p===0)return this.set(0,0,0,0,0,0,0,0,0);let _=1/p;return e[0]=f*_,e[1]=(s*l-h*n)*_,e[2]=(a*n-s*o)*_,e[3]=u*_,e[4]=(h*t-s*c)*_,e[5]=(s*r-a*t)*_,e[6]=d*_,e[7]=(n*c-l*t)*_,e[8]=(o*t-n*r)*_,this}transpose(){let e,t=this.elements;return e=t[1],t[1]=t[3],t[3]=e,e=t[2],t[2]=t[6],t[6]=e,e=t[5],t[5]=t[7],t[7]=e,this}getNormalMatrix(e){return this.setFromMatrix4(e).invert().transpose()}transposeIntoArray(e){let t=this.elements;return e[0]=t[0],e[1]=t[3],e[2]=t[6],e[3]=t[1],e[4]=t[4],e[5]=t[7],e[6]=t[2],e[7]=t[5],e[8]=t[8],this}setUvTransform(e,t,n,s,r,o,a){let c=Math.cos(r),l=Math.sin(r);return this.set(n*c,n*l,-n*(c*o+l*a)+o+e,-s*l,s*c,-s*(-l*o+c*a)+a+t,0,0,1),this}scale(e,t){return ci("Matrix3: .scale() is deprecated. Use .makeScale() instead."),this.premultiply(Ah.makeScale(e,t)),this}rotate(e){return ci("Matrix3: .rotate() is deprecated. Use .makeRotation() instead."),this.premultiply(Ah.makeRotation(-e)),this}translate(e,t){return ci("Matrix3: .translate() is deprecated. Use .makeTranslation() instead."),this.premultiply(Ah.makeTranslation(e,t)),this}makeTranslation(e,t){return e.isVector2?this.set(1,0,e.x,0,1,e.y,0,0,1):this.set(1,0,e,0,1,t,0,0,1),this}makeRotation(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,-n,0,n,t,0,0,0,1),this}makeScale(e,t){return this.set(e,0,0,0,t,0,0,0,1),this}equals(e){let t=this.elements,n=e.elements;for(let s=0;s<9;s++)if(t[s]!==n[s])return!1;return!0}fromArray(e,t=0){for(let n=0;n<9;n++)this.elements[n]=e[n+t];return this}toArray(e=[],t=0){let n=this.elements;return e[t]=n[0],e[t+1]=n[1],e[t+2]=n[2],e[t+3]=n[3],e[t+4]=n[4],e[t+5]=n[5],e[t+6]=n[6],e[t+7]=n[7],e[t+8]=n[8],e}clone(){return new this.constructor().fromArray(this.elements)}},Ah=new Tt,bd=new Tt().set(.4123908,.3575843,.1804808,.212639,.7151687,.0721923,.0193308,.1191948,.9505322),Td=new Tt().set(3.2409699,-1.5373832,-.4986108,-.9692436,1.8759675,.0415551,.0556301,-.203977,1.0569715);function fg(){let i={enabled:!0,workingColorSpace:Hn,spaces:{},convert:function(s,r,o){return this.enabled===!1||r===o||!r||!o||(this.spaces[r].transfer===Kt&&(s.r=rs(s.r),s.g=rs(s.g),s.b=rs(s.b)),this.spaces[r].primaries!==this.spaces[o].primaries&&(s.applyMatrix3(this.spaces[r].toXYZ),s.applyMatrix3(this.spaces[o].fromXYZ)),this.spaces[o].transfer===Kt&&(s.r=Ar(s.r),s.g=Ar(s.g),s.b=Ar(s.b))),s},workingToColorSpace:function(s,r){return this.convert(s,this.workingColorSpace,r)},colorSpaceToWorking:function(s,r){return this.convert(s,r,this.workingColorSpace)},getPrimaries:function(s){return this.spaces[s].primaries},getTransfer:function(s){return s===gs?Do:this.spaces[s].transfer},getToneMappingMode:function(s){return this.spaces[s].outputColorSpaceConfig.toneMappingMode||"standard"},getLuminanceCoefficients:function(s,r=this.workingColorSpace){return s.fromArray(this.spaces[r].luminanceCoefficients)},define:function(s){Object.assign(this.spaces,s)},_getMatrix:function(s,r,o){return s.copy(this.spaces[o].fromXYZ).multiply(this.spaces[r].toXYZ)},_getDrawingBufferColorSpace:function(s){return this.spaces[s].outputColorSpaceConfig.drawingBufferColorSpace},_getUnpackColorSpace:function(s=this.workingColorSpace){return this.spaces[s].workingColorSpaceConfig.unpackColorSpace}},e=[.64,.33,.3,.6,.15,.06],t=[.2126,.7152,.0722],n=[.3127,.329];return i.define({[Hn]:{primaries:e,whitePoint:n,transfer:Do,toXYZ:bd,fromXYZ:Td,luminanceCoefficients:t,workingColorSpaceConfig:{unpackColorSpace:Yt},outputColorSpaceConfig:{drawingBufferColorSpace:Yt}},[Yt]:{primaries:e,whitePoint:n,transfer:Kt,toXYZ:bd,fromXYZ:Td,luminanceCoefficients:t,outputColorSpaceConfig:{drawingBufferColorSpace:Yt}}}),i}var Dt=fg();function rs(i){return i<.04045?i*.0773993808:Math.pow(i*.9478672986+.0521327014,2.4)}function Ar(i){return i<.0031308?i*12.92:1.055*Math.pow(i,.41666)-.055}var fr,Uc=class{static getDataURL(e,t="image/png"){if(/^data:/i.test(e.src)||typeof HTMLCanvasElement>"u")return e.src;let n;if(e instanceof HTMLCanvasElement)n=e;else{fr===void 0&&(fr=Ir("canvas")),fr.width=e.width,fr.height=e.height;let s=fr.getContext("2d");e instanceof ImageData?s.putImageData(e,0,0):s.drawImage(e,0,0,e.width,e.height),n=fr}return n.toDataURL(t)}static sRGBToLinear(e){if(typeof HTMLImageElement<"u"&&e instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&e instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&e instanceof ImageBitmap){let t=Ir("canvas");t.width=e.width,t.height=e.height;let n=t.getContext("2d");n.drawImage(e,0,0,e.width,e.height);let s=n.getImageData(0,0,e.width,e.height),r=s.data;for(let o=0;o<r.length;o++)r[o]=rs(r[o]/255)*255;return n.putImageData(s,0,0),t}else if(e.data){let t=e.data.slice(0);for(let n=0;n<t.length;n++)t instanceof Uint8Array||t instanceof Uint8ClampedArray?t[n]=Math.floor(rs(t[n]/255)*255):t[n]=rs(t[n]);return{data:t,width:e.width,height:e.height}}else return ut("ImageUtils.sRGBToLinear(): Unsupported image type. No color space conversion applied."),e}},dg=0,Lr=class{constructor(e=null){this.isTextureSource=!0,Object.defineProperty(this,"id",{value:dg++}),this.uuid=wi(),this.data=e,this.dataReady=!0,this.version=0}getSize(e){let t=this.data;return typeof HTMLVideoElement<"u"&&t instanceof HTMLVideoElement?e.set(t.videoWidth,t.videoHeight,0):typeof VideoFrame<"u"&&t instanceof VideoFrame?e.set(t.displayWidth,t.displayHeight,0):t!==null?e.set(t.width||0,t.height||0,t.depth||0):e.set(0,0,0),e}set needsUpdate(e){e===!0&&this.version++}toJSON(e){let t=e===void 0||typeof e=="string";if(!t&&e.images[this.uuid]!==void 0)return e.images[this.uuid];let n={uuid:this.uuid,url:""},s=this.data;if(s!==null){let r;if(Array.isArray(s)){r=[];for(let o=0,a=s.length;o<a;o++)s[o].isDataTexture?r.push(Eh(s[o].image)):r.push(Eh(s[o]))}else r=Eh(s);n.url=r}return t||(e.images[this.uuid]=n),n}};function Eh(i){return typeof HTMLImageElement<"u"&&i instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&i instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&i instanceof ImageBitmap?Uc.getDataURL(i):i.data?{data:Array.from(i.data),width:i.width,height:i.height,type:i.data.constructor.name}:(ut("Texture: Unable to serialize Texture."),{})}var pg=0,Ch=new P,gn=class i extends Di{constructor(e=i.DEFAULT_IMAGE,t=i.DEFAULT_MAPPING,n=oi,s=oi,r=mn,o=zi,a=hi,c=$n,l=i.DEFAULT_ANISOTROPY,h=gs){super(),this.isTexture=!0,Object.defineProperty(this,"id",{value:pg++}),this.uuid=wi(),this.name="",this.source=new Lr(e),this.mipmaps=[],this.mapping=t,this.channel=0,this.wrapS=n,this.wrapT=s,this.magFilter=r,this.minFilter=o,this.anisotropy=l,this.format=a,this.internalFormat=null,this.type=c,this.offset=new ye(0,0),this.repeat=new ye(1,1),this.center=new ye(0,0),this.rotation=0,this.matrixAutoUpdate=!0,this.matrix=new Tt,this.generateMipmaps=!0,this.mipmapsAutoUpdate=!0,this.premultiplyAlpha=!1,this.flipY=!0,this.unpackAlignment=4,this.colorSpace=h,this.userData={},this.updateRanges=[],this.version=0,this.onUpdate=null,this.renderTarget=null,this.isRenderTargetTexture=!1,this.isArrayTexture=!!(e&&e.depth&&e.depth>1),this.pmremVersion=0,this.isPMREMTexture=!1,this.normalized=!1}get width(){return this.source.getSize(Ch).x}get height(){return this.source.getSize(Ch).y}get depth(){return this.source.getSize(Ch).z}get image(){return this.source.data}set image(e){this.source.data=e}updateMatrix(){this.matrix.setUvTransform(this.offset.x,this.offset.y,this.repeat.x,this.repeat.y,this.rotation,this.center.x,this.center.y)}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}clone(){return new this.constructor().copy(this)}copy(e){return this.name=e.name,this.source=e.source,this.mipmaps=e.mipmaps.slice(0),this.mapping=e.mapping,this.channel=e.channel,this.wrapS=e.wrapS,this.wrapT=e.wrapT,this.magFilter=e.magFilter,this.minFilter=e.minFilter,this.anisotropy=e.anisotropy,this.format=e.format,this.internalFormat=e.internalFormat,this.type=e.type,this.normalized=e.normalized,this.offset.copy(e.offset),this.repeat.copy(e.repeat),this.center.copy(e.center),this.rotation=e.rotation,this.matrixAutoUpdate=e.matrixAutoUpdate,this.matrix.copy(e.matrix),this.generateMipmaps=e.generateMipmaps,this.mipmapsAutoUpdate=e.mipmapsAutoUpdate,this.premultiplyAlpha=e.premultiplyAlpha,this.flipY=e.flipY,this.unpackAlignment=e.unpackAlignment,this.colorSpace=e.colorSpace,this.renderTarget=e.renderTarget,this.isRenderTargetTexture=e.isRenderTargetTexture,this.isPMREMTexture=e.isPMREMTexture,this.isArrayTexture=e.isArrayTexture,this.userData=JSON.parse(JSON.stringify(e.userData)),this.needsUpdate=!0,this}setValues(e){for(let t in e){let n=e[t];if(n===void 0){ut(`Texture.setValues(): parameter '${t}' has value of undefined.`);continue}let s=this[t];if(s===void 0){ut(`Texture.setValues(): property '${t}' does not exist.`);continue}s&&n&&s.isVector2&&n.isVector2||s&&n&&s.isVector3&&n.isVector3||s&&n&&s.isMatrix3&&n.isMatrix3?s.copy(n):this[t]=n}}toJSON(e){let t=e===void 0||typeof e=="string";if(!t&&e.textures[this.uuid]!==void 0)return e.textures[this.uuid];let n={metadata:{version:4.7,type:"Texture",generator:"Texture.toJSON"},uuid:this.uuid,name:this.name,image:this.source.toJSON(e).uuid,mapping:this.mapping,channel:this.channel,repeat:[this.repeat.x,this.repeat.y],offset:[this.offset.x,this.offset.y],center:[this.center.x,this.center.y],rotation:this.rotation,wrap:[this.wrapS,this.wrapT],format:this.format,internalFormat:this.internalFormat,type:this.type,normalized:this.normalized,colorSpace:this.colorSpace,minFilter:this.minFilter,magFilter:this.magFilter,anisotropy:this.anisotropy,flipY:this.flipY,generateMipmaps:this.generateMipmaps,mipmapsAutoUpdate:this.mipmapsAutoUpdate,premultiplyAlpha:this.premultiplyAlpha,unpackAlignment:this.unpackAlignment};return Object.keys(this.userData).length>0&&(n.userData=this.userData),t||(e.textures[this.uuid]=n),n}dispose(){this.dispatchEvent({type:"dispose"})}transformUv(e){if(this.mapping!==Ru)return e;if(e.applyMatrix3(this.matrix),e.x<0||e.x>1)switch(this.wrapS){case Li:e.x=e.x-Math.floor(e.x);break;case oi:e.x=e.x<0?0:1;break;case Cr:Math.abs(Math.floor(e.x)%2)===1?e.x=Math.ceil(e.x)-e.x:e.x=e.x-Math.floor(e.x);break}if(e.y<0||e.y>1)switch(this.wrapT){case Li:e.y=e.y-Math.floor(e.y);break;case oi:e.y=e.y<0?0:1;break;case Cr:Math.abs(Math.floor(e.y)%2)===1?e.y=Math.ceil(e.y)-e.y:e.y=e.y-Math.floor(e.y);break}return this.flipY&&(e.y=1-e.y),e}set needsUpdate(e){e===!0&&(this.version++,this.source.needsUpdate=!0)}set needsPMREMUpdate(e){e===!0&&this.pmremVersion++}};gn.DEFAULT_IMAGE=null;gn.DEFAULT_MAPPING=Ru;gn.DEFAULT_ANISOTROPY=1;var Bt=class{static{this.prototype.isVector4=!0}constructor(e=0,t=0,n=0,s=1){this.x=e,this.y=t,this.z=n,this.w=s}get width(){return this.z}set width(e){this.z=e}get height(){return this.w}set height(e){this.w=e}set(e,t,n,s){return this.x=e,this.y=t,this.z=n,this.w=s,this}setScalar(e){return this.x=e,this.y=e,this.z=e,this.w=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setZ(e){return this.z=e,this}setW(e){return this.w=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;case 2:this.z=t;break;case 3:this.w=t;break;default:throw new Error("THREE.Vector4: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;case 2:return this.z;case 3:return this.w;default:throw new Error("THREE.Vector4: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y,this.z,this.w)}copy(e){return this.x=e.x,this.y=e.y,this.z=e.z,this.w=e.w!==void 0?e.w:1,this}add(e){return this.x+=e.x,this.y+=e.y,this.z+=e.z,this.w+=e.w,this}addScalar(e){return this.x+=e,this.y+=e,this.z+=e,this.w+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this.z=e.z+t.z,this.w=e.w+t.w,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this.z+=e.z*t,this.w+=e.w*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this.z-=e.z,this.w-=e.w,this}subScalar(e){return this.x-=e,this.y-=e,this.z-=e,this.w-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this.z=e.z-t.z,this.w=e.w-t.w,this}multiply(e){return this.x*=e.x,this.y*=e.y,this.z*=e.z,this.w*=e.w,this}multiplyScalar(e){return this.x*=e,this.y*=e,this.z*=e,this.w*=e,this}applyMatrix4(e){let t=this.x,n=this.y,s=this.z,r=this.w,o=e.elements;return this.x=o[0]*t+o[4]*n+o[8]*s+o[12]*r,this.y=o[1]*t+o[5]*n+o[9]*s+o[13]*r,this.z=o[2]*t+o[6]*n+o[10]*s+o[14]*r,this.w=o[3]*t+o[7]*n+o[11]*s+o[15]*r,this}divide(e){return this.x/=e.x,this.y/=e.y,this.z/=e.z,this.w/=e.w,this}divideScalar(e){return this.multiplyScalar(1/e)}setAxisAngleFromQuaternion(e){let t=Pt(e.w,-1,1);this.w=2*Math.acos(t);let n=Math.sqrt(1-t*t);return n<1e-4?(this.x=1,this.y=0,this.z=0):(this.x=e.x/n,this.y=e.y/n,this.z=e.z/n),this}setAxisAngleFromRotationMatrix(e){let t,n,s,r,c=e.elements,l=c[0],h=c[4],f=c[8],u=c[1],d=c[5],p=c[9],_=c[2],g=c[6],m=c[10];if(Math.abs(h-u)<.01&&Math.abs(f-_)<.01&&Math.abs(p-g)<.01){if(Math.abs(h+u)<.1&&Math.abs(f+_)<.1&&Math.abs(p+g)<.1&&Math.abs(l+d+m-3)<.1)return this.set(1,0,0,0),this;t=Math.PI;let M=(l+1)/2,y=(d+1)/2,A=(m+1)/2,S=(h+u)/4,x=(f+_)/4,b=(p+g)/4;return M>y&&M>A?M<.01?(n=0,s=.707106781,r=.707106781):(n=Math.sqrt(M),s=S/n,r=x/n):y>A?y<.01?(n=.707106781,s=0,r=.707106781):(s=Math.sqrt(y),n=S/s,r=b/s):A<.01?(n=.707106781,s=.707106781,r=0):(r=Math.sqrt(A),n=x/r,s=b/r),this.set(n,s,r,t),this}let v=Math.sqrt((g-p)*(g-p)+(f-_)*(f-_)+(u-h)*(u-h));return Math.abs(v)<.001&&(v=1),this.x=(g-p)/v,this.y=(f-_)/v,this.z=(u-h)/v,this.w=Math.acos((l+d+m-1)/2),this}setFromMatrixPosition(e){let t=e.elements;return this.x=t[12],this.y=t[13],this.z=t[14],this.w=t[15],this}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this.z=Math.min(this.z,e.z),this.w=Math.min(this.w,e.w),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this.z=Math.max(this.z,e.z),this.w=Math.max(this.w,e.w),this}clamp(e,t){return this.x=Pt(this.x,e.x,t.x),this.y=Pt(this.y,e.y,t.y),this.z=Pt(this.z,e.z,t.z),this.w=Pt(this.w,e.w,t.w),this}clampScalar(e,t){return this.x=Pt(this.x,e,t),this.y=Pt(this.y,e,t),this.z=Pt(this.z,e,t),this.w=Pt(this.w,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Pt(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this.w=Math.floor(this.w),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this.w=Math.ceil(this.w),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this.w=Math.round(this.w),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this.w=Math.trunc(this.w),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this.w=-this.w,this}dot(e){return this.x*e.x+this.y*e.y+this.z*e.z+this.w*e.w}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)+Math.abs(this.w)}normalize(){return this.divideScalar(this.length()||1)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this.z+=(e.z-this.z)*t,this.w+=(e.w-this.w)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this.z=e.z+(t.z-e.z)*n,this.w=e.w+(t.w-e.w)*n,this}equals(e){return e.x===this.x&&e.y===this.y&&e.z===this.z&&e.w===this.w}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this.z=e[t+2],this.w=e[t+3],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e[t+2]=this.z,e[t+3]=this.w,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this.z=e.getZ(t),this.w=e.getW(t),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this.w=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z,yield this.w}},Oc=class extends Di{constructor(e=1,t=1,n={}){super(),n=Object.assign({generateMipmaps:!1,internalFormat:null,minFilter:mn,depthBuffer:!0,stencilBuffer:!1,resolveColorBuffer:!0,resolveDepthBuffer:!0,resolveStencilBuffer:!0,storeMultisampledColorBuffer:!0,storeMultisampledDepthBuffer:!0,storeMultisampledStencilBuffer:!0,depthTexture:null,samples:0,count:1,depth:1,multiview:!1,useArrayDepthTexture:!1},n),this.isRenderTarget=!0,this.width=e,this.height=t,this.depth=n.depth,this.scissor=new Bt(0,0,e,t),this.scissorTest=!1,this.viewport=new Bt(0,0,e,t),this.textures=[];let s=n.count;for(let r=0;r<s;r++)this.textures[r]=new gn({width:e,height:t,depth:n.depth}),this.textures[r].isRenderTargetTexture=!0,this.textures[r].renderTarget=this;this._setTextureOptions(n),this.depthBuffer=n.depthBuffer,this.stencilBuffer=n.stencilBuffer,this.resolveColorBuffer=n.resolveColorBuffer,this.resolveDepthBuffer=n.resolveDepthBuffer,this.resolveStencilBuffer=n.resolveStencilBuffer,this.storeMultisampledColorBuffer=n.storeMultisampledColorBuffer,this.storeMultisampledDepthBuffer=n.storeMultisampledDepthBuffer,this.storeMultisampledStencilBuffer=n.storeMultisampledStencilBuffer,this._depthTexture=null,this.depthTexture=n.depthTexture,this.samples=n.samples,this.multiview=n.multiview,this.useArrayDepthTexture=n.useArrayDepthTexture}_setTextureOptions(e={}){let t={minFilter:mn,generateMipmaps:!1,flipY:!1,internalFormat:null};e.mapping!==void 0&&(t.mapping=e.mapping),e.wrapS!==void 0&&(t.wrapS=e.wrapS),e.wrapT!==void 0&&(t.wrapT=e.wrapT),e.wrapR!==void 0&&(t.wrapR=e.wrapR),e.magFilter!==void 0&&(t.magFilter=e.magFilter),e.minFilter!==void 0&&(t.minFilter=e.minFilter),e.format!==void 0&&(t.format=e.format),e.type!==void 0&&(t.type=e.type),e.anisotropy!==void 0&&(t.anisotropy=e.anisotropy),e.colorSpace!==void 0&&(t.colorSpace=e.colorSpace),e.flipY!==void 0&&(t.flipY=e.flipY),e.generateMipmaps!==void 0&&(t.generateMipmaps=e.generateMipmaps),e.mipmapsAutoUpdate!==void 0&&(t.mipmapsAutoUpdate=e.mipmapsAutoUpdate),e.internalFormat!==void 0&&(t.internalFormat=e.internalFormat);for(let n=0;n<this.textures.length;n++)this.textures[n].setValues(t)}get texture(){return this.textures[0]}set texture(e){this.textures[0]=e}set depthTexture(e){this._depthTexture!==null&&this._depthTexture.renderTarget===this&&(this._depthTexture.renderTarget=null),e!==null&&e.renderTarget===null&&(e.renderTarget=this),this._depthTexture=e}get depthTexture(){return this._depthTexture}setSize(e,t,n=1){if(this.width!==e||this.height!==t||this.depth!==n){this.width=e,this.height=t,this.depth=n;for(let r=0,o=this.textures.length;r<o;r++){let a=this.textures[r],c=a.images?a.images[0]:a.image;c.width=e,c.height=t,c.depth=n,a.isData3DTexture!==!0&&(a.isArrayTexture=c.depth>1)}let s=this._depthTexture;this.textures.length===0&&s!==null&&s.renderTarget===this&&(s.image.width=e,s.image.height=t,s.image.depth=n),this.dispose()}this.viewport.set(0,0,e,t),this.scissor.set(0,0,e,t)}clone(){return new this.constructor().copy(this)}copy(e){this.width=e.width,this.height=e.height,this.depth=e.depth,this.scissor.copy(e.scissor),this.scissorTest=e.scissorTest,this.viewport.copy(e.viewport),this.textures.length=0;for(let t=0,n=e.textures.length;t<n;t++){this.textures[t]=e.textures[t].clone(),this.textures[t].isRenderTargetTexture=!0,this.textures[t].renderTarget=this;let s=Object.assign({},e.textures[t].image);this.textures[t].source=new Lr(s)}if(this.depthBuffer=e.depthBuffer,this.stencilBuffer=e.stencilBuffer,this.resolveColorBuffer=e.resolveColorBuffer,this.resolveDepthBuffer=e.resolveDepthBuffer,this.resolveStencilBuffer=e.resolveStencilBuffer,this.storeMultisampledColorBuffer=e.storeMultisampledColorBuffer,this.storeMultisampledDepthBuffer=e.storeMultisampledDepthBuffer,this.storeMultisampledStencilBuffer=e.storeMultisampledStencilBuffer,e.depthTexture!==null)if(e.depthTexture.renderTarget===e){let t=e.depthTexture.clone();t.renderTarget=null,this.depthTexture=t}else this.depthTexture=e.depthTexture;else this.depthTexture=null;return this.samples=e.samples,this.multiview=e.multiview,this.useArrayDepthTexture=e.useArrayDepthTexture,this}dispose(){this.dispatchEvent({type:"dispose"})}},xn=class extends Oc{constructor(e=1,t=1,n={}){super(e,t,n),this.isWebGLRenderTarget=!0}},Oo=class extends gn{constructor(e=null,t=1,n=1,s=1){super(null),this.isDataArrayTexture=!0,this.image={data:e,width:t,height:n,depth:s},this.magFilter=jt,this.minFilter=jt,this.wrapR=oi,this.generateMipmaps=!1,this.flipY=!1,this.unpackAlignment=1,this.layerUpdates=new Set}copy(e){return super.copy(e),this.wrapR=e.wrapR,this}addLayerUpdate(e){this.layerUpdates.add(e)}clearLayerUpdates(){this.layerUpdates.clear()}};var Fc=class extends gn{constructor(e=null,t=1,n=1,s=1){super(null),this.isData3DTexture=!0,this.image={data:e,width:t,height:n,depth:s},this.magFilter=jt,this.minFilter=jt,this.wrapR=oi,this.generateMipmaps=!1,this.flipY=!1,this.unpackAlignment=1}copy(e){return super.copy(e),this.wrapR=e.wrapR,this}};var rt=class i{static{this.prototype.isMatrix4=!0}constructor(e,t,n,s,r,o,a,c,l,h,f,u,d,p,_,g){this.elements=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],e!==void 0&&this.set(e,t,n,s,r,o,a,c,l,h,f,u,d,p,_,g)}set(e,t,n,s,r,o,a,c,l,h,f,u,d,p,_,g){let m=this.elements;return m[0]=e,m[4]=t,m[8]=n,m[12]=s,m[1]=r,m[5]=o,m[9]=a,m[13]=c,m[2]=l,m[6]=h,m[10]=f,m[14]=u,m[3]=d,m[7]=p,m[11]=_,m[15]=g,this}identity(){return this.set(1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1),this}clone(){return new i().fromArray(this.elements)}copy(e){let t=this.elements,n=e.elements;return t[0]=n[0],t[1]=n[1],t[2]=n[2],t[3]=n[3],t[4]=n[4],t[5]=n[5],t[6]=n[6],t[7]=n[7],t[8]=n[8],t[9]=n[9],t[10]=n[10],t[11]=n[11],t[12]=n[12],t[13]=n[13],t[14]=n[14],t[15]=n[15],this}copyPosition(e){let t=this.elements,n=e.elements;return t[12]=n[12],t[13]=n[13],t[14]=n[14],this}setFromMatrix3(e){let t=e.elements;return this.set(t[0],t[3],t[6],0,t[1],t[4],t[7],0,t[2],t[5],t[8],0,0,0,0,1),this}extractBasis(e,t,n){return this.determinantAffine()===0?(e.set(1,0,0),t.set(0,1,0),n.set(0,0,1),this):(e.setFromMatrixColumn(this,0),t.setFromMatrixColumn(this,1),n.setFromMatrixColumn(this,2),this)}makeBasis(e,t,n){return this.set(e.x,t.x,n.x,0,e.y,t.y,n.y,0,e.z,t.z,n.z,0,0,0,0,1),this}extractRotation(e){if(e.determinantAffine()===0)return this.identity();let t=this.elements,n=e.elements,s=1/dr.setFromMatrixColumn(e,0).length(),r=1/dr.setFromMatrixColumn(e,1).length(),o=1/dr.setFromMatrixColumn(e,2).length();return t[0]=n[0]*s,t[1]=n[1]*s,t[2]=n[2]*s,t[3]=0,t[4]=n[4]*r,t[5]=n[5]*r,t[6]=n[6]*r,t[7]=0,t[8]=n[8]*o,t[9]=n[9]*o,t[10]=n[10]*o,t[11]=0,t[12]=0,t[13]=0,t[14]=0,t[15]=1,this}makeRotationFromEuler(e){let t=this.elements,n=e.x,s=e.y,r=e.z,o=Math.cos(n),a=Math.sin(n),c=Math.cos(s),l=Math.sin(s),h=Math.cos(r),f=Math.sin(r);if(e.order==="XYZ"){let u=o*h,d=o*f,p=a*h,_=a*f;t[0]=c*h,t[4]=-c*f,t[8]=l,t[1]=d+p*l,t[5]=u-_*l,t[9]=-a*c,t[2]=_-u*l,t[6]=p+d*l,t[10]=o*c}else if(e.order==="YXZ"){let u=c*h,d=c*f,p=l*h,_=l*f;t[0]=u+_*a,t[4]=p*a-d,t[8]=o*l,t[1]=o*f,t[5]=o*h,t[9]=-a,t[2]=d*a-p,t[6]=_+u*a,t[10]=o*c}else if(e.order==="ZXY"){let u=c*h,d=c*f,p=l*h,_=l*f;t[0]=u-_*a,t[4]=-o*f,t[8]=p+d*a,t[1]=d+p*a,t[5]=o*h,t[9]=_-u*a,t[2]=-o*l,t[6]=a,t[10]=o*c}else if(e.order==="ZYX"){let u=o*h,d=o*f,p=a*h,_=a*f;t[0]=c*h,t[4]=p*l-d,t[8]=u*l+_,t[1]=c*f,t[5]=_*l+u,t[9]=d*l-p,t[2]=-l,t[6]=a*c,t[10]=o*c}else if(e.order==="YZX"){let u=o*c,d=o*l,p=a*c,_=a*l;t[0]=c*h,t[4]=_-u*f,t[8]=p*f+d,t[1]=f,t[5]=o*h,t[9]=-a*h,t[2]=-l*h,t[6]=d*f+p,t[10]=u-_*f}else if(e.order==="XZY"){let u=o*c,d=o*l,p=a*c,_=a*l;t[0]=c*h,t[4]=-f,t[8]=l*h,t[1]=u*f+_,t[5]=o*h,t[9]=d*f-p,t[2]=p*f-d,t[6]=a*h,t[10]=_*f+u}return t[3]=0,t[7]=0,t[11]=0,t[12]=0,t[13]=0,t[14]=0,t[15]=1,this}makeRotationFromQuaternion(e){return this.compose(mg,e,gg)}lookAt(e,t,n){let s=this.elements;return Jn.subVectors(e,t),Jn.lengthSq()===0&&(Jn.z=1),Jn.normalize(),Ms.crossVectors(n,Jn),Ms.lengthSq()===0&&(Math.abs(n.z)===1?Jn.x+=1e-4:Jn.z+=1e-4,Jn.normalize(),Ms.crossVectors(n,Jn)),Ms.normalize(),Ya.crossVectors(Jn,Ms),s[0]=Ms.x,s[4]=Ya.x,s[8]=Jn.x,s[1]=Ms.y,s[5]=Ya.y,s[9]=Jn.y,s[2]=Ms.z,s[6]=Ya.z,s[10]=Jn.z,this}multiply(e){return this.multiplyMatrices(this,e)}premultiply(e){return this.multiplyMatrices(e,this)}multiplyMatrices(e,t){let n=e.elements,s=t.elements,r=this.elements,o=n[0],a=n[4],c=n[8],l=n[12],h=n[1],f=n[5],u=n[9],d=n[13],p=n[2],_=n[6],g=n[10],m=n[14],v=n[3],M=n[7],y=n[11],A=n[15],S=s[0],x=s[4],b=s[8],I=s[12],R=s[1],L=s[5],B=s[9],U=s[13],G=s[2],W=s[6],Q=s[10],k=s[14],J=s[3],j=s[7],re=s[11],Z=s[15];return r[0]=o*S+a*R+c*G+l*J,r[4]=o*x+a*L+c*W+l*j,r[8]=o*b+a*B+c*Q+l*re,r[12]=o*I+a*U+c*k+l*Z,r[1]=h*S+f*R+u*G+d*J,r[5]=h*x+f*L+u*W+d*j,r[9]=h*b+f*B+u*Q+d*re,r[13]=h*I+f*U+u*k+d*Z,r[2]=p*S+_*R+g*G+m*J,r[6]=p*x+_*L+g*W+m*j,r[10]=p*b+_*B+g*Q+m*re,r[14]=p*I+_*U+g*k+m*Z,r[3]=v*S+M*R+y*G+A*J,r[7]=v*x+M*L+y*W+A*j,r[11]=v*b+M*B+y*Q+A*re,r[15]=v*I+M*U+y*k+A*Z,this}multiplyScalar(e){let t=this.elements;return t[0]*=e,t[4]*=e,t[8]*=e,t[12]*=e,t[1]*=e,t[5]*=e,t[9]*=e,t[13]*=e,t[2]*=e,t[6]*=e,t[10]*=e,t[14]*=e,t[3]*=e,t[7]*=e,t[11]*=e,t[15]*=e,this}determinant(){let e=this.elements,t=e[0],n=e[4],s=e[8],r=e[12],o=e[1],a=e[5],c=e[9],l=e[13],h=e[2],f=e[6],u=e[10],d=e[14],p=e[3],_=e[7],g=e[11],m=e[15],v=c*d-l*u,M=a*d-l*f,y=a*u-c*f,A=o*d-l*h,S=o*u-c*h,x=o*f-a*h;return t*(_*v-g*M+m*y)-n*(p*v-g*A+m*S)+s*(p*M-_*A+m*x)-r*(p*y-_*S+g*x)}determinantAffine(){let e=this.elements,t=e[0],n=e[4],s=e[8],r=e[1],o=e[5],a=e[9],c=e[2],l=e[6],h=e[10];return t*(o*h-a*l)-n*(r*h-a*c)+s*(r*l-o*c)}transpose(){let e=this.elements,t;return t=e[1],e[1]=e[4],e[4]=t,t=e[2],e[2]=e[8],e[8]=t,t=e[6],e[6]=e[9],e[9]=t,t=e[3],e[3]=e[12],e[12]=t,t=e[7],e[7]=e[13],e[13]=t,t=e[11],e[11]=e[14],e[14]=t,this}setPosition(e,t,n){let s=this.elements;return e.isVector3?(s[12]=e.x,s[13]=e.y,s[14]=e.z):(s[12]=e,s[13]=t,s[14]=n),this}invert(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],c=e[6],l=e[7],h=e[8],f=e[9],u=e[10],d=e[11],p=e[12],_=e[13],g=e[14],m=e[15],v=t*a-n*o,M=t*c-s*o,y=t*l-r*o,A=n*c-s*a,S=n*l-r*a,x=s*l-r*c,b=h*_-f*p,I=h*g-u*p,R=h*m-d*p,L=f*g-u*_,B=f*m-d*_,U=u*m-d*g,G=v*U-M*B+y*L+A*R-S*I+x*b;if(G===0)return this.set(0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0);let W=1/G;return e[0]=(a*U-c*B+l*L)*W,e[1]=(s*B-n*U-r*L)*W,e[2]=(_*x-g*S+m*A)*W,e[3]=(u*S-f*x-d*A)*W,e[4]=(c*R-o*U-l*I)*W,e[5]=(t*U-s*R+r*I)*W,e[6]=(g*y-p*x-m*M)*W,e[7]=(h*x-u*y+d*M)*W,e[8]=(o*B-a*R+l*b)*W,e[9]=(n*R-t*B-r*b)*W,e[10]=(p*S-_*y+m*v)*W,e[11]=(f*y-h*S-d*v)*W,e[12]=(a*I-o*L-c*b)*W,e[13]=(t*L-n*I+s*b)*W,e[14]=(_*M-p*A-g*v)*W,e[15]=(h*A-f*M+u*v)*W,this}scale(e){let t=this.elements,n=e.x,s=e.y,r=e.z;return t[0]*=n,t[4]*=s,t[8]*=r,t[1]*=n,t[5]*=s,t[9]*=r,t[2]*=n,t[6]*=s,t[10]*=r,t[3]*=n,t[7]*=s,t[11]*=r,this}getMaxScaleOnAxis(){let e=this.elements,t=e[0]*e[0]+e[1]*e[1]+e[2]*e[2],n=e[4]*e[4]+e[5]*e[5]+e[6]*e[6],s=e[8]*e[8]+e[9]*e[9]+e[10]*e[10];return Math.sqrt(Math.max(t,n,s))}makeTranslation(e,t,n){return e.isVector3?this.set(1,0,0,e.x,0,1,0,e.y,0,0,1,e.z,0,0,0,1):this.set(1,0,0,e,0,1,0,t,0,0,1,n,0,0,0,1),this}makeRotationX(e){let t=Math.cos(e),n=Math.sin(e);return this.set(1,0,0,0,0,t,-n,0,0,n,t,0,0,0,0,1),this}makeRotationY(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,0,n,0,0,1,0,0,-n,0,t,0,0,0,0,1),this}makeRotationZ(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,-n,0,0,n,t,0,0,0,0,1,0,0,0,0,1),this}makeRotationAxis(e,t){let n=Math.cos(t),s=Math.sin(t),r=1-n,o=e.x,a=e.y,c=e.z,l=r*o,h=r*a;return this.set(l*o+n,l*a-s*c,l*c+s*a,0,l*a+s*c,h*a+n,h*c-s*o,0,l*c-s*a,h*c+s*o,r*c*c+n,0,0,0,0,1),this}makeScale(e,t,n){return this.set(e,0,0,0,0,t,0,0,0,0,n,0,0,0,0,1),this}makeShear(e,t,n,s,r,o){return this.set(1,n,r,0,e,1,o,0,t,s,1,0,0,0,0,1),this}compose(e,t,n){let s=this.elements,r=t._x,o=t._y,a=t._z,c=t._w,l=r+r,h=o+o,f=a+a,u=r*l,d=r*h,p=r*f,_=o*h,g=o*f,m=a*f,v=c*l,M=c*h,y=c*f,A=n.x,S=n.y,x=n.z;return s[0]=(1-(_+m))*A,s[1]=(d+y)*A,s[2]=(p-M)*A,s[3]=0,s[4]=(d-y)*S,s[5]=(1-(u+m))*S,s[6]=(g+v)*S,s[7]=0,s[8]=(p+M)*x,s[9]=(g-v)*x,s[10]=(1-(u+_))*x,s[11]=0,s[12]=e.x,s[13]=e.y,s[14]=e.z,s[15]=1,this}decompose(e,t,n){let s=this.elements;e.x=s[12],e.y=s[13],e.z=s[14];let r=this.determinantAffine();if(r===0)return n.set(1,1,1),t.identity(),this;let o=dr.set(s[0],s[1],s[2]).length(),a=dr.set(s[4],s[5],s[6]).length(),c=dr.set(s[8],s[9],s[10]).length();r<0&&(o=-o),mi.copy(this);let l=1/o,h=1/a,f=1/c;return mi.elements[0]*=l,mi.elements[1]*=l,mi.elements[2]*=l,mi.elements[4]*=h,mi.elements[5]*=h,mi.elements[6]*=h,mi.elements[8]*=f,mi.elements[9]*=f,mi.elements[10]*=f,t.setFromRotationMatrix(mi),n.x=o,n.y=a,n.z=c,this}makePerspective(e,t,n,s,r,o,a=ai,c=!1){let l=this.elements,h=2*r/(t-e),f=2*r/(n-s),u=(t+e)/(t-e),d=(n+s)/(n-s),p,_;if(c)p=r/(o-r),_=o*r/(o-r);else if(a===ai)p=-(o+r)/(o-r),_=-2*o*r/(o-r);else if(a===Rr)p=-o/(o-r),_=-o*r/(o-r);else throw new Error("THREE.Matrix4.makePerspective(): Invalid coordinate system: "+a);return l[0]=h,l[4]=0,l[8]=u,l[12]=0,l[1]=0,l[5]=f,l[9]=d,l[13]=0,l[2]=0,l[6]=0,l[10]=p,l[14]=_,l[3]=0,l[7]=0,l[11]=-1,l[15]=0,this}makeOrthographic(e,t,n,s,r,o,a=ai,c=!1){let l=this.elements,h=2/(t-e),f=2/(n-s),u=-(t+e)/(t-e),d=-(n+s)/(n-s),p,_;if(c)p=1/(o-r),_=o/(o-r);else if(a===ai)p=-2/(o-r),_=-(o+r)/(o-r);else if(a===Rr)p=-1/(o-r),_=-r/(o-r);else throw new Error("THREE.Matrix4.makeOrthographic(): Invalid coordinate system: "+a);return l[0]=h,l[4]=0,l[8]=0,l[12]=u,l[1]=0,l[5]=f,l[9]=0,l[13]=d,l[2]=0,l[6]=0,l[10]=p,l[14]=_,l[3]=0,l[7]=0,l[11]=0,l[15]=1,this}equals(e){let t=this.elements,n=e.elements;for(let s=0;s<16;s++)if(t[s]!==n[s])return!1;return!0}fromArray(e,t=0){for(let n=0;n<16;n++)this.elements[n]=e[n+t];return this}toArray(e=[],t=0){let n=this.elements;return e[t]=n[0],e[t+1]=n[1],e[t+2]=n[2],e[t+3]=n[3],e[t+4]=n[4],e[t+5]=n[5],e[t+6]=n[6],e[t+7]=n[7],e[t+8]=n[8],e[t+9]=n[9],e[t+10]=n[10],e[t+11]=n[11],e[t+12]=n[12],e[t+13]=n[13],e[t+14]=n[14],e[t+15]=n[15],e}},dr=new P,mi=new rt,mg=new P(0,0,0),gg=new P(1,1,1),Ms=new P,Ya=new P,Jn=new P,wd=new rt,Ad=new In,os=class i{constructor(e=0,t=0,n=0,s=i.DEFAULT_ORDER){this.isEuler=!0,this._x=e,this._y=t,this._z=n,this._order=s}get x(){return this._x}set x(e){this._x=e,this._onChangeCallback()}get y(){return this._y}set y(e){this._y=e,this._onChangeCallback()}get z(){return this._z}set z(e){this._z=e,this._onChangeCallback()}get order(){return this._order}set order(e){this._order=e,this._onChangeCallback()}set(e,t,n,s=this._order){return this._x=e,this._y=t,this._z=n,this._order=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._order)}copy(e){return this._x=e._x,this._y=e._y,this._z=e._z,this._order=e._order,this._onChangeCallback(),this}setFromRotationMatrix(e,t=this._order,n=!0){let s=e.elements,r=s[0],o=s[4],a=s[8],c=s[1],l=s[5],h=s[9],f=s[2],u=s[6],d=s[10];switch(t){case"XYZ":this._y=Math.asin(Pt(a,-1,1)),Math.abs(a)<.9999999?(this._x=Math.atan2(-h,d),this._z=Math.atan2(-o,r)):(this._x=Math.atan2(u,l),this._z=0);break;case"YXZ":this._x=Math.asin(-Pt(h,-1,1)),Math.abs(h)<.9999999?(this._y=Math.atan2(a,d),this._z=Math.atan2(c,l)):(this._y=Math.atan2(-f,r),this._z=0);break;case"ZXY":this._x=Math.asin(Pt(u,-1,1)),Math.abs(u)<.9999999?(this._y=Math.atan2(-f,d),this._z=Math.atan2(-o,l)):(this._y=0,this._z=Math.atan2(c,r));break;case"ZYX":this._y=Math.asin(-Pt(f,-1,1)),Math.abs(f)<.9999999?(this._x=Math.atan2(u,d),this._z=Math.atan2(c,r)):(this._x=0,this._z=Math.atan2(-o,l));break;case"YZX":this._z=Math.asin(Pt(c,-1,1)),Math.abs(c)<.9999999?(this._x=Math.atan2(-h,l),this._y=Math.atan2(-f,r)):(this._x=0,this._y=Math.atan2(a,d));break;case"XZY":this._z=Math.asin(-Pt(o,-1,1)),Math.abs(o)<.9999999?(this._x=Math.atan2(u,l),this._y=Math.atan2(a,r)):(this._x=Math.atan2(-h,d),this._y=0);break;default:ut("Euler: .setFromRotationMatrix() encountered an unknown order: "+t)}return this._order=t,n===!0&&this._onChangeCallback(),this}setFromQuaternion(e,t,n){return wd.makeRotationFromQuaternion(e),this.setFromRotationMatrix(wd,t,n)}setFromVector3(e,t=this._order){return this.set(e.x,e.y,e.z,t)}reorder(e){return Ad.setFromEuler(this),this.setFromQuaternion(Ad,e)}equals(e){return e._x===this._x&&e._y===this._y&&e._z===this._z&&e._order===this._order}fromArray(e){return this._x=e[0],this._y=e[1],this._z=e[2],e[3]!==void 0&&(this._order=e[3]),this._onChangeCallback(),this}toArray(e=[],t=0){return e[t]=this._x,e[t+1]=this._y,e[t+2]=this._z,e[t+3]=this._order,e}_onChange(e){return this._onChangeCallback=e,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._order}};os.DEFAULT_ORDER="XYZ";var Fo=class{constructor(){this.mask=1}set(e){this.mask=(1<<e|0)>>>0}enable(e){this.mask|=1<<e|0}enableAll(){this.mask=-1}toggle(e){this.mask^=1<<e|0}disable(e){this.mask&=~(1<<e|0)}disableAll(){this.mask=0}test(e){return(this.mask&e.mask)!==0}isEnabled(e){return(this.mask&(1<<e|0))!==0}},xg=0,Ed=new P,pr=new In,Qi=new rt,Za=new P,vo=new P,_g=new P,vg=new In,Cd=new P(1,0,0),Rd=new P(0,1,0),Id=new P(0,0,1),Pd={type:"added"},yg={type:"removed"},mr={type:"childadded",child:null},Rh={type:"childremoved",child:null},Ih=!0,Ph=!0,ln=class i extends Di{constructor(){super(),this.isObject3D=!0,Object.defineProperty(this,"id",{value:xg++}),this.uuid=wi(),this.name="",this.type="Object3D",this.parent=null,this.children=[],this.up=i.DEFAULT_UP.clone();let e=new P,t=new os,n=new In,s=new P(1,1,1);function r(){n.setFromEuler(t,!1)}function o(){t.setFromQuaternion(n,void 0,!1)}t._onChange(r),n._onChange(o),Object.defineProperties(this,{position:{configurable:!0,enumerable:!0,value:e},rotation:{configurable:!0,enumerable:!0,value:t},quaternion:{configurable:!0,enumerable:!0,value:n},scale:{configurable:!0,enumerable:!0,value:s},modelViewMatrix:{value:new rt},normalMatrix:{value:new Tt}}),this.matrix=new rt,this.matrixWorld=new rt,this.matrixAutoUpdate=Ih,this.matrixWorldAutoUpdate=Ph,this.matrixWorldNeedsUpdate=!1,this.layers=new Fo,this.visible=!0,this.castShadow=!1,this.receiveShadow=!1,this.frustumCulled=!0,this.renderOrder=0,this.animations=[],this.customDepthMaterial=void 0,this.customDistanceMaterial=void 0,this.static=!1,this.userData={},this.pivot=null}onBeforeShadow(){}onAfterShadow(){}onBeforeRender(){}onAfterRender(){}applyMatrix4(e){this.matrixAutoUpdate&&this.updateMatrix(),this.matrix.premultiply(e),this.matrix.decompose(this.position,this.quaternion,this.scale),this.pivot!==null&&this.position.copy(this.pivot).applyMatrix4(this.matrix).sub(this.pivot)}applyQuaternion(e){return this.quaternion.premultiply(e),this}setRotationFromAxisAngle(e,t){this.quaternion.setFromAxisAngle(e,t)}setRotationFromEuler(e){this.quaternion.setFromEuler(e,!0)}setRotationFromMatrix(e){this.quaternion.setFromRotationMatrix(e)}setRotationFromQuaternion(e){this.quaternion.copy(e)}rotateOnAxis(e,t){return pr.setFromAxisAngle(e,t),this.quaternion.multiply(pr),this}rotateOnWorldAxis(e,t){return pr.setFromAxisAngle(e,t),this.quaternion.premultiply(pr),this}rotateX(e){return this.rotateOnAxis(Cd,e)}rotateY(e){return this.rotateOnAxis(Rd,e)}rotateZ(e){return this.rotateOnAxis(Id,e)}translateOnAxis(e,t){return Ed.copy(e).applyQuaternion(this.quaternion),this.position.add(Ed.multiplyScalar(t)),this}translateX(e){return this.translateOnAxis(Cd,e)}translateY(e){return this.translateOnAxis(Rd,e)}translateZ(e){return this.translateOnAxis(Id,e)}localToWorld(e){return this.updateWorldMatrix(!0,!1),e.applyMatrix4(this.matrixWorld)}worldToLocal(e){return this.updateWorldMatrix(!0,!1),e.applyMatrix4(Qi.copy(this.matrixWorld).invert())}lookAt(e,t,n){e.isVector3?Za.copy(e):Za.set(e,t,n);let s=this.parent;this.updateWorldMatrix(!0,!1),vo.setFromMatrixPosition(this.matrixWorld),this.isCamera||this.isLight?Qi.lookAt(vo,Za,this.up):Qi.lookAt(Za,vo,this.up),this.quaternion.setFromRotationMatrix(Qi),s&&(Qi.extractRotation(s.matrixWorld),pr.setFromRotationMatrix(Qi),this.quaternion.premultiply(pr.invert()))}add(e){if(arguments.length>1){for(let t=0;t<arguments.length;t++)this.add(arguments[t]);return this}return e===this?(_t("Object3D.add: object can't be added as a child of itself.",e),this):(e&&e.isObject3D?(e.removeFromParent(),e.parent=this,this.children.push(e),e.dispatchEvent(Pd),mr.child=e,this.dispatchEvent(mr),mr.child=null):_t("Object3D.add: object not an instance of THREE.Object3D.",e),this)}remove(e){if(arguments.length>1){for(let n=0;n<arguments.length;n++)this.remove(arguments[n]);return this}let t=this.children.indexOf(e);return t!==-1&&(e.parent=null,this.children.splice(t,1),e.dispatchEvent(yg),Rh.child=e,this.dispatchEvent(Rh),Rh.child=null),this}removeFromParent(){let e=this.parent;return e!==null&&e.remove(this),this}clear(){return this.remove(...this.children)}attach(e){return this.updateWorldMatrix(!0,!1),Qi.copy(this.matrixWorld).invert(),e.parent!==null&&(e.parent.updateWorldMatrix(!0,!1),Qi.multiply(e.parent.matrixWorld)),e.applyMatrix4(Qi),e.removeFromParent(),e.parent=this,this.children.push(e),e.updateWorldMatrix(!1,!0),e.dispatchEvent(Pd),mr.child=e,this.dispatchEvent(mr),mr.child=null,this}getObjectById(e){return this.getObjectByProperty("id",e)}getObjectByName(e){return this.getObjectByProperty("name",e)}getObjectByProperty(e,t){if(this[e]===t)return this;for(let n=0,s=this.children.length;n<s;n++){let o=this.children[n].getObjectByProperty(e,t);if(o!==void 0)return o}}getObjectsByProperty(e,t,n=[]){this[e]===t&&n.push(this);let s=this.children;for(let r=0,o=s.length;r<o;r++)s[r].getObjectsByProperty(e,t,n);return n}getWorldPosition(e){return this.updateWorldMatrix(!0,!1),e.setFromMatrixPosition(this.matrixWorld)}getWorldQuaternion(e){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose(vo,e,_g),e}getWorldScale(e){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose(vo,vg,e),e}getWorldDirection(e){this.updateWorldMatrix(!0,!1);let t=this.matrixWorld.elements;return e.set(t[8],t[9],t[10]).normalize()}raycast(){}intersectsFrustum(){return!0}traverse(e){e(this);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].traverse(e)}traverseVisible(e){if(this.visible===!1)return;e(this);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].traverseVisible(e)}traverseAncestors(e){let t=this.parent;t!==null&&(e(t),t.traverseAncestors(e))}updateMatrix(){this.matrix.compose(this.position,this.quaternion,this.scale);let e=this.pivot;if(e!==null){let t=e.x,n=e.y,s=e.z,r=this.matrix.elements;r[12]+=t-r[0]*t-r[4]*n-r[8]*s,r[13]+=n-r[1]*t-r[5]*n-r[9]*s,r[14]+=s-r[2]*t-r[6]*n-r[10]*s}this.matrixWorldNeedsUpdate=!0}updateMatrixWorld(e){this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||e)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,e=!0);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].updateMatrixWorld(e)}updateWorldMatrix(e,t,n=!1){let s=this.parent;if(e===!0&&s!==null&&s.updateWorldMatrix(!0,!1)===!0&&(n=!0),this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||n)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,n=!0),t===!0){let r=this.children;for(let o=0,a=r.length;o<a;o++)r[o].updateWorldMatrix(!1,!0,n)}return n}toJSON(e){let t=e===void 0||typeof e=="string",n={};t&&(e={geometries:{},materials:{},textures:{},images:{},shapes:{},skeletons:{},animations:{},nodes:{}},n.metadata={version:4.7,type:"Object",generator:"Object3D.toJSON"});let s={};s.uuid=this.uuid,s.type=this.type,s.name=this.name,s.castShadow=this.castShadow,s.receiveShadow=this.receiveShadow,s.visible=this.visible,s.frustumCulled=this.frustumCulled,s.renderOrder=this.renderOrder,s.static=this.static,s.matrixAutoUpdate=this.matrixAutoUpdate,s.matrixWorldAutoUpdate=this.matrixWorldAutoUpdate,Object.keys(this.userData).length>0&&(s.userData=this.userData),s.layers=this.layers.mask,s.matrix=this.matrix.toArray(),s.up=this.up.toArray(),this.pivot!==null&&(s.pivot=this.pivot.toArray()),this.morphTargetDictionary!==void 0&&(s.morphTargetDictionary=Object.assign({},this.morphTargetDictionary)),this.morphTargetInfluences!==void 0&&(s.morphTargetInfluences=this.morphTargetInfluences.slice()),this.isMesh&&(s.count=this.count),this.isInstancedMesh&&(s.type="InstancedMesh",s.instanceMatrix=this.instanceMatrix.toJSON(),this.instanceColor!==null&&(s.instanceColor=this.instanceColor.toJSON()),this.morphTexture!==null&&(s.morphTexture=this.morphTexture.toJSON(e))),this.isBatchedMesh&&(s.type="BatchedMesh",s.perObjectFrustumCulled=this.perObjectFrustumCulled,s.sortObjects=this.sortObjects,s.drawRanges=this._drawRanges,s.reservedRanges=this._reservedRanges,s.geometryInfo=this._geometryInfo.map(a=>({...a,boundingBox:a.boundingBox?a.boundingBox.toJSON():void 0,boundingSphere:a.boundingSphere?a.boundingSphere.toJSON():void 0})),s.instanceInfo=this._instanceInfo.map(a=>({...a})),s.availableInstanceIds=this._availableInstanceIds.slice(),s.availableGeometryIds=this._availableGeometryIds.slice(),s.nextIndexStart=this._nextIndexStart,s.nextVertexStart=this._nextVertexStart,s.geometryCount=this._geometryCount,s.maxInstanceCount=this._maxInstanceCount,s.maxVertexCount=this._maxVertexCount,s.maxIndexCount=this._maxIndexCount,s.geometryInitialized=this._geometryInitialized,s.matricesTexture=this._matricesTexture.toJSON(e),s.indirectTexture=this._indirectTexture.toJSON(e),this._colorsTexture!==null&&(s.colorsTexture=this._colorsTexture.toJSON(e)),this.boundingSphere!==null&&(s.boundingSphere=this.boundingSphere.toJSON()),this.boundingBox!==null&&(s.boundingBox=this.boundingBox.toJSON()));function r(a,c){return a[c.uuid]===void 0&&(a[c.uuid]=c.toJSON(e)),c.uuid}if(this.isScene)this.background&&(this.background.isColor?s.background=this.background.toJSON():this.background.isTexture&&(s.background=this.background.toJSON(e).uuid)),this.environment&&this.environment.isTexture&&this.environment.isRenderTargetTexture!==!0&&(s.environment=this.environment.toJSON(e).uuid);else if(this.isMesh||this.isLine||this.isPoints){s.geometry=r(e.geometries,this.geometry);let a=this.geometry.parameters;if(a!==void 0&&a.shapes!==void 0){let c=a.shapes;if(Array.isArray(c))for(let l=0,h=c.length;l<h;l++){let f=c[l];r(e.shapes,f)}else r(e.shapes,c)}}if(this.isSkinnedMesh&&(s.bindMode=this.bindMode,s.bindMatrix=this.bindMatrix.toArray(),this.skeleton!==void 0&&(r(e.skeletons,this.skeleton),s.skeleton=this.skeleton.uuid)),this.material!==void 0)if(Array.isArray(this.material)){let a=[];for(let c=0,l=this.material.length;c<l;c++)a.push(r(e.materials,this.material[c]));s.material=a}else s.material=r(e.materials,this.material);if(this.children.length>0){s.children=[];for(let a=0;a<this.children.length;a++)s.children.push(this.children[a].toJSON(e).object)}if(this.animations.length>0){s.animations=[];for(let a=0;a<this.animations.length;a++){let c=this.animations[a];s.animations.push(r(e.animations,c))}}if(t){let a=o(e.geometries),c=o(e.materials),l=o(e.textures),h=o(e.images),f=o(e.shapes),u=o(e.skeletons),d=o(e.animations),p=o(e.nodes);a.length>0&&(n.geometries=a),c.length>0&&(n.materials=c),l.length>0&&(n.textures=l),h.length>0&&(n.images=h),f.length>0&&(n.shapes=f),u.length>0&&(n.skeletons=u),d.length>0&&(n.animations=d),p.length>0&&(n.nodes=p)}return n.object=s,n;function o(a){let c=[];for(let l in a){let h=a[l];delete h.metadata,c.push(h)}return c}}clone(e){return new this.constructor().copy(this,e)}copy(e,t=!0){if(this.name=e.name,this.up.copy(e.up),this.position.copy(e.position),this.rotation.order=e.rotation.order,this.quaternion.copy(e.quaternion),this.scale.copy(e.scale),this.pivot=e.pivot!==null?e.pivot.clone():null,this.matrix.copy(e.matrix),this.matrixWorld.copy(e.matrixWorld),this.matrixAutoUpdate=e.matrixAutoUpdate,this.matrixWorldAutoUpdate=e.matrixWorldAutoUpdate,this.matrixWorldNeedsUpdate=e.matrixWorldNeedsUpdate,this.layers.mask=e.layers.mask,this.visible=e.visible,this.castShadow=e.castShadow,this.receiveShadow=e.receiveShadow,this.frustumCulled=e.frustumCulled,this.renderOrder=e.renderOrder,this.static=e.static,this.animations=e.animations.slice(),this.userData=JSON.parse(JSON.stringify(e.userData)),t===!0)for(let n=0;n<e.children.length;n++){let s=e.children[n];this.add(s.clone())}return this}dispose(){this.dispatchEvent({type:"dispose"})}static get DEFAULT_MATRIX_AUTO_UPDATE(){return ci('Object3D: "DEFAULT_MATRIX_AUTO_UPDATE" has been deprecated. Set "matrixAutoUpdate" per object instead.'),Ih}static set DEFAULT_MATRIX_AUTO_UPDATE(e){ci('Object3D: "DEFAULT_MATRIX_AUTO_UPDATE" has been deprecated. Set "matrixAutoUpdate" per object instead.'),Ih=e}static get DEFAULT_MATRIX_WORLD_AUTO_UPDATE(){return ci('Object3D: "DEFAULT_MATRIX_WORLD_AUTO_UPDATE" has been deprecated. Set "matrixWorldAutoUpdate" per object instead.'),Ph}static set DEFAULT_MATRIX_WORLD_AUTO_UPDATE(e){ci('Object3D: "DEFAULT_MATRIX_WORLD_AUTO_UPDATE" has been deprecated. Set "matrixWorldAutoUpdate" per object instead.'),Ph=e}};ln.DEFAULT_UP=new P(0,1,0);var Et=class extends ln{constructor(){super(),this.isGroup=!0,this.type="Group"}},Mg={type:"move"},Nr=class{constructor(){this._targetRay=null,this._grip=null,this._hand=null}getHandSpace(){return this._hand===null&&(this._hand=new Et,this._hand.matrixAutoUpdate=!1,this._hand.visible=!1,this._hand.joints={},this._hand.inputState={pinching:!1}),this._hand}getTargetRaySpace(){return this._targetRay===null&&(this._targetRay=new Et,this._targetRay.matrixAutoUpdate=!1,this._targetRay.visible=!1,this._targetRay.hasLinearVelocity=!1,this._targetRay.linearVelocity=new P,this._targetRay.hasAngularVelocity=!1,this._targetRay.angularVelocity=new P),this._targetRay}getGripSpace(){return this._grip===null&&(this._grip=new Et,this._grip.matrixAutoUpdate=!1,this._grip.visible=!1,this._grip.hasLinearVelocity=!1,this._grip.linearVelocity=new P,this._grip.hasAngularVelocity=!1,this._grip.angularVelocity=new P,this._grip.eventsEnabled=!1),this._grip}dispatchEvent(e){return this._targetRay!==null&&this._targetRay.dispatchEvent(e),this._grip!==null&&this._grip.dispatchEvent(e),this._hand!==null&&this._hand.dispatchEvent(e),this}connect(e){if(e&&e.hand){let t=this._hand;if(t)for(let n of e.hand.values())this._getHandJoint(t,n)}return this.dispatchEvent({type:"connected",data:e}),this}disconnect(e){return this.dispatchEvent({type:"disconnected",data:e}),this._targetRay!==null&&(this._targetRay.visible=!1),this._grip!==null&&(this._grip.visible=!1),this._hand!==null&&(this._hand.visible=!1),this}update(e,t,n){let s=null,r=null,o=null,a=this._targetRay,c=this._grip,l=this._hand;if(e&&t.session.visibilityState!=="visible-blurred"){if(l&&e.hand){o=!0;for(let _ of e.hand.values()){let g=t.getJointPose(_,n),m=this._getHandJoint(l,_);g!==null&&(m.matrix.fromArray(g.transform.matrix),m.matrix.decompose(m.position,m.quaternion,m.scale),m.matrixWorldNeedsUpdate=!0,m.jointRadius=g.radius),m.visible=g!==null}let h=l.joints["index-finger-tip"],f=l.joints["thumb-tip"],u=h.position.distanceTo(f.position),d=.02,p=.005;l.inputState.pinching&&u>d+p?(l.inputState.pinching=!1,this.dispatchEvent({type:"pinchend",handedness:e.handedness,target:this})):!l.inputState.pinching&&u<=d-p&&(l.inputState.pinching=!0,this.dispatchEvent({type:"pinchstart",handedness:e.handedness,target:this}))}else c!==null&&e.gripSpace&&(r=t.getPose(e.gripSpace,n),r!==null&&(c.matrix.fromArray(r.transform.matrix),c.matrix.decompose(c.position,c.quaternion,c.scale),c.matrixWorldNeedsUpdate=!0,r.linearVelocity?(c.hasLinearVelocity=!0,c.linearVelocity.copy(r.linearVelocity)):c.hasLinearVelocity=!1,r.angularVelocity?(c.hasAngularVelocity=!0,c.angularVelocity.copy(r.angularVelocity)):c.hasAngularVelocity=!1,c.eventsEnabled&&c.dispatchEvent({type:"gripUpdated",data:e,target:this})));a!==null&&(s=t.getPose(e.targetRaySpace,n),s===null&&r!==null&&(s=r),s!==null&&(a.matrix.fromArray(s.transform.matrix),a.matrix.decompose(a.position,a.quaternion,a.scale),a.matrixWorldNeedsUpdate=!0,s.linearVelocity?(a.hasLinearVelocity=!0,a.linearVelocity.copy(s.linearVelocity)):a.hasLinearVelocity=!1,s.angularVelocity?(a.hasAngularVelocity=!0,a.angularVelocity.copy(s.angularVelocity)):a.hasAngularVelocity=!1,this.dispatchEvent(Mg)))}return a!==null&&(a.visible=s!==null),c!==null&&(c.visible=r!==null),l!==null&&(l.visible=o!==null),this}_getHandJoint(e,t){if(e.joints[t.jointName]===void 0){let n=new Et;n.matrixAutoUpdate=!1,n.visible=!1,e.joints[t.jointName]=n,e.add(n)}return e.joints[t.jointName]}},jp={aliceblue:15792383,antiquewhite:16444375,aqua:65535,aquamarine:8388564,azure:15794175,beige:16119260,bisque:16770244,black:0,blanchedalmond:16772045,blue:255,blueviolet:9055202,brown:10824234,burlywood:14596231,cadetblue:6266528,chartreuse:8388352,chocolate:13789470,coral:16744272,cornflowerblue:6591981,cornsilk:16775388,crimson:14423100,cyan:65535,darkblue:139,darkcyan:35723,darkgoldenrod:12092939,darkgray:11119017,darkgreen:25600,darkgrey:11119017,darkkhaki:12433259,darkmagenta:9109643,darkolivegreen:5597999,darkorange:16747520,darkorchid:10040012,darkred:9109504,darksalmon:15308410,darkseagreen:9419919,darkslateblue:4734347,darkslategray:3100495,darkslategrey:3100495,darkturquoise:52945,darkviolet:9699539,deeppink:16716947,deepskyblue:49151,dimgray:6908265,dimgrey:6908265,dodgerblue:2003199,firebrick:11674146,floralwhite:16775920,forestgreen:2263842,fuchsia:16711935,gainsboro:14474460,ghostwhite:16316671,gold:16766720,goldenrod:14329120,gray:8421504,green:32768,greenyellow:11403055,grey:8421504,honeydew:15794160,hotpink:16738740,indianred:13458524,indigo:4915330,ivory:16777200,khaki:15787660,lavender:15132410,lavenderblush:16773365,lawngreen:8190976,lemonchiffon:16775885,lightblue:11393254,lightcoral:15761536,lightcyan:14745599,lightgoldenrodyellow:16448210,lightgray:13882323,lightgreen:9498256,lightgrey:13882323,lightpink:16758465,lightsalmon:16752762,lightseagreen:2142890,lightskyblue:8900346,lightslategray:7833753,lightslategrey:7833753,lightsteelblue:11584734,lightyellow:16777184,lime:65280,limegreen:3329330,linen:16445670,magenta:16711935,maroon:8388608,mediumaquamarine:6737322,mediumblue:205,mediumorchid:12211667,mediumpurple:9662683,mediumseagreen:3978097,mediumslateblue:8087790,mediumspringgreen:64154,mediumturquoise:4772300,mediumvioletred:13047173,midnightblue:1644912,mintcream:16121850,mistyrose:16770273,moccasin:16770229,navajowhite:16768685,navy:128,oldlace:16643558,olive:8421376,olivedrab:7048739,orange:16753920,orangered:16729344,orchid:14315734,palegoldenrod:15657130,palegreen:10025880,paleturquoise:11529966,palevioletred:14381203,papayawhip:16773077,peachpuff:16767673,peru:13468991,pink:16761035,plum:14524637,powderblue:11591910,purple:8388736,rebeccapurple:6697881,red:16711680,rosybrown:12357519,royalblue:4286945,saddlebrown:9127187,salmon:16416882,sandybrown:16032864,seagreen:3050327,seashell:16774638,sienna:10506797,silver:12632256,skyblue:8900331,slateblue:6970061,slategray:7372944,slategrey:7372944,snow:16775930,springgreen:65407,steelblue:4620980,tan:13808780,teal:32896,thistle:14204888,tomato:16737095,turquoise:4251856,violet:15631086,wheat:16113331,white:16777215,whitesmoke:16119285,yellow:16776960,yellowgreen:10145074},gi={h:0,s:0,l:0},zs={h:0,s:0,l:0};function Lh(i,e,t){return t<0&&(t+=1),t>1&&(t-=1),t<1/6?i+(e-i)*6*t:t<1/2?e:t<2/3?i+(e-i)*6*(2/3-t):i}var ot=class{constructor(e,t,n){return this.isColor=!0,this.r=1,this.g=1,this.b=1,this.set(e,t,n)}set(e,t,n){if(t===void 0&&n===void 0){let s=e;s&&s.isColor?this.copy(s):typeof s=="number"?this.setHex(s):typeof s=="string"&&this.setStyle(s)}else this.setRGB(e,t,n);return this}setScalar(e){return this.r=e,this.g=e,this.b=e,this}setHex(e,t=Yt){return e=Math.floor(e),this.r=(e>>16&255)/255,this.g=(e>>8&255)/255,this.b=(e&255)/255,Dt.colorSpaceToWorking(this,t),this}setRGB(e,t,n,s=Dt.workingColorSpace){return this.r=e,this.g=t,this.b=n,Dt.colorSpaceToWorking(this,s),this}setHSL(e,t,n,s=Dt.workingColorSpace){if(e=Hu(e,1),t=Pt(t,0,1),n=Pt(n,0,1),t===0)this.r=this.g=this.b=n;else{let r=n<=.5?n*(1+t):n+t-n*t,o=2*n-r;this.r=Lh(o,r,e+1/3),this.g=Lh(o,r,e),this.b=Lh(o,r,e-1/3)}return Dt.colorSpaceToWorking(this,s),this}setStyle(e,t=Yt){function n(r){r!==void 0&&parseFloat(r)<1&&ut("Color: Alpha component of "+e+" will be ignored.")}let s;if(s=/^(\w+)\(([^\)]*)\)/.exec(e)){let r,o=s[1],a=s[2];switch(o){case"rgb":case"rgba":if(r=/^\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setRGB(Math.min(255,parseInt(r[1],10))/255,Math.min(255,parseInt(r[2],10))/255,Math.min(255,parseInt(r[3],10))/255,t);if(r=/^\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setRGB(Math.min(100,parseFloat(r[1]))/100,Math.min(100,parseFloat(r[2]))/100,Math.min(100,parseFloat(r[3]))/100,t);break;case"hsl":case"hsla":if(r=/^\s*([+-]?(?:\d+(?:\.\d+)?|\.\d+))\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setHSL(parseFloat(r[1])/360,parseFloat(r[2])/100,parseFloat(r[3])/100,t);break;default:ut("Color: Unknown color model "+e)}}else if(s=/^\#([A-Fa-f\d]+)$/.exec(e)){let r=s[1],o=r.length;if(o===3)return this.setRGB(parseInt(r.charAt(0),16)/15,parseInt(r.charAt(1),16)/15,parseInt(r.charAt(2),16)/15,t);if(o===6)return this.setHex(parseInt(r,16),t);ut("Color: Invalid hex color "+e)}else if(e&&e.length>0)return this.setColorName(e,t);return this}setColorName(e,t=Yt){let n=jp[e.toLowerCase()];return n!==void 0?this.setHex(n,t):ut("Color: Unknown color "+e),this}clone(){return new this.constructor(this.r,this.g,this.b)}copy(e){return this.r=e.r,this.g=e.g,this.b=e.b,this}copySRGBToLinear(e){return this.r=rs(e.r),this.g=rs(e.g),this.b=rs(e.b),this}copyLinearToSRGB(e){return this.r=Ar(e.r),this.g=Ar(e.g),this.b=Ar(e.b),this}convertSRGBToLinear(){return this.copySRGBToLinear(this),this}convertLinearToSRGB(){return this.copyLinearToSRGB(this),this}getHex(e=Yt){return Dt.workingToColorSpace(Fn.copy(this),e),Math.round(Pt(Fn.r*255,0,255))*65536+Math.round(Pt(Fn.g*255,0,255))*256+Math.round(Pt(Fn.b*255,0,255))}getHexString(e=Yt){return("000000"+this.getHex(e).toString(16)).slice(-6)}getHSL(e,t=Dt.workingColorSpace){Dt.workingToColorSpace(Fn.copy(this),t);let n=Fn.r,s=Fn.g,r=Fn.b,o=Math.max(n,s,r),a=Math.min(n,s,r),c,l,h=(a+o)/2;if(a===o)c=0,l=0;else{let f=o-a;switch(l=h<=.5?f/(o+a):f/(2-o-a),o){case n:c=(s-r)/f+(s<r?6:0);break;case s:c=(r-n)/f+2;break;case r:c=(n-s)/f+4;break}c/=6}return e.h=c,e.s=l,e.l=h,e}getRGB(e,t=Dt.workingColorSpace){return Dt.workingToColorSpace(Fn.copy(this),t),e.r=Fn.r,e.g=Fn.g,e.b=Fn.b,e}getStyle(e=Yt){Dt.workingToColorSpace(Fn.copy(this),e);let t=Fn.r,n=Fn.g,s=Fn.b;return e!==Yt?`color(${e} ${t.toFixed(3)} ${n.toFixed(3)} ${s.toFixed(3)})`:`rgb(${Math.round(t*255)},${Math.round(n*255)},${Math.round(s*255)})`}offsetHSL(e,t,n){return this.getHSL(gi),this.setHSL(gi.h+e,gi.s+t,gi.l+n)}add(e){return this.r+=e.r,this.g+=e.g,this.b+=e.b,this}addColors(e,t){return this.r=e.r+t.r,this.g=e.g+t.g,this.b=e.b+t.b,this}addScalar(e){return this.r+=e,this.g+=e,this.b+=e,this}sub(e){return this.r=Math.max(0,this.r-e.r),this.g=Math.max(0,this.g-e.g),this.b=Math.max(0,this.b-e.b),this}multiply(e){return this.r*=e.r,this.g*=e.g,this.b*=e.b,this}multiplyScalar(e){return this.r*=e,this.g*=e,this.b*=e,this}lerp(e,t){return this.r+=(e.r-this.r)*t,this.g+=(e.g-this.g)*t,this.b+=(e.b-this.b)*t,this}lerpColors(e,t,n){return this.r=e.r+(t.r-e.r)*n,this.g=e.g+(t.g-e.g)*n,this.b=e.b+(t.b-e.b)*n,this}lerpHSL(e,t){this.getHSL(gi),e.getHSL(zs),gi.s===0&&(gi.h=zs.h),zs.s===0&&(zs.h=gi.h);let n=Po(gi.h,zs.h,t),s=Po(gi.s,zs.s,t),r=Po(gi.l,zs.l,t);return this.setHSL(n,s,r),this}setFromVector3(e){return this.r=e.x,this.g=e.y,this.b=e.z,this}applyMatrix3(e){let t=this.r,n=this.g,s=this.b,r=e.elements;return this.r=r[0]*t+r[3]*n+r[6]*s,this.g=r[1]*t+r[4]*n+r[7]*s,this.b=r[2]*t+r[5]*n+r[8]*s,this}equals(e){return e.r===this.r&&e.g===this.g&&e.b===this.b}fromArray(e,t=0){return this.r=e[t],this.g=e[t+1],this.b=e[t+2],this}toArray(e=[],t=0){return e[t]=this.r,e[t+1]=this.g,e[t+2]=this.b,e}fromBufferAttribute(e,t){return this.r=e.getX(t),this.g=e.getY(t),this.b=e.getZ(t),this}toJSON(){return this.getHex()}*[Symbol.iterator](){yield this.r,yield this.g,yield this.b}},Fn=new ot;ot.NAMES=jp;var Bo=class i{constructor(e,t=1,n=1e3){this.isFog=!0,this.name="",this.color=new ot(e),this.near=t,this.far=n}clone(){return new i(this.color,this.near,this.far)}toJSON(){return{type:"Fog",name:this.name,color:this.color.getHex(),near:this.near,far:this.far}}},yi=class extends ln{constructor(){super(),this.isScene=!0,this.type="Scene",this.background=null,this.environment=null,this.fog=null,this.backgroundBlurriness=0,this.backgroundIntensity=1,this.backgroundRotation=new os,this.environmentIntensity=1,this.environmentRotation=new os,this.overrideMaterial=null,typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}copy(e,t){return super.copy(e,t),this.background=e.background!==null?e.background.clone():null,this.environment=e.environment!==null?e.environment.clone():null,this.fog=e.fog!==null?e.fog.clone():null,this.backgroundBlurriness=e.backgroundBlurriness,this.backgroundIntensity=e.backgroundIntensity,this.backgroundRotation.copy(e.backgroundRotation),this.environmentIntensity=e.environmentIntensity,this.environmentRotation.copy(e.environmentRotation),this.overrideMaterial=e.overrideMaterial!==null?e.overrideMaterial.clone():null,this.matrixAutoUpdate=e.matrixAutoUpdate,this}toJSON(e){let t=super.toJSON(e);return this.fog!==null&&(t.object.fog=this.fog.toJSON()),t.object.backgroundBlurriness=this.backgroundBlurriness,t.object.backgroundIntensity=this.backgroundIntensity,t.object.backgroundRotation=this.backgroundRotation.toArray(),t.object.environmentIntensity=this.environmentIntensity,t.object.environmentRotation=this.environmentRotation.toArray(),t}},xi=new P,es=new P,Nh=new P,ts=new P,gr=new P,xr=new P,Ld=new P,Dh=new P,Uh=new P,Oh=new P,Fh=new Bt,Bh=new Bt,zh=new Bt,zo=class i{constructor(e=new P,t=new P,n=new P){this.a=e,this.b=t,this.c=n}static getNormal(e,t,n,s){s.subVectors(n,t),xi.subVectors(e,t),s.cross(xi);let r=s.lengthSq();return r>0?s.multiplyScalar(1/Math.sqrt(r)):s.set(0,0,0)}static getBarycoord(e,t,n,s,r){xi.subVectors(s,t),es.subVectors(n,t),Nh.subVectors(e,t);let o=xi.dot(xi),a=xi.dot(es),c=xi.dot(Nh),l=es.dot(es),h=es.dot(Nh),f=o*l-a*a;if(f===0)return r.set(0,0,0),null;let u=1/f,d=(l*c-a*h)*u,p=(o*h-a*c)*u;return r.set(1-d-p,p,d)}static containsPoint(e,t,n,s){return this.getBarycoord(e,t,n,s,ts)===null?!1:ts.x>=0&&ts.y>=0&&ts.x+ts.y<=1}static getInterpolation(e,t,n,s,r,o,a,c){return this.getBarycoord(e,t,n,s,ts)===null?(c.x=0,c.y=0,"z"in c&&(c.z=0),"w"in c&&(c.w=0),null):(c.setScalar(0),c.addScaledVector(r,ts.x),c.addScaledVector(o,ts.y),c.addScaledVector(a,ts.z),c)}static getInterpolatedAttribute(e,t,n,s,r,o){return Fh.setScalar(0),Bh.setScalar(0),zh.setScalar(0),Fh.fromBufferAttribute(e,t),Bh.fromBufferAttribute(e,n),zh.fromBufferAttribute(e,s),o.setScalar(0),o.addScaledVector(Fh,r.x),o.addScaledVector(Bh,r.y),o.addScaledVector(zh,r.z),o}static isFrontFacing(e,t,n,s){return xi.subVectors(n,t),es.subVectors(e,t),xi.cross(es).dot(s)<0}set(e,t,n){return this.a.copy(e),this.b.copy(t),this.c.copy(n),this}setFromPointsAndIndices(e,t,n,s){return this.a.copy(e[t]),this.b.copy(e[n]),this.c.copy(e[s]),this}setFromAttributeAndIndices(e,t,n,s){return this.a.fromBufferAttribute(e,t),this.b.fromBufferAttribute(e,n),this.c.fromBufferAttribute(e,s),this}clone(){return new this.constructor().copy(this)}copy(e){return this.a.copy(e.a),this.b.copy(e.b),this.c.copy(e.c),this}getArea(){return xi.subVectors(this.c,this.b),es.subVectors(this.a,this.b),xi.cross(es).length()*.5}getMidpoint(e){return e.addVectors(this.a,this.b).add(this.c).multiplyScalar(1/3)}getNormal(e){return i.getNormal(this.a,this.b,this.c,e)}getPlane(e){return e.setFromCoplanarPoints(this.a,this.b,this.c)}getBarycoord(e,t){return i.getBarycoord(e,this.a,this.b,this.c,t)}getInterpolation(e,t,n,s,r){return i.getInterpolation(e,this.a,this.b,this.c,t,n,s,r)}containsPoint(e){return i.containsPoint(e,this.a,this.b,this.c)}isFrontFacing(e){return i.isFrontFacing(this.a,this.b,this.c,e)}intersectsBox(e){return e.intersectsTriangle(this)}closestPointToPoint(e,t){let n=this.a,s=this.b,r=this.c,o,a;gr.subVectors(s,n),xr.subVectors(r,n),Dh.subVectors(e,n);let c=gr.dot(Dh),l=xr.dot(Dh);if(c<=0&&l<=0)return t.copy(n);Uh.subVectors(e,s);let h=gr.dot(Uh),f=xr.dot(Uh);if(h>=0&&f<=h)return t.copy(s);let u=c*f-h*l;if(u<=0&&c>=0&&h<=0&&c-h>0)return o=c/(c-h),t.copy(n).addScaledVector(gr,o);Oh.subVectors(e,r);let d=gr.dot(Oh),p=xr.dot(Oh);if(p>=0&&d<=p)return t.copy(r);let _=d*l-c*p;if(_<=0&&l>=0&&p<=0)return a=l/(l-p),t.copy(n).addScaledVector(xr,a);let g=h*p-d*f;if(g<=0&&f-h>=0&&d-p>=0)return Ld.subVectors(r,s),a=(f-h)/(f-h+(d-p)),t.copy(s).addScaledVector(Ld,a);let m=1/(g+_+u);return o=_*m,a=u*m,t.copy(n).addScaledVector(gr,o).addScaledVector(xr,a)}equals(e){return e.a.equals(this.a)&&e.b.equals(this.b)&&e.c.equals(this.c)}},Sn=class{constructor(e=new P(1/0,1/0,1/0),t=new P(-1/0,-1/0,-1/0)){this.isBox3=!0,this.min=e,this.max=t}set(e,t){return this.min.copy(e),this.max.copy(t),this}setFromArray(e){this.makeEmpty();for(let t=0,n=e.length;t<n;t+=3)this.expandByPoint(_i.fromArray(e,t));return this}setFromBufferAttribute(e){this.makeEmpty();for(let t=0,n=e.count;t<n;t++)this.expandByPoint(_i.fromBufferAttribute(e,t));return this}setFromPoints(e){this.makeEmpty();for(let t=0,n=e.length;t<n;t++)this.expandByPoint(e[t]);return this}setFromCenterAndSize(e,t){let n=_i.copy(t).multiplyScalar(.5);return this.min.copy(e).sub(n),this.max.copy(e).add(n),this}setFromObject(e,t=!1){return this.makeEmpty(),this.expandByObject(e,t)}clone(){return new this.constructor().copy(this)}copy(e){return this.min.copy(e.min),this.max.copy(e.max),this}makeEmpty(){return this.min.x=this.min.y=this.min.z=1/0,this.max.x=this.max.y=this.max.z=-1/0,this}isEmpty(){return this.max.x<this.min.x||this.max.y<this.min.y||this.max.z<this.min.z}getCenter(e){return this.isEmpty()?e.set(0,0,0):e.addVectors(this.min,this.max).multiplyScalar(.5)}getSize(e){return this.isEmpty()?e.set(0,0,0):e.subVectors(this.max,this.min)}expandByPoint(e){return this.min.min(e),this.max.max(e),this}expandByVector(e){return this.min.sub(e),this.max.add(e),this}expandByScalar(e){return this.min.addScalar(-e),this.max.addScalar(e),this}expandByObject(e,t=!1){e.updateWorldMatrix(!1,!1);let n=e.geometry;if(n!==void 0){let r=n.getAttribute("position");if(t===!0&&r!==void 0&&e.isInstancedMesh!==!0&&e.isBatchedMesh!==!0)for(let o=0,a=r.count;o<a;o++)e.isMesh===!0?e.getVertexPosition(o,_i):_i.fromBufferAttribute(r,o),_i.applyMatrix4(e.matrixWorld),this.expandByPoint(_i);else e.boundingBox!==void 0?(e.boundingBox===null&&e.computeBoundingBox(),$a.copy(e.boundingBox)):(n.boundingBox===null&&n.computeBoundingBox(),$a.copy(n.boundingBox)),$a.applyMatrix4(e.matrixWorld),this.union($a)}let s=e.children;for(let r=0,o=s.length;r<o;r++)this.expandByObject(s[r],t);return this}containsPoint(e){return e.x>=this.min.x&&e.x<=this.max.x&&e.y>=this.min.y&&e.y<=this.max.y&&e.z>=this.min.z&&e.z<=this.max.z}containsBox(e){return this.min.x<=e.min.x&&e.max.x<=this.max.x&&this.min.y<=e.min.y&&e.max.y<=this.max.y&&this.min.z<=e.min.z&&e.max.z<=this.max.z}getParameter(e,t){return t.set((e.x-this.min.x)/(this.max.x-this.min.x),(e.y-this.min.y)/(this.max.y-this.min.y),(e.z-this.min.z)/(this.max.z-this.min.z))}intersectsBox(e){return e.max.x>=this.min.x&&e.min.x<=this.max.x&&e.max.y>=this.min.y&&e.min.y<=this.max.y&&e.max.z>=this.min.z&&e.min.z<=this.max.z}intersectsSphere(e){return e.isEmpty()?!1:(this.clampPoint(e.center,_i),_i.distanceToSquared(e.center)<=e.radius*e.radius)}intersectsPlane(e){let t,n;return e.normal.x>0?(t=e.normal.x*this.min.x,n=e.normal.x*this.max.x):(t=e.normal.x*this.max.x,n=e.normal.x*this.min.x),e.normal.y>0?(t+=e.normal.y*this.min.y,n+=e.normal.y*this.max.y):(t+=e.normal.y*this.max.y,n+=e.normal.y*this.min.y),e.normal.z>0?(t+=e.normal.z*this.min.z,n+=e.normal.z*this.max.z):(t+=e.normal.z*this.max.z,n+=e.normal.z*this.min.z),t<=-e.constant&&n>=-e.constant}intersectsTriangle(e){if(this.isEmpty()||(this.getCenter(yo),Ja.subVectors(this.max,yo),_r.subVectors(e.a,yo),vr.subVectors(e.b,yo),yr.subVectors(e.c,yo),!kh(Sg,_r,vr,yr,Ja)))return!1;Ss.subVectors(vr,_r),bs.subVectors(yr,vr),ks.subVectors(_r,yr);let t=[0,-Ss.z,Ss.y,0,-bs.z,bs.y,0,-ks.z,ks.y,Ss.z,0,-Ss.x,bs.z,0,-bs.x,ks.z,0,-ks.x,-Ss.y,Ss.x,0,-bs.y,bs.x,0,-ks.y,ks.x,0];return kh(t,_r,vr,yr,Ja)?(ja.crossVectors(Ss,bs),t=[ja.x,ja.y,ja.z],kh(t,_r,vr,yr,Ja)):!1}clampPoint(e,t){return t.copy(e).clamp(this.min,this.max)}distanceToPoint(e){return this.clampPoint(e,_i).distanceTo(e)}getBoundingSphere(e){return this.isEmpty()?e.makeEmpty():(this.getCenter(e.center),e.radius=this.getSize(_i).length()*.5),e}intersect(e){return this.min.max(e.min),this.max.min(e.max),this.isEmpty()&&this.makeEmpty(),this}union(e){return this.min.min(e.min),this.max.max(e.max),this}applyMatrix4(e){return this.isEmpty()?this:(ns[0].set(this.min.x,this.min.y,this.min.z).applyMatrix4(e),ns[1].set(this.min.x,this.min.y,this.max.z).applyMatrix4(e),ns[2].set(this.min.x,this.max.y,this.min.z).applyMatrix4(e),ns[3].set(this.min.x,this.max.y,this.max.z).applyMatrix4(e),ns[4].set(this.max.x,this.min.y,this.min.z).applyMatrix4(e),ns[5].set(this.max.x,this.min.y,this.max.z).applyMatrix4(e),ns[6].set(this.max.x,this.max.y,this.min.z).applyMatrix4(e),ns[7].set(this.max.x,this.max.y,this.max.z).applyMatrix4(e),this.setFromPoints(ns),this)}translate(e){return this.min.add(e),this.max.add(e),this}equals(e){return e.min.equals(this.min)&&e.max.equals(this.max)}toJSON(){return{min:this.min.toArray(),max:this.max.toArray()}}fromJSON(e){return this.min.fromArray(e.min),this.max.fromArray(e.max),this}},ns=[new P,new P,new P,new P,new P,new P,new P,new P],_i=new P,$a=new Sn,_r=new P,vr=new P,yr=new P,Ss=new P,bs=new P,ks=new P,yo=new P,Ja=new P,ja=new P,Gs=new P,Sg=[1,0,0,0,1,0,0,0,1];function kh(i,e,t,n,s){for(let r=0,o=i.length-3;r<=o;r+=3){Gs.fromArray(i,r);let a=s.x*Math.abs(Gs.x)+s.y*Math.abs(Gs.y)+s.z*Math.abs(Gs.z),c=e.dot(Gs),l=t.dot(Gs),h=n.dot(Gs);if(Math.max(-Math.max(c,l,h),Math.min(c,l,h))>a)return!1}return!0}var hn=new P,Qa=new ye,bg=0,tn=class extends Di{constructor(e,t,n=!1){if(super(),Array.isArray(e))throw new TypeError("THREE.BufferAttribute: array should be a Typed Array.");this.isBufferAttribute=!0,Object.defineProperty(this,"id",{value:bg++}),this.name="",this.array=e,this.itemSize=t,this.count=e!==void 0?e.length/t:0,this.normalized=n,this.usage=Gu,this.updateRanges=[],this.gpuType=wn,this.version=0,this._normalizationScale=e!==void 0?Gl(e):void 0}onUploadCallback(){}set needsUpdate(e){e===!0&&this.version++}setUsage(e){return this.usage=e,this}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}copy(e){return this.name=e.name,this.array=new e.array.constructor(e.array),this.itemSize=e.itemSize,this.count=e.count,this.normalized=e.normalized,this.usage=e.usage,this.gpuType=e.gpuType,this._normalizationScale=e._normalizationScale,this}copyAt(e,t,n){e*=this.itemSize,n*=t.itemSize;for(let s=0,r=this.itemSize;s<r;s++)this.array[e+s]=t.array[n+s];return this}copyArray(e){return this.array.set(e),this}applyMatrix3(e){if(this.itemSize===2)for(let t=0,n=this.count;t<n;t++)Qa.fromBufferAttribute(this,t),Qa.applyMatrix3(e),this.setXY(t,Qa.x,Qa.y);else if(this.itemSize===3)for(let t=0,n=this.count;t<n;t++)hn.fromBufferAttribute(this,t),hn.applyMatrix3(e),this.setXYZ(t,hn.x,hn.y,hn.z);return this}applyMatrix4(e){for(let t=0,n=this.count;t<n;t++)hn.fromBufferAttribute(this,t),hn.applyMatrix4(e),this.setXYZ(t,hn.x,hn.y,hn.z);return this}applyNormalMatrix(e){for(let t=0,n=this.count;t<n;t++)hn.fromBufferAttribute(this,t),hn.applyNormalMatrix(e),this.setXYZ(t,hn.x,hn.y,hn.z);return this}transformDirection(e){for(let t=0,n=this.count;t<n;t++)hn.fromBufferAttribute(this,t),hn.transformDirection(e),this.setXYZ(t,hn.x,hn.y,hn.z);return this}set(e,t=0){return this.array.set(e,t),this}getComponent(e,t){let n=this.array[e*this.itemSize+t];return this.normalized&&(n=this._denormalize(n)),n}setComponent(e,t,n){return this.normalized&&(n=this._normalize(n)),this.array[e*this.itemSize+t]=n,this}getX(e){let t=this.array[e*this.itemSize];return this.normalized&&(t=this._denormalize(t)),t}setX(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize]=t,this}getY(e){let t=this.array[e*this.itemSize+1];return this.normalized&&(t=this._denormalize(t)),t}setY(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+1]=t,this}getZ(e){let t=this.array[e*this.itemSize+2];return this.normalized&&(t=this._denormalize(t)),t}setZ(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+2]=t,this}getW(e){let t=this.array[e*this.itemSize+3];return this.normalized&&(t=this._denormalize(t)),t}setW(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+3]=t,this}setXY(e,t,n){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n)),this.array[e+0]=t,this.array[e+1]=n,this}setXYZ(e,t,n,s){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s)),this.array[e+0]=t,this.array[e+1]=n,this.array[e+2]=s,this}setXYZW(e,t,n,s,r){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s),r=this._normalize(r)),this.array[e+0]=t,this.array[e+1]=n,this.array[e+2]=s,this.array[e+3]=r,this}onUpload(e){return this.onUploadCallback=e,this}clone(){return new this.constructor(this.array,this.itemSize).copy(this)}toJSON(){let e={itemSize:this.itemSize,type:this.array.constructor.name,array:Array.from(this.array),normalized:this.normalized};return e.name=this.name,e.usage=this.usage,e.gpuType=this.gpuType,e}dispose(){this.dispatchEvent({type:"dispose"})}_denormalize(e){let t=this._normalizationScale;return t!==void 0?Math.max(e/t,-1):Wu(e,this.array)}_normalize(e){let t=this._normalizationScale;return t!==void 0?Math.round(e*t):Xu(e,this.array)}};var Dr=class extends tn{constructor(e,t,n){super(new Uint16Array(e),t,n)}};var Ur=class extends tn{constructor(e,t,n){super(new Uint32Array(e),t,n)}};var yt=class extends tn{constructor(e,t,n){super(new Float32Array(e),t,n)}},Tg=new Sn,Mo=new P,Gh=new P,qn=class{constructor(e=new P,t=-1){this.isSphere=!0,this.center=e,this.radius=t}set(e,t){return this.center.copy(e),this.radius=t,this}setFromPoints(e,t){let n=this.center;t!==void 0?n.copy(t):Tg.setFromPoints(e).getCenter(n);let s=0;for(let r=0,o=e.length;r<o;r++)s=Math.max(s,n.distanceToSquared(e[r]));return this.radius=Math.sqrt(s),this}copy(e){return this.center.copy(e.center),this.radius=e.radius,this}isEmpty(){return this.radius<0}makeEmpty(){return this.center.set(0,0,0),this.radius=-1,this}containsPoint(e){return this.radius>=0&&e.distanceToSquared(this.center)<=this.radius*this.radius}distanceToPoint(e){return e.distanceTo(this.center)-this.radius}intersectsSphere(e){if(this.isEmpty()||e.isEmpty())return!1;let t=this.radius+e.radius;return e.center.distanceToSquared(this.center)<=t*t}intersectsBox(e){return e.intersectsSphere(this)}intersectsPlane(e){return Math.abs(e.distanceToPoint(this.center))<=this.radius}clampPoint(e,t){let n=this.center.distanceToSquared(e);return t.copy(e),n>this.radius*this.radius&&(t.sub(this.center).normalize(),t.multiplyScalar(this.radius).add(this.center)),t}getBoundingBox(e){return this.isEmpty()?(e.makeEmpty(),e):(e.set(this.center,this.center),e.expandByScalar(this.radius),e)}applyMatrix4(e){return this.center.applyMatrix4(e),this.radius=this.radius*e.getMaxScaleOnAxis(),this}translate(e){return this.center.add(e),this}expandByPoint(e){if(this.isEmpty())return this.center.copy(e),this.radius=0,this;Mo.subVectors(e,this.center);let t=Mo.lengthSq();if(t>this.radius*this.radius){let n=Math.sqrt(t),s=(n-this.radius)*.5;this.center.addScaledVector(Mo,s/n),this.radius+=s}return this}union(e){return e.isEmpty()?this:this.isEmpty()?(this.copy(e),this):(this.center.equals(e.center)===!0?this.radius=Math.max(this.radius,e.radius):(Gh.subVectors(e.center,this.center).setLength(e.radius),this.expandByPoint(Mo.copy(e.center).add(Gh)),this.expandByPoint(Mo.copy(e.center).sub(Gh))),this)}equals(e){return e.center.equals(this.center)&&e.radius===this.radius}clone(){return new this.constructor().copy(this)}toJSON(){return{radius:this.radius,center:this.center.toArray()}}fromJSON(e){return this.radius=e.radius,this.center.fromArray(e.center),this}},wg=0,ri=new rt,Vh=new ln,Mr=new P,jn=new Sn,So=new Sn,Ci=new P,ec=new P,tc=new P,Zt=class i extends Di{constructor(){super(),this.isBufferGeometry=!0,Object.defineProperty(this,"id",{value:wg++}),this.uuid=wi(),this.name="",this.type="BufferGeometry",this.index=null,this.indirect=null,this.indirectOffset=0,this.attributes={},this.morphAttributes={},this.morphTargetsRelative=!1,this.groups=[],this.boundingBox=null,this.boundingSphere=null,this.drawRange={start:0,count:1/0},this.userData={},this._transformed=!1}getIndex(){return this.index}setIndex(e){return Array.isArray(e)?this.index=new(Y0(e)?Ur:Dr)(e,1):this.index=e,this}setIndirect(e,t=0){return this.indirect=e,this.indirectOffset=t,this}getIndirect(){return this.indirect}getAttribute(e){return this.attributes[e]}setAttribute(e,t){return this.attributes[e]=t,this}deleteAttribute(e){return delete this.attributes[e],this}hasAttribute(e){return this.attributes[e]!==void 0}addGroup(e,t,n=0){this.groups.push({start:e,count:t,materialIndex:n})}clearGroups(){this.groups=[]}setDrawRange(e,t){this.drawRange.start=e,this.drawRange.count=t}applyMatrix4(e){let t=this.attributes.position;t!==void 0&&(t.applyMatrix4(e),t.needsUpdate=!0);let n=this.attributes.normal;if(n!==void 0){let r=new Tt().getNormalMatrix(e);n.applyNormalMatrix(r),n.needsUpdate=!0}let s=this.attributes.tangent;return s!==void 0&&(s.transformDirection(e),s.needsUpdate=!0),this.boundingBox!==null&&this.computeBoundingBox(),this.boundingSphere!==null&&this.computeBoundingSphere(),this._transformed=!0,this}applyQuaternion(e){return ri.makeRotationFromQuaternion(e),this.applyMatrix4(ri),this}rotateX(e){return ri.makeRotationX(e),this.applyMatrix4(ri),this}rotateY(e){return ri.makeRotationY(e),this.applyMatrix4(ri),this}rotateZ(e){return ri.makeRotationZ(e),this.applyMatrix4(ri),this}translate(e,t,n){return ri.makeTranslation(e,t,n),this.applyMatrix4(ri),this}scale(e,t,n){return ri.makeScale(e,t,n),this.applyMatrix4(ri),this}lookAt(e){return Vh.lookAt(e),Vh.updateMatrix(),this.applyMatrix4(Vh.matrix),this}center(){return this.computeBoundingBox(),this.boundingBox.getCenter(Mr).negate(),this.translate(Mr.x,Mr.y,Mr.z),this}setFromPoints(e){let t=this.getAttribute("position");if(t===void 0){let n=[];for(let s=0,r=e.length;s<r;s++){let o=e[s];n.push(o.x,o.y,o.z||0)}this.setAttribute("position",new yt(n,3))}else{let n=Math.min(e.length,t.count);for(let s=0;s<n;s++){let r=e[s];t.setXYZ(s,r.x,r.y,r.z||0)}e.length>t.count&&ut("BufferGeometry: Buffer size too small for points data. Use .dispose() and create a new geometry."),t.needsUpdate=!0}return this}computeBoundingBox(){this.boundingBox===null&&(this.boundingBox=new Sn);let e=this.attributes.position,t=this.morphAttributes.position;if(e&&e.isGLBufferAttribute){_t("BufferGeometry.computeBoundingBox(): GLBufferAttribute requires a manual bounding box.",this),this.boundingBox.set(new P(-1/0,-1/0,-1/0),new P(1/0,1/0,1/0));return}if(e!==void 0){if(this.boundingBox.setFromBufferAttribute(e),t)for(let n=0,s=t.length;n<s;n++){let r=t[n];jn.setFromBufferAttribute(r),this.morphTargetsRelative?(ec.addVectors(this.boundingBox.min,jn.min),tc.addVectors(this.boundingBox.max,jn.max),this.boundingBox.expandByPoint(ec),this.boundingBox.expandByPoint(tc)):(this.boundingBox.expandByPoint(jn.min),this.boundingBox.expandByPoint(jn.max))}}else this.boundingBox.makeEmpty();(isNaN(this.boundingBox.min.x)||isNaN(this.boundingBox.min.y)||isNaN(this.boundingBox.min.z))&&_t('BufferGeometry.computeBoundingBox(): Computed min/max have NaN values. The "position" attribute is likely to have NaN values.',this)}computeBoundingSphere(){this.boundingSphere===null&&(this.boundingSphere=new qn);let e=this.attributes.position,t=this.morphAttributes.position;if(e&&e.isGLBufferAttribute){_t("BufferGeometry.computeBoundingSphere(): GLBufferAttribute requires a manual bounding sphere.",this),this.boundingSphere.set(new P,1/0);return}if(e){let n=this.boundingSphere.center;if(jn.setFromBufferAttribute(e),t)for(let r=0,o=t.length;r<o;r++){let a=t[r];So.setFromBufferAttribute(a),this.morphTargetsRelative?(ec.addVectors(jn.min,So.min),tc.addVectors(jn.max,So.max),jn.expandByPoint(ec),jn.expandByPoint(tc)):(jn.expandByPoint(So.min),jn.expandByPoint(So.max))}jn.getCenter(n);let s=0;for(let r=0,o=e.count;r<o;r++)Ci.fromBufferAttribute(e,r),s=Math.max(s,n.distanceToSquared(Ci));if(t)for(let r=0,o=t.length;r<o;r++){let a=t[r],c=this.morphTargetsRelative;for(let l=0,h=a.count;l<h;l++)Ci.fromBufferAttribute(a,l),c&&(Mr.fromBufferAttribute(e,l),Ci.add(Mr)),s=Math.max(s,n.distanceToSquared(Ci))}this.boundingSphere.radius=Math.sqrt(s),isNaN(this.boundingSphere.radius)&&_t('BufferGeometry.computeBoundingSphere(): Computed radius is NaN. The "position" attribute is likely to have NaN values.',this)}}computeTangents(){let e=this.index,t=this.attributes;if(e===null||t.position===void 0||t.normal===void 0||t.uv===void 0){_t("BufferGeometry: .computeTangents() failed. Missing required attributes (index, position, normal or uv)");return}let n=t.position,s=t.normal,r=t.uv,o=this.getAttribute("tangent");(o===void 0||o.count!==n.count)&&(o=new tn(new Float32Array(4*n.count),4),this.setAttribute("tangent",o));let a=[],c=[],l=new Uint8Array(n.count);for(let I=0;I<n.count;I++)a[I]=new P,c[I]=new P;let h=new P,f=new P,u=new P,d=new ye,p=new ye,_=new ye,g=new P,m=new P;function v(I,R,L){l[I]=l[R]=l[L]=1,h.fromBufferAttribute(n,I),f.fromBufferAttribute(n,R),u.fromBufferAttribute(n,L),d.fromBufferAttribute(r,I),p.fromBufferAttribute(r,R),_.fromBufferAttribute(r,L),f.sub(h),u.sub(h),p.sub(d),_.sub(d);let B=1/(p.x*_.y-_.x*p.y);isFinite(B)&&(g.copy(f).multiplyScalar(_.y).addScaledVector(u,-p.y).multiplyScalar(B),m.copy(u).multiplyScalar(p.x).addScaledVector(f,-_.x).multiplyScalar(B),a[I].add(g),a[R].add(g),a[L].add(g),c[I].add(m),c[R].add(m),c[L].add(m))}let M=this.groups;M.length===0&&(M=[{start:0,count:e.count}]);for(let I=0,R=M.length;I<R;++I){let L=M[I],B=L.start,U=L.count;for(let G=B,W=Math.min(e.count,B+U);G<W;G+=3)v(e.getX(G+0),e.getX(G+1),e.getX(G+2))}let y=new P,A=new P,S=new P,x=new P;function b(I){S.fromBufferAttribute(s,I),x.copy(S);let R=a[I];y.copy(R),y.sub(S.multiplyScalar(S.dot(R))).normalize(),y.lengthSq()===0&&(Math.abs(x.x)<.9?y.set(1,0,0):y.set(0,1,0),y.crossVectors(x,y).normalize()),A.crossVectors(x,R);let B=A.dot(c[I])<0?-1:1;o.setXYZW(I,y.x,y.y,y.z,B)}for(let I=0,R=n.count;I<R;++I)l[I]&&b(I);this._transformed=!0}computeVertexNormals(){let e=this.index,t=this.getAttribute("position");if(t!==void 0){let n=this.getAttribute("normal");if(n===void 0||n.count!==t.count)n=new tn(new Float32Array(t.count*3),3),this.setAttribute("normal",n);else for(let u=0,d=n.count;u<d;u++)n.setXYZ(u,0,0,0);let s=new P,r=new P,o=new P,a=new P,c=new P,l=new P,h=new P,f=new P;if(e)for(let u=0,d=e.count;u<d;u+=3){let p=e.getX(u+0),_=e.getX(u+1),g=e.getX(u+2);s.fromBufferAttribute(t,p),r.fromBufferAttribute(t,_),o.fromBufferAttribute(t,g),h.subVectors(o,r),f.subVectors(s,r),h.cross(f),a.fromBufferAttribute(n,p),c.fromBufferAttribute(n,_),l.fromBufferAttribute(n,g),a.add(h),c.add(h),l.add(h),n.setXYZ(p,a.x,a.y,a.z),n.setXYZ(_,c.x,c.y,c.z),n.setXYZ(g,l.x,l.y,l.z)}else for(let u=0,d=t.count;u<d;u+=3)s.fromBufferAttribute(t,u+0),r.fromBufferAttribute(t,u+1),o.fromBufferAttribute(t,u+2),h.subVectors(o,r),f.subVectors(s,r),h.cross(f),n.setXYZ(u+0,h.x,h.y,h.z),n.setXYZ(u+1,h.x,h.y,h.z),n.setXYZ(u+2,h.x,h.y,h.z);this.normalizeNormals(),n.needsUpdate=!0}}normalizeNormals(){let e=this.attributes.normal;for(let t=0,n=e.count;t<n;t++)Ci.fromBufferAttribute(e,t),Ci.normalize(),e.setXYZ(t,Ci.x,Ci.y,Ci.z)}toNonIndexed(){function e(a,c){let l=a.array,h=a.itemSize,f=a.normalized,u=new l.constructor(c.length*h),d=0,p=0;for(let _=0,g=c.length;_<g;_++){a.isInterleavedBufferAttribute?d=c[_]*a.data.stride+a.offset:d=c[_]*h;for(let m=0;m<h;m++)u[p++]=l[d++]}return new tn(u,h,f)}if(this.index===null)return ut("BufferGeometry.toNonIndexed(): BufferGeometry is already non-indexed."),this;let t=new i,n=this.index.array,s=this.attributes;for(let a in s){let c=s[a],l=e(c,n);t.setAttribute(a,l)}let r=this.morphAttributes;for(let a in r){let c=[],l=r[a];for(let h=0,f=l.length;h<f;h++){let u=l[h],d=e(u,n);c.push(d)}t.morphAttributes[a]=c}t.morphTargetsRelative=this.morphTargetsRelative;let o=this.groups;for(let a=0,c=o.length;a<c;a++){let l=o[a];t.addGroup(l.start,l.count,l.materialIndex)}return t}toJSON(){let e={metadata:{version:4.7,type:"BufferGeometry",generator:"BufferGeometry.toJSON"}};if(e.uuid=this.uuid,e.type=this.parameters!==void 0&&this._transformed===!0?"BufferGeometry":this.type,e.name=this.name,Object.keys(this.userData).length>0&&(e.userData=this.userData),this.parameters!==void 0&&this._transformed!==!0){let c=this.parameters;for(let l in c)c[l]!==void 0&&(e[l]=c[l]);return e}e.data={attributes:{}};let t=this.index;t!==null&&(e.data.index={type:t.array.constructor.name,array:Array.prototype.slice.call(t.array)});let n=this.attributes;for(let c in n){let l=n[c];e.data.attributes[c]=l.toJSON(e.data)}let s={},r=!1;for(let c in this.morphAttributes){let l=this.morphAttributes[c],h=[];for(let f=0,u=l.length;f<u;f++){let d=l[f];h.push(d.toJSON(e.data))}h.length>0&&(s[c]=h,r=!0)}r&&(e.data.morphAttributes=s,e.data.morphTargetsRelative=this.morphTargetsRelative);let o=this.groups;o.length>0&&(e.data.groups=JSON.parse(JSON.stringify(o)));let a=this.boundingSphere;return a!==null&&(e.data.boundingSphere=a.toJSON()),e}clone(){return new this.constructor().copy(this)}copy(e){this.index=null,this.attributes={},this.morphAttributes={},this.groups=[],this.boundingBox=null,this.boundingSphere=null;let t={};this.name=e.name;let n=e.index;n!==null&&this.setIndex(n.clone());let s=e.attributes;for(let l in s){let h=s[l];this.setAttribute(l,h.clone(t))}let r=e.morphAttributes;for(let l in r){let h=[],f=r[l];for(let u=0,d=f.length;u<d;u++)h.push(f[u].clone(t));this.morphAttributes[l]=h}this.morphTargetsRelative=e.morphTargetsRelative;let o=e.groups;for(let l=0,h=o.length;l<h;l++){let f=o[l];this.addGroup(f.start,f.count,f.materialIndex)}let a=e.boundingBox;a!==null&&(this.boundingBox=a.clone());let c=e.boundingSphere;return c!==null&&(this.boundingSphere=c.clone()),this.drawRange.start=e.drawRange.start,this.drawRange.count=e.drawRange.count,this.userData=e.userData,this._transformed=e._transformed,this}dispose(){this.dispatchEvent({type:"dispose"})}},Or=class{constructor(e,t){this.isInterleavedBuffer=!0,this.array=e,this.stride=t,this.count=e!==void 0?e.length/t:0,this.usage=Gu,this.updateRanges=[],this.version=0,this.uuid=wi()}onUploadCallback(){}set needsUpdate(e){e===!0&&this.version++}setUsage(e){return this.usage=e,this}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}copy(e){return this.array=new e.array.constructor(e.array),this.count=e.count,this.stride=e.stride,this.usage=e.usage,this}copyAt(e,t,n){e*=this.stride,n*=t.stride;for(let s=0,r=this.stride;s<r;s++)this.array[e+s]=t.array[n+s];return this}set(e,t=0){return this.array.set(e,t),this}clone(e){e.arrayBuffers===void 0&&(e.arrayBuffers={});let t=Nd(this.array);e.arrayBuffers[t]===void 0&&(e.arrayBuffers[t]=this.array.slice(0).buffer);let n=new this.array.constructor(e.arrayBuffers[t]),s=new this.constructor(n,this.stride);return s.setUsage(this.usage),s}onUpload(e){return this.onUploadCallback=e,this}toJSON(e){e.arrayBuffers===void 0&&(e.arrayBuffers={});let t=Nd(this.array);e.arrayBuffers[t]===void 0&&(e.arrayBuffers[t]=Array.from(new Uint32Array(this.array.slice(0).buffer)));let n={uuid:this.uuid,buffer:t,type:this.array.constructor.name,stride:this.stride};return n.usage=this.usage,n}};function Nd(i){return i.buffer._uuid===void 0&&(i.buffer._uuid=wi()),i.byteOffset===0&&i.byteLength===i.buffer.byteLength?i.buffer._uuid:i.buffer._uuid+":"+i.byteOffset+":"+i.byteLength}var Vn=new P,Fr=class i{constructor(e,t,n,s=!1){this.isInterleavedBufferAttribute=!0,this.name="",this.data=e,this.itemSize=t,this.offset=n,this.normalized=s,this._normalizationScale=e!==void 0?Gl(e.array):void 0}get count(){return this.data.count}get array(){return this.data.array}set needsUpdate(e){this.data.needsUpdate=e}applyMatrix4(e){for(let t=0,n=this.data.count;t<n;t++)Vn.fromBufferAttribute(this,t),Vn.applyMatrix4(e),this.setXYZ(t,Vn.x,Vn.y,Vn.z);return this}applyNormalMatrix(e){for(let t=0,n=this.count;t<n;t++)Vn.fromBufferAttribute(this,t),Vn.applyNormalMatrix(e),this.setXYZ(t,Vn.x,Vn.y,Vn.z);return this}transformDirection(e){for(let t=0,n=this.count;t<n;t++)Vn.fromBufferAttribute(this,t),Vn.transformDirection(e),this.setXYZ(t,Vn.x,Vn.y,Vn.z);return this}getComponent(e,t){let n=this.array[e*this.data.stride+this.offset+t];return this.normalized&&(n=this._denormalize(n)),n}setComponent(e,t,n){return this.normalized&&(n=this._normalize(n)),this.data.array[e*this.data.stride+this.offset+t]=n,this}setX(e,t){return this.normalized&&(t=this._normalize(t)),this.data.array[e*this.data.stride+this.offset]=t,this}setY(e,t){return this.normalized&&(t=this._normalize(t)),this.data.array[e*this.data.stride+this.offset+1]=t,this}setZ(e,t){return this.normalized&&(t=this._normalize(t)),this.data.array[e*this.data.stride+this.offset+2]=t,this}setW(e,t){return this.normalized&&(t=this._normalize(t)),this.data.array[e*this.data.stride+this.offset+3]=t,this}getX(e){let t=this.data.array[e*this.data.stride+this.offset];return this.normalized&&(t=this._denormalize(t)),t}getY(e){let t=this.data.array[e*this.data.stride+this.offset+1];return this.normalized&&(t=this._denormalize(t)),t}getZ(e){let t=this.data.array[e*this.data.stride+this.offset+2];return this.normalized&&(t=this._denormalize(t)),t}getW(e){let t=this.data.array[e*this.data.stride+this.offset+3];return this.normalized&&(t=this._denormalize(t)),t}setXY(e,t,n){return e=e*this.data.stride+this.offset,this.normalized&&(t=this._normalize(t),n=this._normalize(n)),this.data.array[e+0]=t,this.data.array[e+1]=n,this}setXYZ(e,t,n,s){return e=e*this.data.stride+this.offset,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s)),this.data.array[e+0]=t,this.data.array[e+1]=n,this.data.array[e+2]=s,this}setXYZW(e,t,n,s,r){return e=e*this.data.stride+this.offset,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s),r=this._normalize(r)),this.data.array[e+0]=t,this.data.array[e+1]=n,this.data.array[e+2]=s,this.data.array[e+3]=r,this}clone(e){if(e===void 0){Uo("InterleavedBufferAttribute.clone(): Cloning an interleaved buffer attribute will de-interleave buffer data.");let t=[];for(let n=0;n<this.count;n++){let s=n*this.data.stride+this.offset;for(let r=0;r<this.itemSize;r++)t.push(this.data.array[s+r])}return new tn(new this.array.constructor(t),this.itemSize,this.normalized)}else return e.interleavedBuffers===void 0&&(e.interleavedBuffers={}),e.interleavedBuffers[this.data.uuid]===void 0&&(e.interleavedBuffers[this.data.uuid]=this.data.clone(e)),new i(e.interleavedBuffers[this.data.uuid],this.itemSize,this.offset,this.normalized)}toJSON(e){if(e===void 0){Uo("InterleavedBufferAttribute.toJSON(): Serializing an interleaved buffer attribute will de-interleave buffer data.");let t=[];for(let n=0;n<this.count;n++){let s=n*this.data.stride+this.offset;for(let r=0;r<this.itemSize;r++)t.push(this.data.array[s+r])}return{itemSize:this.itemSize,type:this.array.constructor.name,array:t,normalized:this.normalized}}else return e.interleavedBuffers===void 0&&(e.interleavedBuffers={}),e.interleavedBuffers[this.data.uuid]===void 0&&(e.interleavedBuffers[this.data.uuid]=this.data.toJSON(e)),{isInterleavedBufferAttribute:!0,itemSize:this.itemSize,data:this.data.uuid,offset:this.offset,normalized:this.normalized}}_denormalize(e){let t=this._normalizationScale;return t!==void 0?Math.max(e/t,-1):Wu(e,this.data.array)}_normalize(e){let t=this._normalizationScale;return t!==void 0?Math.round(e*t):Xu(e,this.data.array)}},Hh=new P,Ag=new P,Eg=new Tt,vi=class{constructor(e=new P(1,0,0),t=0){this.isPlane=!0,this.normal=e,this.constant=t}set(e,t){return this.normal.copy(e),this.constant=t,this}setComponents(e,t,n,s){return this.normal.set(e,t,n),this.constant=s,this}setFromNormalAndCoplanarPoint(e,t){return this.normal.copy(e),this.constant=-t.dot(this.normal),this}setFromCoplanarPoints(e,t,n){let s=Hh.subVectors(n,t).cross(Ag.subVectors(e,t)).normalize();return this.setFromNormalAndCoplanarPoint(s,e),this}copy(e){return this.normal.copy(e.normal),this.constant=e.constant,this}normalize(){let e=1/this.normal.length();return this.normal.multiplyScalar(e),this.constant*=e,this}negate(){return this.constant*=-1,this.normal.negate(),this}distanceToPoint(e){return this.normal.dot(e)+this.constant}distanceToSphere(e){return this.distanceToPoint(e.center)-e.radius}projectPoint(e,t){return t.copy(e).addScaledVector(this.normal,-this.distanceToPoint(e))}intersectLine(e,t,n=!0){let s=e.delta(Hh),r=this.normal.dot(s);if(r===0)return this.distanceToPoint(e.start)===0?t.copy(e.start):null;let o=-(e.start.dot(this.normal)+this.constant)/r;return n===!0&&(o<0||o>1)?null:t.copy(e.start).addScaledVector(s,o)}intersectsLine(e){let t=this.distanceToPoint(e.start),n=this.distanceToPoint(e.end);return t<0&&n>0||n<0&&t>0}intersectsBox(e){return e.intersectsPlane(this)}intersectsSphere(e){return e.intersectsPlane(this)}coplanarPoint(e){return e.copy(this.normal).multiplyScalar(-this.constant)}applyMatrix4(e,t){let n=t||Eg.getNormalMatrix(e),s=this.coplanarPoint(Hh).applyMatrix4(e),r=this.normal.applyMatrix3(n).normalize();return this.constant=-s.dot(r),this}translate(e){return this.constant-=e.dot(this.normal),this}equals(e){return e.normal.equals(this.normal)&&e.constant===this.constant}clone(){return new this.constructor().copy(this)}toJSON(){return{normal:this.normal.toArray(),constant:this.constant}}fromJSON(e){return this.normal.fromArray(e.normal),this.constant=e.constant,this}},Cg=0,Kn=class extends Di{constructor(){super(),this.isMaterial=!0,Object.defineProperty(this,"id",{value:Cg++}),this.uuid=wi(),this.name="",this.type="Material",this.blending=Qr,this.side=Bi,this.vertexColors=!1,this.opacity=1,this.transparent=!1,this.alphaHash=!1,this.blendSrc=vu,this.blendDst=yu,this.blendEquation=tr,this.blendSrcAlpha=null,this.blendDstAlpha=null,this.blendEquationAlpha=null,this.blendColor=new ot(0,0,0),this.blendAlpha=0,this.depthFunc=Er,this.depthTest=!0,this.depthWrite=!0,this.stencilWriteMask=255,this.stencilFunc=Vp,this.stencilRef=0,this.stencilFuncMask=255,this.stencilFail=Ec,this.stencilZFail=Ec,this.stencilZPass=Ec,this.stencilWrite=!1,this.clippingPlanes=null,this.clipIntersection=!1,this.clipShadows=!1,this.shadowSide=null,this.colorWrite=!0,this.precision=null,this.polygonOffset=!1,this.polygonOffsetFactor=0,this.polygonOffsetUnits=0,this.dithering=!1,this.alphaToCoverage=!1,this.premultipliedAlpha=!1,this.forceSinglePass=!1,this.allowOverride=!0,this.visible=!0,this.toneMapped=!0,this.userData={},this.version=0,this._alphaTest=0}get alphaTest(){return this._alphaTest}set alphaTest(e){this._alphaTest>0!=e>0&&this.version++,this._alphaTest=e}onBeforeRender(){}onBeforeCompile(){}customProgramCacheKey(){return this.onBeforeCompile.toString()}setValues(e){if(e!==void 0)for(let t in e){let n=e[t];if(n===void 0){ut(`Material: parameter '${t}' has value of undefined.`);continue}let s=this[t];if(s===void 0){ut(`Material: '${t}' is not a property of THREE.${this.type}.`);continue}s&&s.isColor?s.set(n):s&&s.isVector2&&n&&n.isVector2||s&&s.isEuler&&n&&n.isEuler||s&&s.isVector3&&n&&n.isVector3?s.copy(n):this[t]=n}}toJSON(e){let t=e===void 0||typeof e=="string";t&&(e={textures:{},images:{}});let n={metadata:{version:4.7,type:"Material",generator:"Material.toJSON"}};n.uuid=this.uuid,n.type=this.type,n.blending=this.blending,n.side=this.side,n.shadowSide=this.shadowSide,n.vertexColors=this.vertexColors,n.opacity=this.opacity,n.transparent=this.transparent,n.blendSrc=this.blendSrc,n.blendDst=this.blendDst,n.blendEquation=this.blendEquation,n.blendSrcAlpha=this.blendSrcAlpha,n.blendDstAlpha=this.blendDstAlpha,n.blendEquationAlpha=this.blendEquationAlpha,n.blendColor=this.blendColor.getHex(),n.blendAlpha=this.blendAlpha,n.depthFunc=this.depthFunc,n.depthTest=this.depthTest,n.depthWrite=this.depthWrite,n.colorWrite=this.colorWrite,n.clipIntersection=this.clipIntersection,n.clipShadows=this.clipShadows,n.stencilWriteMask=this.stencilWriteMask,n.stencilFunc=this.stencilFunc,n.stencilRef=this.stencilRef,n.stencilFuncMask=this.stencilFuncMask,n.stencilFail=this.stencilFail,n.stencilZFail=this.stencilZFail,n.stencilZPass=this.stencilZPass,n.stencilWrite=this.stencilWrite,n.polygonOffset=this.polygonOffset,n.polygonOffsetFactor=this.polygonOffsetFactor,n.polygonOffsetUnits=this.polygonOffsetUnits,n.dithering=this.dithering,n.alphaTest=this.alphaTest,n.alphaHash=this.alphaHash,n.alphaToCoverage=this.alphaToCoverage,n.premultipliedAlpha=this.premultipliedAlpha,n.forceSinglePass=this.forceSinglePass,n.allowOverride=this.allowOverride,n.visible=this.visible,n.toneMapped=this.toneMapped,n.name=this.name,this.color&&this.color.isColor&&(n.color=this.color.getHex()),this.roughness!==void 0&&(n.roughness=this.roughness),this.metalness!==void 0&&(n.metalness=this.metalness),this.sheen!==void 0&&(n.sheen=this.sheen),this.sheenColor&&this.sheenColor.isColor&&(n.sheenColor=this.sheenColor.getHex()),this.sheenRoughness!==void 0&&(n.sheenRoughness=this.sheenRoughness),this.emissive&&this.emissive.isColor&&(n.emissive=this.emissive.getHex()),this.emissiveIntensity!==void 0&&(n.emissiveIntensity=this.emissiveIntensity),this.specular&&this.specular.isColor&&(n.specular=this.specular.getHex()),this.specularIntensity!==void 0&&(n.specularIntensity=this.specularIntensity),this.specularColor&&this.specularColor.isColor&&(n.specularColor=this.specularColor.getHex()),this.shininess!==void 0&&(n.shininess=this.shininess),this.clearcoat!==void 0&&(n.clearcoat=this.clearcoat),this.clearcoatRoughness!==void 0&&(n.clearcoatRoughness=this.clearcoatRoughness),this.diffuseRoughness!==void 0&&(n.diffuseRoughness=this.diffuseRoughness),this.diffuseRoughnessMap&&this.diffuseRoughnessMap.isTexture&&(n.diffuseRoughnessMap=this.diffuseRoughnessMap.toJSON(e).uuid),this.clearcoatMap&&this.clearcoatMap.isTexture&&(n.clearcoatMap=this.clearcoatMap.toJSON(e).uuid),this.clearcoatRoughnessMap&&this.clearcoatRoughnessMap.isTexture&&(n.clearcoatRoughnessMap=this.clearcoatRoughnessMap.toJSON(e).uuid),this.clearcoatNormalMap&&this.clearcoatNormalMap.isTexture&&(n.clearcoatNormalMap=this.clearcoatNormalMap.toJSON(e).uuid,n.clearcoatNormalScale=this.clearcoatNormalScale.toArray()),this.sheenColorMap&&this.sheenColorMap.isTexture&&(n.sheenColorMap=this.sheenColorMap.toJSON(e).uuid),this.sheenRoughnessMap&&this.sheenRoughnessMap.isTexture&&(n.sheenRoughnessMap=this.sheenRoughnessMap.toJSON(e).uuid),this.dispersion!==void 0&&(n.dispersion=this.dispersion),this.retroreflectivity!==void 0&&(n.retroreflectivity=this.retroreflectivity),this.iridescence!==void 0&&(n.iridescence=this.iridescence),this.iridescenceIOR!==void 0&&(n.iridescenceIOR=this.iridescenceIOR),this.iridescenceThicknessMinimum!==void 0&&(n.iridescenceThicknessMinimum=this.iridescenceThicknessMinimum),this.iridescenceThicknessMaximum!==void 0&&(n.iridescenceThicknessMaximum=this.iridescenceThicknessMaximum),this.iridescenceMap&&this.iridescenceMap.isTexture&&(n.iridescenceMap=this.iridescenceMap.toJSON(e).uuid),this.iridescenceThicknessMap&&this.iridescenceThicknessMap.isTexture&&(n.iridescenceThicknessMap=this.iridescenceThicknessMap.toJSON(e).uuid),this.anisotropy!==void 0&&(n.anisotropy=this.anisotropy),this.anisotropyRotation!==void 0&&(n.anisotropyRotation=this.anisotropyRotation),this.anisotropyMap&&this.anisotropyMap.isTexture&&(n.anisotropyMap=this.anisotropyMap.toJSON(e).uuid),this.map&&this.map.isTexture&&(n.map=this.map.toJSON(e).uuid),this.matcap&&this.matcap.isTexture&&(n.matcap=this.matcap.toJSON(e).uuid),this.alphaMap&&this.alphaMap.isTexture&&(n.alphaMap=this.alphaMap.toJSON(e).uuid),this.lightMap&&this.lightMap.isTexture&&(n.lightMap=this.lightMap.toJSON(e).uuid,n.lightMapIntensity=this.lightMapIntensity),this.aoMap&&this.aoMap.isTexture&&(n.aoMap=this.aoMap.toJSON(e).uuid,n.aoMapIntensity=this.aoMapIntensity),this.bumpMap&&this.bumpMap.isTexture&&(n.bumpMap=this.bumpMap.toJSON(e).uuid,n.bumpScale=this.bumpScale),this.normalMap&&this.normalMap.isTexture&&(n.normalMap=this.normalMap.toJSON(e).uuid,n.normalMapType=this.normalMapType,n.normalScale=this.normalScale.toArray()),this.displacementMap&&this.displacementMap.isTexture&&(n.displacementMap=this.displacementMap.toJSON(e).uuid,n.displacementScale=this.displacementScale,n.displacementBias=this.displacementBias),this.roughnessMap&&this.roughnessMap.isTexture&&(n.roughnessMap=this.roughnessMap.toJSON(e).uuid),this.metalnessMap&&this.metalnessMap.isTexture&&(n.metalnessMap=this.metalnessMap.toJSON(e).uuid),this.emissiveMap&&this.emissiveMap.isTexture&&(n.emissiveMap=this.emissiveMap.toJSON(e).uuid),this.specularMap&&this.specularMap.isTexture&&(n.specularMap=this.specularMap.toJSON(e).uuid),this.specularIntensityMap&&this.specularIntensityMap.isTexture&&(n.specularIntensityMap=this.specularIntensityMap.toJSON(e).uuid),this.specularColorMap&&this.specularColorMap.isTexture&&(n.specularColorMap=this.specularColorMap.toJSON(e).uuid),this.envMap&&this.envMap.isTexture&&(n.envMap=this.envMap.toJSON(e).uuid,this.combine!==void 0&&(n.combine=this.combine)),this.envMapRotation!==void 0&&(n.envMapRotation=this.envMapRotation.toArray()),this.envMapIntensity!==void 0&&(n.envMapIntensity=this.envMapIntensity),this.reflectivity!==void 0&&(n.reflectivity=this.reflectivity),this.refractionRatio!==void 0&&(n.refractionRatio=this.refractionRatio),this.gradientMap&&this.gradientMap.isTexture&&(n.gradientMap=this.gradientMap.toJSON(e).uuid),this.transmission!==void 0&&(n.transmission=this.transmission),this.transmissionMap&&this.transmissionMap.isTexture&&(n.transmissionMap=this.transmissionMap.toJSON(e).uuid),this.thickness!==void 0&&(n.thickness=this.thickness),this.thicknessMap&&this.thicknessMap.isTexture&&(n.thicknessMap=this.thicknessMap.toJSON(e).uuid),this.attenuationDistance!==void 0&&(n.attenuationDistance=this.attenuationDistance),this.attenuationColor!==void 0&&(n.attenuationColor=this.attenuationColor.getHex()),this.size!==void 0&&(n.size=this.size),this.sizeAttenuation!==void 0&&(n.sizeAttenuation=this.sizeAttenuation),Array.isArray(this.clippingPlanes)&&this.clippingPlanes.length>0&&(n.clippingPlanes=this.clippingPlanes.map(r=>r.toJSON())),this.rotation!==void 0&&(n.rotation=this.rotation),this.depthPacking!==void 0&&(n.depthPacking=this.depthPacking),this.linewidth!==void 0&&(n.linewidth=this.linewidth),this.linecap!==void 0&&(n.linecap=this.linecap),this.linejoin!==void 0&&(n.linejoin=this.linejoin),this.dashSize!==void 0&&(n.dashSize=this.dashSize),this.gapSize!==void 0&&(n.gapSize=this.gapSize),this.scale!==void 0&&(n.scale=this.scale),this.wireframe!==void 0&&(n.wireframe=this.wireframe),this.wireframeLinewidth!==void 0&&(n.wireframeLinewidth=this.wireframeLinewidth),this.wireframeLinecap!==void 0&&(n.wireframeLinecap=this.wireframeLinecap),this.wireframeLinejoin!==void 0&&(n.wireframeLinejoin=this.wireframeLinejoin),this.flatShading!==void 0&&(n.flatShading=this.flatShading),this.fog!==void 0&&(n.fog=this.fog),Object.keys(this.userData).length>0&&(n.userData=this.userData);function s(r){let o=[];for(let a in r){let c=r[a];delete c.metadata,o.push(c)}return o}if(t){let r=s(e.textures),o=s(e.images);r.length>0&&(n.textures=r),o.length>0&&(n.images=o)}return n}fromJSON(e,t){if(e.uuid!==void 0&&(this.uuid=e.uuid),e.name!==void 0&&(this.name=e.name),e.color!==void 0&&this.color!==void 0&&this.color.setHex(e.color),e.roughness!==void 0&&(this.roughness=e.roughness),e.metalness!==void 0&&(this.metalness=e.metalness),e.sheen!==void 0&&(this.sheen=e.sheen),e.sheenColor!==void 0&&(this.sheenColor=new ot().setHex(e.sheenColor)),e.sheenRoughness!==void 0&&(this.sheenRoughness=e.sheenRoughness),e.emissive!==void 0&&this.emissive!==void 0&&this.emissive.setHex(e.emissive),e.specular!==void 0&&this.specular!==void 0&&this.specular.setHex(e.specular),e.specularIntensity!==void 0&&(this.specularIntensity=e.specularIntensity),e.specularColor!==void 0&&this.specularColor!==void 0&&this.specularColor.setHex(e.specularColor),e.shininess!==void 0&&(this.shininess=e.shininess),e.clearcoat!==void 0&&(this.clearcoat=e.clearcoat),e.clearcoatRoughness!==void 0&&(this.clearcoatRoughness=e.clearcoatRoughness),e.diffuseRoughness!==void 0&&(this.diffuseRoughness=e.diffuseRoughness),e.dispersion!==void 0&&(this.dispersion=e.dispersion),e.retroreflectivity!==void 0&&(this.retroreflectivity=e.retroreflectivity),e.iridescence!==void 0&&(this.iridescence=e.iridescence),e.iridescenceIOR!==void 0&&(this.iridescenceIOR=e.iridescenceIOR),e.iridescenceThicknessMinimum!==void 0&&(this.iridescenceThicknessMinimum=e.iridescenceThicknessMinimum),e.iridescenceThicknessMaximum!==void 0&&(this.iridescenceThicknessMaximum=e.iridescenceThicknessMaximum),e.iridescenceThicknessRange!==void 0&&(this.iridescenceThicknessMinimum=e.iridescenceThicknessRange[0],this.iridescenceThicknessMaximum=e.iridescenceThicknessRange[1]),e.transmission!==void 0&&(this.transmission=e.transmission),e.thickness!==void 0&&(this.thickness=e.thickness),e.attenuationDistance!==void 0&&(this.attenuationDistance=e.attenuationDistance===null?1/0:e.attenuationDistance),e.attenuationColor!==void 0&&this.attenuationColor!==void 0&&this.attenuationColor.setHex(e.attenuationColor),e.anisotropy!==void 0&&(this.anisotropy=e.anisotropy),e.anisotropyRotation!==void 0&&(this.anisotropyRotation=e.anisotropyRotation),e.fog!==void 0&&(this.fog=e.fog),e.flatShading!==void 0&&(this.flatShading=e.flatShading),e.blending!==void 0&&(this.blending=e.blending),e.combine!==void 0&&(this.combine=e.combine),e.side!==void 0&&(this.side=e.side),e.shadowSide!==void 0&&(this.shadowSide=e.shadowSide),e.opacity!==void 0&&(this.opacity=e.opacity),e.transparent!==void 0&&(this.transparent=e.transparent),e.alphaTest!==void 0&&(this.alphaTest=e.alphaTest),e.alphaHash!==void 0&&(this.alphaHash=e.alphaHash),e.depthFunc!==void 0&&(this.depthFunc=e.depthFunc),e.depthTest!==void 0&&(this.depthTest=e.depthTest),e.depthWrite!==void 0&&(this.depthWrite=e.depthWrite),e.colorWrite!==void 0&&(this.colorWrite=e.colorWrite),e.clippingPlanes!==void 0&&(this.clippingPlanes=e.clippingPlanes.map(n=>new vi().fromJSON(n))),e.clipIntersection!==void 0&&(this.clipIntersection=e.clipIntersection),e.clipShadows!==void 0&&(this.clipShadows=e.clipShadows),e.depthPacking!==void 0&&(this.depthPacking=e.depthPacking),e.blendSrc!==void 0&&(this.blendSrc=e.blendSrc),e.blendDst!==void 0&&(this.blendDst=e.blendDst),e.blendEquation!==void 0&&(this.blendEquation=e.blendEquation),e.blendSrcAlpha!==void 0&&(this.blendSrcAlpha=e.blendSrcAlpha),e.blendDstAlpha!==void 0&&(this.blendDstAlpha=e.blendDstAlpha),e.blendEquationAlpha!==void 0&&(this.blendEquationAlpha=e.blendEquationAlpha),e.blendColor!==void 0&&this.blendColor!==void 0&&this.blendColor.setHex(e.blendColor),e.blendAlpha!==void 0&&(this.blendAlpha=e.blendAlpha),e.stencilWriteMask!==void 0&&(this.stencilWriteMask=e.stencilWriteMask),e.stencilFunc!==void 0&&(this.stencilFunc=e.stencilFunc),e.stencilRef!==void 0&&(this.stencilRef=e.stencilRef),e.stencilFuncMask!==void 0&&(this.stencilFuncMask=e.stencilFuncMask),e.stencilFail!==void 0&&(this.stencilFail=e.stencilFail),e.stencilZFail!==void 0&&(this.stencilZFail=e.stencilZFail),e.stencilZPass!==void 0&&(this.stencilZPass=e.stencilZPass),e.stencilWrite!==void 0&&(this.stencilWrite=e.stencilWrite),e.wireframe!==void 0&&(this.wireframe=e.wireframe),e.wireframeLinewidth!==void 0&&(this.wireframeLinewidth=e.wireframeLinewidth),e.wireframeLinecap!==void 0&&(this.wireframeLinecap=e.wireframeLinecap),e.wireframeLinejoin!==void 0&&(this.wireframeLinejoin=e.wireframeLinejoin),e.rotation!==void 0&&(this.rotation=e.rotation),e.linewidth!==void 0&&(this.linewidth=e.linewidth),e.linecap!==void 0&&(this.linecap=e.linecap),e.linejoin!==void 0&&(this.linejoin=e.linejoin),e.dashSize!==void 0&&(this.dashSize=e.dashSize),e.gapSize!==void 0&&(this.gapSize=e.gapSize),e.scale!==void 0&&(this.scale=e.scale),e.polygonOffset!==void 0&&(this.polygonOffset=e.polygonOffset),e.polygonOffsetFactor!==void 0&&(this.polygonOffsetFactor=e.polygonOffsetFactor),e.polygonOffsetUnits!==void 0&&(this.polygonOffsetUnits=e.polygonOffsetUnits),e.dithering!==void 0&&(this.dithering=e.dithering),e.alphaToCoverage!==void 0&&(this.alphaToCoverage=e.alphaToCoverage),e.premultipliedAlpha!==void 0&&(this.premultipliedAlpha=e.premultipliedAlpha),e.forceSinglePass!==void 0&&(this.forceSinglePass=e.forceSinglePass),e.allowOverride!==void 0&&(this.allowOverride=e.allowOverride),e.visible!==void 0&&(this.visible=e.visible),e.toneMapped!==void 0&&(this.toneMapped=e.toneMapped),e.userData!==void 0&&(this.userData=e.userData),e.vertexColors!==void 0&&(typeof e.vertexColors=="number"?this.vertexColors=e.vertexColors>0:this.vertexColors=e.vertexColors),e.size!==void 0&&(this.size=e.size),e.sizeAttenuation!==void 0&&(this.sizeAttenuation=e.sizeAttenuation),e.map!==void 0&&(this.map=t[e.map]||null),e.matcap!==void 0&&(this.matcap=t[e.matcap]||null),e.alphaMap!==void 0&&(this.alphaMap=t[e.alphaMap]||null),e.bumpMap!==void 0&&(this.bumpMap=t[e.bumpMap]||null),e.bumpScale!==void 0&&(this.bumpScale=e.bumpScale),e.normalMap!==void 0&&(this.normalMap=t[e.normalMap]||null),e.normalMapType!==void 0&&(this.normalMapType=e.normalMapType),e.normalScale!==void 0){let n=e.normalScale;Array.isArray(n)===!1&&(n=[n,n]),this.normalScale=new ye().fromArray(n)}return e.displacementMap!==void 0&&(this.displacementMap=t[e.displacementMap]||null),e.displacementScale!==void 0&&(this.displacementScale=e.displacementScale),e.displacementBias!==void 0&&(this.displacementBias=e.displacementBias),e.roughnessMap!==void 0&&(this.roughnessMap=t[e.roughnessMap]||null),e.metalnessMap!==void 0&&(this.metalnessMap=t[e.metalnessMap]||null),e.emissiveMap!==void 0&&(this.emissiveMap=t[e.emissiveMap]||null),e.emissiveIntensity!==void 0&&(this.emissiveIntensity=e.emissiveIntensity),e.specularMap!==void 0&&(this.specularMap=t[e.specularMap]||null),e.specularIntensityMap!==void 0&&(this.specularIntensityMap=t[e.specularIntensityMap]||null),e.specularColorMap!==void 0&&(this.specularColorMap=t[e.specularColorMap]||null),e.envMap!==void 0&&(this.envMap=t[e.envMap]||null),e.envMapRotation!==void 0&&this.envMapRotation.fromArray(e.envMapRotation),e.envMapIntensity!==void 0&&(this.envMapIntensity=e.envMapIntensity),e.reflectivity!==void 0&&(this.reflectivity=e.reflectivity),e.refractionRatio!==void 0&&(this.refractionRatio=e.refractionRatio),e.lightMap!==void 0&&(this.lightMap=t[e.lightMap]||null),e.lightMapIntensity!==void 0&&(this.lightMapIntensity=e.lightMapIntensity),e.aoMap!==void 0&&(this.aoMap=t[e.aoMap]||null),e.aoMapIntensity!==void 0&&(this.aoMapIntensity=e.aoMapIntensity),e.gradientMap!==void 0&&(this.gradientMap=t[e.gradientMap]||null),e.clearcoatMap!==void 0&&(this.clearcoatMap=t[e.clearcoatMap]||null),e.clearcoatRoughnessMap!==void 0&&(this.clearcoatRoughnessMap=t[e.clearcoatRoughnessMap]||null),e.clearcoatNormalMap!==void 0&&(this.clearcoatNormalMap=t[e.clearcoatNormalMap]||null),e.clearcoatNormalScale!==void 0&&(this.clearcoatNormalScale=new ye().fromArray(e.clearcoatNormalScale)),e.diffuseRoughnessMap!==void 0&&(this.diffuseRoughnessMap=t[e.diffuseRoughnessMap]||null),e.iridescenceMap!==void 0&&(this.iridescenceMap=t[e.iridescenceMap]||null),e.iridescenceThicknessMap!==void 0&&(this.iridescenceThicknessMap=t[e.iridescenceThicknessMap]||null),e.transmissionMap!==void 0&&(this.transmissionMap=t[e.transmissionMap]||null),e.thicknessMap!==void 0&&(this.thicknessMap=t[e.thicknessMap]||null),e.anisotropyMap!==void 0&&(this.anisotropyMap=t[e.anisotropyMap]||null),e.sheenColorMap!==void 0&&(this.sheenColorMap=t[e.sheenColorMap]||null),e.sheenRoughnessMap!==void 0&&(this.sheenRoughnessMap=t[e.sheenRoughnessMap]||null),this}clone(){return new this.constructor().copy(this)}copy(e){this.name=e.name,this.blending=e.blending,this.side=e.side,this.vertexColors=e.vertexColors,this.opacity=e.opacity,this.transparent=e.transparent,this.blendSrc=e.blendSrc,this.blendDst=e.blendDst,this.blendEquation=e.blendEquation,this.blendSrcAlpha=e.blendSrcAlpha,this.blendDstAlpha=e.blendDstAlpha,this.blendEquationAlpha=e.blendEquationAlpha,this.blendColor.copy(e.blendColor),this.blendAlpha=e.blendAlpha,this.depthFunc=e.depthFunc,this.depthTest=e.depthTest,this.depthWrite=e.depthWrite,this.stencilWriteMask=e.stencilWriteMask,this.stencilFunc=e.stencilFunc,this.stencilRef=e.stencilRef,this.stencilFuncMask=e.stencilFuncMask,this.stencilFail=e.stencilFail,this.stencilZFail=e.stencilZFail,this.stencilZPass=e.stencilZPass,this.stencilWrite=e.stencilWrite;let t=e.clippingPlanes,n=null;if(t!==null){let s=t.length;n=new Array(s);for(let r=0;r!==s;++r)n[r]=t[r].clone()}return this.clippingPlanes=n,this.clipIntersection=e.clipIntersection,this.clipShadows=e.clipShadows,this.shadowSide=e.shadowSide,this.colorWrite=e.colorWrite,this.precision=e.precision,this.polygonOffset=e.polygonOffset,this.polygonOffsetFactor=e.polygonOffsetFactor,this.polygonOffsetUnits=e.polygonOffsetUnits,this.dithering=e.dithering,this.alphaTest=e.alphaTest,this.alphaHash=e.alphaHash,this.alphaToCoverage=e.alphaToCoverage,this.premultipliedAlpha=e.premultipliedAlpha,this.forceSinglePass=e.forceSinglePass,this.allowOverride=e.allowOverride,this.visible=e.visible,this.toneMapped=e.toneMapped,this.userData=JSON.parse(JSON.stringify(e.userData)),this}dispose(){this.dispatchEvent({type:"dispose"})}set needsUpdate(e){e===!0&&this.version++}};var is=new P,Wh=new P,nc=new P,ic=new P,as=class{constructor(e=new P,t=new P(0,0,-1)){this.origin=e,this.direction=t}set(e,t){return this.origin.copy(e),this.direction.copy(t),this}copy(e){return this.origin.copy(e.origin),this.direction.copy(e.direction),this}at(e,t){return t.copy(this.origin).addScaledVector(this.direction,e)}lookAt(e){return this.direction.copy(e).sub(this.origin).normalize(),this}recast(e){return this.origin.copy(this.at(e,is)),this}closestPointToPoint(e,t){t.subVectors(e,this.origin);let n=t.dot(this.direction);return n<0?t.copy(this.origin):t.copy(this.origin).addScaledVector(this.direction,n)}distanceToPoint(e){return Math.sqrt(this.distanceSqToPoint(e))}distanceSqToPoint(e){let t=is.subVectors(e,this.origin).dot(this.direction);return t<0?this.origin.distanceToSquared(e):(is.copy(this.origin).addScaledVector(this.direction,t),is.distanceToSquared(e))}distanceSqToSegment(e,t,n,s){Wh.copy(e).add(t).multiplyScalar(.5),nc.copy(t).sub(e).normalize(),ic.copy(this.origin).sub(Wh);let r=e.distanceTo(t)*.5,o=-this.direction.dot(nc),a=ic.dot(this.direction),c=-ic.dot(nc),l=ic.lengthSq(),h=Math.abs(1-o*o),f,u,d,p;if(h>0)if(f=o*c-a,u=o*a-c,p=r*h,f>=0)if(u>=-p)if(u<=p){let _=1/h;f*=_,u*=_,d=f*(f+o*u+2*a)+u*(o*f+u+2*c)+l}else u=r,f=Math.max(0,-(o*u+a)),d=-f*f+u*(u+2*c)+l;else u=-r,f=Math.max(0,-(o*u+a)),d=-f*f+u*(u+2*c)+l;else u<=-p?(f=Math.max(0,-(-o*r+a)),u=f>0?-r:Math.min(Math.max(-r,-c),r),d=-f*f+u*(u+2*c)+l):u<=p?(f=0,u=Math.min(Math.max(-r,-c),r),d=u*(u+2*c)+l):(f=Math.max(0,-(o*r+a)),u=f>0?r:Math.min(Math.max(-r,-c),r),d=-f*f+u*(u+2*c)+l);else u=o>0?-r:r,f=Math.max(0,-(o*u+a)),d=-f*f+u*(u+2*c)+l;return n&&n.copy(this.origin).addScaledVector(this.direction,f),s&&s.copy(Wh).addScaledVector(nc,u),d}intersectSphere(e,t){if(e.radius<0)return null;is.subVectors(e.center,this.origin);let n=is.dot(this.direction),s=is.dot(is)-n*n,r=e.radius*e.radius;if(s>r)return null;let o=Math.sqrt(r-s),a=n-o,c=n+o;return c<0?null:a<0?this.at(c,t):this.at(a,t)}intersectsSphere(e){return e.radius<0?!1:this.distanceSqToPoint(e.center)<=e.radius*e.radius}distanceToPlane(e){let t=e.normal.dot(this.direction);if(t===0)return e.distanceToPoint(this.origin)===0?0:null;let n=-(this.origin.dot(e.normal)+e.constant)/t;return n>=0?n:null}intersectPlane(e,t){let n=this.distanceToPlane(e);return n===null?null:this.at(n,t)}intersectsPlane(e){let t=e.distanceToPoint(this.origin);return t===0||e.normal.dot(this.direction)*t<0}intersectBox(e,t){let n,s,r,o,a,c,l=1/this.direction.x,h=1/this.direction.y,f=1/this.direction.z,u=this.origin;return l>=0?(n=(e.min.x-u.x)*l,s=(e.max.x-u.x)*l):(n=(e.max.x-u.x)*l,s=(e.min.x-u.x)*l),h>=0?(r=(e.min.y-u.y)*h,o=(e.max.y-u.y)*h):(r=(e.max.y-u.y)*h,o=(e.min.y-u.y)*h),n>o||r>s||((r>n||isNaN(n))&&(n=r),(o<s||isNaN(s))&&(s=o),f>=0?(a=(e.min.z-u.z)*f,c=(e.max.z-u.z)*f):(a=(e.max.z-u.z)*f,c=(e.min.z-u.z)*f),n>c||a>s)||((a>n||n!==n)&&(n=a),(c<s||s!==s)&&(s=c),s<0)?null:this.at(n>=0?n:s,t)}intersectsBox(e){return this.intersectBox(e,is)!==null}intersectTriangle(e,t,n,s,r){let o=this.origin,a=this.direction,c=a.x,l=a.y,h=a.z,f=e.x-o.x,u=e.y-o.y,d=e.z-o.z,p=t.x-o.x,_=t.y-o.y,g=t.z-o.z,m=n.x-o.x,v=n.y-o.y,M=n.z-o.z,y=Math.abs(c),A=Math.abs(l),S=Math.abs(h),x,b,I,R,L,B,U,G,W,Q,k,J;if(y>=A&&y>=S?(I=c,B=f,W=p,J=m,c>=0?(x=l,b=h,R=u,L=d,U=_,G=g,Q=v,k=M):(x=h,b=l,R=d,L=u,U=g,G=_,Q=M,k=v)):A>=S?(I=l,B=u,W=_,J=v,l>=0?(x=h,b=c,R=d,L=f,U=g,G=p,Q=M,k=m):(x=c,b=h,R=f,L=d,U=p,G=g,Q=m,k=M)):(I=h,B=d,W=g,J=M,h>=0?(x=c,b=l,R=f,L=u,U=p,G=_,Q=m,k=v):(x=l,b=c,R=u,L=f,U=_,G=p,Q=v,k=m)),I===0)return null;let j=x/I,re=b/I,Z=1/I,he=R-j*B,Re=L-re*B,V=U-j*W,ue=G-re*W,we=Q-j*J,pe=k-re*J,_e=we*ue-pe*V,ge=he*pe-Re*we,wt=V*Re-ue*he;if(s){if(_e<0||ge<0||wt<0)return null}else if((_e<0||ge<0||wt<0)&&(_e>0||ge>0||wt>0))return null;let Ve=_e+ge+wt;if(Ve===0)return null;let $e=Z*(_e*B+ge*W+wt*J);return(Ve>0?$e<0:$e>0)?null:this.at($e/Ve,r)}applyMatrix4(e){return this.origin.applyMatrix4(e),this.direction.transformDirection(e),this}equals(e){return e.origin.equals(this.origin)&&e.direction.equals(this.direction)}clone(){return new this.constructor().copy(this)}},Yn=class extends Kn{constructor(e){super(),this.isMeshBasicMaterial=!0,this.type="MeshBasicMaterial",this.color=new ot(16777215),this.map=null,this.lightMap=null,this.lightMapIntensity=1,this.aoMap=null,this.aoMapIntensity=1,this.specularMap=null,this.alphaMap=null,this.envMap=null,this.envMapRotation=new os,this.combine=Mu,this.reflectivity=1,this.refractionRatio=.98,this.wireframe=!1,this.wireframeLinewidth=1,this.wireframeLinecap="round",this.wireframeLinejoin="round",this.fog=!0,this.setValues(e)}copy(e){return super.copy(e),this.color.copy(e.color),this.map=e.map,this.lightMap=e.lightMap,this.lightMapIntensity=e.lightMapIntensity,this.aoMap=e.aoMap,this.aoMapIntensity=e.aoMapIntensity,this.specularMap=e.specularMap,this.alphaMap=e.alphaMap,this.envMap=e.envMap,this.envMapRotation.copy(e.envMapRotation),this.combine=e.combine,this.reflectivity=e.reflectivity,this.refractionRatio=e.refractionRatio,this.wireframe=e.wireframe,this.wireframeLinewidth=e.wireframeLinewidth,this.wireframeLinecap=e.wireframeLinecap,this.wireframeLinejoin=e.wireframeLinejoin,this.fog=e.fog,this}},Dd=new rt,Vs=new as,sc=new qn,Ud=new P,rc=new P,oc=new P,ac=new P,Od=new P,Fd=new P,Bd=new P,cc=new ye,lc=new ye,hc=new ye,Xh=new Bt,uc=new Bt,zd=new P,fc=new P,vt=class extends ln{constructor(e=new Zt,t=new Yn){super(),this.isMesh=!0,this.type="Mesh",this.geometry=e,this.material=t,this.morphTargetDictionary=void 0,this.morphTargetInfluences=void 0,this.count=1,this.updateMorphTargets()}copy(e,t){return super.copy(e,t),e.morphTargetInfluences!==void 0?this.morphTargetInfluences=e.morphTargetInfluences.slice():this.morphTargetInfluences=void 0,e.morphTargetDictionary!==void 0?this.morphTargetDictionary=Object.assign({},e.morphTargetDictionary):this.morphTargetDictionary=void 0,this.material=Array.isArray(e.material)?e.material.slice():e.material,this.geometry=e.geometry,this.count=e.count,this}updateMorphTargets(){let t=this.geometry.morphAttributes,n=Object.keys(t);if(n.length>0){let s=t[n[0]];if(s!==void 0){this.morphTargetInfluences=[],this.morphTargetDictionary={};for(let r=0,o=s.length;r<o;r++){let a=s[r].name||String(r);this.morphTargetInfluences.push(0),this.morphTargetDictionary[a]=r}}}}getVertexPosition(e,t){return this.getVertexAttribute("position",e,t)}getVertexAttribute(e,t,n){let s=this.geometry,r=s.attributes[e],o=s.morphAttributes[e],a=s.morphTargetsRelative;n.fromBufferAttribute(r,t);let c=this.morphTargetInfluences;if(o&&c){uc.setScalar(0);for(let l=0,h=o.length;l<h;l++){let f=c[l];f!==0&&(Xh.fromBufferAttribute(o[l],t),a?uc.addScaledVector(Xh,f):uc.addScaledVector(Xh.sub(n),f))}n.add(uc)}return n}intersectsFrustum(e){return e.intersectsObject(this)}raycast(e,t){let n=this.geometry,s=this.material,r=this.matrixWorld;s!==void 0&&(n.boundingSphere===null&&n.computeBoundingSphere(),sc.copy(n.boundingSphere),sc.applyMatrix4(r),Vs.copy(e.ray).recast(e.near),!(sc.containsPoint(Vs.origin)===!1&&(Vs.intersectSphere(sc,Ud)===null||Vs.origin.distanceToSquared(Ud)>(e.far-e.near)**2))&&(Dd.copy(r).invert(),Vs.copy(e.ray).applyMatrix4(Dd),!(n.boundingBox!==null&&Vs.intersectsBox(n.boundingBox)===!1)&&this._computeIntersections(e,t,Vs)))}_computeIntersections(e,t,n){let s,r=this.geometry,o=this.material,a=r.index,c=r.attributes.position,l=r.attributes.uv,h=r.attributes.uv1,f=r.attributes.normal,u=r.groups,d=r.drawRange;if(a!==null)if(Array.isArray(o))for(let p=0,_=u.length;p<_;p++){let g=u[p],m=o[g.materialIndex],v=Math.max(g.start,d.start),M=Math.min(a.count,Math.min(g.start+g.count,d.start+d.count));for(let y=v,A=M;y<A;y+=3){let S=a.getX(y),x=a.getX(y+1),b=a.getX(y+2);s=dc(this,m,e,n,l,h,f,S,x,b),s&&(s.faceIndex=Math.floor(y/3),s.face.materialIndex=g.materialIndex,t.push(s))}}else{let p=Math.max(0,d.start),_=Math.min(a.count,d.start+d.count);for(let g=p,m=_;g<m;g+=3){let v=a.getX(g),M=a.getX(g+1),y=a.getX(g+2);s=dc(this,o,e,n,l,h,f,v,M,y),s&&(s.faceIndex=Math.floor(g/3),t.push(s))}}else if(c!==void 0)if(Array.isArray(o))for(let p=0,_=u.length;p<_;p++){let g=u[p],m=o[g.materialIndex],v=Math.max(g.start,d.start),M=Math.min(c.count,Math.min(g.start+g.count,d.start+d.count));for(let y=v,A=M;y<A;y+=3){let S=y,x=y+1,b=y+2;s=dc(this,m,e,n,l,h,f,S,x,b),s&&(s.faceIndex=Math.floor(y/3),s.face.materialIndex=g.materialIndex,t.push(s))}}else{let p=Math.max(0,d.start),_=Math.min(c.count,d.start+d.count);for(let g=p,m=_;g<m;g+=3){let v=g,M=g+1,y=g+2;s=dc(this,o,e,n,l,h,f,v,M,y),s&&(s.faceIndex=Math.floor(g/3),t.push(s))}}}};function Rg(i,e,t,n,s,r,o,a){let c;if(e.side===Tn?c=n.intersectTriangle(o,r,s,!0,a):c=n.intersectTriangle(s,r,o,e.side===Bi,a),c===null)return null;fc.copy(a),fc.applyMatrix4(i.matrixWorld);let l=t.ray.origin.distanceTo(fc);return l<t.near||l>t.far?null:{distance:l,point:fc.clone(),object:i}}function dc(i,e,t,n,s,r,o,a,c,l){i.getVertexAttribute("position",a,rc),i.getVertexAttribute("position",c,oc),i.getVertexAttribute("position",l,ac);let h=Rg(i,e,t,n,rc,oc,ac,zd);if(h){let f=new P;zo.getBarycoord(zd,rc,oc,ac,f),s&&(i.getVertexAttribute("uv",a,cc),i.getVertexAttribute("uv",c,lc),i.getVertexAttribute("uv",l,hc),h.uv=new ye().addScaledVector(cc,f.x).addScaledVector(lc,f.y).addScaledVector(hc,f.z)),r&&(i.getVertexAttribute("uv1",a,cc),i.getVertexAttribute("uv1",c,lc),i.getVertexAttribute("uv1",l,hc),h.uv1=new ye().addScaledVector(cc,f.x).addScaledVector(lc,f.y).addScaledVector(hc,f.z)),o&&(i.getVertexAttribute("normal",a,Od),i.getVertexAttribute("normal",c,Fd),i.getVertexAttribute("normal",l,Bd),h.normal=new P().addScaledVector(Od,f.x).addScaledVector(Fd,f.y).addScaledVector(Bd,f.z),h.normal.dot(n.direction)>0&&h.normal.multiplyScalar(-1));let u={a,b:c,c:l,normal:new P,materialIndex:0};zo.getNormal(rc,oc,ac,u.normal),h.face=u,h.barycoord=f}return h}var bo=new Bt,kd=new Bt,Gd=new Bt,Vd=new Bt,To=new Bt,pc=new P,qh=new qn,Hd=new rt,Kh=new as,ko=class extends vt{constructor(e,t){super(e,t),this.isSkinnedMesh=!0,this.type="SkinnedMesh",this.bindMode=eu,this.bindMatrix=new rt,this.bindMatrixInverse=new rt,this.boundingBox=null,this.boundingSphere=null}computeBoundingBox(){let e=this.geometry;this.boundingBox===null&&(this.boundingBox=new Sn),this.boundingBox.makeEmpty();let t=e.getAttribute("position");for(let n=0;n<t.count;n++)this.getVertexPosition(n,pc),this.boundingBox.expandByPoint(pc)}computeBoundingSphere(){let e=this.geometry;this.boundingSphere===null&&(this.boundingSphere=new qn),this.boundingSphere.makeEmpty();let t=e.getAttribute("position");for(let n=0;n<t.count;n++)this.getVertexPosition(n,pc),this.boundingSphere.expandByPoint(pc)}copy(e,t){return super.copy(e,t),this.bindMode=e.bindMode,this.bindMatrix.copy(e.bindMatrix),this.bindMatrixInverse.copy(e.bindMatrixInverse),this.skeleton=e.skeleton,this.boundingBox=e.boundingBox!==null?e.boundingBox.clone():null,this.boundingSphere=e.boundingSphere!==null?e.boundingSphere.clone():null,this}raycast(e,t){let n=this.material,s=this.matrixWorld;n!==void 0&&(this.boundingSphere===null&&this.computeBoundingSphere(),qh.copy(this.boundingSphere),qh.applyMatrix4(s),e.ray.intersectsSphere(qh)!==!1&&(Hd.copy(s).invert(),Kh.copy(e.ray).applyMatrix4(Hd),!(this.boundingBox!==null&&Kh.intersectsBox(this.boundingBox)===!1)&&this._computeIntersections(e,t,Kh)))}getVertexAttribute(e,t,n){return super.getVertexAttribute(e,t,n),e==="position"?this.applyBoneTransform(t,n):(e==="normal"||e==="tangent")&&(To.set(n.x,n.y,n.z,0),this.applyBoneTransform(t,To),n.x=To.x,n.y=To.y,n.z=To.z),n}bind(e,t){this.skeleton=e,t===void 0&&(this.updateMatrixWorld(!0),this.skeleton.calculateInverses(),t=this.matrixWorld),this.bindMatrix.copy(t),this.bindMatrixInverse.copy(t).invert()}pose(){this.skeleton.pose()}normalizeSkinWeights(){let e=new Bt,t=this.geometry.attributes.skinWeight;for(let n=0,s=t.count;n<s;n++){e.fromBufferAttribute(t,n);let r=1/e.manhattanLength();r!==1/0?e.multiplyScalar(r):e.set(1,0,0,0),t.setXYZW(n,e.x,e.y,e.z,e.w)}}updateMatrixWorld(e){super.updateMatrixWorld(e),this.bindMode===eu?this.bindMatrixInverse.copy(this.matrixWorld).invert():this.bindMode===Bp?this.bindMatrixInverse.copy(this.bindMatrix).invert():ut("SkinnedMesh: Unrecognized bindMode: "+this.bindMode)}applyBoneTransform(e,t){let n=this.skeleton,s=this.geometry;kd.fromBufferAttribute(s.attributes.skinIndex,e),Gd.fromBufferAttribute(s.attributes.skinWeight,e),t.isVector4?(bo.copy(t),t.set(0,0,0,0)):(bo.set(t.x,t.y,t.z,1),t.set(0,0,0)),bo.applyMatrix4(this.bindMatrix);for(let r=0;r<4;r++){let o=Gd.getComponent(r);if(o!==0){let a=kd.getComponent(r);Vd.copy(bo).applyMatrix4(n.boneInverses[a]).applyMatrix4(n.bones[a].matrixWorld),t.addScaledVector(Vd,o)}}return t.isVector4&&(t.w=bo.w),t.applyMatrix4(this.bindMatrixInverse)}},Br=class extends ln{constructor(){super(),this.isBone=!0,this.type="Bone"}},zr=class extends gn{constructor(e=null,t=1,n=1,s,r,o,a,c,l=jt,h=jt,f,u){super(null,o,a,c,l,h,s,r,f,u),this.isDataTexture=!0,this.image={data:e,width:t,height:n},this.generateMipmaps=!1,this.flipY=!1,this.unpackAlignment=1}},Wd=new rt,Ig=new rt,Go=class i{constructor(e=[],t=[]){this.uuid=wi(),this.bones=e.slice(0),this.boneInverses=t,this.boneMatrices=null,this.previousBoneMatrices=null,this.boneTexture=null,this.previousBoneTexture=null,this.init()}init(){let e=this.bones,t=this.boneInverses;if(this.boneMatrices=new Float32Array(e.length*16),t.length===0)this.calculateInverses();else if(e.length!==t.length){ut("Skeleton: Number of inverse bone matrices does not match amount of bones."),this.boneInverses=[];for(let n=0,s=this.bones.length;n<s;n++)this.boneInverses.push(new rt)}}calculateInverses(){this.boneInverses.length=0;for(let e=0,t=this.bones.length;e<t;e++){let n=new rt;this.bones[e]&&n.copy(this.bones[e].matrixWorld).invert(),this.boneInverses.push(n)}}pose(){for(let e=0,t=this.bones.length;e<t;e++){let n=this.bones[e];n&&n.matrixWorld.copy(this.boneInverses[e]).invert()}for(let e=0,t=this.bones.length;e<t;e++){let n=this.bones[e];n&&(n.parent&&n.parent.isBone?(n.matrix.copy(n.parent.matrixWorld).invert(),n.matrix.multiply(n.matrixWorld)):n.matrix.copy(n.matrixWorld),n.matrix.decompose(n.position,n.quaternion,n.scale))}}update(){let e=this.bones,t=this.boneInverses,n=this.boneMatrices,s=this.boneTexture;for(let r=0,o=e.length;r<o;r++){let a=e[r]?e[r].matrixWorld:Ig;Wd.multiplyMatrices(a,t[r]),Wd.toArray(n,r*16)}s!==null&&(s.needsUpdate=!0)}clone(){return new i(this.bones,this.boneInverses)}computeBoneTexture(){let e=Math.sqrt(this.bones.length*4);e=Math.ceil(e/4)*4,e=Math.max(e,4);let t=new Float32Array(e*e*4);t.set(this.boneMatrices);let n=new zr(t,e,e,hi,wn);return n.needsUpdate=!0,this.boneMatrices=t,this.boneTexture=n,this}getBoneByName(e){for(let t=0,n=this.bones.length;t<n;t++){let s=this.bones[t];if(s.name===e)return s}}dispose(){this.boneTexture!==null&&(this.boneTexture.dispose(),this.boneTexture=null),this.previousBoneTexture!==null&&(this.previousBoneTexture.dispose(),this.previousBoneTexture=null)}fromJSON(e,t){this.uuid=e.uuid;for(let n=0,s=e.bones.length;n<s;n++){let r=e.bones[n],o=t[r];o===void 0&&(ut("Skeleton: No bone found with UUID:",r),o=new Br),this.bones.push(o),this.boneInverses.push(new rt().fromArray(e.boneInverses[n]))}return this.init(),this}toJSON(){let e={metadata:{version:4.7,type:"Skeleton",generator:"Skeleton.toJSON"},bones:[],boneInverses:[]};e.uuid=this.uuid;let t=this.bones,n=this.boneInverses;for(let s=0,r=t.length;s<r;s++){let o=t[s];e.bones.push(o.uuid);let a=n[s];e.boneInverses.push(a.toArray())}return e}},cs=class extends tn{constructor(e,t,n,s=1){super(e,t,n),this.isInstancedBufferAttribute=!0,this.meshPerAttribute=s}copy(e){return super.copy(e),this.meshPerAttribute=e.meshPerAttribute,this}toJSON(){let e=super.toJSON();return e.meshPerAttribute=this.meshPerAttribute,e.isInstancedBufferAttribute=!0,e}},Sr=new rt,Xd=new rt,mc=[],qd=new Sn,Pg=new rt,wo=new vt,Ao=new qn,Qn=class extends vt{constructor(e,t,n){super(e,t),this.isInstancedMesh=!0,this.instanceMatrix=new cs(new Float32Array(n*16),16),this.instanceColor=null,this.morphTexture=null,this.previousMorphTexture=null,this.count=n,this.boundingBox=null,this.boundingSphere=null;for(let s=0;s<n;s++)this.setMatrixAt(s,Pg)}computeBoundingBox(){let e=this.geometry,t=this.count;this.boundingBox===null&&(this.boundingBox=new Sn),e.boundingBox===null&&e.computeBoundingBox(),this.boundingBox.makeEmpty();for(let n=0;n<t;n++)this.getMatrixAt(n,Sr),qd.copy(e.boundingBox).applyMatrix4(Sr),this.boundingBox.union(qd)}computeBoundingSphere(){let e=this.geometry,t=this.count;this.boundingSphere===null&&(this.boundingSphere=new qn),e.boundingSphere===null&&e.computeBoundingSphere(),this.boundingSphere.makeEmpty();for(let n=0;n<t;n++)this.getMatrixAt(n,Sr),Ao.copy(e.boundingSphere).applyMatrix4(Sr),this.boundingSphere.union(Ao)}copy(e,t){return super.copy(e,t),this.instanceMatrix.copy(e.instanceMatrix),this.morphTexture=e.morphTexture!==null?e.morphTexture.clone():null,this.instanceColor=e.instanceColor!==null?e.instanceColor.clone():null,this.count=e.count,this.boundingBox=e.boundingBox!==null?e.boundingBox.clone():null,this.boundingSphere=e.boundingSphere!==null?e.boundingSphere.clone():null,this}getColorAt(e,t){return this.instanceColor===null?t.setRGB(1,1,1):t.fromArray(this.instanceColor.array,e*3)}getMatrixAt(e,t){return t.fromArray(this.instanceMatrix.array,e*16)}getMorphAt(e,t){let n=t.morphTargetInfluences,s=this.morphTexture.source.data.data,r=n.length+1,o=e*r+1;for(let a=0;a<n.length;a++)n[a]=s[o+a]}raycast(e,t){let n=this.matrixWorld,s=this.count;if(wo.geometry=this.geometry,wo.material=this.material,wo.material!==void 0&&(this.boundingSphere===null&&this.computeBoundingSphere(),Ao.copy(this.boundingSphere),Ao.applyMatrix4(n),e.ray.intersectsSphere(Ao)!==!1))for(let r=0;r<s;r++){this.getMatrixAt(r,Sr),Xd.multiplyMatrices(n,Sr),wo.matrixWorld=Xd,wo.raycast(e,mc);for(let o=0,a=mc.length;o<a;o++){let c=mc[o];c.instanceId=r,c.object=this,t.push(c)}mc.length=0}}setColorAt(e,t){return this.instanceColor===null&&(this.instanceColor=new cs(new Float32Array(this.instanceMatrix.count*3).fill(1),3)),t.toArray(this.instanceColor.array,e*3),this}setMatrixAt(e,t){return t.toArray(this.instanceMatrix.array,e*16),this}setMorphAt(e,t){let n=t.morphTargetInfluences,s=n.length+1;this.morphTexture===null&&(this.morphTexture=new zr(new Float32Array(s*this.count),s,this.count,ol,wn));let r=this.morphTexture.source.data.data,o=0;for(let l=0;l<n.length;l++)o+=n[l];let a=this.geometry.morphTargetsRelative?1:1-o,c=s*e;return r[c]=a,r.set(n,c+1),this}updateMorphTargets(){}dispose(){super.dispose(),this.instanceMatrix.dispose(),this.instanceColor!==null&&this.instanceColor.dispose(),this.morphTexture!==null&&(this.morphTexture.dispose(),this.morphTexture=null),this.previousMorphTexture!==null&&(this.previousMorphTexture.dispose(),this.previousMorphTexture=null)}},Hs=new qn,Lg=new ye(.5,.5),gc=new P,As=class{constructor(e=new vi,t=new vi,n=new vi,s=new vi,r=new vi,o=new vi){this.planes=[e,t,n,s,r,o]}set(e,t,n,s,r,o){let a=this.planes;return a[0].copy(e),a[1].copy(t),a[2].copy(n),a[3].copy(s),a[4].copy(r),a[5].copy(o),this}copy(e){let t=this.planes;for(let n=0;n<6;n++)t[n].copy(e.planes[n]);return this}setFromProjectionMatrix(e,t=ai,n=!1){let s=this.planes,r=e.elements,o=r[0],a=r[1],c=r[2],l=r[3],h=r[4],f=r[5],u=r[6],d=r[7],p=r[8],_=r[9],g=r[10],m=r[11],v=r[12],M=r[13],y=r[14],A=r[15];if(s[0].setComponents(l-o,d-h,m-p,A-v).normalize(),s[1].setComponents(l+o,d+h,m+p,A+v).normalize(),s[2].setComponents(l+a,d+f,m+_,A+M).normalize(),s[3].setComponents(l-a,d-f,m-_,A-M).normalize(),n)s[4].setComponents(c,u,g,y).normalize(),s[5].setComponents(l-c,d-u,m-g,A-y).normalize();else if(s[4].setComponents(l-c,d-u,m-g,A-y).normalize(),t===ai)s[5].setComponents(l+c,d+u,m+g,A+y).normalize();else if(t===Rr)s[5].setComponents(c,u,g,y).normalize();else throw new Error("THREE.Frustum.setFromProjectionMatrix(): Invalid coordinate system: "+t);return this}intersectsObject(e){if(e.boundingSphere!==void 0)e.boundingSphere===null&&e.computeBoundingSphere(),Hs.copy(e.boundingSphere).applyMatrix4(e.matrixWorld);else{let t=e.geometry;t.boundingSphere===null&&t.computeBoundingSphere(),Hs.copy(t.boundingSphere).applyMatrix4(e.matrixWorld)}return this.intersectsSphere(Hs)}intersectsSprite(e){Hs.center.set(0,0,0);let t=Lg.distanceTo(e.center);return Hs.radius=.7071067811865476+t,Hs.applyMatrix4(e.matrixWorld),this.intersectsSphere(Hs)}intersectsSphere(e){let t=this.planes,n=e.center,s=-e.radius;for(let r=0;r<6;r++)if(t[r].distanceToPoint(n)<s)return!1;return!0}intersectsBox(e){let t=this.planes;for(let n=0;n<6;n++){let s=t[n];if(gc.x=s.normal.x>0?e.max.x:e.min.x,gc.y=s.normal.y>0?e.max.y:e.min.y,gc.z=s.normal.z>0?e.max.z:e.min.z,s.distanceToPoint(gc)<0)return!1}return!0}containsPoint(e){let t=this.planes;for(let n=0;n<6;n++)if(t[n].distanceToPoint(e)<0)return!1;return!0}clone(){return new this.constructor().copy(this)}},Kd=new rt,Bc=class i{constructor(){this.coordinateSystem=ai,this._frustums=[],this._count=0}setFromArrayCamera(e){let t=e.cameras,n=this._frustums;for(let s=0;s<t.length;s++){let r=t[s];Kd.multiplyMatrices(r.projectionMatrix,r.matrixWorldInverse),n[s]===void 0&&(n[s]=new As),n[s].setFromProjectionMatrix(Kd,r.coordinateSystem,r.reversedDepth)}return this._count=t.length,this}getFrustum(e){return this._frustums[e]}intersectsObject(e){let t=this._frustums;for(let n=0;n<this._count;n++)if(t[n].intersectsObject(e))return!0;return!1}intersectsSprite(e){let t=this._frustums;for(let n=0;n<this._count;n++)if(t[n].intersectsSprite(e))return!0;return!1}intersectsSphere(e){let t=this._frustums;for(let n=0;n<this._count;n++)if(t[n].intersectsSphere(e))return!0;return!1}intersectsBox(e){let t=this._frustums;for(let n=0;n<this._count;n++)if(t[n].intersectsBox(e))return!0;return!1}containsPoint(e){let t=this._frustums;for(let n=0;n<this._count;n++)if(t[n].containsPoint(e))return!0;return!1}copy(e){this.coordinateSystem=e.coordinateSystem;let t=this._frustums,n=e._frustums;for(let s=0;s<e._count;s++)t[s]===void 0&&(t[s]=new As),t[s].copy(n[s]);return this._count=e._count,this}clone(){return new i().copy(this)}};var kr=class extends Kn{constructor(e){super(),this.isLineBasicMaterial=!0,this.type="LineBasicMaterial",this.color=new ot(16777215),this.map=null,this.linewidth=1,this.linecap="round",this.linejoin="round",this.fog=!0,this.setValues(e)}copy(e){return super.copy(e),this.color.copy(e.color),this.map=e.map,this.linewidth=e.linewidth,this.linecap=e.linecap,this.linejoin=e.linejoin,this.fog=e.fog,this}},zc=new P,kc=new P,Yd=new rt,Eo=new as,xc=new qn,Yh=new P,Zd=new P,Ks=class extends ln{constructor(e=new Zt,t=new kr){super(),this.isLine=!0,this.type="Line",this.geometry=e,this.material=t,this.morphTargetDictionary=void 0,this.morphTargetInfluences=void 0,this.updateMorphTargets()}copy(e,t){return super.copy(e,t),e.morphTargetInfluences!==void 0?this.morphTargetInfluences=e.morphTargetInfluences.slice():this.morphTargetInfluences=void 0,e.morphTargetDictionary!==void 0?this.morphTargetDictionary=Object.assign({},e.morphTargetDictionary):this.morphTargetDictionary=void 0,this.material=Array.isArray(e.material)?e.material.slice():e.material,this.geometry=e.geometry,this}computeLineDistances(){let e=this.geometry;if(e.index===null){let t=e.attributes.position,n=[0];for(let s=1,r=t.count;s<r;s++)zc.fromBufferAttribute(t,s-1),kc.fromBufferAttribute(t,s),n[s]=n[s-1],n[s]+=zc.distanceTo(kc);e.setAttribute("lineDistance",new yt(n,1))}else ut("Line.computeLineDistances(): Computation only possible with non-indexed BufferGeometry.");return this}intersectsFrustum(e){return e.intersectsObject(this)}raycast(e,t){let n=this.geometry,s=this.matrixWorld,r=e.params.Line.threshold,o=n.drawRange;if(n.boundingSphere===null&&n.computeBoundingSphere(),xc.copy(n.boundingSphere),xc.applyMatrix4(s),xc.radius+=r,e.ray.intersectsSphere(xc)===!1)return;Yd.copy(s).invert(),Eo.copy(e.ray).applyMatrix4(Yd);let a=r/s.getMaxScaleOnAxis(),c=a*a,l=this.isLineSegments?2:1,h=n.index,u=n.attributes.position;if(h!==null){let d=Math.max(0,o.start),p=Math.min(h.count,o.start+o.count);for(let _=d,g=p-1;_<g;_+=l){let m=h.getX(_),v=h.getX(_+1),M=_c(this,e,Eo,c,m,v,_);M&&t.push(M)}if(this.isLineLoop){let _=h.getX(p-1),g=h.getX(d),m=_c(this,e,Eo,c,_,g,p-1);m&&t.push(m)}}else{let d=Math.max(0,o.start),p=Math.min(u.count,o.start+o.count);for(let _=d,g=p-1;_<g;_+=l){let m=_c(this,e,Eo,c,_,_+1,_);m&&t.push(m)}if(this.isLineLoop){let _=_c(this,e,Eo,c,p-1,d,p-1);_&&t.push(_)}}}updateMorphTargets(){let t=this.geometry.morphAttributes,n=Object.keys(t);if(n.length>0){let s=t[n[0]];if(s!==void 0){this.morphTargetInfluences=[],this.morphTargetDictionary={};for(let r=0,o=s.length;r<o;r++){let a=s[r].name||String(r);this.morphTargetInfluences.push(0),this.morphTargetDictionary[a]=r}}}}};function _c(i,e,t,n,s,r,o){let a=i.geometry.attributes.position;if(zc.fromBufferAttribute(a,s),kc.fromBufferAttribute(a,r),t.distanceSqToSegment(zc,kc,Yh,Zd)>n)return;Yh.applyMatrix4(i.matrixWorld);let l=e.ray.origin.distanceTo(Yh);if(!(l<e.near||l>e.far))return{distance:l,point:Zd.clone().applyMatrix4(i.matrixWorld),index:o,face:null,faceIndex:null,barycoord:null,object:i}}var $d=new P,Jd=new P,Vo=class extends Ks{constructor(e,t){super(e,t),this.isLineSegments=!0,this.type="LineSegments"}computeLineDistances(){let e=this.geometry;if(e.index===null){let t=e.attributes.position,n=[];for(let s=0,r=t.count;s<r;s+=2)$d.fromBufferAttribute(t,s),Jd.fromBufferAttribute(t,s+1),n[s]=s===0?0:n[s-1],n[s+1]=n[s]+$d.distanceTo(Jd);e.setAttribute("lineDistance",new yt(n,1))}else ut("LineSegments.computeLineDistances(): Computation only possible with non-indexed BufferGeometry.");return this}},Ho=class extends Ks{constructor(e,t){super(e,t),this.isLineLoop=!0,this.type="LineLoop"}},Gr=class extends Kn{constructor(e){super(),this.isPointsMaterial=!0,this.type="PointsMaterial",this.color=new ot(16777215),this.map=null,this.alphaMap=null,this.size=1,this.sizeAttenuation=!0,this.fog=!0,this.setValues(e)}copy(e){return super.copy(e),this.color.copy(e.color),this.map=e.map,this.alphaMap=e.alphaMap,this.size=e.size,this.sizeAttenuation=e.sizeAttenuation,this.fog=e.fog,this}},jd=new rt,ru=new as,vc=new qn,yc=new P,Wo=class extends ln{constructor(e=new Zt,t=new Gr){super(),this.isPoints=!0,this.type="Points",this.geometry=e,this.material=t,this.morphTargetDictionary=void 0,this.morphTargetInfluences=void 0,this.updateMorphTargets()}copy(e,t){return super.copy(e,t),e.morphTargetInfluences!==void 0?this.morphTargetInfluences=e.morphTargetInfluences.slice():this.morphTargetInfluences=void 0,e.morphTargetDictionary!==void 0?this.morphTargetDictionary=Object.assign({},e.morphTargetDictionary):this.morphTargetDictionary=void 0,this.material=Array.isArray(e.material)?e.material.slice():e.material,this.geometry=e.geometry,this}intersectsFrustum(e){return e.intersectsObject(this)}raycast(e,t){let n=this.geometry,s=this.matrixWorld,r=e.params.Points.threshold,o=n.drawRange;if(n.boundingSphere===null&&n.computeBoundingSphere(),vc.copy(n.boundingSphere),vc.applyMatrix4(s),vc.radius+=r,e.ray.intersectsSphere(vc)===!1)return;jd.copy(s).invert(),ru.copy(e.ray).applyMatrix4(jd);let a=r/s.getMaxScaleOnAxis(),c=a*a,l=n.index,f=n.attributes.position;if(l!==null){let u=Math.max(0,o.start),d=Math.min(l.count,o.start+o.count);for(let p=u,_=d;p<_;p++){let g=l.getX(p);yc.fromBufferAttribute(f,g),Qd(yc,g,c,s,e,t,this)}}else{let u=Math.max(0,o.start),d=Math.min(f.count,o.start+o.count);for(let p=u,_=d;p<_;p++)yc.fromBufferAttribute(f,p),Qd(yc,p,c,s,e,t,this)}}updateMorphTargets(){let t=this.geometry.morphAttributes,n=Object.keys(t);if(n.length>0){let s=t[n[0]];if(s!==void 0){this.morphTargetInfluences=[],this.morphTargetDictionary={};for(let r=0,o=s.length;r<o;r++){let a=s[r].name||String(r);this.morphTargetInfluences.push(0),this.morphTargetDictionary[a]=r}}}}};function Qd(i,e,t,n,s,r,o){let a=ru.distanceSqToPoint(i);if(a<t){let c=new P;ru.closestPointToPoint(i,c),c.applyMatrix4(n);let l=s.ray.origin.distanceTo(c);if(l<s.near||l>s.far)return;r.push({distance:l,distanceToRay:Math.sqrt(a),point:c,index:e,face:null,faceIndex:null,barycoord:null,object:o})}}var Xo=class extends gn{constructor(e=[],t=ms,n,s,r,o,a,c,l,h){super(e,t,n,s,r,o,a,c,l,h),this.isCubeTexture=!0,this.flipY=!1}get images(){return this.image}set images(e){this.image=e}},qo=class extends gn{constructor(e,t,n,s,r,o,a,c,l){super(e,t,n,s,r,o,a,c,l),this.isCanvasTexture=!0,this.needsUpdate=!0}};var Mi=class extends gn{constructor(e,t,n=Ti,s,r,o,a=jt,c=jt,l,h=Ni,f=1){if(h!==Ni&&h!==ki)throw new Error("THREE.DepthTexture: format must be either THREE.DepthFormat or THREE.DepthStencilFormat");let u={width:e,height:t,depth:f};super(u,s,r,o,a,c,h,n,l),this.isDepthTexture=!0,this.flipY=!1,this.generateMipmaps=!1,this.compareFunction=null}copy(e){return super.copy(e),this.source=new Lr(Object.assign({},e.image)),this.compareFunction=e.compareFunction,this}toJSON(e){let t=super.toJSON(e);return t.compareFunction=this.compareFunction,t}},Ko=class extends Mi{constructor(e,t=Ti,n=ms,s,r,o=jt,a=jt,c,l=Ni){let h={width:e,height:e,depth:1},f=[h,h,h,h,h,h];super(e,e,t,n,s,r,o,a,c,l),this.image=f,this.isCubeDepthTexture=!0,this.isCubeTexture=!0}get images(){return this.image}set images(e){this.image=e}},Yo=class extends gn{constructor(e=null){super(),this.sourceTexture=e,this.isExternalTexture=!0}copy(e){return super.copy(e),this.sourceTexture=e.sourceTexture,this}},Wn=class i extends Zt{constructor(e=1,t=1,n=1,s=1,r=1,o=1){super(),this.type="BoxGeometry",this.parameters={width:e,height:t,depth:n,widthSegments:s,heightSegments:r,depthSegments:o};let a=this;s=Math.floor(s),r=Math.floor(r),o=Math.floor(o);let c=[],l=[],h=[],f=[],u=0,d=0;p("z","y","x",-1,-1,n,t,e,o,r,0),p("z","y","x",1,-1,n,t,-e,o,r,1),p("x","z","y",1,1,e,n,t,s,o,2),p("x","z","y",1,-1,e,n,-t,s,o,3),p("x","y","z",1,-1,e,t,n,s,r,4),p("x","y","z",-1,-1,e,t,-n,s,r,5),this.setIndex(c),this.setAttribute("position",new yt(l,3)),this.setAttribute("normal",new yt(h,3)),this.setAttribute("uv",new yt(f,2));function p(_,g,m,v,M,y,A,S,x,b,I){let R=y/x,L=A/b,B=y/2,U=A/2,G=S/2,W=x+1,Q=b+1,k=0,J=0,j=new P;for(let re=0;re<Q;re++){let Z=re*L-U;for(let he=0;he<W;he++){let Re=he*R-B;j[_]=Re*v,j[g]=Z*M,j[m]=G,l.push(j.x,j.y,j.z),j[_]=0,j[g]=0,j[m]=S>0?1:-1,h.push(j.x,j.y,j.z),f.push(he/x),f.push(1-re/b),k+=1}}for(let re=0;re<b;re++)for(let Z=0;Z<x;Z++){let he=u+Z+W*re,Re=u+Z+W*(re+1),V=u+(Z+1)+W*(re+1),ue=u+(Z+1)+W*re;c.push(he,Re,ue),c.push(Re,V,ue),J+=6}a.addGroup(d,J,I),d+=J,u+=k}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.width,e.height,e.depth,e.widthSegments,e.heightSegments,e.depthSegments)}},ls=class i extends Zt{constructor(e=1,t=1,n=4,s=8,r=1){super(),this.type="CapsuleGeometry",this.parameters={radius:e,height:t,capSegments:n,radialSegments:s,heightSegments:r},t=Math.max(0,t),n=Math.max(1,Math.floor(n)),s=Math.max(3,Math.floor(s)),r=Math.max(1,Math.floor(r));let o=[],a=[],c=[],l=[],h=t/2,f=Math.PI/2*e,u=t,d=2*f+u,p=n*2+r,_=s+1,g=new P,m=new P;for(let v=0;v<=p;v++){let M=0,y=0,A=0,S=0;if(v<=n){let I=v/n,R=I*Math.PI/2;y=-h-e*Math.cos(R),A=e*Math.sin(R),S=-e*Math.cos(R),M=I*f}else if(v<=n+r){let I=(v-n)/r;y=-h+I*t,A=e,S=0,M=f+I*u}else{let I=(v-n-r)/n,R=I*Math.PI/2;y=h+e*Math.sin(R),A=e*Math.cos(R),S=e*Math.sin(R),M=f+u+I*f}let x=Math.max(0,Math.min(1,M/d)),b=0;v===0?b=-.5/s:v===p&&(b=.5/s);for(let I=0;I<=s;I++){let R=I/s,L=R*Math.PI*2,B=Math.sin(L),U=Math.cos(L);m.x=-A*U,m.y=y,m.z=A*B,a.push(m.x,m.y,m.z),g.set(-A*U,S,A*B),g.normalize(),c.push(g.x,g.y,g.z),l.push(R+b,x)}if(v>0){let I=(v-1)*_;for(let R=0;R<s;R++){let L=I+R,B=I+R+1,U=v*_+R,G=v*_+R+1;o.push(L,B,U),o.push(B,G,U)}}}this.setIndex(o),this.setAttribute("position",new yt(a,3)),this.setAttribute("normal",new yt(c,3)),this.setAttribute("uv",new yt(l,2))}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.radius,e.height,e.capSegments,e.radialSegments,e.heightSegments)}},Zo=class i extends Zt{constructor(e=1,t=32,n=0,s=Math.PI*2){super(),this.type="CircleGeometry",this.parameters={radius:e,segments:t,thetaStart:n,thetaLength:s},t=Math.max(3,t);let r=[],o=[],a=[],c=[],l=new P,h=new ye;o.push(0,0,0),a.push(0,0,1),c.push(.5,.5);for(let f=0,u=3;f<=t;f++,u+=3){let d=n+f/t*s;l.x=e*Math.cos(d),l.y=e*Math.sin(d),o.push(l.x,l.y,l.z),a.push(0,0,1),h.x=(o[u]/e+1)/2,h.y=(o[u+1]/e+1)/2,c.push(h.x,h.y)}for(let f=1;f<=t;f++)r.push(f,f+1,0);this.setIndex(r),this.setAttribute("position",new yt(o,3)),this.setAttribute("normal",new yt(a,3)),this.setAttribute("uv",new yt(c,2))}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.radius,e.segments,e.thetaStart,e.thetaLength)}},Pn=class i extends Zt{constructor(e=1,t=1,n=1,s=32,r=1,o=!1,a=0,c=Math.PI*2){super(),this.type="CylinderGeometry",this.parameters={radiusTop:e,radiusBottom:t,height:n,radialSegments:s,heightSegments:r,openEnded:o,thetaStart:a,thetaLength:c};let l=this;s=Math.floor(s),r=Math.floor(r);let h=[],f=[],u=[],d=[],p=0,_=[],g=n/2,m=0;v(),o===!1&&(e>0&&M(!0),t>0&&M(!1)),this.setIndex(h),this.setAttribute("position",new yt(f,3)),this.setAttribute("normal",new yt(u,3)),this.setAttribute("uv",new yt(d,2));function v(){let y=new P,A=new P,S=0,x=(t-e)/n;for(let b=0;b<=r;b++){let I=[],R=b/r,L=R*(t-e)+e;for(let B=0;B<=s;B++){let U=B/s,G=U*c+a,W=Math.sin(G),Q=Math.cos(G);A.x=L*W,A.y=-R*n+g,A.z=L*Q,f.push(A.x,A.y,A.z),y.set(W,x,Q).normalize(),u.push(y.x,y.y,y.z),d.push(U,1-R),I.push(p++)}_.push(I)}for(let b=0;b<s;b++)for(let I=0;I<r;I++){let R=_[I][b],L=_[I+1][b],B=_[I+1][b+1],U=_[I][b+1];(e>0||I!==0)&&(h.push(R,L,U),S+=3),(t>0||I!==r-1)&&(h.push(L,B,U),S+=3)}l.addGroup(m,S,0),m+=S}function M(y){let A=p,S=new ye,x=new P,b=0,I=y===!0?e:t,R=y===!0?1:-1;for(let B=1;B<=s;B++)f.push(0,g*R,0),u.push(0,R,0),d.push(.5,.5),p++;let L=p;for(let B=0;B<=s;B++){let G=B/s*c+a,W=Math.cos(G),Q=Math.sin(G);x.x=I*Q,x.y=g*R,x.z=I*W,f.push(x.x,x.y,x.z),u.push(0,R,0),S.x=W*.5+.5,S.y=Q*.5*R+.5,d.push(S.x,S.y),p++}for(let B=0;B<s;B++){let U=A+B,G=L+B;y===!0?h.push(G,G+1,U):h.push(G+1,G,U),b+=3}l.addGroup(m,b,y===!0?1:2),m+=b}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.radiusTop,e.radiusBottom,e.height,e.radialSegments,e.heightSegments,e.openEnded,e.thetaStart,e.thetaLength)}},$o=class i extends Pn{constructor(e=1,t=1,n=32,s=1,r=!1,o=0,a=Math.PI*2){super(0,e,t,n,s,r,o,a),this.type="ConeGeometry",this.parameters={radius:e,height:t,radialSegments:n,heightSegments:s,openEnded:r,thetaStart:o,thetaLength:a}}static fromJSON(e){return new i(e.radius,e.height,e.radialSegments,e.heightSegments,e.openEnded,e.thetaStart,e.thetaLength)}};var ei=class{constructor(){this.type="Curve",this.arcLengthDivisions=200,this.needsUpdate=!1,this.cacheArcLengths=null}getPoint(){ut("Curve: .getPoint() not implemented.")}getPointAt(e,t){let n=this.getUtoTmapping(e);return this.getPoint(n,t)}getPoints(e=5){let t=[];for(let n=0;n<=e;n++)t.push(this.getPoint(n/e));return t}getSpacedPoints(e=5){let t=[];for(let n=0;n<=e;n++)t.push(this.getPointAt(n/e));return t}getLength(){let e=this.getLengths();return e[e.length-1]}getLengths(e=this.arcLengthDivisions){if(this.cacheArcLengths&&this.cacheArcLengths.length===e+1&&!this.needsUpdate)return this.cacheArcLengths;this.needsUpdate=!1;let t=[],n,s=this.getPoint(0),r=0;t.push(0);for(let o=1;o<=e;o++)n=this.getPoint(o/e),r+=n.distanceTo(s),t.push(r),s=n;return this.cacheArcLengths=t,t}updateArcLengths(){this.needsUpdate=!0,this.getLengths()}getUtoTmapping(e,t=null){let n=this.getLengths(),s=0,r=n.length,o;t?o=t:o=e*n[r-1];let a=0,c=r-1,l;for(;a<=c;)if(s=Math.floor(a+(c-a)/2),l=n[s]-o,l<0)a=s+1;else if(l>0)c=s-1;else{c=s;break}if(s=c,n[s]===o)return s/(r-1);let h=n[s],u=n[s+1]-h,d=(o-h)/u;return(s+d)/(r-1)}getTangent(e,t){let s=e-1e-4,r=e+1e-4;s<0&&(s=0),r>1&&(r=1);let o=this.getPoint(s),a=this.getPoint(r),c=t||(o.isVector2?new ye:new P);return c.copy(a).sub(o).normalize(),c}getTangentAt(e,t){let n=this.getUtoTmapping(e);return this.getTangent(n,t)}computeFrenetFrames(e,t=!1){let n=new P,s=[],r=[],o=[],a=new P,c=new rt;for(let d=0;d<=e;d++){let p=d/e;s[d]=this.getTangentAt(p,new P)}r[0]=new P,o[0]=new P;let l=Number.MAX_VALUE,h=Math.abs(s[0].x),f=Math.abs(s[0].y),u=Math.abs(s[0].z);h<=l&&(l=h,n.set(1,0,0)),f<=l&&(l=f,n.set(0,1,0)),u<=l&&n.set(0,0,1),a.crossVectors(s[0],n).normalize(),r[0].crossVectors(s[0],a),o[0].crossVectors(s[0],r[0]);for(let d=1;d<=e;d++){if(r[d]=r[d-1].clone(),o[d]=o[d-1].clone(),a.crossVectors(s[d-1],s[d]),a.length()>Number.EPSILON){a.normalize();let p=Math.acos(Pt(s[d-1].dot(s[d]),-1,1));r[d].applyMatrix4(c.makeRotationAxis(a,p))}o[d].crossVectors(s[d],r[d])}if(t===!0){let d=Math.acos(Pt(r[0].dot(r[e]),-1,1));d/=e,s[0].dot(a.crossVectors(r[0],r[e]))>0&&(d=-d);for(let p=1;p<=e;p++)r[p].applyMatrix4(c.makeRotationAxis(s[p],d*p)),o[p].crossVectors(s[p],r[p])}return{tangents:s,normals:r,binormals:o}}clone(){return new this.constructor().copy(this)}copy(e){return this.arcLengthDivisions=e.arcLengthDivisions,this.cacheArcLengths=null,this}toJSON(){let e={metadata:{version:4.7,type:"Curve",generator:"Curve.toJSON"}};return e.arcLengthDivisions=this.arcLengthDivisions,e.type=this.type,e}fromJSON(e){return this.arcLengthDivisions=e.arcLengthDivisions,this.cacheArcLengths=null,this}},Vr=class extends ei{constructor(e=0,t=0,n=1,s=1,r=0,o=Math.PI*2,a=!1,c=0){super(),this.isEllipseCurve=!0,this.type="EllipseCurve",this.aX=e,this.aY=t,this.xRadius=n,this.yRadius=s,this.aStartAngle=r,this.aEndAngle=o,this.aClockwise=a,this.aRotation=c}getPoint(e,t=new ye){let n=t,s=Math.PI*2,r=this.aEndAngle-this.aStartAngle,o=Math.abs(r)<Number.EPSILON;for(;r<0;)r+=s;for(;r>s;)r-=s;r<Number.EPSILON&&(o?r=0:r=s),this.aClockwise===!0&&!o&&(r===s?r=-s:r=r-s);let a=this.aStartAngle+e*r,c=this.aX+this.xRadius*Math.cos(a),l=this.aY+this.yRadius*Math.sin(a);if(this.aRotation!==0){let h=Math.cos(this.aRotation),f=Math.sin(this.aRotation),u=c-this.aX,d=l-this.aY;c=u*h-d*f+this.aX,l=u*f+d*h+this.aY}return n.set(c,l)}copy(e){return super.copy(e),this.aX=e.aX,this.aY=e.aY,this.xRadius=e.xRadius,this.yRadius=e.yRadius,this.aStartAngle=e.aStartAngle,this.aEndAngle=e.aEndAngle,this.aClockwise=e.aClockwise,this.aRotation=e.aRotation,this}toJSON(){let e=super.toJSON();return e.aX=this.aX,e.aY=this.aY,e.xRadius=this.xRadius,e.yRadius=this.yRadius,e.aStartAngle=this.aStartAngle,e.aEndAngle=this.aEndAngle,e.aClockwise=this.aClockwise,e.aRotation=this.aRotation,e}fromJSON(e){return super.fromJSON(e),this.aX=e.aX,this.aY=e.aY,this.xRadius=e.xRadius,this.yRadius=e.yRadius,this.aStartAngle=e.aStartAngle,this.aEndAngle=e.aEndAngle,this.aClockwise=e.aClockwise,this.aRotation=e.aRotation,this}},Gc=class extends Vr{constructor(e,t,n,s,r,o){super(e,t,n,n,s,r,o),this.isArcCurve=!0,this.type="ArcCurve"}};function qu(){let i=0,e=0,t=0,n=0;function s(r,o,a,c){i=r,e=a,t=-3*r+3*o-2*a-c,n=2*r-2*o+a+c}return{initCatmullRom:function(r,o,a,c,l){s(o,a,l*(a-r),l*(c-o))},initNonuniformCatmullRom:function(r,o,a,c,l,h,f){let u=(o-r)/l-(a-r)/(l+h)+(a-o)/h,d=(a-o)/h-(c-o)/(h+f)+(c-a)/f;u*=h,d*=h,s(o,a,u,d)},calc:function(r){let o=r*r,a=o*r;return i+e*r+t*o+n*a}}}var ep=new P,tp=new P,Zh=new qu,$h=new qu,Jh=new qu,Hr=class extends ei{constructor(e=[],t=!1,n="centripetal",s=.5){super(),this.isCatmullRomCurve3=!0,this.type="CatmullRomCurve3",this.points=e,this.closed=t,this.curveType=n,this.tension=s}getPoint(e,t=new P){let n=t,s=this.points,r=s.length,o=(r-(this.closed?0:1))*e,a=Math.floor(o),c=o-a;this.closed?a+=a>0?0:(Math.floor(Math.abs(a)/r)+1)*r:c===0&&a===r-1&&(a=r-2,c=1);let l,h;this.closed||a>0?l=s[(a-1)%r]:(tp.subVectors(s[0],s[1]).add(s[0]),l=tp);let f=s[a%r],u=s[(a+1)%r];if(this.closed||a+2<r?h=s[(a+2)%r]:(ep.subVectors(s[r-1],s[r-2]).add(s[r-1]),h=ep),this.curveType==="centripetal"||this.curveType==="chordal"){let d=this.curveType==="chordal"?.5:.25,p=Math.pow(l.distanceToSquared(f),d),_=Math.pow(f.distanceToSquared(u),d),g=Math.pow(u.distanceToSquared(h),d);_<1e-4&&(_=1),p<1e-4&&(p=_),g<1e-4&&(g=_),Zh.initNonuniformCatmullRom(l.x,f.x,u.x,h.x,p,_,g),$h.initNonuniformCatmullRom(l.y,f.y,u.y,h.y,p,_,g),Jh.initNonuniformCatmullRom(l.z,f.z,u.z,h.z,p,_,g)}else this.curveType==="catmullrom"&&(Zh.initCatmullRom(l.x,f.x,u.x,h.x,this.tension),$h.initCatmullRom(l.y,f.y,u.y,h.y,this.tension),Jh.initCatmullRom(l.z,f.z,u.z,h.z,this.tension));return n.set(Zh.calc(c),$h.calc(c),Jh.calc(c)),n}copy(e){super.copy(e),this.points=[];for(let t=0,n=e.points.length;t<n;t++){let s=e.points[t];this.points.push(s.clone())}return this.closed=e.closed,this.curveType=e.curveType,this.tension=e.tension,this}toJSON(){let e=super.toJSON();e.points=[];for(let t=0,n=this.points.length;t<n;t++){let s=this.points[t];e.points.push(s.toArray())}return e.closed=this.closed,e.curveType=this.curveType,e.tension=this.tension,e}fromJSON(e){super.fromJSON(e),this.points=[];for(let t=0,n=e.points.length;t<n;t++){let s=e.points[t];this.points.push(new P().fromArray(s))}return this.closed=e.closed,this.curveType=e.curveType,this.tension=e.tension,this}};function np(i,e,t,n,s){let r=(n-e)*.5,o=(s-t)*.5,a=i*i,c=i*a;return(2*t-2*n+r+o)*c+(-3*t+3*n-2*r-o)*a+r*i+t}function Ng(i,e){let t=1-i;return t*t*e}function Dg(i,e){return 2*(1-i)*i*e}function Ug(i,e){return i*i*e}function Lo(i,e,t,n){return Ng(i,e)+Dg(i,t)+Ug(i,n)}function Og(i,e){let t=1-i;return t*t*t*e}function Fg(i,e){let t=1-i;return 3*t*t*i*e}function Bg(i,e){return 3*(1-i)*i*i*e}function zg(i,e){return i*i*i*e}function No(i,e,t,n,s){return Og(i,e)+Fg(i,t)+Bg(i,n)+zg(i,s)}var Jo=class extends ei{constructor(e=new ye,t=new ye,n=new ye,s=new ye){super(),this.isCubicBezierCurve=!0,this.type="CubicBezierCurve",this.v0=e,this.v1=t,this.v2=n,this.v3=s}getPoint(e,t=new ye){let n=t,s=this.v0,r=this.v1,o=this.v2,a=this.v3;return n.set(No(e,s.x,r.x,o.x,a.x),No(e,s.y,r.y,o.y,a.y)),n}copy(e){return super.copy(e),this.v0.copy(e.v0),this.v1.copy(e.v1),this.v2.copy(e.v2),this.v3.copy(e.v3),this}toJSON(){let e=super.toJSON();return e.v0=this.v0.toArray(),e.v1=this.v1.toArray(),e.v2=this.v2.toArray(),e.v3=this.v3.toArray(),e}fromJSON(e){return super.fromJSON(e),this.v0.fromArray(e.v0),this.v1.fromArray(e.v1),this.v2.fromArray(e.v2),this.v3.fromArray(e.v3),this}},Vc=class extends ei{constructor(e=new P,t=new P,n=new P,s=new P){super(),this.isCubicBezierCurve3=!0,this.type="CubicBezierCurve3",this.v0=e,this.v1=t,this.v2=n,this.v3=s}getPoint(e,t=new P){let n=t,s=this.v0,r=this.v1,o=this.v2,a=this.v3;return n.set(No(e,s.x,r.x,o.x,a.x),No(e,s.y,r.y,o.y,a.y),No(e,s.z,r.z,o.z,a.z)),n}copy(e){return super.copy(e),this.v0.copy(e.v0),this.v1.copy(e.v1),this.v2.copy(e.v2),this.v3.copy(e.v3),this}toJSON(){let e=super.toJSON();return e.v0=this.v0.toArray(),e.v1=this.v1.toArray(),e.v2=this.v2.toArray(),e.v3=this.v3.toArray(),e}fromJSON(e){return super.fromJSON(e),this.v0.fromArray(e.v0),this.v1.fromArray(e.v1),this.v2.fromArray(e.v2),this.v3.fromArray(e.v3),this}},jo=class extends ei{constructor(e=new ye,t=new ye){super(),this.isLineCurve=!0,this.type="LineCurve",this.v1=e,this.v2=t}getPoint(e,t=new ye){let n=t;return e===1?n.copy(this.v2):(n.copy(this.v2).sub(this.v1),n.multiplyScalar(e).add(this.v1)),n}getPointAt(e,t){return this.getPoint(e,t)}getTangent(e,t=new ye){return t.subVectors(this.v2,this.v1).normalize()}getTangentAt(e,t){return this.getTangent(e,t)}copy(e){return super.copy(e),this.v1.copy(e.v1),this.v2.copy(e.v2),this}toJSON(){let e=super.toJSON();return e.v1=this.v1.toArray(),e.v2=this.v2.toArray(),e}fromJSON(e){return super.fromJSON(e),this.v1.fromArray(e.v1),this.v2.fromArray(e.v2),this}},Hc=class extends ei{constructor(e=new P,t=new P){super(),this.isLineCurve3=!0,this.type="LineCurve3",this.v1=e,this.v2=t}getPoint(e,t=new P){let n=t;return e===1?n.copy(this.v2):(n.copy(this.v2).sub(this.v1),n.multiplyScalar(e).add(this.v1)),n}getPointAt(e,t){return this.getPoint(e,t)}getTangent(e,t=new P){return t.subVectors(this.v2,this.v1).normalize()}getTangentAt(e,t){return this.getTangent(e,t)}copy(e){return super.copy(e),this.v1.copy(e.v1),this.v2.copy(e.v2),this}toJSON(){let e=super.toJSON();return e.v1=this.v1.toArray(),e.v2=this.v2.toArray(),e}fromJSON(e){return super.fromJSON(e),this.v1.fromArray(e.v1),this.v2.fromArray(e.v2),this}},Qo=class extends ei{constructor(e=new ye,t=new ye,n=new ye){super(),this.isQuadraticBezierCurve=!0,this.type="QuadraticBezierCurve",this.v0=e,this.v1=t,this.v2=n}getPoint(e,t=new ye){let n=t,s=this.v0,r=this.v1,o=this.v2;return n.set(Lo(e,s.x,r.x,o.x),Lo(e,s.y,r.y,o.y)),n}copy(e){return super.copy(e),this.v0.copy(e.v0),this.v1.copy(e.v1),this.v2.copy(e.v2),this}toJSON(){let e=super.toJSON();return e.v0=this.v0.toArray(),e.v1=this.v1.toArray(),e.v2=this.v2.toArray(),e}fromJSON(e){return super.fromJSON(e),this.v0.fromArray(e.v0),this.v1.fromArray(e.v1),this.v2.fromArray(e.v2),this}},ea=class extends ei{constructor(e=new P,t=new P,n=new P){super(),this.isQuadraticBezierCurve3=!0,this.type="QuadraticBezierCurve3",this.v0=e,this.v1=t,this.v2=n}getPoint(e,t=new P){let n=t,s=this.v0,r=this.v1,o=this.v2;return n.set(Lo(e,s.x,r.x,o.x),Lo(e,s.y,r.y,o.y),Lo(e,s.z,r.z,o.z)),n}copy(e){return super.copy(e),this.v0.copy(e.v0),this.v1.copy(e.v1),this.v2.copy(e.v2),this}toJSON(){let e=super.toJSON();return e.v0=this.v0.toArray(),e.v1=this.v1.toArray(),e.v2=this.v2.toArray(),e}fromJSON(e){return super.fromJSON(e),this.v0.fromArray(e.v0),this.v1.fromArray(e.v1),this.v2.fromArray(e.v2),this}},ta=class extends ei{constructor(e=[]){super(),this.isSplineCurve=!0,this.type="SplineCurve",this.points=e}getPoint(e,t=new ye){let n=t,s=this.points,r=(s.length-1)*e,o=Math.floor(r),a=r-o,c=s[o===0?o:o-1],l=s[o],h=s[o>s.length-2?s.length-1:o+1],f=s[o>s.length-3?s.length-1:o+2];return n.set(np(a,c.x,l.x,h.x,f.x),np(a,c.y,l.y,h.y,f.y)),n}copy(e){super.copy(e),this.points=[];for(let t=0,n=e.points.length;t<n;t++){let s=e.points[t];this.points.push(s.clone())}return this}toJSON(){let e=super.toJSON();e.points=[];for(let t=0,n=this.points.length;t<n;t++){let s=this.points[t];e.points.push(s.toArray())}return e}fromJSON(e){super.fromJSON(e),this.points=[];for(let t=0,n=e.points.length;t<n;t++){let s=e.points[t];this.points.push(new ye().fromArray(s))}return this}},Wc=Object.freeze({__proto__:null,ArcCurve:Gc,CatmullRomCurve3:Hr,CubicBezierCurve:Jo,CubicBezierCurve3:Vc,EllipseCurve:Vr,LineCurve:jo,LineCurve3:Hc,QuadraticBezierCurve:Qo,QuadraticBezierCurve3:ea,SplineCurve:ta}),Xc=class extends ei{constructor(){super(),this.type="CurvePath",this.curves=[],this.autoClose=!1,this.cacheLengths=null}add(e){this.curves.push(e)}closePath(){let e=this.curves[0].getPoint(0),t=this.curves[this.curves.length-1].getPoint(1);if(!e.equals(t)){let n=e.isVector2===!0?"LineCurve":"LineCurve3";this.curves.push(new Wc[n](t,e))}return this}getPoint(e,t){let n=e*this.getLength(),s=this.getCurveLengths(),r=0;for(;r<s.length;){if(s[r]>=n){let o=s[r]-n,a=this.curves[r],c=a.getLength(),l=c===0?0:1-o/c;return a.getPointAt(l,t)}r++}return null}getLength(){let e=this.getCurveLengths();return e[e.length-1]}updateArcLengths(){this.needsUpdate=!0,this.cacheLengths=null,this.getCurveLengths()}getCurveLengths(){if(this.cacheLengths&&this.cacheLengths.length===this.curves.length)return this.cacheLengths;let e=[],t=0;for(let n=0,s=this.curves.length;n<s;n++)t+=this.curves[n].getLength(),e.push(t);return this.cacheLengths=e,e}getSpacedPoints(e=40){let t=[];for(let n=0;n<=e;n++)t.push(this.getPoint(n/e));return this.autoClose&&t.push(t[0]),t}getPoints(e=12){let t=[],n;for(let s=0,r=this.curves;s<r.length;s++){let o=r[s],a=o.isEllipseCurve?e*2:o.isLineCurve||o.isLineCurve3?1:o.isSplineCurve?e*o.points.length:e,c=o.getPoints(a);for(let l=0;l<c.length;l++){let h=c[l];n&&n.equals(h)||(t.push(h),n=h)}}return this.autoClose&&t.length>1&&!t[t.length-1].equals(t[0])&&t.push(t[0]),t}copy(e){super.copy(e),this.curves=[];for(let t=0,n=e.curves.length;t<n;t++){let s=e.curves[t];this.curves.push(s.clone())}return this.autoClose=e.autoClose,this.cacheLengths=null,this}toJSON(){let e=super.toJSON();e.autoClose=this.autoClose,e.curves=[];for(let t=0,n=this.curves.length;t<n;t++){let s=this.curves[t];e.curves.push(s.toJSON())}return e}fromJSON(e){super.fromJSON(e),this.autoClose=e.autoClose,this.curves=[];for(let t=0,n=e.curves.length;t<n;t++){let s=e.curves[t];this.curves.push(new Wc[s.type]().fromJSON(s))}return this.cacheLengths=null,this}},Ys=class extends Xc{constructor(e){super(),this.type="Path",this.currentPoint=new ye,e&&this.setFromPoints(e)}setFromPoints(e){this.moveTo(e[0].x,e[0].y);for(let t=1,n=e.length;t<n;t++)this.lineTo(e[t].x,e[t].y);return this}moveTo(e,t){return this.currentPoint.set(e,t),this}lineTo(e,t){let n=new jo(this.currentPoint.clone(),new ye(e,t));return this.curves.push(n),this.currentPoint.set(e,t),this}quadraticCurveTo(e,t,n,s){let r=new Qo(this.currentPoint.clone(),new ye(e,t),new ye(n,s));return this.curves.push(r),this.currentPoint.set(n,s),this}bezierCurveTo(e,t,n,s,r,o){let a=new Jo(this.currentPoint.clone(),new ye(e,t),new ye(n,s),new ye(r,o));return this.curves.push(a),this.currentPoint.set(r,o),this}splineThru(e){let t=[this.currentPoint.clone()].concat(e),n=new ta(t);return this.curves.push(n),this.currentPoint.copy(e[e.length-1]),this}arc(e,t,n,s,r,o){let a=this.currentPoint.x,c=this.currentPoint.y;return this.absarc(e+a,t+c,n,s,r,o),this}absarc(e,t,n,s,r,o){return this.absellipse(e,t,n,n,s,r,o),this}ellipse(e,t,n,s,r,o,a,c){let l=this.currentPoint.x,h=this.currentPoint.y;return this.absellipse(e+l,t+h,n,s,r,o,a,c),this}absellipse(e,t,n,s,r,o,a,c){let l=new Vr(e,t,n,s,r,o,a,c);if(this.curves.length>0){let f=l.getPoint(0);f.equals(this.currentPoint)||this.lineTo(f.x,f.y)}this.curves.push(l);let h=l.getPoint(1);return this.currentPoint.copy(h),this}copy(e){return super.copy(e),this.currentPoint.copy(e.currentPoint),this}toJSON(){let e=super.toJSON();return e.currentPoint=this.currentPoint.toArray(),e}fromJSON(e){return super.fromJSON(e),this.currentPoint.fromArray(e.currentPoint),this}},Ui=class extends Ys{constructor(e){super(e),this.uuid=wi(),this.type="Shape",this.holes=[]}getPointsHoles(e){let t=[];for(let n=0,s=this.holes.length;n<s;n++)t[n]=this.holes[n].getPoints(e);return t}extractPoints(e){return{shape:this.getPoints(e),holes:this.getPointsHoles(e)}}copy(e){super.copy(e),this.holes=[];for(let t=0,n=e.holes.length;t<n;t++){let s=e.holes[t];this.holes.push(s.clone())}return this}toJSON(){let e=super.toJSON();e.uuid=this.uuid,e.holes=[];for(let t=0,n=this.holes.length;t<n;t++){let s=this.holes[t];e.holes.push(s.toJSON())}return e}fromJSON(e){super.fromJSON(e),this.uuid=e.uuid,this.holes=[];for(let t=0,n=e.holes.length;t<n;t++){let s=e.holes[t];this.holes.push(new Ys().fromJSON(s))}return this}};function kg(i,e,t=2){let n=e&&e.length,s=n?e[0]*t:i.length,r=Qp(i,0,s,t,!0),o=[];if(!r||r.next===r.prev)return o;let a,c,l;if(n&&(r=Xg(i,e,r,t)),i.length>80*t){a=i[0],c=i[1];let h=a,f=c;for(let u=t;u<s;u+=t){let d=i[u],p=i[u+1];d<a&&(a=d),p<c&&(c=p),d>h&&(h=d),p>f&&(f=p)}l=Math.max(h-a,f-c),l=l!==0?32767/l:0}return na(r,o,t,a,c,l,0),o}function Qp(i,e,t,n,s){let r;if(s===nx(i,e,t,n)>0)for(let o=e;o<t;o+=n)r=ip(o/n|0,i[o],i[o+1],r);else for(let o=t-n;o>=e;o-=n)r=ip(o/n|0,i[o],i[o+1],r);return r&&Wr(r,r.next)&&(sa(r),r=r.next),r}function Zs(i,e){if(!i)return i;e||(e=i);let t=i,n;do if(n=!1,!t.steiner&&(Wr(t,t.next)||rn(t.prev,t,t.next)===0)){if(sa(t),t=e=t.prev,t===t.next)break;n=!0}else t=t.next;while(n||t!==e);return e}function na(i,e,t,n,s,r,o){if(!i)return;!o&&r&&$g(i,n,s,r);let a=i;for(;i.prev!==i.next;){let c=i.prev,l=i.next;if(r?Vg(i,n,s,r):Gg(i)){e.push(c.i,i.i,l.i),sa(i),i=l.next,a=l.next;continue}if(i=l,i===a){o?o===1?(i=Hg(Zs(i),e),na(i,e,t,n,s,r,2)):o===2&&Wg(i,e,t,n,s,r):na(Zs(i),e,t,n,s,r,1);break}}}function Gg(i){let e=i.prev,t=i,n=i.next;if(rn(e,t,n)>=0)return!1;let s=e.x,r=t.x,o=n.x,a=e.y,c=t.y,l=n.y,h=Math.min(s,r,o),f=Math.min(a,c,l),u=Math.max(s,r,o),d=Math.max(a,c,l),p=n.next;for(;p!==e;){if(p.x>=h&&p.x<=u&&p.y>=f&&p.y<=d&&Co(s,a,r,c,o,l,p.x,p.y)&&rn(p.prev,p,p.next)>=0)return!1;p=p.next}return!0}function Vg(i,e,t,n){let s=i.prev,r=i,o=i.next;if(rn(s,r,o)>=0)return!1;let a=s.x,c=r.x,l=o.x,h=s.y,f=r.y,u=o.y,d=Math.min(a,c,l),p=Math.min(h,f,u),_=Math.max(a,c,l),g=Math.max(h,f,u),m=ou(d,p,e,t,n),v=ou(_,g,e,t,n),M=i.prevZ,y=i.nextZ;for(;M&&M.z>=m&&y&&y.z<=v;){if(M.x>=d&&M.x<=_&&M.y>=p&&M.y<=g&&M!==s&&M!==o&&Co(a,h,c,f,l,u,M.x,M.y)&&rn(M.prev,M,M.next)>=0||(M=M.prevZ,y.x>=d&&y.x<=_&&y.y>=p&&y.y<=g&&y!==s&&y!==o&&Co(a,h,c,f,l,u,y.x,y.y)&&rn(y.prev,y,y.next)>=0))return!1;y=y.nextZ}for(;M&&M.z>=m;){if(M.x>=d&&M.x<=_&&M.y>=p&&M.y<=g&&M!==s&&M!==o&&Co(a,h,c,f,l,u,M.x,M.y)&&rn(M.prev,M,M.next)>=0)return!1;M=M.prevZ}for(;y&&y.z<=v;){if(y.x>=d&&y.x<=_&&y.y>=p&&y.y<=g&&y!==s&&y!==o&&Co(a,h,c,f,l,u,y.x,y.y)&&rn(y.prev,y,y.next)>=0)return!1;y=y.nextZ}return!0}function Hg(i,e){let t=i;do{let n=t.prev,s=t.next.next;!Wr(n,s)&&tm(n,t,t.next,s)&&ia(n,s)&&ia(s,n)&&(e.push(n.i,t.i,s.i),sa(t),sa(t.next),t=i=s),t=t.next}while(t!==i);return Zs(t)}function Wg(i,e,t,n,s,r){let o=i;do{let a=o.next.next;for(;a!==o.prev;){if(o.i!==a.i&&Qg(o,a)){let c=nm(o,a);o=Zs(o,o.next),c=Zs(c,c.next),na(o,e,t,n,s,r,0),na(c,e,t,n,s,r,0);return}a=a.next}o=o.next}while(o!==i)}function Xg(i,e,t,n){let s=[];for(let r=0,o=e.length;r<o;r++){let a=e[r]*n,c=r<o-1?e[r+1]*n:i.length,l=Qp(i,a,c,n,!1);l===l.next&&(l.steiner=!0),s.push(jg(l))}s.sort(qg);for(let r=0;r<s.length;r++)t=Kg(s[r],t);return t}function qg(i,e){let t=i.x-e.x;if(t===0&&(t=i.y-e.y,t===0)){let n=(i.next.y-i.y)/(i.next.x-i.x),s=(e.next.y-e.y)/(e.next.x-e.x);t=n-s}return t}function Kg(i,e){let t=Yg(i,e);if(!t)return e;let n=nm(t,i);return Zs(n,n.next),Zs(t,t.next)}function Yg(i,e){let t=e,n=i.x,s=i.y,r=-1/0,o;if(Wr(i,t))return t;do{if(Wr(i,t.next))return t.next;if(s<=t.y&&s>=t.next.y&&t.next.y!==t.y){let f=t.x+(s-t.y)*(t.next.x-t.x)/(t.next.y-t.y);if(f<=n&&f>r&&(r=f,o=t.x<t.next.x?t:t.next,f===n))return o}t=t.next}while(t!==e);if(!o)return null;let a=o,c=o.x,l=o.y,h=1/0;t=o;do{if(n>=t.x&&t.x>=c&&n!==t.x&&em(s<l?n:r,s,c,l,s<l?r:n,s,t.x,t.y)){let f=Math.abs(s-t.y)/(n-t.x);ia(t,i)&&(f<h||f===h&&(t.x>o.x||t.x===o.x&&Zg(o,t)))&&(o=t,h=f)}t=t.next}while(t!==a);return o}function Zg(i,e){return rn(i.prev,i,e.prev)<0&&rn(e.next,i,i.next)<0}function $g(i,e,t,n){let s=i;do s.z===0&&(s.z=ou(s.x,s.y,e,t,n)),s.prevZ=s.prev,s.nextZ=s.next,s=s.next;while(s!==i);s.prevZ.nextZ=null,s.prevZ=null,Jg(s)}function Jg(i){let e,t=1;do{let n=i,s;i=null;let r=null;for(e=0;n;){e++;let o=n,a=0;for(let l=0;l<t&&(a++,o=o.nextZ,!!o);l++);let c=t;for(;a>0||c>0&&o;)a!==0&&(c===0||!o||n.z<=o.z)?(s=n,n=n.nextZ,a--):(s=o,o=o.nextZ,c--),r?r.nextZ=s:i=s,s.prevZ=r,r=s;n=o}r.nextZ=null,t*=2}while(e>1);return i}function ou(i,e,t,n,s){return i=(i-t)*s|0,e=(e-n)*s|0,i=(i|i<<8)&16711935,i=(i|i<<4)&252645135,i=(i|i<<2)&858993459,i=(i|i<<1)&1431655765,e=(e|e<<8)&16711935,e=(e|e<<4)&252645135,e=(e|e<<2)&858993459,e=(e|e<<1)&1431655765,i|e<<1}function jg(i){let e=i,t=i;do(e.x<t.x||e.x===t.x&&e.y<t.y)&&(t=e),e=e.next;while(e!==i);return t}function em(i,e,t,n,s,r,o,a){return(s-o)*(e-a)>=(i-o)*(r-a)&&(i-o)*(n-a)>=(t-o)*(e-a)&&(t-o)*(r-a)>=(s-o)*(n-a)}function Co(i,e,t,n,s,r,o,a){return!(i===o&&e===a)&&em(i,e,t,n,s,r,o,a)}function Qg(i,e){return i.next.i!==e.i&&i.prev.i!==e.i&&!ex(i,e)&&(ia(i,e)&&ia(e,i)&&tx(i,e)&&(rn(i.prev,i,e.prev)||rn(i,e.prev,e))||Wr(i,e)&&rn(i.prev,i,i.next)>0&&rn(e.prev,e,e.next)>0)}function rn(i,e,t){return(e.y-i.y)*(t.x-e.x)-(e.x-i.x)*(t.y-e.y)}function Wr(i,e){return i.x===e.x&&i.y===e.y}function tm(i,e,t,n){let s=Sc(rn(i,e,t)),r=Sc(rn(i,e,n)),o=Sc(rn(t,n,i)),a=Sc(rn(t,n,e));return!!(s!==r&&o!==a||s===0&&Mc(i,t,e)||r===0&&Mc(i,n,e)||o===0&&Mc(t,i,n)||a===0&&Mc(t,e,n))}function Mc(i,e,t){return e.x<=Math.max(i.x,t.x)&&e.x>=Math.min(i.x,t.x)&&e.y<=Math.max(i.y,t.y)&&e.y>=Math.min(i.y,t.y)}function Sc(i){return i>0?1:i<0?-1:0}function ex(i,e){let t=i;do{if(t.i!==i.i&&t.next.i!==i.i&&t.i!==e.i&&t.next.i!==e.i&&tm(t,t.next,i,e))return!0;t=t.next}while(t!==i);return!1}function ia(i,e){return rn(i.prev,i,i.next)<0?rn(i,e,i.next)>=0&&rn(i,i.prev,e)>=0:rn(i,e,i.prev)<0||rn(i,i.next,e)<0}function tx(i,e){let t=i,n=!1,s=(i.x+e.x)/2,r=(i.y+e.y)/2;do t.y>r!=t.next.y>r&&t.next.y!==t.y&&s<(t.next.x-t.x)*(r-t.y)/(t.next.y-t.y)+t.x&&(n=!n),t=t.next;while(t!==i);return n}function nm(i,e){let t=au(i.i,i.x,i.y),n=au(e.i,e.x,e.y),s=i.next,r=e.prev;return i.next=e,e.prev=i,t.next=s,s.prev=t,n.next=t,t.prev=n,r.next=n,n.prev=r,n}function ip(i,e,t,n){let s=au(i,e,t);return n?(s.next=n.next,s.prev=n,n.next.prev=s,n.next=s):(s.prev=s,s.next=s),s}function sa(i){i.next.prev=i.prev,i.prev.next=i.next,i.prevZ&&(i.prevZ.nextZ=i.nextZ),i.nextZ&&(i.nextZ.prevZ=i.prevZ)}function au(i,e,t){return{i,x:e,y:t,prev:null,next:null,z:0,prevZ:null,nextZ:null,steiner:!1}}function nx(i,e,t,n){let s=0;for(let r=e,o=t-n;r<t;r+=n)s+=(i[o]-i[r])*(i[r+1]+i[o+1]),o=r;return s}var cu=class{static triangulate(e,t,n=2){return kg(e,t,n)}},Ii=class i{static area(e){let t=e.length,n=0;for(let s=t-1,r=0;r<t;s=r++)n+=e[s].x*e[r].y-e[r].x*e[s].y;return n*.5}static isClockWise(e){return i.area(e)<0}static triangulateShape(e,t){let n=[],s=[],r=[];sp(e),rp(n,e);let o=e.length;t.forEach(sp);for(let c=0;c<t.length;c++)s.push(o),o+=t[c].length,rp(n,t[c]);let a=cu.triangulate(n,s);for(let c=0;c<a.length;c+=3)r.push(a.slice(c,c+3));return r}};function sp(i){let e=i.length;e>2&&i[e-1].equals(i[0])&&i.pop()}function rp(i,e){for(let t=0;t<e.length;t++)i.push(e[t].x),i.push(e[t].y)}var Xr=class i extends Zt{constructor(e=new Ui([new ye(.5,.5),new ye(-.5,.5),new ye(-.5,-.5),new ye(.5,-.5)]),t={}){super(),this.type="ExtrudeGeometry",this.parameters={shapes:e,options:t},e=Array.isArray(e)?e:[e];let n=this,s=[],r=[];for(let a=0,c=e.length;a<c;a++){let l=e[a];o(l)}this.setAttribute("position",new yt(s,3)),this.setAttribute("uv",new yt(r,2)),this.computeVertexNormals();function o(a){let c=[],l=t.curveSegments!==void 0?t.curveSegments:12,h=t.steps!==void 0?t.steps:1,f=t.depth!==void 0?t.depth:1,u=t.bevelEnabled!==void 0?t.bevelEnabled:!0,d=t.bevelThickness!==void 0?t.bevelThickness:.2,p=t.bevelSize!==void 0?t.bevelSize:d-.1,_=t.bevelOffset!==void 0?t.bevelOffset:0,g=t.bevelSegments!==void 0?t.bevelSegments:3,m=t.extrudePath,v=t.UVGenerator!==void 0?t.UVGenerator:ix,M,y=!1,A,S,x,b;if(m){M=m.getSpacedPoints(h),y=!0,u=!1;let le=m.isCatmullRomCurve3?m.closed:!1;A=m.computeFrenetFrames(h,le),S=new P,x=new P,b=new P}u||(g=0,d=0,p=0,_=0);let I=a.extractPoints(l),R=I.shape,L=I.holes;!Ii.isClockWise(R)&&(R=R.reverse());for(let le=0,Ae=L.length;le<Ae;le++){let Te=L[le];Ii.isClockWise(Te)&&(L[le]=Te.reverse())}function U(le){let Te=10000000000000001e-36,Ne=le[0];for(let Se=1;Se<=le.length;Se++){let Be=Se%le.length,ie=le[Be],ze=ie.x-Ne.x,Ue=ie.y-Ne.y,it=ze*ze+Ue*Ue,F=Math.max(Math.abs(ie.x),Math.abs(ie.y),Math.abs(Ne.x),Math.abs(Ne.y)),bt=Te*F*F;if(it<=bt){le.splice(Be,1),Se--;continue}Ne=ie}}U(R),L.forEach(U);let G=L.length,W=R;for(let le=0;le<G;le++){let Ae=L[le];R=R.concat(Ae)}function Q(le,Ae,Te){return Ae||_t("ExtrudeGeometry: vec does not exist"),le.clone().addScaledVector(Ae,Te)}let k=R.length;function J(le,Ae,Te){let Ne,Se,Be,ie=le.x-Ae.x,ze=le.y-Ae.y,Ue=Te.x-le.x,it=Te.y-le.y,F=ie*ie+ze*ze,bt=ie*it-ze*Ue;if(Math.abs(bt)>Number.EPSILON){let ke=Math.sqrt(F),st=Math.sqrt(Ue*Ue+it*it),Me=Ae.x-ze/ke,St=Ae.y+ie/ke,tt=Te.x-it/st,ht=Te.y+Ue/st,C=((tt-Me)*it-(ht-St)*Ue)/(ie*it-ze*Ue);Ne=Me+ie*C-le.x,Se=St+ze*C-le.y;let w=Ne*Ne+Se*Se;if(w<=2)return new ye(Ne,Se);Be=Math.sqrt(w/2)}else{let ke=!1;ie>Number.EPSILON?Ue>Number.EPSILON&&(ke=!0):ie<-Number.EPSILON?Ue<-Number.EPSILON&&(ke=!0):Math.sign(ze)===Math.sign(it)&&(ke=!0),ke?(Ne=-ze,Se=ie,Be=Math.sqrt(F)):(Ne=ie,Se=ze,Be=Math.sqrt(F/2))}return new ye(Ne/Be,Se/Be)}let j=[];for(let le=0,Ae=W.length,Te=Ae-1,Ne=le+1;le<Ae;le++,Te++,Ne++)Te===Ae&&(Te=0),Ne===Ae&&(Ne=0),j[le]=J(W[le],W[Te],W[Ne]);let re=[],Z,he=j.concat();for(let le=0,Ae=G;le<Ae;le++){let Te=L[le];Z=[];for(let Ne=0,Se=Te.length,Be=Se-1,ie=Ne+1;Ne<Se;Ne++,Be++,ie++)Be===Se&&(Be=0),ie===Se&&(ie=0),Z[Ne]=J(Te[Ne],Te[Be],Te[ie]);re.push(Z),he=he.concat(Z)}let Re;if(g===0)Re=Ii.triangulateShape(W,L);else{let le=[],Ae=[];for(let Te=0;Te<g;Te++){let Ne=Te/g,Se=d*Math.cos(Ne*Math.PI/2),Be=p*Math.sin(Ne*Math.PI/2)+_;for(let ie=0,ze=W.length;ie<ze;ie++){let Ue=Q(W[ie],j[ie],Be);ge(Ue.x,Ue.y,-Se),Ne===0&&le.push(Ue)}for(let ie=0,ze=G;ie<ze;ie++){let Ue=L[ie];Z=re[ie];let it=[];for(let F=0,bt=Ue.length;F<bt;F++){let ke=Q(Ue[F],Z[F],Be);ge(ke.x,ke.y,-Se),Ne===0&&it.push(ke)}Ne===0&&Ae.push(it)}}Re=Ii.triangulateShape(le,Ae)}let V=Re.length,ue=p+_;for(let le=0;le<k;le++){let Ae=u?Q(R[le],he[le],ue):R[le];y?(x.copy(A.normals[0]).multiplyScalar(Ae.x),S.copy(A.binormals[0]).multiplyScalar(Ae.y),b.copy(M[0]).add(x).add(S),ge(b.x,b.y,b.z)):ge(Ae.x,Ae.y,0)}for(let le=1;le<=h;le++)for(let Ae=0;Ae<k;Ae++){let Te=u?Q(R[Ae],he[Ae],ue):R[Ae];y?(x.copy(A.normals[le]).multiplyScalar(Te.x),S.copy(A.binormals[le]).multiplyScalar(Te.y),b.copy(M[le]).add(x).add(S),ge(b.x,b.y,b.z)):ge(Te.x,Te.y,f/h*le)}for(let le=g-1;le>=0;le--){let Ae=le/g,Te=d*Math.cos(Ae*Math.PI/2),Ne=p*Math.sin(Ae*Math.PI/2)+_;for(let Se=0,Be=W.length;Se<Be;Se++){let ie=Q(W[Se],j[Se],Ne);ge(ie.x,ie.y,f+Te)}for(let Se=0,Be=L.length;Se<Be;Se++){let ie=L[Se];Z=re[Se];for(let ze=0,Ue=ie.length;ze<Ue;ze++){let it=Q(ie[ze],Z[ze],Ne);y?ge(it.x,it.y+M[h-1].y,M[h-1].x+Te):ge(it.x,it.y,f+Te)}}}we(),pe();function we(){let le=s.length/3;if(u){let Ae=0,Te=k*Ae;for(let Ne=0;Ne<V;Ne++){let Se=Re[Ne];wt(Se[2]+Te,Se[1]+Te,Se[0]+Te)}Ae=h+g*2,Te=k*Ae;for(let Ne=0;Ne<V;Ne++){let Se=Re[Ne];wt(Se[0]+Te,Se[1]+Te,Se[2]+Te)}}else{for(let Ae=0;Ae<V;Ae++){let Te=Re[Ae];wt(Te[2],Te[1],Te[0])}for(let Ae=0;Ae<V;Ae++){let Te=Re[Ae];wt(Te[0]+k*h,Te[1]+k*h,Te[2]+k*h)}}n.addGroup(le,s.length/3-le,0)}function pe(){let le=s.length/3,Ae=0;_e(W,Ae),Ae+=W.length;for(let Te=0,Ne=L.length;Te<Ne;Te++){let Se=L[Te];_e(Se,Ae),Ae+=Se.length}n.addGroup(le,s.length/3-le,1)}function _e(le,Ae){let Te=le.length;for(;--Te>=0;){let Ne=Te,Se=Te-1;Se<0&&(Se=le.length-1);for(let Be=0,ie=h+g*2;Be<ie;Be++){let ze=k*Be,Ue=k*(Be+1),it=Ae+Ne+ze,F=Ae+Se+ze,bt=Ae+Se+Ue,ke=Ae+Ne+Ue;Ve(it,F,bt,ke)}}}function ge(le,Ae,Te){c.push(le),c.push(Ae),c.push(Te)}function wt(le,Ae,Te){$e(le),$e(Ae),$e(Te);let Ne=s.length/3,Se=v.generateTopUV(n,s,Ne-3,Ne-2,Ne-1);dt(Se[0]),dt(Se[1]),dt(Se[2])}function Ve(le,Ae,Te,Ne){$e(le),$e(Ae),$e(Ne),$e(Ae),$e(Te),$e(Ne);let Se=s.length/3,Be=v.generateSideWallUV(n,s,Se-6,Se-3,Se-2,Se-1);dt(Be[0]),dt(Be[1]),dt(Be[3]),dt(Be[1]),dt(Be[2]),dt(Be[3])}function $e(le){s.push(c[le*3+0]),s.push(c[le*3+1]),s.push(c[le*3+2])}function dt(le){r.push(le.x),r.push(le.y)}}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}toJSON(){let e=super.toJSON(),t=this.parameters.shapes,n=this.parameters.options;return sx(t,n,e)}static fromJSON(e,t){let n=[];for(let r=0,o=e.shapes.length;r<o;r++){let a=t[e.shapes[r]];n.push(a)}let s=e.options.extrudePath;return s!==void 0&&(e.options.extrudePath=new Wc[s.type]().fromJSON(s)),new i(n,e.options)}},ix={generateTopUV:function(i,e,t,n,s){let r=e[t*3],o=e[t*3+1],a=e[n*3],c=e[n*3+1],l=e[s*3],h=e[s*3+1];return[new ye(r,o),new ye(a,c),new ye(l,h)]},generateSideWallUV:function(i,e,t,n,s,r){let o=e[t*3],a=e[t*3+1],c=e[t*3+2],l=e[n*3],h=e[n*3+1],f=e[n*3+2],u=e[s*3],d=e[s*3+1],p=e[s*3+2],_=e[r*3],g=e[r*3+1],m=e[r*3+2];return Math.abs(a-h)<Math.abs(o-l)?[new ye(o,1-c),new ye(l,1-f),new ye(u,1-p),new ye(_,1-m)]:[new ye(a,1-c),new ye(h,1-f),new ye(d,1-p),new ye(g,1-m)]}};function sx(i,e,t){if(t.shapes=[],Array.isArray(i))for(let n=0,s=i.length;n<s;n++){let r=i[n];t.shapes.push(r.uuid)}else t.shapes.push(i.uuid);return t.options=Object.assign({},e),e.extrudePath!==void 0&&(t.options.extrudePath=e.extrudePath.toJSON()),t}var qr=class i extends Zt{constructor(e=[new ye(0,-.5),new ye(.5,0),new ye(0,.5)],t=12,n=0,s=Math.PI*2){super(),this.type="LatheGeometry",this.parameters={points:e,segments:t,phiStart:n,phiLength:s},t=Math.floor(t),s=Pt(s,0,Math.PI*2);let r=[],o=[],a=[],c=[],l=[],h=1/t,f=new P,u=new ye,d=new P,p=new P,_=new P,g=0,m=0;for(let v=0;v<=e.length-1;v++)switch(v){case 0:g=e[v+1].x-e[v].x,m=e[v+1].y-e[v].y,d.x=m*1,d.y=-g,d.z=m*0,_.copy(d),d.normalize(),c.push(d.x,d.y,d.z);break;case e.length-1:_.normalize(),c.push(_.x,_.y,_.z);break;default:g=e[v+1].x-e[v].x,m=e[v+1].y-e[v].y,d.x=m*1,d.y=-g,d.z=m*0,p.copy(d),d.x+=_.x,d.y+=_.y,d.z+=_.z,d.normalize(),c.push(d.x,d.y,d.z),_.copy(p)}for(let v=0;v<=t;v++){let M=n+v*h*s,y=Math.sin(M),A=Math.cos(M);for(let S=0;S<=e.length-1;S++){f.x=e[S].x*y,f.y=e[S].y,f.z=e[S].x*A,o.push(f.x,f.y,f.z),u.x=v/t,u.y=S/(e.length-1),a.push(u.x,u.y);let x=c[3*S+0]*y,b=c[3*S+1],I=c[3*S+0]*A;l.push(x,b,I)}}for(let v=0;v<t;v++)for(let M=0;M<e.length-1;M++){let y=M+v*e.length,A=y,S=y+e.length,x=y+e.length+1,b=y+1;r.push(A,S,b),r.push(x,b,S)}this.setIndex(r),this.setAttribute("position",new yt(o,3)),this.setAttribute("uv",new yt(a,2)),this.setAttribute("normal",new yt(l,3))}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.points,e.segments,e.phiStart,e.phiLength)}};var $s=class i extends Zt{constructor(e=1,t=1,n=1,s=1){super(),this.type="PlaneGeometry",this.parameters={width:e,height:t,widthSegments:n,heightSegments:s};let r=e/2,o=t/2,a=Math.floor(n),c=Math.floor(s),l=a+1,h=c+1,f=e/a,u=t/c,d=[],p=[],_=[],g=[];for(let m=0;m<h;m++){let v=m*u-o;for(let M=0;M<l;M++){let y=M*f-r;p.push(y,-v,0),_.push(0,0,1),g.push(M/a),g.push(1-m/c)}}for(let m=0;m<c;m++)for(let v=0;v<a;v++){let M=v+l*m,y=v+l*(m+1),A=v+1+l*(m+1),S=v+1+l*m;d.push(M,y,S),d.push(y,A,S)}this.setIndex(d),this.setAttribute("position",new yt(p,3)),this.setAttribute("normal",new yt(_,3)),this.setAttribute("uv",new yt(g,2))}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.width,e.height,e.widthSegments,e.heightSegments)}};var ra=class i extends Zt{constructor(e=new Ui([new ye(0,.5),new ye(-.5,-.5),new ye(.5,-.5)]),t=12){super(),this.type="ShapeGeometry",this.parameters={shapes:e,curveSegments:t};let n=[],s=[],r=[],o=[],a=0,c=0;if(Array.isArray(e)===!1)l(e);else for(let h=0;h<e.length;h++)l(e[h]),this.addGroup(a,c,h),a+=c,c=0;this.setIndex(n),this.setAttribute("position",new yt(s,3)),this.setAttribute("normal",new yt(r,3)),this.setAttribute("uv",new yt(o,2));function l(h){let f=s.length/3,u=h.extractPoints(t),d=u.shape,p=u.holes;Ii.isClockWise(d)===!1&&(d=d.reverse());for(let g=0,m=p.length;g<m;g++){let v=p[g];Ii.isClockWise(v)===!0&&(p[g]=v.reverse())}let _=Ii.triangulateShape(d,p);for(let g=0,m=p.length;g<m;g++){let v=p[g];d=d.concat(v)}for(let g=0,m=d.length;g<m;g++){let v=d[g];s.push(v.x,v.y,0),r.push(0,0,1),o.push(v.x,v.y)}for(let g=0,m=_.length;g<m;g++){let v=_[g],M=v[0]+f,y=v[1]+f,A=v[2]+f;n.push(M,y,A),c+=3}}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}toJSON(){let e=super.toJSON(),t=this.parameters.shapes;return rx(t,e)}static fromJSON(e,t){let n=[];for(let s=0,r=e.shapes.length;s<r;s++){let o=t[e.shapes[s]];n.push(o)}return new i(n,e.curveSegments)}};function rx(i,e){if(e.shapes=[],Array.isArray(i))for(let t=0,n=i.length;t<n;t++){let s=i[t];e.shapes.push(s.uuid)}else e.shapes.push(i.uuid);return e}var Si=class i extends Zt{constructor(e=1,t=32,n=16,s=0,r=Math.PI*2,o=0,a=Math.PI){super(),this.type="SphereGeometry",this.parameters={radius:e,widthSegments:t,heightSegments:n,phiStart:s,phiLength:r,thetaStart:o,thetaLength:a},t=Math.max(3,Math.floor(t)),n=Math.max(2,Math.floor(n));let c=Math.min(o+a,Math.PI),l=0,h=[],f=new P,u=new P,d=[],p=[],_=[],g=[];for(let m=0;m<=n;m++){let v=[],M=m/n,y=o+M*a,A=e*Math.cos(y),S=Math.sqrt(e*e-A*A),x=0;m===0&&o===0?x=.5/t:m===n&&c===Math.PI&&(x=-.5/t);for(let b=0;b<=t;b++){let I=b/t,R=s+I*r;f.x=-S*Math.cos(R),f.y=A,f.z=S*Math.sin(R),p.push(f.x,f.y,f.z),u.copy(f).normalize(),_.push(u.x,u.y,u.z),g.push(I+x,1-M),v.push(l++)}h.push(v)}for(let m=0;m<n;m++)for(let v=0;v<t;v++){let M=h[m][v+1],y=h[m][v],A=h[m+1][v],S=h[m+1][v+1];(m!==0||o>0)&&d.push(M,y,S),(m!==n-1||c<Math.PI)&&d.push(y,A,S)}this.setIndex(d),this.setAttribute("position",new yt(p,3)),this.setAttribute("normal",new yt(_,3)),this.setAttribute("uv",new yt(g,2))}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.radius,e.widthSegments,e.heightSegments,e.phiStart,e.phiLength,e.thetaStart,e.thetaLength)}};var oa=class i extends Zt{constructor(e=1,t=.4,n=12,s=48,r=Math.PI*2,o=0,a=Math.PI*2){super(),this.type="TorusGeometry",this.parameters={radius:e,tube:t,radialSegments:n,tubularSegments:s,arc:r,thetaStart:o,thetaLength:a},n=Math.floor(n),s=Math.floor(s);let c=[],l=[],h=[],f=[],u=new P,d=new P,p=new P;for(let _=0;_<=n;_++){let g=o+_/n*a;for(let m=0;m<=s;m++){let v=m/s*r;d.x=(e+t*Math.cos(g))*Math.cos(v),d.y=(e+t*Math.cos(g))*Math.sin(v),d.z=t*Math.sin(g),l.push(d.x,d.y,d.z),u.x=e*Math.cos(v),u.y=e*Math.sin(v),p.subVectors(d,u).normalize(),h.push(p.x,p.y,p.z),f.push(m/s),f.push(_/n)}}for(let _=1;_<=n;_++)for(let g=1;g<=s;g++){let m=(s+1)*_+g-1,v=(s+1)*(_-1)+g-1,M=(s+1)*(_-1)+g,y=(s+1)*_+g;c.push(m,v,y),c.push(v,M,y)}this.setIndex(c),this.setAttribute("position",new yt(l,3)),this.setAttribute("normal",new yt(h,3)),this.setAttribute("uv",new yt(f,2))}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.radius,e.tube,e.radialSegments,e.tubularSegments,e.arc,e.thetaStart,e.thetaLength)}};var aa=class i extends Zt{constructor(e=new ea(new P(-1,-1,0),new P(-1,1,0),new P(1,1,0)),t=64,n=1,s=8,r=!1){super(),this.type="TubeGeometry",this.parameters={path:e,tubularSegments:t,radius:n,radialSegments:s,closed:r};let o=e.computeFrenetFrames(t,r);this.tangents=o.tangents,this.normals=o.normals,this.binormals=o.binormals;let a=new P,c=new P,l=new ye,h=new P,f=[],u=[],d=[],p=[];_(),this.setIndex(p),this.setAttribute("position",new yt(f,3)),this.setAttribute("normal",new yt(u,3)),this.setAttribute("uv",new yt(d,2));function _(){for(let M=0;M<t;M++)g(M);g(r===!1?t:0),v(),m()}function g(M){h=e.getPointAt(M/t,h);let y=o.normals[M],A=o.binormals[M];for(let S=0;S<=s;S++){let x=S/s*Math.PI*2,b=Math.sin(x),I=-Math.cos(x);c.x=I*y.x+b*A.x,c.y=I*y.y+b*A.y,c.z=I*y.z+b*A.z,c.normalize(),u.push(c.x,c.y,c.z),a.x=h.x+n*c.x,a.y=h.y+n*c.y,a.z=h.z+n*c.z,f.push(a.x,a.y,a.z)}}function m(){for(let M=1;M<=t;M++)for(let y=1;y<=s;y++){let A=(s+1)*(M-1)+(y-1),S=(s+1)*M+(y-1),x=(s+1)*M+y,b=(s+1)*(M-1)+y;p.push(A,S,b),p.push(S,x,b)}}function v(){for(let M=0;M<=t;M++)for(let y=0;y<=s;y++)l.x=M/t,l.y=y/s,d.push(l.x,l.y)}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this.tangents=e.tangents,this.normals=e.normals,this.binormals=e.binormals,this}toJSON(){let e=super.toJSON();return e.path=this.parameters.path.toJSON(),e}static fromJSON(e){return new i(new Wc[e.path.type]().fromJSON(e.path),e.tubularSegments,e.radius,e.radialSegments,e.closed)}};function ir(i){let e={};for(let t in i){e[t]={};for(let n in i[t]){let s=i[t][n];if(op(s))s.isRenderTargetTexture?(ut("UniformsUtils: Textures of render targets cannot be cloned via cloneUniforms() or mergeUniforms()."),e[t][n]=null):e[t][n]=s.clone();else if(Array.isArray(s))if(op(s[0])){let r=[];for(let o=0,a=s.length;o<a;o++)r[o]=s[o].clone();e[t][n]=r}else e[t][n]=s.slice();else e[t][n]=s}}return e}function Bn(i){let e={};for(let t=0;t<i.length;t++){let n=ir(i[t]);for(let s in n)e[s]=n[s]}return e}function op(i){return i&&(i.isColor||i.isMatrix3||i.isMatrix4||i.isVector2||i.isVector3||i.isVector4||i.isTexture||i.isQuaternion)}function ox(i){let e=[];for(let t=0;t<i.length;t++)e.push(i[t].clone());return e}function Ku(i){let e=i.getRenderTarget();return e===null?i.outputColorSpace:e.isXRRenderTarget===!0?e.texture.colorSpace:Dt.workingColorSpace}var im={clone:ir,merge:Bn},ax=`void main() {
	gl_Position = projectionMatrix * modelViewMatrix * vec4( position, 1.0 );
}`,cx=`void main() {
	gl_FragColor = vec4( 1.0, 0.0, 0.0, 1.0 );
}`,bn=class extends Kn{constructor(e){super(),this.isShaderMaterial=!0,this.type="ShaderMaterial",this.defines={},this.uniforms={},this.uniformsGroups=[],this.vertexShader=ax,this.fragmentShader=cx,this.linewidth=1,this.wireframe=!1,this.wireframeLinewidth=1,this.fog=!1,this.lights=!1,this.clipping=!1,this.forceSinglePass=!0,this.extensions={clipCullDistance:!1,multiDraw:!1},this.defaultAttributeValues={color:[1,1,1],uv:[0,0],uv1:[0,0]},this.index0AttributeName=void 0,this.uniformsNeedUpdate=!1,this.glslVersion=null,e!==void 0&&this.setValues(e)}copy(e){return super.copy(e),this.fragmentShader=e.fragmentShader,this.vertexShader=e.vertexShader,this.uniforms=ir(e.uniforms),this.uniformsGroups=ox(e.uniformsGroups),this.defines=Object.assign({},e.defines),this.linewidth=e.linewidth,this.wireframe=e.wireframe,this.wireframeLinewidth=e.wireframeLinewidth,this.fog=e.fog,this.lights=e.lights,this.clipping=e.clipping,this.extensions=Object.assign({},e.extensions),this.glslVersion=e.glslVersion,this.defaultAttributeValues=Object.assign({},e.defaultAttributeValues),this.index0AttributeName=e.index0AttributeName,this.uniformsNeedUpdate=e.uniformsNeedUpdate,this}toJSON(e){let t=super.toJSON(e);t.glslVersion=this.glslVersion,t.uniforms={};for(let s in this.uniforms){let o=this.uniforms[s].value;o&&o.isTexture?t.uniforms[s]={type:"t",value:o.toJSON(e).uuid}:o&&o.isColor?t.uniforms[s]={type:"c",value:o.getHex()}:o&&o.isVector2?t.uniforms[s]={type:"v2",value:o.toArray()}:o&&o.isVector3?t.uniforms[s]={type:"v3",value:o.toArray()}:o&&o.isVector4?t.uniforms[s]={type:"v4",value:o.toArray()}:o&&o.isMatrix3?t.uniforms[s]={type:"m3",value:o.toArray()}:o&&o.isMatrix4?t.uniforms[s]={type:"m4",value:o.toArray()}:t.uniforms[s]={value:o}}Object.keys(this.defines).length>0&&(t.defines=this.defines),t.vertexShader=this.vertexShader,t.fragmentShader=this.fragmentShader,t.lights=this.lights,t.clipping=this.clipping;let n={};for(let s in this.extensions)this.extensions[s]===!0&&(n[s]=!0);return Object.keys(n).length>0&&(t.extensions=n),t}fromJSON(e,t){if(super.fromJSON(e,t),e.uniforms!==void 0)for(let n in e.uniforms){let s=e.uniforms[n];switch(this.uniforms[n]={},s.type){case"t":this.uniforms[n].value=t[s.value]||null;break;case"c":this.uniforms[n].value=new ot().setHex(s.value);break;case"v2":this.uniforms[n].value=new ye().fromArray(s.value);break;case"v3":this.uniforms[n].value=new P().fromArray(s.value);break;case"v4":this.uniforms[n].value=new Bt().fromArray(s.value);break;case"m3":this.uniforms[n].value=new Tt().fromArray(s.value);break;case"m4":this.uniforms[n].value=new rt().fromArray(s.value);break;default:this.uniforms[n].value=s.value}}if(e.defines!==void 0&&(this.defines=e.defines),e.vertexShader!==void 0&&(this.vertexShader=e.vertexShader),e.fragmentShader!==void 0&&(this.fragmentShader=e.fragmentShader),e.glslVersion!==void 0&&(this.glslVersion=e.glslVersion),e.extensions!==void 0)for(let n in e.extensions)this.extensions[n]=e.extensions[n];return e.lights!==void 0&&(this.lights=e.lights),e.clipping!==void 0&&(this.clipping=e.clipping),this}},qc=class extends bn{constructor(e){super(e),this.isRawShaderMaterial=!0,this.type="RawShaderMaterial"}},Ln=class extends Kn{constructor(e){super(),this.isMeshStandardMaterial=!0,this.type="MeshStandardMaterial",this.defines={STANDARD:""},this.color=new ot(16777215),this.roughness=1,this.metalness=0,this.map=null,this.lightMap=null,this.lightMapIntensity=1,this.aoMap=null,this.aoMapIntensity=1,this.emissive=new ot(0),this.emissiveIntensity=1,this.emissiveMap=null,this.bumpMap=null,this.bumpScale=1,this.normalMap=null,this.normalMapType=kl,this.normalScale=new ye(1,1),this.displacementMap=null,this.displacementScale=1,this.displacementBias=0,this.roughnessMap=null,this.metalnessMap=null,this.alphaMap=null,this.envMap=null,this.envMapRotation=new os,this.envMapIntensity=1,this.wireframe=!1,this.wireframeLinewidth=1,this.wireframeLinecap="round",this.wireframeLinejoin="round",this.flatShading=!1,this.fog=!0,this.setValues(e)}copy(e){return super.copy(e),this.defines={STANDARD:""},this.color.copy(e.color),this.roughness=e.roughness,this.metalness=e.metalness,this.map=e.map,this.lightMap=e.lightMap,this.lightMapIntensity=e.lightMapIntensity,this.aoMap=e.aoMap,this.aoMapIntensity=e.aoMapIntensity,this.emissive.copy(e.emissive),this.emissiveMap=e.emissiveMap,this.emissiveIntensity=e.emissiveIntensity,this.bumpMap=e.bumpMap,this.bumpScale=e.bumpScale,this.normalMap=e.normalMap,this.normalMapType=e.normalMapType,this.normalScale.copy(e.normalScale),this.displacementMap=e.displacementMap,this.displacementScale=e.displacementScale,this.displacementBias=e.displacementBias,this.roughnessMap=e.roughnessMap,this.metalnessMap=e.metalnessMap,this.alphaMap=e.alphaMap,this.envMap=e.envMap,this.envMapRotation.copy(e.envMapRotation),this.envMapIntensity=e.envMapIntensity,this.wireframe=e.wireframe,this.wireframeLinewidth=e.wireframeLinewidth,this.wireframeLinecap=e.wireframeLinecap,this.wireframeLinejoin=e.wireframeLinejoin,this.flatShading=e.flatShading,this.fog=e.fog,this}},Xn=class extends Ln{constructor(e){super(),this.isMeshPhysicalMaterial=!0,this.defines={STANDARD:"",PHYSICAL:""},this.type="MeshPhysicalMaterial",this.anisotropyRotation=0,this.anisotropyMap=null,this.clearcoatMap=null,this.clearcoatRoughness=0,this.clearcoatRoughnessMap=null,this.clearcoatNormalScale=new ye(1,1),this.clearcoatNormalMap=null,this.diffuseRoughnessMap=null,this.ior=1.5,this.iridescenceMap=null,this.iridescenceIOR=1.3,this.iridescenceThicknessMinimum=100,this.iridescenceThicknessMaximum=400,this.iridescenceThicknessMap=null,this.sheenColor=new ot(0),this.sheenColorMap=null,this.sheenRoughness=1,this.sheenRoughnessMap=null,this.transmissionMap=null,this.thickness=0,this.thicknessMap=null,this.attenuationDistance=1/0,this.attenuationColor=new ot(1,1,1),this.specularIntensity=1,this.specularIntensityMap=null,this.specularColor=new ot(1,1,1),this.specularColorMap=null,this._anisotropy=0,this._clearcoat=0,this._diffuseRoughness=0,this._dispersion=0,this._iridescence=0,this._retroreflectivity=0,this._sheen=0,this._transmission=0,this.setValues(e)}get anisotropy(){return this._anisotropy}set anisotropy(e){this._anisotropy>0!=e>0&&this.version++,this._anisotropy=e}get clearcoat(){return this._clearcoat}set clearcoat(e){this._clearcoat>0!=e>0&&this.version++,this._clearcoat=e}get diffuseRoughness(){return this._diffuseRoughness}set diffuseRoughness(e){this._diffuseRoughness>0!=e>0&&this.version++,this._diffuseRoughness=e}get iridescence(){return this._iridescence}set iridescence(e){this._iridescence>0!=e>0&&this.version++,this._iridescence=e}get dispersion(){return this._dispersion}set dispersion(e){this._dispersion>0!=e>0&&this.version++,this._dispersion=e}get reflectivity(){return Pt(2.5*(this.ior-1)/(this.ior+1),0,1)}set reflectivity(e){this.ior=(1+.4*e)/(1-.4*e)}get retroreflectivity(){return this._retroreflectivity}set retroreflectivity(e){this._retroreflectivity>0!=e>0&&this.version++,this._retroreflectivity=e}get sheen(){return this._sheen}set sheen(e){this._sheen>0!=e>0&&this.version++,this._sheen=e}get transmission(){return this._transmission}set transmission(e){this._transmission>0!=e>0&&this.version++,this._transmission=e}get iridescenceThicknessRange(){return ci('MeshPhysicalMaterial: The "iridescenceThicknessRange" property has been replaced by "iridescenceThicknessMinimum" and "iridescenceThicknessMaximum".'),[this.iridescenceThicknessMinimum,this.iridescenceThicknessMaximum]}set iridescenceThicknessRange(e){ci('MeshPhysicalMaterial: The "iridescenceThicknessRange" property has been replaced by "iridescenceThicknessMinimum" and "iridescenceThicknessMaximum".'),this.iridescenceThicknessMinimum=e[0],this.iridescenceThicknessMaximum=e[1]}copy(e){return super.copy(e),this.defines={STANDARD:"",PHYSICAL:""},this.anisotropy=e.anisotropy,this.anisotropyRotation=e.anisotropyRotation,this.anisotropyMap=e.anisotropyMap,this.clearcoat=e.clearcoat,this.clearcoatMap=e.clearcoatMap,this.clearcoatRoughness=e.clearcoatRoughness,this.clearcoatRoughnessMap=e.clearcoatRoughnessMap,this.clearcoatNormalMap=e.clearcoatNormalMap,this.clearcoatNormalScale.copy(e.clearcoatNormalScale),this.diffuseRoughness=e.diffuseRoughness,this.diffuseRoughnessMap=e.diffuseRoughnessMap,this.dispersion=e.dispersion,this.ior=e.ior,this.iridescence=e.iridescence,this.iridescenceMap=e.iridescenceMap,this.iridescenceIOR=e.iridescenceIOR,this.iridescenceThicknessMinimum=e.iridescenceThicknessMinimum,this.iridescenceThicknessMaximum=e.iridescenceThicknessMaximum,this.iridescenceThicknessMap=e.iridescenceThicknessMap,this.retroreflectivity=e.retroreflectivity,this.sheen=e.sheen,this.sheenColor.copy(e.sheenColor),this.sheenColorMap=e.sheenColorMap,this.sheenRoughness=e.sheenRoughness,this.sheenRoughnessMap=e.sheenRoughnessMap,this.transmission=e.transmission,this.transmissionMap=e.transmissionMap,this.thickness=e.thickness,this.thicknessMap=e.thicknessMap,this.attenuationDistance=e.attenuationDistance,this.attenuationColor.copy(e.attenuationColor),this.specularIntensity=e.specularIntensity,this.specularIntensityMap=e.specularIntensityMap,this.specularColor.copy(e.specularColor),this.specularColorMap=e.specularColorMap,this}};var Kr=class extends Kn{constructor(e){super(),this.isMeshDepthMaterial=!0,this.type="MeshDepthMaterial",this.depthPacking=kp,this.map=null,this.alphaMap=null,this.displacementMap=null,this.displacementScale=1,this.displacementBias=0,this.wireframe=!1,this.wireframeLinewidth=1,this.setValues(e)}copy(e){return super.copy(e),this.depthPacking=e.depthPacking,this.map=e.map,this.alphaMap=e.alphaMap,this.displacementMap=e.displacementMap,this.displacementScale=e.displacementScale,this.displacementBias=e.displacementBias,this.wireframe=e.wireframe,this.wireframeLinewidth=e.wireframeLinewidth,this}},Kc=class extends Kn{constructor(e){super(),this.isMeshDistanceMaterial=!0,this.type="MeshDistanceMaterial",this.map=null,this.alphaMap=null,this.displacementMap=null,this.displacementScale=1,this.displacementBias=0,this.setValues(e)}copy(e){return super.copy(e),this.map=e.map,this.alphaMap=e.alphaMap,this.displacementMap=e.displacementMap,this.displacementScale=e.displacementScale,this.displacementBias=e.displacementBias,this}};function ws(i,e){return!i||i.constructor===e?i:typeof e.BYTES_PER_ELEMENT=="number"?new e(i):Array.prototype.slice.call(i)}function Ro(i){return i!==void 0&&i.inTangents!==void 0&&i.outTangents!==void 0}function lx(i){function e(s,r){return i[s]-i[r]}let t=i.length,n=new Array(t);for(let s=0;s!==t;++s)n[s]=s;return n.sort(e),n}function ap(i,e,t){let n=i.length,s=new i.constructor(n);for(let r=0,o=0;o!==n;++r){let a=t[r]*e;for(let c=0;c!==e;++c)s[o++]=i[a+c]}return s}function hx(i,e,t,n){let s=1,r=i[0];for(;r!==void 0&&r[n]===void 0;)r=i[s++];if(r===void 0)return;let o=r[n];if(o!==void 0)if(Array.isArray(o))do o=r[n],o!==void 0&&(e.push(r.time),t.push(...o)),r=i[s++];while(r!==void 0);else if(o.toArray!==void 0)do o=r[n],o!==void 0&&(e.push(r.time),o.toArray(t,t.length)),r=i[s++];while(r!==void 0);else do o=r[n],o!==void 0&&(e.push(r.time),t.push(o)),r=i[s++];while(r!==void 0)}var Oi=class{constructor(e,t,n,s){this.parameterPositions=e,this._cachedIndex=0,this.resultBuffer=s!==void 0?s:new t.constructor(n),this.sampleValues=t,this.valueSize=n,this.settings=null,this.DefaultSettings_={}}evaluate(e){let t=this.parameterPositions,n=this._cachedIndex,s=t[n],r=t[n-1];n:{e:{let o;t:{i:if(!(e<s)){for(let a=n+2;;){if(s===void 0){if(e<r)break i;return n=t.length,this._cachedIndex=n,this.copySampleValue_(n-1)}if(n===a)break;if(r=s,s=t[++n],e<s)break e}o=t.length;break t}if(!(e>=r)){let a=t[1];e<a&&(n=2,r=a);for(let c=n-2;;){if(r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(n===c)break;if(s=r,r=t[--n-1],e>=r)break e}o=n,n=0;break t}break n}for(;n<o;){let a=n+o>>>1;e<t[a]?o=a:n=a+1}if(s=t[n],r=t[n-1],r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(s===void 0)return n=t.length,this._cachedIndex=n,this.copySampleValue_(n-1)}this._cachedIndex=n,this.intervalChanged_(n,r,s)}return this.interpolate_(n,r,e,s)}getSettings_(){return this.settings||this.DefaultSettings_}copySampleValue_(e){let t=this.resultBuffer,n=this.sampleValues,s=this.valueSize,r=e*s;for(let o=0;o!==s;++o)t[o]=n[r+o];return t}interpolate_(){throw new Error("THREE.Interpolant: Call to abstract method.")}intervalChanged_(){}},Yc=class extends Oi{constructor(e,t,n,s){super(e,t,n,s),this._weightPrev=-0,this._offsetPrev=-0,this._weightNext=-0,this._offsetNext=-0,this.DefaultSettings_={endingStart:nu,endingEnd:nu}}intervalChanged_(e,t,n){let s=this.parameterPositions,r=e-2,o=e+1,a=s[r],c=s[o];if(a===void 0)switch(this.getSettings_().endingStart){case iu:r=e,a=2*t-n;break;case su:r=s.length-2,a=t+s[r]-s[r+1];break;default:r=e,a=n}if(c===void 0)switch(this.getSettings_().endingEnd){case iu:o=e,c=2*n-t;break;case su:o=1,c=n+s[1]-s[0];break;default:o=e-1,c=t}let l=(n-t)*.5,h=this.valueSize;this._weightPrev=l/(t-a),this._weightNext=l/(c-n),this._offsetPrev=r*h,this._offsetNext=o*h}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,c=e*a,l=c-a,h=this._offsetPrev,f=this._offsetNext,u=this._weightPrev,d=this._weightNext,p=(n-t)/(s-t),_=p*p,g=_*p,m=-u*g+2*u*_-u*p,v=(1+u)*g+(-1.5-2*u)*_+(-.5+u)*p+1,M=(-1-d)*g+(1.5+d)*_+.5*p,y=d*g-d*_;for(let A=0;A!==a;++A)r[A]=m*o[h+A]+v*o[l+A]+M*o[c+A]+y*o[f+A];return r}},Zc=class extends Oi{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,c=e*a,l=c-a,h=(n-t)/(s-t),f=1-h;for(let u=0;u!==a;++u)r[u]=o[l+u]*f+o[c+u]*h;return r}},$c=class extends Oi{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e){return this.copySampleValue_(e-1)}},Jc=class extends Oi{interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,c=e*a,l=c-a,h=this.inTangents,f=this.outTangents;if(!h||!f){let p=(n-t)/(s-t),_=1-p;for(let g=0;g!==a;++g)r[g]=o[l+g]*_+o[c+g]*p;return r}let u=a*2,d=e-1;for(let p=0;p!==a;++p){let _=o[l+p],g=o[c+p],m=d*u+p*2,v=f[m],M=f[m+1],y=e*u+p*2,A=h[y],S=h[y+1],x=fx(n,t,v,A,s);r[p]=sm(x,_,M,S,g)}return r}};function sm(i,e,t,n,s){let r=1-i;return r*r*r*e+3*r*r*i*t+3*r*i*i*n+i*i*i*s}function ux(i,e,t,n,s){let r=1-i;return 3*r*r*(t-e)+6*r*i*(n-t)+3*i*i*(s-n)}function fx(i,e,t,n,s){let r=(i-e)/(s-e);for(let o=0;o<8;o++){let a=sm(r,e,t,n,s)-i;if(Math.abs(a)<1e-10)break;let c=ux(r,e,t,n,s);if(Math.abs(c)<1e-10)break;r=Math.max(0,Math.min(1,r-a/c))}return r}var Zn=class{constructor(e,t,n,s){if(e===void 0)throw new Error("THREE.KeyframeTrack: track name is undefined");if(t===void 0||t.length===0)throw new Error("THREE.KeyframeTrack: no keyframes in track named "+e);this.name=e,this.times=ws(t,this.TimeBufferType),this.values=ws(n,this.ValueBufferType),this.setInterpolation(s||this.DefaultInterpolation)}static toJSON(e){let t=e.constructor,n;if(t.toJSON!==this.toJSON)n=t.toJSON(e);else{n={name:e.name,times:ws(e.times,Array),values:ws(e.values,Array)};let s=e.getInterpolation();s!==e.DefaultInterpolation&&(n.interpolation=s),Ro(e.settings)&&(n.settings={inTangents:ws(e.settings.inTangents,Array),outTangents:ws(e.settings.outTangents,Array)})}return n.type=e.ValueTypeName,n}InterpolantFactoryMethodDiscrete(e){return new $c(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodLinear(e){return new Zc(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodSmooth(e){return new Yc(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodBezier(e){let t=new Jc(this.times,this.values,this.getValueSize(),e);return this.settings&&(t.inTangents=this.settings.inTangents,t.outTangents=this.settings.outTangents),t}setInterpolation(e){let t;switch(e){case Ws:t=this.InterpolantFactoryMethodDiscrete;break;case Xs:t=this.InterpolantFactoryMethodLinear;break;case Ac:t=this.InterpolantFactoryMethodSmooth;break;case tu:t=this.InterpolantFactoryMethodBezier;break}if(t===void 0){let n="unsupported interpolation for "+this.ValueTypeName+" keyframe track named "+this.name;if(this.createInterpolant===void 0)if(e!==this.DefaultInterpolation)this.setInterpolation(this.DefaultInterpolation);else throw new Error(n);return ut("KeyframeTrack:",n),this}return this.createInterpolant=t,this}getInterpolation(){switch(this.createInterpolant){case this.InterpolantFactoryMethodDiscrete:return Ws;case this.InterpolantFactoryMethodLinear:return Xs;case this.InterpolantFactoryMethodSmooth:return Ac;case this.InterpolantFactoryMethodBezier:return tu}}getValueSize(){return this.values.length/this.times.length}shift(e){if(e!==0){let t=this.times;for(let n=0,s=t.length;n!==s;++n)t[n]+=e;Ro(this.settings)&&(cp(this.settings.inTangents,e),cp(this.settings.outTangents,e))}return this}scale(e){if(e!==1){let t=this.times;for(let n=0,s=t.length;n!==s;++n)t[n]*=e;Ro(this.settings)&&(lp(this.settings.inTangents,e),lp(this.settings.outTangents,e))}return this}trim(e,t){let n=this.times,s=n.length,r=0,o=s-1;for(;r!==s&&n[r]<e;)++r;for(;o!==-1&&n[o]>t;)--o;if(++o,r!==0||o!==s){r>=o&&(o=Math.max(o,1),r=o-1);let a=this.getValueSize();this.times=n.slice(r,o),this.values=this.values.slice(r*a,o*a)}return this}validate(){let e=!0,t=this.getValueSize();t-Math.floor(t)!==0&&(_t("KeyframeTrack: Invalid value size in track.",this),e=!1);let n=this.times,s=this.values,r=n.length;r===0&&(_t("KeyframeTrack: Track is empty.",this),e=!1);let o=null;for(let a=0;a!==r;a++){let c=n[a];if(typeof c=="number"&&isNaN(c)){_t("KeyframeTrack: Time is not a valid number.",this,a,c),e=!1;break}if(o!==null&&o>c){_t("KeyframeTrack: Out of order keys.",this,a,c,o),e=!1;break}o=c}if(s!==void 0&&$0(s))for(let a=0,c=s.length;a!==c;++a){let l=s[a];if(isNaN(l)){_t("KeyframeTrack: Value is not a valid number.",this,a,l),e=!1;break}}return e}optimize(){let e=this.times.slice(),t=this.values.slice(),n=this.getValueSize(),s=this.getInterpolation()===Ac,r=e.length-1,o=1;for(let a=1;a<r;++a){let c=!1,l=e[a],h=e[a+1];if(l!==h&&(a!==1||l!==e[0]))if(s)c=!0;else{let f=a*n,u=f-n,d=f+n;for(let p=0;p!==n;++p){let _=t[f+p];if(_!==t[u+p]||_!==t[d+p]){c=!0;break}}}if(c){if(a!==o){e[o]=e[a];let f=a*n,u=o*n;for(let d=0;d!==n;++d)t[u+d]=t[f+d]}++o}}if(r>0){e[o]=e[r];for(let a=r*n,c=o*n,l=0;l!==n;++l)t[c+l]=t[a+l];++o}return o!==e.length?(this.times=e.slice(0,o),this.values=t.slice(0,o*n)):(this.times=e,this.values=t),this}clone(){let e=this.times.slice(),t=this.values.slice(),n=this.constructor,s=new n(this.name,e,t);return s.createInterpolant=this.createInterpolant,Ro(this.settings)&&(s.settings={inTangents:this.settings.inTangents.slice(),outTangents:this.settings.outTangents.slice()}),s}};function cp(i,e){for(let t=0,n=i.length;t!==n;t+=2)i[t]+=e}function lp(i,e){for(let t=0,n=i.length;t!==n;t+=2)i[t]*=e}Zn.prototype.ValueTypeName="";Zn.prototype.TimeBufferType=Float32Array;Zn.prototype.ValueBufferType=Float32Array;Zn.prototype.DefaultInterpolation=Xs;var hs=class extends Zn{constructor(e,t,n){super(e,t,n)}};hs.prototype.ValueTypeName="bool";hs.prototype.ValueBufferType=Array;hs.prototype.DefaultInterpolation=Ws;hs.prototype.InterpolantFactoryMethodLinear=void 0;hs.prototype.InterpolantFactoryMethodSmooth=void 0;var ca=class extends Zn{constructor(e,t,n,s){super(e,t,n,s)}};ca.prototype.ValueTypeName="color";var us=class extends Zn{constructor(e,t,n,s){super(e,t,n,s)}};us.prototype.ValueTypeName="number";var jc=class extends Oi{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,c=(n-t)/(s-t),l=e*a;for(let h=l+a;l!==h;l+=4)In.slerpFlat(r,0,o,l-a,o,l,c);return r}},fs=class extends Zn{constructor(e,t,n,s){super(e,t,n,s)}InterpolantFactoryMethodLinear(e){return new jc(this.times,this.values,this.getValueSize(),e)}};fs.prototype.ValueTypeName="quaternion";fs.prototype.InterpolantFactoryMethodSmooth=void 0;var ds=class extends Zn{constructor(e,t,n){super(e,t,n)}};ds.prototype.ValueTypeName="string";ds.prototype.ValueBufferType=Array;ds.prototype.DefaultInterpolation=Ws;ds.prototype.InterpolantFactoryMethodLinear=void 0;ds.prototype.InterpolantFactoryMethodSmooth=void 0;var Es=class extends Zn{constructor(e,t,n,s){super(e,t,n,s)}};Es.prototype.ValueTypeName="vector";var la=class{constructor(e="",t=-1,n=[],s=zp){this.name=e,this.tracks=n,this.duration=t,this.blendMode=s,this.uuid=wi(),this.userData={},this.duration<0&&this.resetDuration()}static parse(e){let t=[],n=e.tracks,s=1/(e.fps||1);for(let o=0,a=n.length;o!==a;++o)t.push(px(n[o]).scale(s));let r=new this(e.name,e.duration,t,e.blendMode);return r.uuid=e.uuid,r.userData=JSON.parse(e.userData||"{}"),r}static toJSON(e){let t=[],n=e.tracks,s={name:e.name,duration:e.duration,tracks:t,uuid:e.uuid,blendMode:e.blendMode,userData:JSON.stringify(e.userData)};for(let r=0,o=n.length;r!==o;++r)t.push(Zn.toJSON(n[r]));return s}static CreateFromMorphTargetSequence(e,t,n,s){let r=t.length,o=[];for(let a=0;a<r;a++){let c=[],l=[];c.push((a+r-1)%r,a,(a+1)%r),l.push(0,1,0);let h=lx(c);c=ap(c,1,h),l=ap(l,1,h),!s&&c[0]===0&&(c.push(r),l.push(l[0])),o.push(new us(".morphTargetInfluences["+t[a].name+"]",c,l).scale(1/n))}return new this(e,-1,o)}static findByName(e,t){let n=e;if(!Array.isArray(e)){let s=e;n=s.geometry&&s.geometry.animations||s.animations}for(let s=0;s<n.length;s++)if(n[s].name===t)return n[s];return null}static CreateClipsFromMorphTargetSequences(e,t,n){let s={},r=/^([\w-]*?)([\d]+)$/;for(let a=0,c=e.length;a<c;a++){let l=e[a],h=l.name.match(r);if(h&&h.length>1){let f=h[1],u=s[f];u||(s[f]=u=[]),u.push(l)}}let o=[];for(let a in s)o.push(this.CreateFromMorphTargetSequence(a,s[a],t,n));return o}resetDuration(){let e=this.tracks,t=0;for(let n=0,s=e.length;n!==s;++n){let r=this.tracks[n];t=Math.max(t,r.times[r.times.length-1])}return this.duration=t,this}trim(){for(let e=0;e<this.tracks.length;e++)this.tracks[e].trim(0,this.duration);return this}validate(){let e=!0;for(let t=0;t<this.tracks.length;t++)e=e&&this.tracks[t].validate();return e}optimize(){for(let e=0;e<this.tracks.length;e++)this.tracks[e].optimize();return this}clone(){let e=[];for(let n=0;n<this.tracks.length;n++)e.push(this.tracks[n].clone());let t=new this.constructor(this.name,this.duration,e,this.blendMode);return t.userData=JSON.parse(JSON.stringify(this.userData)),t}toJSON(){return this.constructor.toJSON(this)}};function dx(i){switch(i.toLowerCase()){case"scalar":case"double":case"float":case"number":case"integer":return us;case"vector":case"vector2":case"vector3":case"vector4":return Es;case"color":return ca;case"quaternion":return fs;case"bool":case"boolean":return hs;case"string":return ds}throw new Error("THREE.KeyframeTrack: Unsupported typeName: "+i)}function px(i){if(i.type===void 0)throw new Error("THREE.KeyframeTrack: track type undefined, can not parse");let e=dx(i.type);if(i.times===void 0){let n=[],s=[];hx(i.keys,n,s,"value"),i.times=n,i.values=s}let t;return e.parse!==void 0?t=e.parse(i):t=new e(i.name,i.times,i.values,i.interpolation),Ro(i.settings)&&(t.settings={inTangents:ws(i.settings.inTangents,Float32Array),outTangents:ws(i.settings.outTangents,Float32Array)}),t}var Pi={enabled:!1,files:{},add:function(i,e){this.enabled!==!1&&(hp(i)||(this.files[i]=e))},get:function(i){if(this.enabled!==!1&&!hp(i))return this.files[i]},remove:function(i){delete this.files[i]},clear:function(){this.files={}}};function hp(i){try{let e=i.slice(i.indexOf(":")+1);return new URL(e).protocol==="blob:"}catch{return!1}}var Qc=class{constructor(e,t,n){let s=this,r=!1,o=0,a=0,c,l=[];this.onStart=void 0,this.onLoad=e,this.onProgress=t,this.onError=n,this._abortController=null,this.itemStart=function(h){a++,r===!1&&s.onStart!==void 0&&s.onStart(h,o,a),r=!0},this.itemEnd=function(h){o++,s.onProgress!==void 0&&s.onProgress(h,o,a),o===a&&(r=!1,s.onLoad!==void 0&&s.onLoad())},this.itemError=function(h){s.onError!==void 0&&s.onError(h)},this.resolveURL=function(h){return h=h.normalize("NFC"),c?c(h):h},this.setURLModifier=function(h){return c=h,this},this.addHandler=function(h,f){return l.push(h,f),this},this.removeHandler=function(h){let f=l.indexOf(h);return f!==-1&&l.splice(f,2),this},this.getHandler=function(h){for(let f=0,u=l.length;f<u;f+=2){let d=l[f],p=l[f+1];if(d.global&&(d.lastIndex=0),d.test(h))return p}return null},this.abort=function(){return this.abortController.abort(),this._abortController=null,this}}get abortController(){return this._abortController||(this._abortController=new AbortController),this._abortController}},rm=new Qc,Fi=class{constructor(e){this.manager=e!==void 0?e:rm,this.crossOrigin="anonymous",this.withCredentials=!1,this.path="",this.resourcePath="",this.requestHeader={},this.priority="auto",this.cache="default",typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}load(){}loadAsync(e,t){let n=this;return new Promise(function(s,r){n.load(e,s,t,r)})}parse(){}setCrossOrigin(e){return this.crossOrigin=e,this}setWithCredentials(e){return this.withCredentials=e,this}setPath(e){return this.path=e,this}setResourcePath(e){return this.resourcePath=e,this}setRequestHeader(e){return this.requestHeader=e,this}setPriority(e){return this.priority=e,this}setCache(e){return this.cache=e,this}abort(){return this}};Fi.DEFAULT_MATERIAL_NAME="__DEFAULT";var ss={},lu=class extends Error{constructor(e,t){super(e),this.response=t}},Yr=class extends Fi{constructor(e){super(e),this.mimeType="",this.responseType="",this._abortController=new AbortController}load(e,t,n,s){e===void 0&&(e=""),this.path!==void 0&&(e=this.path+e),e=this.manager.resolveURL(e);let r=Pi.get(`file:${e}`);if(r!==void 0){this.manager.itemStart(e),setTimeout(()=>{t&&t(r),this.manager.itemEnd(e)},0);return}if(ss[e]!==void 0){ss[e].push({onLoad:t,onProgress:n,onError:s});return}ss[e]=[],ss[e].push({onLoad:t,onProgress:n,onError:s});let o=new Request(e,{headers:new Headers(this.requestHeader),credentials:this.withCredentials?"include":"same-origin",priority:this.priority,cache:this.cache,signal:typeof AbortSignal.any=="function"?AbortSignal.any([this._abortController.signal,this.manager.abortController.signal]):this._abortController.signal}),a=this.mimeType,c=this.responseType;fetch(o).then(l=>{if(l.status===200||l.status===0){if(l.status===0&&ut("FileLoader: HTTP Status 0 received."),typeof ReadableStream>"u"||l.body===void 0||l.body.getReader===void 0)return l;let h=ss[e],f=l.body.getReader(),u=l.headers.get("X-File-Size")||l.headers.get("Content-Length"),d=u?parseInt(u):0,p=d!==0,_=0,g=new ReadableStream({start(m){v();function v(){f.read().then(({done:M,value:y})=>{if(M)m.close();else{_+=y.byteLength;let A=new ProgressEvent("progress",{lengthComputable:p,loaded:_,total:d});for(let S=0,x=h.length;S<x;S++){let b=h[S];b.onProgress&&b.onProgress(A)}m.enqueue(y),v()}},M=>{m.error(M)})}}});return new Response(g)}else throw new lu(`fetch for "${l.url}" responded with ${l.status}: ${l.statusText}`,l)}).then(l=>{switch(c){case"arraybuffer":return l.arrayBuffer();case"blob":return l.blob();case"document":return l.text().then(h=>new DOMParser().parseFromString(h,a));case"json":return l.json();default:if(a==="")return l.text();{let f=/charset="?([^;"\s]*)"?/i.exec(a),u=f&&f[1]?f[1].toLowerCase():void 0,d=new TextDecoder(u);return l.arrayBuffer().then(p=>d.decode(p))}}}).then(l=>{Pi.add(`file:${e}`,l);let h=ss[e];delete ss[e];for(let f=0,u=h.length;f<u;f++){let d=h[f];d.onLoad&&d.onLoad(l)}}).catch(l=>{let h=ss[e];if(h===void 0)throw this.manager.itemError(e),l;delete ss[e];for(let f=0,u=h.length;f<u;f++){let d=h[f];d.onError&&d.onError(l)}this.manager.itemError(e)}).finally(()=>{this.manager.itemEnd(e)}),this.manager.itemStart(e)}setResponseType(e){return this.responseType=e,this}setMimeType(e){return this.mimeType=e,this}abort(){return this._abortController.abort(),this._abortController=new AbortController,this}};var br=new WeakMap,el=class extends Fi{constructor(e){super(e)}load(e,t,n,s){this.path!==void 0&&(e=this.path+e),e=this.manager.resolveURL(e);let r=this,o=Pi.get(`image:${e}`);if(o!==void 0){if(o.complete===!0)r.manager.itemStart(e),setTimeout(function(){t&&t(o),r.manager.itemEnd(e)},0);else{let f=br.get(o);f===void 0&&(f=[],br.set(o,f)),f.push({onLoad:t,onError:s})}return o}let a=Ir("img");function c(){h(),t&&t(this);let f=br.get(this)||[];for(let u=0;u<f.length;u++){let d=f[u];d.onLoad&&d.onLoad(this)}br.delete(this),r.manager.itemEnd(e)}function l(f){h(),s&&s(f),Pi.remove(`image:${e}`);let u=br.get(this)||[];for(let d=0;d<u.length;d++){let p=u[d];p.onError&&p.onError(f)}br.delete(this),r.manager.itemError(e),r.manager.itemEnd(e)}function h(){a.removeEventListener("load",c,!1),a.removeEventListener("error",l,!1)}return a.addEventListener("load",c,!1),a.addEventListener("error",l,!1),e.slice(0,5)!=="data:"&&this.crossOrigin!==void 0&&(a.crossOrigin=this.crossOrigin),Pi.add(`image:${e}`,a),r.manager.itemStart(e),a.fetchPriority=this.priority,a.src=e,a}};var Js=class extends Fi{constructor(e){super(e)}load(e,t,n,s){let r=new gn,o=new el(this.manager);return o.setPriority(this.priority),o.setCache(this.cache),o.setCrossOrigin(this.crossOrigin),o.setPath(this.path),o.load(e,function(a){r.image=a,r.needsUpdate=!0,t!==void 0&&t(r)},n,s),r}},Zr=class extends ln{static registerNode(e){this.prototype._lightNode=e}constructor(e,t=1){super(),this.isLight=!0,this.type="Light",this.color=new ot(e),this.intensity=t}copy(e,t){return super.copy(e,t),this.color.copy(e.color),this.intensity=e.intensity,this}toJSON(e){let t=super.toJSON(e);return t.object.color=this.color.getHex(),t.object.intensity=this.intensity,t}};var jh=new rt,up=new P,fp=new P,$r=class{constructor(e){this.camera=e,this.intensity=1,this.bias=0,this.biasNode=null,this.filterNode=null,this.shadowNode=null,this.normalBias=0,this.radius=1,this.blurSamples=8,this.mapSize=new ye(512,512),this.mapType=$n,this.map=null,this.mapPass=null,this.matrix=new rt,this.autoUpdate=!0,this.needsUpdate=!1,this._frustum=new As,this._frameExtents=new ye(1,1),this._viewportCount=1,this._viewports=[new Bt(0,0,1,1)]}getViewportCount(){return this._viewportCount}getCamera(){return this.camera}getFrustum(){return this._frustum}updateMatrices(e){let t=this.camera;up.setFromMatrixPosition(e.matrixWorld),t.position.copy(up),fp.setFromMatrixPosition(e.target.matrixWorld),t.lookAt(fp),t.updateMatrixWorld(),this._updateMatrix(t,this.matrix,this._frustum)}_updateMatrix(e,t,n,s){jh.multiplyMatrices(e.projectionMatrix,e.matrixWorldInverse),n.setFromProjectionMatrix(jh,e.coordinateSystem,e.reversedDepth);let r=this._frameExtents,o=s?s.z/r.x:1,a=s?s.w/r.y:1,c=s?s.x/r.x:0,l=s?s.y/r.y:0;e.coordinateSystem===Rr||e.reversedDepth?t.set(.5*o,0,0,.5*o+c,0,.5*a,0,.5*a+l,0,0,1,0,0,0,0,1):t.set(.5*o,0,0,.5*o+c,0,.5*a,0,.5*a+l,0,0,.5,.5,0,0,0,1),t.multiply(jh)}getViewport(e){return this._viewports[e]}getFrameExtents(){return this._frameExtents}dispose(){this.map&&this.map.dispose(),this.mapPass&&this.mapPass.dispose()}copy(e){return this.camera=e.camera.clone(),this.intensity=e.intensity,this.bias=e.bias,this.radius=e.radius,this.autoUpdate=e.autoUpdate,this.needsUpdate=e.needsUpdate,this.normalBias=e.normalBias,this.blurSamples=e.blurSamples,this.mapSize.copy(e.mapSize),this.mapType=e.mapType,this.biasNode=e.biasNode,this.filterNode=e.filterNode,this}clone(){return new this.constructor().copy(this)}toJSON(){let e={};return e.intensity=this.intensity,e.bias=this.bias,e.normalBias=this.normalBias,e.radius=this.radius,e.autoUpdate=this.autoUpdate,e.blurSamples=this.blurSamples,e.mapSize=this.mapSize.toArray(),e.mapType=this.mapType,e.camera=this.camera.toJSON(!1).object,delete e.camera.matrix,e}},bc=new P,Tc=new In,Ri=new P,ha=class extends ln{constructor(){super(),this.isCamera=!0,this.type="Camera",this.matrixWorldInverse=new rt,this.projectionMatrix=new rt,this.projectionMatrixInverse=new rt,this.coordinateSystem=ai,this._reversedDepth=!1}get reversedDepth(){return this._reversedDepth}copy(e,t){return super.copy(e,t),this.matrixWorldInverse.copy(e.matrixWorldInverse),this.projectionMatrix.copy(e.projectionMatrix),this.projectionMatrixInverse.copy(e.projectionMatrixInverse),this.coordinateSystem=e.coordinateSystem,this}getWorldDirection(e){return super.getWorldDirection(e).negate()}updateMatrixWorld(e){super.updateMatrixWorld(e),this.matrixWorld.decompose(bc,Tc,Ri),Ri.x===1&&Ri.y===1&&Ri.z===1?this.matrixWorldInverse.copy(this.matrixWorld).invert():this.matrixWorldInverse.compose(bc,Tc,Ri.set(1,1,1)).invert()}updateWorldMatrix(e,t,n=!1){let s=super.updateWorldMatrix(e,t,n);return this.matrixWorld.decompose(bc,Tc,Ri),Ri.x===1&&Ri.y===1&&Ri.z===1?this.matrixWorldInverse.copy(this.matrixWorld).invert():this.matrixWorldInverse.compose(bc,Tc,Ri.set(1,1,1)).invert(),s}clone(){return new this.constructor().copy(this)}},Ts=new P,dp=new ye,pp=new ye,pn=class extends ha{constructor(e=50,t=1,n=.1,s=2e3){super(),this.isPerspectiveCamera=!0,this.type="PerspectiveCamera",this.fov=e,this.zoom=1,this.near=n,this.far=s,this.focus=10,this.aspect=t,this.view=null,this.filmGauge=35,this.filmOffset=0,this.updateProjectionMatrix()}copy(e,t){return super.copy(e,t),this.fov=e.fov,this.zoom=e.zoom,this.near=e.near,this.far=e.far,this.focus=e.focus,this.aspect=e.aspect,this.view=e.view===null?null:Object.assign({},e.view),this.filmGauge=e.filmGauge,this.filmOffset=e.filmOffset,this}setFocalLength(e){let t=.5*this.getFilmHeight()/e;this.fov=qs*2*Math.atan(t),this.updateProjectionMatrix()}getFocalLength(){let e=Math.tan(Io*.5*this.fov);return .5*this.getFilmHeight()/e}getEffectiveFOV(){return qs*2*Math.atan(Math.tan(Io*.5*this.fov)/this.zoom)}getFilmWidth(){return this.filmGauge*Math.min(this.aspect,1)}getFilmHeight(){return this.filmGauge/Math.max(this.aspect,1)}getViewBounds(e,t,n){Ts.set(-1,-1,.5).applyMatrix4(this.projectionMatrixInverse),t.set(Ts.x,Ts.y).multiplyScalar(-e/Ts.z),Ts.set(1,1,.5).applyMatrix4(this.projectionMatrixInverse),n.set(Ts.x,Ts.y).multiplyScalar(-e/Ts.z)}getViewSize(e,t){return this.getViewBounds(e,dp,pp),t.subVectors(pp,dp)}setViewOffset(e,t,n,s,r,o){this.aspect=e/t,this.view===null&&(this.view={enabled:!0,fullWidth:1,fullHeight:1,offsetX:0,offsetY:0,width:1,height:1}),this.view.enabled=!0,this.view.fullWidth=e,this.view.fullHeight=t,this.view.offsetX=n,this.view.offsetY=s,this.view.width=r,this.view.height=o,this.updateProjectionMatrix()}clearViewOffset(){this.view!==null&&(this.view.enabled=!1),this.updateProjectionMatrix()}updateProjectionMatrix(){let e=this.near,t=e*Math.tan(Io*.5*this.fov)/this.zoom,n=2*t,s=this.aspect*n,r=-.5*s,o=this.view;if(this.view!==null&&this.view.enabled){let c=o.fullWidth,l=o.fullHeight;r+=o.offsetX*s/c,t-=o.offsetY*n/l,s*=o.width/c,n*=o.height/l}let a=this.filmOffset;a!==0&&(r+=e*a/this.getFilmWidth()),this.projectionMatrix.makePerspective(r,r+s,t,t-n,e,this.far,this.coordinateSystem,this.reversedDepth),this.projectionMatrixInverse.copy(this.projectionMatrix).invert()}toJSON(e){let t=super.toJSON(e);return t.object.fov=this.fov,t.object.zoom=this.zoom,t.object.near=this.near,t.object.far=this.far,t.object.focus=this.focus,t.object.aspect=this.aspect,this.view!==null&&(t.object.view=Object.assign({},this.view)),t.object.filmGauge=this.filmGauge,t.object.filmOffset=this.filmOffset,t}},hu=class extends $r{constructor(){super(new pn(50,1,.5,500)),this.isSpotLightShadow=!0,this.focus=1,this.aspect=1}updateMatrices(e){let t=this.camera,n=qs*2*e.angle*this.focus,s=this.mapSize.width/this.mapSize.height*this.aspect,r=e.distance||t.far;(n!==t.fov||s!==t.aspect||r!==t.far)&&(t.fov=n,t.aspect=s,t.far=r,t.updateProjectionMatrix()),super.updateMatrices(e)}copy(e){return super.copy(e),this.focus=e.focus,this.aspect=e.aspect,this}toJSON(){let e=super.toJSON();return e.focus=this.focus,e.aspect=this.aspect,e}},ua=class extends Zr{constructor(e,t,n=0,s=Math.PI/3,r=0,o=2){super(e,t),this.isSpotLight=!0,this.type="SpotLight",this.position.copy(ln.DEFAULT_UP),this.updateMatrix(),this.target=new ln,this.distance=n,this.angle=s,this.penumbra=r,this.decay=o,this.map=null,this.shadow=new hu}get power(){return this.intensity*Math.PI}set power(e){this.intensity=e/Math.PI}dispose(){super.dispose(),this.shadow.dispose()}copy(e,t){return super.copy(e,t),this.distance=e.distance,this.angle=e.angle,this.penumbra=e.penumbra,this.decay=e.decay,this.target=e.target.clone(),this.map=e.map,this.shadow=e.shadow.clone(),this}toJSON(e){let t=super.toJSON(e);return t.object.distance=this.distance,t.object.angle=this.angle,t.object.decay=this.decay,t.object.penumbra=this.penumbra,t.object.target=this.target.uuid,this.map&&this.map.isTexture&&(t.object.map=this.map.toJSON(e).uuid),t.object.shadow=this.shadow.toJSON(),t}},uu=class extends $r{constructor(){super(new pn(90,1,.5,500)),this.isPointLightShadow=!0}},fa=class extends Zr{constructor(e,t,n=0,s=2){super(e,t),this.isPointLight=!0,this.type="PointLight",this.distance=n,this.decay=s,this.shadow=new uu}get power(){return this.intensity*4*Math.PI}set power(e){this.intensity=e/(4*Math.PI)}dispose(){super.dispose(),this.shadow.dispose()}copy(e,t){return super.copy(e,t),this.distance=e.distance,this.decay=e.decay,this.shadow=e.shadow.clone(),this}toJSON(e){let t=super.toJSON(e);return t.object.distance=this.distance,t.object.decay=this.decay,t.object.shadow=this.shadow.toJSON(),t}},bi=class extends ha{constructor(e=-1,t=1,n=1,s=-1,r=.1,o=2e3){super(),this.isOrthographicCamera=!0,this.type="OrthographicCamera",this.zoom=1,this.view=null,this.left=e,this.right=t,this.top=n,this.bottom=s,this.near=r,this.far=o,this.updateProjectionMatrix()}copy(e,t){return super.copy(e,t),this.left=e.left,this.right=e.right,this.top=e.top,this.bottom=e.bottom,this.near=e.near,this.far=e.far,this.zoom=e.zoom,this.view=e.view===null?null:Object.assign({},e.view),this}setViewOffset(e,t,n,s,r,o){this.view===null&&(this.view={enabled:!0,fullWidth:1,fullHeight:1,offsetX:0,offsetY:0,width:1,height:1}),this.view.enabled=!0,this.view.fullWidth=e,this.view.fullHeight=t,this.view.offsetX=n,this.view.offsetY=s,this.view.width=r,this.view.height=o,this.updateProjectionMatrix()}clearViewOffset(){this.view!==null&&(this.view.enabled=!1),this.updateProjectionMatrix()}updateProjectionMatrix(){let e=(this.right-this.left)/(2*this.zoom),t=(this.top-this.bottom)/(2*this.zoom),n=(this.right+this.left)/2,s=(this.top+this.bottom)/2,r=n-e,o=n+e,a=s+t,c=s-t;if(this.view!==null&&this.view.enabled){let l=(this.right-this.left)/this.view.fullWidth/this.zoom,h=(this.top-this.bottom)/this.view.fullHeight/this.zoom;r+=l*this.view.offsetX,o=r+l*this.view.width,a-=h*this.view.offsetY,c=a-h*this.view.height}this.projectionMatrix.makeOrthographic(r,o,a,c,this.near,this.far,this.coordinateSystem,this.reversedDepth),this.projectionMatrixInverse.copy(this.projectionMatrix).invert()}toJSON(e){let t=super.toJSON(e);return t.object.zoom=this.zoom,t.object.left=this.left,t.object.right=this.right,t.object.top=this.top,t.object.bottom=this.bottom,t.object.near=this.near,t.object.far=this.far,this.view!==null&&(t.object.view=Object.assign({},this.view)),t}},fu=class extends $r{constructor(){super(new bi(-5,5,5,-5,.5,500)),this.isDirectionalLightShadow=!0}},js=class extends Zr{constructor(e,t){super(e,t),this.isDirectionalLight=!0,this.type="DirectionalLight",this.position.copy(ln.DEFAULT_UP),this.updateMatrix(),this.target=new ln,this.shadow=new fu}dispose(){super.dispose(),this.shadow.dispose()}copy(e,t){return super.copy(e,t),this.target=e.target.clone(),this.shadow=e.shadow.clone(),this}toJSON(e){let t=super.toJSON(e);return t.object.shadow=this.shadow.toJSON(),t.object.target=this.target.uuid,t}};var ps=class{static extractUrlBase(e){let t=e.lastIndexOf("/");return t===-1?"./":e.slice(0,t+1)}static resolveURL(e,t){return typeof e!="string"||e===""?"":(/^https?:\/\//i.test(t)&&/^\//.test(e)&&(t=t.replace(/(^https?:\/\/[^\/]+).*/i,"$1")),/^(https?:)?\/\//i.test(e)||/^data:.*,.*$/i.test(e)||/^blob:.*$/i.test(e)?e:t+e)}};var Qh=new WeakMap,da=class extends Fi{constructor(e){super(e),this.isImageBitmapLoader=!0,typeof createImageBitmap>"u"&&ut("ImageBitmapLoader: createImageBitmap() not supported."),typeof fetch>"u"&&ut("ImageBitmapLoader: fetch() not supported."),this.options={premultiplyAlpha:"none"},this._abortController=new AbortController}setOptions(e){return this.options=e,this}load(e,t,n,s){e===void 0&&(e=""),this.path!==void 0&&(e=this.path+e),e=this.manager.resolveURL(e);let r=this,o=Pi.get(`image-bitmap:${e}`);if(o!==void 0){if(r.manager.itemStart(e),o.then){o.then(l=>{Qh.has(o)===!0?(s&&s(Qh.get(o)),r.manager.itemError(e),r.manager.itemEnd(e)):(t&&t(l),r.manager.itemEnd(e))});return}setTimeout(function(){t&&t(o),r.manager.itemEnd(e)},0);return}let a={};a.credentials=this.withCredentials||this.crossOrigin!=="anonymous"?"include":"same-origin",a.headers=this.requestHeader,a.priority=this.priority,a.cache=this.cache,a.signal=typeof AbortSignal.any=="function"?AbortSignal.any([this._abortController.signal,this.manager.abortController.signal]):this._abortController.signal;let c=fetch(e,a).then(function(l){return l.blob()}).then(function(l){return createImageBitmap(l,Object.assign({},r.options,{colorSpaceConversion:"none"}))}).then(function(l){return Pi.add(`image-bitmap:${e}`,l),t&&t(l),r.manager.itemEnd(e),l}).catch(function(l){s&&s(l),Qh.set(c,l),Pi.remove(`image-bitmap:${e}`),r.manager.itemError(e),r.manager.itemEnd(e)});Pi.add(`image-bitmap:${e}`,c),r.manager.itemStart(e)}abort(){return this._abortController.abort(),this._abortController=new AbortController,this}};var Tr=-90,wr=1,Jr=class extends ln{constructor(e,t,n){super(),this.type="CubeCamera",this.renderTarget=n,this.coordinateSystem=null,this.activeMipmapLevel=0;let s=new pn(Tr,wr,e,t);s.layers=this.layers,this.add(s);let r=new pn(Tr,wr,e,t);r.layers=this.layers,this.add(r);let o=new pn(Tr,wr,e,t);o.layers=this.layers,this.add(o);let a=new pn(Tr,wr,e,t);a.layers=this.layers,this.add(a);let c=new pn(Tr,wr,e,t);c.layers=this.layers,this.add(c);let l=new pn(Tr,wr,e,t);l.layers=this.layers,this.add(l)}updateCoordinateSystem(){let e=this.coordinateSystem,t=this.children.concat(),[n,s,r,o,a,c]=t;for(let l of t)this.remove(l);if(e===ai)n.up.set(0,1,0),n.lookAt(1,0,0),s.up.set(0,1,0),s.lookAt(-1,0,0),r.up.set(0,0,-1),r.lookAt(0,1,0),o.up.set(0,0,1),o.lookAt(0,-1,0),a.up.set(0,1,0),a.lookAt(0,0,1),c.up.set(0,1,0),c.lookAt(0,0,-1);else if(e===Rr)n.up.set(0,-1,0),n.lookAt(-1,0,0),s.up.set(0,-1,0),s.lookAt(1,0,0),r.up.set(0,0,1),r.lookAt(0,1,0),o.up.set(0,0,-1),o.lookAt(0,-1,0),a.up.set(0,-1,0),a.lookAt(0,0,1),c.up.set(0,-1,0),c.lookAt(0,0,-1);else throw new Error("THREE.CubeCamera.updateCoordinateSystem(): Invalid coordinate system: "+e);for(let l of t)this.add(l),l.updateMatrixWorld()}update(e,t){this.parent===null&&this.updateMatrixWorld();let{renderTarget:n,activeMipmapLevel:s}=this;this.coordinateSystem!==e.coordinateSystem&&(this.coordinateSystem=e.coordinateSystem,this.updateCoordinateSystem());let[r,o,a,c,l,h]=this.children,f=e.getRenderTarget(),u=e.getActiveCubeFace(),d=e.getActiveMipmapLevel(),p=e.xr.enabled;e.xr.enabled=!1;let _=n.texture.mipmapsAutoUpdate;n.texture.mipmapsAutoUpdate=!1;let g=!1;e.isWebGLRenderer===!0?g=e.state.buffers.depth.getReversed():g=e.reversedDepthBuffer,e.setRenderTarget(n,0,s),g&&e.autoClear===!1&&e.clearDepth(),e.render(t,r),e.setRenderTarget(n,1,s),g&&e.autoClear===!1&&e.clearDepth(),e.render(t,o),e.setRenderTarget(n,2,s),g&&e.autoClear===!1&&e.clearDepth(),e.render(t,a),e.setRenderTarget(n,3,s),g&&e.autoClear===!1&&e.clearDepth(),e.render(t,c),e.setRenderTarget(n,4,s),g&&e.autoClear===!1&&e.clearDepth(),e.render(t,l),n.texture.mipmapsAutoUpdate=_,e.setRenderTarget(n,5,s),g&&e.autoClear===!1&&e.clearDepth(),e.render(t,h),e.setRenderTarget(f,u,d),e.xr.enabled=p,n.texture.needsPMREMUpdate=!0}},tl=class extends pn{constructor(e=[]){super(),this.isArrayCamera=!0,this.isMultiViewCamera=!1,this.cameras=e,this.perCameraFrustumCulled=!1}};var Yu="\\[\\]\\.:\\/",mx=new RegExp("["+Yu+"]","g"),Zu="[^"+Yu+"]",gx="[^"+Yu.replace("\\.","")+"]",xx=/((?:WC+[\/:])*)/.source.replace("WC",Zu),_x=/(WCOD+)?/.source.replace("WCOD",gx),vx=/(?:\.(WC+)(?:\[(.+)\])?)?/.source.replace("WC",Zu),yx=/\.(WC+)(?:\[(.+)\])?/.source.replace("WC",Zu),Mx=new RegExp("^"+xx+_x+vx+yx+"$"),Sx=["material","materials","bones","map"],wc=["__proto__","constructor","prototype"],du=class{constructor(e,t,n){let s=n||Jt.parseTrackName(t);this._targetGroup=e,this._bindings=e.subscribe_(t,s)}getValue(e,t){this.bind();let n=this._targetGroup.nCachedObjects_,s=this._bindings[n];s!==void 0&&s.getValue(e,t)}setValue(e,t){let n=this._bindings;for(let s=this._targetGroup.nCachedObjects_,r=n.length;s!==r;++s)n[s].setValue(e,t)}bind(){let e=this._bindings;for(let t=this._targetGroup.nCachedObjects_,n=e.length;t!==n;++t)e[t].bind()}unbind(){let e=this._bindings;for(let t=this._targetGroup.nCachedObjects_,n=e.length;t!==n;++t)e[t].unbind()}},Jt=class i{constructor(e,t,n){this.path=t,this.parsedPath=n||i.parseTrackName(t),this.node=i.findNode(e,this.parsedPath.nodeName),this.rootNode=e,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}static create(e,t,n){return e&&e.isAnimationObjectGroup?new i.Composite(e,t,n):new i(e,t,n)}static sanitizeNodeName(e){return e.replace(/\s/g,"_").replace(mx,"")}static parseTrackName(e){let t=Mx.exec(e);if(t===null)throw new Error("THREE.PropertyBinding: Cannot parse trackName: "+e);let n={nodeName:t[2],objectName:t[3],objectIndex:t[4],propertyName:t[5],propertyIndex:t[6]},s=n.nodeName&&n.nodeName.lastIndexOf(".");if(s!==void 0&&s!==-1){let r=n.nodeName.substring(s+1);Sx.indexOf(r)!==-1&&(n.nodeName=n.nodeName.substring(0,s),n.objectName=r)}if(n.propertyName===null||n.propertyName.length===0)throw new Error("THREE.PropertyBinding: can not parse propertyName from trackName: "+e);return n}static findNode(e,t){if(t===void 0||t===""||t==="."||t===-1||t===e.name||t===e.uuid)return e;if(e.skeleton){let n=e.skeleton.getBoneByName(t);if(n!==void 0)return n}if(e.children){let n=function(r){for(let o=0;o<r.length;o++){let a=r[o];if(a.name===t||a.uuid===t)return a;let c=n(a.children);if(c)return c}return null},s=n(e.children);if(s)return s}return null}_getValue_unavailable(){}_setValue_unavailable(){}_getValue_direct(e,t){e[t]=this.targetObject[this.propertyName]}_getValue_array(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)e[t++]=n[s]}_getValue_arrayElement(e,t){e[t]=this.resolvedProperty[this.propertyIndex]}_getValue_toArray(e,t){this.resolvedProperty.toArray(e,t)}_setValue_direct(e,t){this.targetObject[this.propertyName]=e[t]}_setValue_direct_setNeedsUpdate(e,t){this.targetObject[this.propertyName]=e[t],this.targetObject.needsUpdate=!0}_setValue_direct_setMatrixWorldNeedsUpdate(e,t){this.targetObject[this.propertyName]=e[t],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_array(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++]}_setValue_array_setNeedsUpdate(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++];this.targetObject.needsUpdate=!0}_setValue_array_setMatrixWorldNeedsUpdate(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++];this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_arrayElement(e,t){this.resolvedProperty[this.propertyIndex]=e[t]}_setValue_arrayElement_setNeedsUpdate(e,t){this.resolvedProperty[this.propertyIndex]=e[t],this.targetObject.needsUpdate=!0}_setValue_arrayElement_setMatrixWorldNeedsUpdate(e,t){this.resolvedProperty[this.propertyIndex]=e[t],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_fromArray(e,t){this.resolvedProperty.fromArray(e,t)}_setValue_fromArray_setNeedsUpdate(e,t){this.resolvedProperty.fromArray(e,t),this.targetObject.needsUpdate=!0}_setValue_fromArray_setMatrixWorldNeedsUpdate(e,t){this.resolvedProperty.fromArray(e,t),this.targetObject.matrixWorldNeedsUpdate=!0}_getValue_unbound(e,t){this.bind(),this.getValue(e,t)}_setValue_unbound(e,t){this.bind(),this.setValue(e,t)}bind(){let e=this.node,t=this.parsedPath,n=t.objectName,s=t.propertyName,r=t.propertyIndex;if(e||(e=i.findNode(this.rootNode,t.nodeName),this.node=e),this.getValue=this._getValue_unavailable,this.setValue=this._setValue_unavailable,!e){ut("PropertyBinding: No target node found for track: "+this.path+".");return}if(wc.includes(n)||wc.includes(t.objectIndex)||wc.includes(s)||wc.includes(r)){_t("PropertyBinding: Can not bind to unsafe property for track: "+this.path+".");return}if(n){let l=t.objectIndex;switch(n){case"materials":if(!e.material){_t("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!e.material.materials){_t("PropertyBinding: Can not bind to material.materials as node.material does not have a materials array.",this);return}e=e.material.materials;break;case"bones":if(!e.skeleton){_t("PropertyBinding: Can not bind to bones as node does not have a skeleton.",this);return}e=e.skeleton.bones;for(let h=0;h<e.length;h++)if(e[h].name===l){l=h;break}break;case"map":if("map"in e){e=e.map;break}if(!e.material){_t("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!e.material.map){_t("PropertyBinding: Can not bind to material.map as node.material does not have a map.",this);return}e=e.material.map;break;default:if(e[n]===void 0){_t("PropertyBinding: Can not bind to objectName of node undefined.",this);return}e=e[n]}if(l!==void 0){if(e[l]===void 0){_t("PropertyBinding: Trying to bind to objectIndex of objectName, but is undefined.",this,e);return}e=e[l]}}let o=e[s];if(o===void 0){let l=t.nodeName;_t("PropertyBinding: Trying to update property for track: "+l+"."+s+" but it wasn't found.",e);return}let a=this.Versioning.None;this.targetObject=e,e.isMaterial===!0?a=this.Versioning.NeedsUpdate:e.isObject3D===!0&&(a=this.Versioning.MatrixWorldNeedsUpdate);let c=this.BindingType.Direct;if(r!==void 0){if(s==="morphTargetInfluences"){if(!e.geometry){_t("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.",this);return}if(!e.geometry.morphAttributes){_t("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.morphAttributes.",this);return}e.morphTargetDictionary[r]!==void 0&&(r=e.morphTargetDictionary[r])}if(o[r]===void 0){_t("PropertyBinding: Trying to update property index for track: "+this.path+" but it wasn't found.",e);return}c=this.BindingType.ArrayElement,this.resolvedProperty=o,this.propertyIndex=r}else o.fromArray!==void 0&&o.toArray!==void 0?(c=this.BindingType.HasFromToArray,this.resolvedProperty=o):Array.isArray(o)?(c=this.BindingType.EntireArray,this.resolvedProperty=o):this.propertyName=s;this.getValue=this.GetterByBindingType[c],this.setValue=this.SetterByBindingTypeAndVersioning[c][a]}unbind(){this.node=null,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}};Jt.Composite=du;Jt.prototype.BindingType={Direct:0,EntireArray:1,ArrayElement:2,HasFromToArray:3};Jt.prototype.Versioning={None:0,NeedsUpdate:1,MatrixWorldNeedsUpdate:2};Jt.prototype.GetterByBindingType=[Jt.prototype._getValue_direct,Jt.prototype._getValue_array,Jt.prototype._getValue_arrayElement,Jt.prototype._getValue_toArray];Jt.prototype.SetterByBindingTypeAndVersioning=[[Jt.prototype._setValue_direct,Jt.prototype._setValue_direct_setNeedsUpdate,Jt.prototype._setValue_direct_setMatrixWorldNeedsUpdate],[Jt.prototype._setValue_array,Jt.prototype._setValue_array_setNeedsUpdate,Jt.prototype._setValue_array_setMatrixWorldNeedsUpdate],[Jt.prototype._setValue_arrayElement,Jt.prototype._setValue_arrayElement_setNeedsUpdate,Jt.prototype._setValue_arrayElement_setMatrixWorldNeedsUpdate],[Jt.prototype._setValue_fromArray,Jt.prototype._setValue_fromArray_setNeedsUpdate,Jt.prototype._setValue_fromArray_setMatrixWorldNeedsUpdate]];var rb=new Float32Array(1);var pu=class{static{this.prototype.isMatrix2=!0}constructor(e,t,n,s){this.elements=[1,0,0,1],e!==void 0&&this.set(e,t,n,s)}identity(){return this.set(1,0,0,1),this}fromArray(e,t=0){for(let n=0;n<4;n++)this.elements[n]=e[n+t];return this}set(e,t,n,s){let r=this.elements;return r[0]=e,r[2]=t,r[1]=n,r[3]=s,this}};function $u(i,e,t,n){let s=bx(n);switch(t){case Du:return i*e;case ol:return i*e/s.components*s.byteLength;case al:return i*e/s.components*s.byteLength;case Rs:return i*e*2/s.components*s.byteLength;case cl:return i*e*2/s.components*s.byteLength;case Uu:return i*e*3/s.components*s.byteLength;case hi:return i*e*4/s.components*s.byteLength;case ll:return i*e*4/s.components*s.byteLength;case xa:case _a:return Math.floor((i+3)/4)*Math.floor((e+3)/4)*8;case va:case ya:return Math.floor((i+3)/4)*Math.floor((e+3)/4)*16;case ul:case dl:return Math.max(i,16)*Math.max(e,8)/4;case hl:case fl:return Math.max(i,8)*Math.max(e,8)/2;case pl:case ml:case xl:case _l:return Math.floor((i+3)/4)*Math.floor((e+3)/4)*8;case gl:case Ma:case vl:return Math.floor((i+3)/4)*Math.floor((e+3)/4)*16;case yl:return Math.floor((i+3)/4)*Math.floor((e+3)/4)*16;case Ml:return Math.floor((i+4)/5)*Math.floor((e+3)/4)*16;case Sl:return Math.floor((i+4)/5)*Math.floor((e+4)/5)*16;case bl:return Math.floor((i+5)/6)*Math.floor((e+4)/5)*16;case Tl:return Math.floor((i+5)/6)*Math.floor((e+5)/6)*16;case wl:return Math.floor((i+7)/8)*Math.floor((e+4)/5)*16;case Al:return Math.floor((i+7)/8)*Math.floor((e+5)/6)*16;case El:return Math.floor((i+7)/8)*Math.floor((e+7)/8)*16;case Cl:return Math.floor((i+9)/10)*Math.floor((e+4)/5)*16;case Rl:return Math.floor((i+9)/10)*Math.floor((e+5)/6)*16;case Il:return Math.floor((i+9)/10)*Math.floor((e+7)/8)*16;case Pl:return Math.floor((i+9)/10)*Math.floor((e+9)/10)*16;case Ll:return Math.floor((i+11)/12)*Math.floor((e+9)/10)*16;case Nl:return Math.floor((i+11)/12)*Math.floor((e+11)/12)*16;case Dl:case Ul:case Ol:return Math.ceil(i/4)*Math.ceil(e/4)*16;case Fl:case Bl:return Math.ceil(i/4)*Math.ceil(e/4)*8;case Sa:case zl:return Math.ceil(i/4)*Math.ceil(e/4)*16}throw new Error(`Unable to determine texture byte length for ${t} format.`)}function bx(i){switch(i){case $n:case Iu:return{byteLength:1,components:1};case to:case Pu:case ti:return{byteLength:2,components:1};case sl:case rl:return{byteLength:2,components:4};case Ti:case il:case wn:return{byteLength:4,components:1};case Lu:case Nu:return{byteLength:4,components:3}}throw new Error(`THREE.TextureUtils: Unknown texture type ${i}.`)}typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("register",{detail:{revision:"188"}}));typeof window<"u"&&(window.__THREE__?ut("WARNING: Multiple instances of Three.js being imported."):window.__THREE__="188");/**
 * @license
 * Copyright 2010-2026 Three.js Authors
 * SPDX-License-Identifier: MIT
 */function Em(){let i=null,e=!1,t=null,n=null;function s(r,o){n=i.requestAnimationFrame(s),t(r,o)}return{start:function(){e!==!0&&t!==null&&i!==null&&(n=i.requestAnimationFrame(s),e=!0)},stop:function(){i!==null&&i.cancelAnimationFrame(n),e=!1},setAnimationLoop:function(r){t=r},setContext:function(r){i=r}}}function wx(i){let e=new WeakMap;function t(c,l){let h=c.array,f=c.usage,u=h.byteLength,d=i.createBuffer();i.bindBuffer(l,d),i.bufferData(l,h,f),c.onUploadCallback();let p;if(h instanceof Float32Array)p=i.FLOAT;else if(typeof Float16Array<"u"&&h instanceof Float16Array)p=i.HALF_FLOAT;else if(h instanceof Uint16Array)p=i.UNSIGNED_SHORT;else if(h instanceof Int16Array)p=i.SHORT;else if(h instanceof Uint32Array)p=i.UNSIGNED_INT;else if(h instanceof Int32Array)p=i.INT;else if(h instanceof Int8Array)p=i.BYTE;else if(h instanceof Uint8Array)p=i.UNSIGNED_BYTE;else if(h instanceof Uint8ClampedArray)p=i.UNSIGNED_BYTE;else throw new Error("THREE.WebGLAttributes: Unsupported buffer data format: "+h);return{buffer:d,type:p,bytesPerElement:h.BYTES_PER_ELEMENT,version:c.version,size:u}}function n(c,l,h){let f=l.array,u=l.updateRanges;if(i.bindBuffer(h,c),u.length===0)i.bufferSubData(h,0,f);else{u.sort(s);let d=0;for(let p=1;p<u.length;p++){let _=u[d],g=u[p];g.start<=_.start+_.count+1?_.count=Math.max(_.count,g.start+g.count-_.start):(++d,u[d]=g)}u.length=d+1;for(let p=0,_=u.length;p<_;p++){let g=u[p];i.bufferSubData(h,g.start*f.BYTES_PER_ELEMENT,f,g.start,g.count)}l.clearUpdateRanges()}l.onUploadCallback()}function s(c,l){return c.start-l.start}function r(c){return c.isInterleavedBufferAttribute&&(c=c.data),e.get(c)}function o(c){c.isInterleavedBufferAttribute&&(c=c.data);let l=e.get(c);l&&(i.deleteBuffer(l.buffer),e.delete(c))}function a(c,l){if(c.isInterleavedBufferAttribute&&(c=c.data),c.isGLBufferAttribute){let f=e.get(c);(!f||f.version<c.version)&&e.set(c,{buffer:c.buffer,type:c.type,bytesPerElement:c.elementSize,version:c.version});return}let h=e.get(c);if(h===void 0)e.set(c,t(c,l));else if(h.version<c.version){if(h.size!==c.array.byteLength)throw new Error("THREE.WebGLAttributes: The size of the buffer attribute's array buffer does not match the original size. Resizing buffer attributes is not supported.");n(h.buffer,c,l),h.version=c.version}}return{get:r,remove:o,update:a}}var Ax=`#ifdef USE_ALPHAHASH
	if ( diffuseColor.a < getAlphaHashThreshold( vPosition ) ) discard;
#endif`,Ex=`#ifdef USE_ALPHAHASH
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
#endif`,Cx=`#ifdef USE_ALPHAMAP
	diffuseColor.a *= texture2D( alphaMap, vAlphaMapUv ).g;
#endif`,Rx=`#ifdef USE_ALPHAMAP
	uniform sampler2D alphaMap;
#endif`,Ix=`#ifdef USE_ALPHATEST
	#ifdef ALPHA_TO_COVERAGE
	diffuseColor.a = smoothstep( alphaTest, alphaTest + fwidth( diffuseColor.a ), diffuseColor.a );
	if ( diffuseColor.a == 0.0 ) discard;
	#else
	if ( diffuseColor.a < alphaTest ) discard;
	#endif
#endif`,Px=`#ifdef USE_ALPHATEST
	uniform float alphaTest;
#endif`,Lx=`#ifdef USE_AOMAP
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
#endif`,Nx=`#ifdef USE_AOMAP
	uniform sampler2D aoMap;
	uniform float aoMapIntensity;
#endif`,Dx=`#ifdef USE_BATCHING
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
#endif`,Ux=`#ifdef USE_BATCHING
	mat4 batchingMatrix = getBatchingMatrix( getIndirectIndex( gl_DrawID ) );
#endif`,Ox=`vec3 transformed = vec3( position );
#ifdef USE_ALPHAHASH
	vPosition = vec3( position );
#endif`,Fx=`vec3 objectNormal = vec3( normal );
#ifdef USE_TANGENT
	vec3 objectTangent = vec3( tangent.xyz );
#endif`,Bx=`float G_BlinnPhong_Implicit( ) {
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
} // validated`,zx=`#ifdef USE_IRIDESCENCE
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
#endif`,kx=`#ifdef USE_BUMPMAP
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
#endif`,Gx=`#if NUM_CLIPPING_PLANES > 0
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
#endif`,Vx=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
	uniform vec4 clippingPlanes[ NUM_CLIPPING_PLANES ];
#endif`,Hx=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
#endif`,Wx=`#if NUM_CLIPPING_PLANES > 0
	vClipPosition = - mvPosition.xyz;
#endif`,Xx=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	diffuseColor *= vColor;
#endif`,qx=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	varying vec4 vColor;
#endif`,Kx=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
	varying vec4 vColor;
#endif`,Yx=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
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
#endif`,Zx=`#define PI 3.141592653589793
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
} // validated`,$x=`vec3 transformedNormal = objectNormal;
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
#endif`,Jx=`#ifdef USE_DISPLACEMENTMAP
	uniform sampler2D displacementMap;
	uniform float displacementScale;
	uniform float displacementBias;
#endif`,jx=`#ifdef USE_DISPLACEMENTMAP
	transformed += normalize( objectNormal ) * ( texture2D( displacementMap, vDisplacementMapUv ).x * displacementScale + displacementBias );
#endif`,Qx=`#ifdef USE_EMISSIVEMAP
	vec4 emissiveColor = texture2D( emissiveMap, vEmissiveMapUv );
	#ifdef DECODE_VIDEO_TEXTURE_EMISSIVE
		emissiveColor = sRGBTransferEOTF( emissiveColor );
	#endif
	totalEmissiveRadiance *= emissiveColor.rgb;
#endif`,e_=`#ifdef USE_EMISSIVEMAP
	uniform sampler2D emissiveMap;
#endif`,t_="gl_FragColor = linearToOutputTexel( gl_FragColor );",n_=`vec4 LinearTransferOETF( in vec4 value ) {
	return value;
}
vec4 sRGBTransferEOTF( in vec4 value ) {
	return vec4( mix( pow( value.rgb * 0.9478672986 + vec3( 0.0521327014 ), vec3( 2.4 ) ), value.rgb * 0.0773993808, vec3( lessThanEqual( value.rgb, vec3( 0.04045 ) ) ) ), value.a );
}
vec4 sRGBTransferOETF( in vec4 value ) {
	return vec4( mix( pow( value.rgb, vec3( 0.41666 ) ) * 1.055 - vec3( 0.055 ), value.rgb * 12.92, vec3( lessThanEqual( value.rgb, vec3( 0.0031308 ) ) ) ), value.a );
}`,i_=`#ifdef USE_ENVMAP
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
#endif`,s_=`#ifdef USE_ENVMAP
	uniform float envMapIntensity;
	uniform mat3 envMapRotation;
	uniform samplerCube envMap;
	#ifdef ENVMAP_TYPE_PMREM
		float roughnessToMip( const in float roughness ) {
			float r = clamp( roughness, 0.0, 1.0 );
			return ENVMAP_MAX_LOD * r * ( 2.0 - r );
		}
	#endif
#endif`,r_=`#ifdef USE_ENVMAP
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
#endif`,o_=`#ifdef USE_ENVMAP
	#if defined( USE_BUMPMAP ) || defined( USE_NORMALMAP ) || defined( PHONG ) || defined( LAMBERT )
		#define ENV_WORLDPOS
	#endif
	#ifdef ENV_WORLDPOS
		
		varying vec3 vWorldPosition;
	#else
		varying vec3 vReflect;
		uniform float refractionRatio;
	#endif
#endif`,a_=`#ifdef USE_ENVMAP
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
#endif`,c_=`#ifdef USE_FOG
	vFogDepth = - mvPosition.z;
#endif`,l_=`#ifdef USE_FOG
	varying float vFogDepth;
#endif`,h_=`#ifdef USE_FOG
	#ifdef FOG_EXP2
		float fogFactor = 1.0 - exp( - fogDensity * fogDensity * vFogDepth * vFogDepth );
	#else
		float fogFactor = smoothstep( fogNear, fogFar, vFogDepth );
	#endif
	gl_FragColor.rgb = mix( gl_FragColor.rgb, fogColor, fogFactor );
#endif`,u_=`#ifdef USE_FOG
	uniform vec3 fogColor;
	varying float vFogDepth;
	#ifdef FOG_EXP2
		uniform float fogDensity;
	#else
		uniform float fogNear;
		uniform float fogFar;
	#endif
#endif`,f_=`#ifdef USE_GRADIENTMAP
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
}`,d_=`#ifdef USE_LIGHTMAP
	uniform sampler2D lightMap;
	uniform float lightMapIntensity;
#endif`,p_=`LambertMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularStrength = specularStrength;`,m_=`varying vec3 vViewPosition;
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
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Lambert`,g_=`uniform bool receiveShadow;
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
#include <lightprobes_pars_fragment>`,x_=`#ifdef USE_ANISOTROPY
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
#endif`,__=`ToonMaterial material;
material.diffuseColor = diffuseColor.rgb;`,v_=`varying vec3 vViewPosition;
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
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Toon`,y_=`BlinnPhongMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularColor = specular;
material.specularShininess = shininess;
material.specularStrength = specularStrength;`,M_=`varying vec3 vViewPosition;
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
#define RE_IndirectDiffuse		RE_IndirectDiffuse_BlinnPhong`,S_=`PhysicalMaterial material;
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
#endif`,b_=`uniform sampler2D dfgLUT;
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
}`,T_=`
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
#endif`,w_=`#if defined( RE_IndirectDiffuse )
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
#endif`,A_=`#if defined( RE_IndirectDiffuse )
	RE_IndirectDiffuse( irradiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif
#if defined( RE_IndirectSpecular )
	RE_IndirectSpecular( radiance, clearcoatRadiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif`,E_=`#if NUM_LIGHT_PROBE_GRIDS > 0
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
#endif`,C_=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	gl_FragDepth = vIsPerspective == 0.0 ? gl_FragCoord.z : log2( vFragDepth ) * logDepthBufFC * 0.5;
#endif`,R_=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	uniform float logDepthBufFC;
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,I_=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,P_=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	vFragDepth = 1.0 + gl_Position.w;
	vIsPerspective = float( isPerspectiveMatrix( projectionMatrix ) );
#endif`,L_=`#ifdef USE_MAP
	vec4 sampledDiffuseColor = texture2D( map, vMapUv );
	#ifdef DECODE_VIDEO_TEXTURE
		sampledDiffuseColor = sRGBTransferEOTF( sampledDiffuseColor );
	#endif
	diffuseColor *= sampledDiffuseColor;
#endif`,N_=`#ifdef USE_MAP
	uniform sampler2D map;
#endif`,D_=`#if defined( USE_MAP ) || defined( USE_ALPHAMAP )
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
#endif`,U_=`#if defined( USE_POINTS_UV )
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
#endif`,O_=`float metalnessFactor = metalness;
#ifdef USE_METALNESSMAP
	vec4 texelMetalness = texture2D( metalnessMap, vMetalnessMapUv );
	metalnessFactor *= texelMetalness.b;
#endif`,F_=`#ifdef USE_METALNESSMAP
	uniform sampler2D metalnessMap;
#endif`,B_=`#ifdef USE_INSTANCING_MORPH
	float morphTargetInfluences[ MORPHTARGETS_COUNT ];
	float morphTargetBaseInfluence = texelFetch( morphTexture, ivec2( 0, gl_InstanceID ), 0 ).r;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		morphTargetInfluences[i] =  texelFetch( morphTexture, ivec2( i + 1, gl_InstanceID ), 0 ).r;
	}
#endif`,z_=`#if defined( USE_MORPHCOLORS )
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
#endif`,k_=`#ifdef USE_MORPHNORMALS
	objectNormal *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) objectNormal += getMorph( gl_VertexID, i, 1 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,G_=`#ifdef USE_MORPHTARGETS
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
#endif`,V_=`#ifdef USE_MORPHTARGETS
	transformed *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) transformed += getMorph( gl_VertexID, i, 0 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,H_=`float faceDirection = gl_FrontFacing ? 1.0 : - 1.0;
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
vec3 nonPerturbedNormal = normal;`,W_=`#ifdef USE_NORMALMAP_OBJECTSPACE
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
#endif`,X_=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,q_=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,K_=`#ifndef FLAT_SHADED
	vNormal = normalize( transformedNormal );
	#ifdef USE_TANGENT
		vTangent = normalize( transformedTangent );
		vBitangent = normalize( cross( vNormal, vTangent ) * tangent.w );
		#ifdef FLIP_SIDED
			vBitangent = - vBitangent;
		#endif
	#endif
#endif`,Y_=`#ifdef USE_NORMALMAP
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
#endif`,Z_=`#ifdef USE_CLEARCOAT
	vec3 clearcoatNormal = nonPerturbedNormal;
#endif`,$_=`#ifdef USE_CLEARCOAT_NORMALMAP
	vec3 clearcoatMapN = texture2D( clearcoatNormalMap, vClearcoatNormalMapUv ).xyz * 2.0 - 1.0;
	clearcoatMapN.xy *= clearcoatNormalScale;
	clearcoatNormal = normalize( tbn2 * clearcoatMapN );
#endif`,J_=`#ifdef USE_CLEARCOATMAP
	uniform sampler2D clearcoatMap;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	uniform sampler2D clearcoatNormalMap;
	uniform vec2 clearcoatNormalScale;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	uniform sampler2D clearcoatRoughnessMap;
#endif`,j_=`#ifdef USE_IRIDESCENCEMAP
	uniform sampler2D iridescenceMap;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	uniform sampler2D iridescenceThicknessMap;
#endif`,Q_=`#ifdef OPAQUE
diffuseColor.a = 1.0;
#endif
#ifdef USE_TRANSMISSION
diffuseColor.a *= material.transmissionAlpha;
#endif
gl_FragColor = vec4( outgoingLight, diffuseColor.a );`,ev=`vec3 packNormalToRGB( const in vec3 normal ) {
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
}`,tv=`#ifdef PREMULTIPLIED_ALPHA
	gl_FragColor.rgb *= gl_FragColor.a;
#endif`,nv=`vec4 mvPosition = vec4( transformed, 1.0 );
#ifdef USE_BATCHING
	mvPosition = batchingMatrix * mvPosition;
#endif
#ifdef USE_INSTANCING
	mvPosition = instanceMatrix * mvPosition;
#endif
mvPosition = modelViewMatrix * mvPosition;
gl_Position = projectionMatrix * mvPosition;`,iv=`#ifdef DITHERING
	gl_FragColor.rgb = dithering( gl_FragColor.rgb );
#endif`,sv=`#ifdef DITHERING
	vec3 dithering( vec3 color ) {
		float grid_position = rand( gl_FragCoord.xy );
		vec3 dither_shift_RGB = vec3( 0.25 / 255.0, -0.25 / 255.0, 0.25 / 255.0 );
		dither_shift_RGB = mix( 2.0 * dither_shift_RGB, -2.0 * dither_shift_RGB, grid_position );
		return color + dither_shift_RGB;
	}
#endif`,rv=`float roughnessFactor = roughness;
#ifdef USE_ROUGHNESSMAP
	vec4 texelRoughness = texture2D( roughnessMap, vRoughnessMapUv );
	roughnessFactor *= texelRoughness.g;
#endif`,ov=`#ifdef USE_ROUGHNESSMAP
	uniform sampler2D roughnessMap;
#endif`,av=`#if NUM_SPOT_LIGHT_COORDS > 0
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
#endif`,cv=`#if NUM_SPOT_LIGHT_COORDS > 0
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
#endif`,lv=`#if ( defined( USE_SHADOWMAP ) && ( NUM_DIR_LIGHT_SHADOWS > 0 || NUM_SUN_LIGHT_SHADOWS > 0 || NUM_POINT_LIGHT_SHADOWS > 0 ) ) || ( NUM_SPOT_LIGHT_COORDS > 0 )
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
#endif`,hv=`float getShadowMask() {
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
}`,uv=`#ifdef USE_SKINNING
	mat4 boneMatX = getBoneMatrix( skinIndex.x );
	mat4 boneMatY = getBoneMatrix( skinIndex.y );
	mat4 boneMatZ = getBoneMatrix( skinIndex.z );
	mat4 boneMatW = getBoneMatrix( skinIndex.w );
#endif`,fv=`#ifdef USE_SKINNING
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
#endif`,dv=`#ifdef USE_SKINNING
	vec4 skinVertex = bindMatrix * vec4( transformed, 1.0 );
	vec4 skinned = vec4( 0.0 );
	skinned += boneMatX * skinVertex * skinWeight.x;
	skinned += boneMatY * skinVertex * skinWeight.y;
	skinned += boneMatZ * skinVertex * skinWeight.z;
	skinned += boneMatW * skinVertex * skinWeight.w;
	transformed = ( bindMatrixInverse * skinned ).xyz;
#endif`,pv=`#ifdef USE_SKINNING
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
#endif`,mv=`float specularStrength;
#ifdef USE_SPECULARMAP
	vec4 texelSpecular = texture2D( specularMap, vSpecularMapUv );
	specularStrength = texelSpecular.r;
#else
	specularStrength = 1.0;
#endif`,gv=`#ifdef USE_SPECULARMAP
	uniform sampler2D specularMap;
#endif`,xv=`#if defined( TONE_MAPPING )
	gl_FragColor.rgb = toneMapping( gl_FragColor.rgb );
#endif`,_v=`#ifndef saturate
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
vec3 CustomToneMapping( vec3 color ) { return color; }`,vv=`#ifdef USE_TRANSMISSION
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
#endif`,yv=`#ifdef USE_TRANSMISSION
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
#endif`,Mv=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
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
#endif`,Sv=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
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
#endif`,bv=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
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
#endif`,Tv=`#if defined( USE_ENVMAP ) || defined( DISTANCE ) || defined ( USE_SHADOWMAP ) || defined ( USE_TRANSMISSION ) || NUM_SPOT_LIGHT_COORDS > 0
	vec4 worldPosition = vec4( transformed, 1.0 );
	#ifdef USE_BATCHING
		worldPosition = batchingMatrix * worldPosition;
	#endif
	#ifdef USE_INSTANCING
		worldPosition = instanceMatrix * worldPosition;
	#endif
	worldPosition = modelMatrix * worldPosition;
#endif`,wv=`varying vec2 vUv;
uniform mat3 uvTransform;
void main() {
	vUv = ( uvTransform * vec3( uv, 1 ) ).xy;
	gl_Position = vec4( position.xy, 1.0, 1.0 );
}`,Av=`uniform sampler2D t2D;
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
}`,Ev=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Cv=`uniform float backgroundBlurriness;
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
}`,Rv=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Iv=`uniform samplerCube tCube;
uniform float tFlip;
uniform float opacity;
varying vec3 vWorldDirection;
void main() {
	vec4 texColor = textureCube( tCube, vec3( tFlip * vWorldDirection.x, vWorldDirection.yz ) );
	gl_FragColor = texColor;
	gl_FragColor.a *= opacity;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Pv=`#include <common>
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
}`,Lv=`#if DEPTH_PACKING == 3200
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
}`,Nv=`#define DISTANCE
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
}`,Dv=`#define DISTANCE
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
}`,Uv=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
}`,Ov=`uniform sampler2D tEquirect;
varying vec3 vWorldDirection;
#include <common>
void main() {
	vec3 direction = normalize( vWorldDirection );
	vec2 sampleUV = equirectUv( direction );
	gl_FragColor = texture2D( tEquirect, sampleUV );
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Fv=`uniform float scale;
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
}`,Bv=`uniform vec3 diffuse;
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
}`,zv=`#include <common>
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
}`,kv=`uniform vec3 diffuse;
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
}`,Gv=`#define LAMBERT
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
}`,Vv=`#define LAMBERT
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
}`,Hv=`#define MATCAP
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
}`,Wv=`#define MATCAP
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
}`,Xv=`#define NORMAL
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
}`,qv=`#define NORMAL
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
}`,Kv=`#define PHONG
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
}`,Yv=`#define PHONG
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
}`,Zv=`#define STANDARD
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
}`,$v=`#define STANDARD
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
}`,Jv=`#define TOON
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
}`,jv=`#define TOON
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
}`,Qv=`uniform float size;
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
}`,ey=`uniform vec3 diffuse;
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
}`,ty=`#include <common>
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
}`,ny=`uniform vec3 color;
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
}`,iy=`uniform float rotation;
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
}`,sy=`uniform vec3 diffuse;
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
}`,It={alphahash_fragment:Ax,alphahash_pars_fragment:Ex,alphamap_fragment:Cx,alphamap_pars_fragment:Rx,alphatest_fragment:Ix,alphatest_pars_fragment:Px,aomap_fragment:Lx,aomap_pars_fragment:Nx,batching_pars_vertex:Dx,batching_vertex:Ux,begin_vertex:Ox,beginnormal_vertex:Fx,bsdfs:Bx,iridescence_fragment:zx,bumpmap_pars_fragment:kx,clipping_planes_fragment:Gx,clipping_planes_pars_fragment:Vx,clipping_planes_pars_vertex:Hx,clipping_planes_vertex:Wx,color_fragment:Xx,color_pars_fragment:qx,color_pars_vertex:Kx,color_vertex:Yx,common:Zx,defaultnormal_vertex:$x,displacementmap_pars_vertex:Jx,displacementmap_vertex:jx,emissivemap_fragment:Qx,emissivemap_pars_fragment:e_,colorspace_fragment:t_,colorspace_pars_fragment:n_,envmap_fragment:i_,envmap_common_pars_fragment:s_,envmap_pars_fragment:r_,envmap_pars_vertex:o_,envmap_physical_pars_fragment:x_,envmap_vertex:a_,fog_vertex:c_,fog_pars_vertex:l_,fog_fragment:h_,fog_pars_fragment:u_,gradientmap_pars_fragment:f_,lightmap_pars_fragment:d_,lights_lambert_fragment:p_,lights_lambert_pars_fragment:m_,lights_pars_begin:g_,lights_toon_fragment:__,lights_toon_pars_fragment:v_,lights_phong_fragment:y_,lights_phong_pars_fragment:M_,lights_physical_fragment:S_,lights_physical_pars_fragment:b_,lights_fragment_begin:T_,lights_fragment_maps:w_,lights_fragment_end:A_,lightprobes_pars_fragment:E_,logdepthbuf_fragment:C_,logdepthbuf_pars_fragment:R_,logdepthbuf_pars_vertex:I_,logdepthbuf_vertex:P_,map_fragment:L_,map_pars_fragment:N_,map_particle_fragment:D_,map_particle_pars_fragment:U_,metalnessmap_fragment:O_,metalnessmap_pars_fragment:F_,morphinstance_vertex:B_,morphcolor_vertex:z_,morphnormal_vertex:k_,morphtarget_pars_vertex:G_,morphtarget_vertex:V_,normal_fragment_begin:H_,normal_fragment_maps:W_,normal_pars_fragment:X_,normal_pars_vertex:q_,normal_vertex:K_,normalmap_pars_fragment:Y_,clearcoat_normal_fragment_begin:Z_,clearcoat_normal_fragment_maps:$_,clearcoat_pars_fragment:J_,iridescence_pars_fragment:j_,opaque_fragment:Q_,packing:ev,premultiplied_alpha_fragment:tv,project_vertex:nv,dithering_fragment:iv,dithering_pars_fragment:sv,roughnessmap_fragment:rv,roughnessmap_pars_fragment:ov,shadowmap_pars_fragment:av,shadowmap_pars_vertex:cv,shadowmap_vertex:lv,shadowmask_pars_fragment:hv,skinbase_vertex:uv,skinning_pars_vertex:fv,skinning_vertex:dv,skinnormal_vertex:pv,specularmap_fragment:mv,specularmap_pars_fragment:gv,tonemapping_fragment:xv,tonemapping_pars_fragment:_v,transmission_fragment:vv,transmission_pars_fragment:yv,uv_pars_fragment:Mv,uv_pars_vertex:Sv,uv_vertex:bv,worldpos_vertex:Tv,background_vert:wv,background_frag:Av,backgroundCube_vert:Ev,backgroundCube_frag:Cv,cube_vert:Rv,cube_frag:Iv,depth_vert:Pv,depth_frag:Lv,distance_vert:Nv,distance_frag:Dv,equirect_vert:Uv,equirect_frag:Ov,linedashed_vert:Fv,linedashed_frag:Bv,meshbasic_vert:zv,meshbasic_frag:kv,meshlambert_vert:Gv,meshlambert_frag:Vv,meshmatcap_vert:Hv,meshmatcap_frag:Wv,meshnormal_vert:Xv,meshnormal_frag:qv,meshphong_vert:Kv,meshphong_frag:Yv,meshphysical_vert:Zv,meshphysical_frag:$v,meshtoon_vert:Jv,meshtoon_frag:jv,points_vert:Qv,points_frag:ey,shadow_vert:ty,shadow_frag:ny,sprite_vert:iy,sprite_frag:sy},Ea=class extends xn{constructor(e=1,t={}){super(e,e,t),this.isWebGLCubeRenderTarget=!0;let n={width:e,height:e,depth:1},s=[n,n,n,n,n,n];this.texture=new Xo(s),this._setTextureOptions(t),this.texture.isRenderTargetTexture=!0}fromEquirectangularTexture(e,t){this.texture.type=t.type,this.texture.colorSpace=t.colorSpace,this.texture.generateMipmaps=t.generateMipmaps,this.texture.minFilter=t.minFilter,this.texture.magFilter=t.magFilter;let n={uniforms:{tEquirect:{value:null}},vertexShader:`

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
			`},s=new Wn(5,5,5),r=new bn({name:"CubemapFromEquirect",uniforms:ir(n.uniforms),vertexShader:n.vertexShader,fragmentShader:n.fragmentShader,side:Tn,blending:er});r.uniforms.tEquirect.value=t;let o=new vt(s,r),a=t.minFilter;return t.minFilter===zi&&(t.minFilter=mn),new Jr(1,10,this).update(e,o),t.minFilter=a,o.geometry.dispose(),o.material.dispose(),this}clear(e,t=!0,n=!0,s=!0){let r=e.getRenderTarget();for(let o=0;o<6;o++)e.setRenderTarget(this,o),e.clear(t,n,s);e.setRenderTarget(r)}},Xl=class{constructor(e,t){this._renderer=e,this._name=t,this._cubeCamera=new Jr(1,10,null),this._boxMesh=new vt(new Wn(5,5,5),null),this._cubemapMaterial=null,this._equirectMaterial=null}fromTexture(e,t){let n;return e.mapping===ms||e.mapping===Cs?(this._cubemapMaterial===null&&(this._cubemapMaterial=am(this._name)),n=this._cubemapMaterial,n.uniforms.flipEnvMap.value=e.isRenderTargetTexture===!1?-1:1):(this._equirectMaterial===null&&(this._equirectMaterial=om(this._name)),n=this._equirectMaterial),n.uniforms.envMap.value=e,this.render(t,0,n),t}render(e,t,n){let s=this._boxMesh,r=this._cubeCamera;s.material=n,r.renderTarget=e,r.activeMipmapLevel=t;let o=e.width>>t;e.viewport.set(0,0,o,o),r.update(this._renderer,s),e.viewport.set(0,0,e.width,e.height)}compileCubemapShader(){this._cubemapMaterial===null&&(this._cubemapMaterial=am(this._name),this._compileMaterial(this._cubemapMaterial))}compileEquirectangularShader(){this._equirectMaterial===null&&(this._equirectMaterial=om(this._name),this._compileMaterial(this._equirectMaterial))}dispose(){this._cubemapMaterial!==null&&this._cubemapMaterial.dispose(),this._equirectMaterial!==null&&this._equirectMaterial.dispose(),this._boxMesh.geometry.dispose()}_compileMaterial(e){this._boxMesh.material=e,this._renderer.compile(this._boxMesh,this._cubeCamera.children[0])}};function ql(i,e,t){return new Ea(i,{minFilter:zi,generateMipmaps:e,type:ti,colorSpace:Hn,depthBuffer:t})}function ro(i,e,t){return new bn({name:i,uniforms:e,vertexShader:It.cube_vert,fragmentShader:t,side:Tn,blending:er,depthTest:!1,depthWrite:!1})}function om(i){return ro(i+"EquirectangularToCubemap",{envMap:{value:null}},`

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
	`)}function am(i){return ro(i+"CubemapToCubemap",{envMap:{value:null},flipEnvMap:{value:-1}},`

		varying vec3 vWorldDirection;

		uniform samplerCube envMap;
		uniform float flipEnvMap;

		void main() {

			gl_FragColor = vec4( textureLod( envMap, vec3( flipEnvMap * vWorldDirection.x, vWorldDirection.yz ), 0.0 ).rgb, 1.0 );

		}
	`)}var ry=256,cm=256,oy=512,Qu=class{constructor(e){this._cubeMapGenerator=new Xl(e,"BackgroundBlur"),this._sourceTarget=null,this._blurMaterial=null}fromTexture(e,t,n=null){let s=t*9-1,r=(s<0?Math.max(s+1,0):Math.pow(2,s))/64,o=Math.min(Math.max(Ta(6/r),16),ry),a=Math.min(2*o,cm),c=2/a,l=2/o,h=Math.max(Math.sqrt(Math.max(r*r-l*l/3-c*c/6,0)),.25*l);n!==null&&n.width!==o&&(n.dispose(),n=null),n===null&&(n=ql(o,!1,!1),n.texture.minFilter=mn);let f=this._getSourceTarget(e);this._blurMaterial===null&&(this._blurMaterial=ay());let u=this._blurMaterial.uniforms;return u.envMap.value=f.texture,u.falloff.value=-.5/(h*h),u.level.value=Math.log2(f.width/a),u.sourceSize.value=a,u.radius.value=o>16?Math.ceil(4*h/c):0,this._cubeMapGenerator.render(n,0,this._blurMaterial),n}dispose(){this._sourceTarget!==null&&this._sourceTarget.dispose(),this._blurMaterial!==null&&this._blurMaterial.dispose(),this._cubeMapGenerator.dispose()}_getSourceTarget(e){let t=e.image,s=e.mapping===ms||e.mapping===Cs?t[0].width||t[0].image.width:t.width/8,r=Math.min(Math.max(Ta(s),cm),oy);return this._sourceTarget!==null&&this._sourceTarget.width!==r&&(this._sourceTarget.dispose(),this._sourceTarget=null),this._sourceTarget===null&&(this._sourceTarget=ql(r,!0,!1)),this._cubeMapGenerator.fromTexture(e,this._sourceTarget),this._sourceTarget}};function ay(){return ro("BackgroundBlur",{envMap:{value:null},falloff:{value:0},level:{value:0},sourceSize:{value:0},radius:{value:0}},`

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
	`)}var We={common:{diffuse:{value:new ot(16777215)},opacity:{value:1},map:{value:null},mapTransform:{value:new Tt},alphaMap:{value:null},alphaMapTransform:{value:new Tt},alphaTest:{value:0}},specularmap:{specularMap:{value:null},specularMapTransform:{value:new Tt}},envmap:{envMap:{value:null},envMapRotation:{value:new Tt},reflectivity:{value:1},ior:{value:1.5},refractionRatio:{value:.98},dfgLUT:{value:null}},aomap:{aoMap:{value:null},aoMapIntensity:{value:1},aoMapTransform:{value:new Tt}},lightmap:{lightMap:{value:null},lightMapIntensity:{value:1},lightMapTransform:{value:new Tt}},bumpmap:{bumpMap:{value:null},bumpMapTransform:{value:new Tt},bumpScale:{value:1}},normalmap:{normalMap:{value:null},normalMapTransform:{value:new Tt},normalScale:{value:new ye(1,1)}},displacementmap:{displacementMap:{value:null},displacementMapTransform:{value:new Tt},displacementScale:{value:1},displacementBias:{value:0}},emissivemap:{emissiveMap:{value:null},emissiveMapTransform:{value:new Tt}},metalnessmap:{metalnessMap:{value:null},metalnessMapTransform:{value:new Tt}},roughnessmap:{roughnessMap:{value:null},roughnessMapTransform:{value:new Tt}},gradientmap:{gradientMap:{value:null}},fog:{fogDensity:{value:25e-5},fogNear:{value:1},fogFar:{value:2e3},fogColor:{value:new ot(16777215)}},lights:{ambientLightColor:{value:[]},sunLights:{value:[],properties:{direction:{},color:{}}},sunLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},sunShadowMatrix:{value:[]},sunShadowCascade:{value:[]},directionalLights:{value:[],properties:{direction:{},color:{}}},directionalLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},directionalShadowMatrix:{value:[]},spotLights:{value:[],properties:{color:{},position:{},direction:{},distance:{},coneCos:{},penumbraCos:{},decay:{}}},spotLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},spotLightMap:{value:[]},spotLightMatrix:{value:[]},pointLights:{value:[],properties:{color:{},position:{},decay:{},distance:{}}},pointLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{},shadowCameraNear:{},shadowCameraFar:{}}},pointShadowMatrix:{value:[]},hemisphereLights:{value:[],properties:{direction:{},skyColor:{},groundColor:{}}},rectAreaLights:{value:[],properties:{color:{},position:{},width:{},height:{}}},ltc_1:{value:null},ltc_2:{value:null},probesSH:{value:[]},probesMin:{value:[]},probesMax:{value:[]},probesResolution:{value:[]},probesIntensity:{value:[]}},points:{diffuse:{value:new ot(16777215)},opacity:{value:1},size:{value:1},scale:{value:1},map:{value:null},alphaMap:{value:null},alphaMapTransform:{value:new Tt},alphaTest:{value:0},uvTransform:{value:new Tt}},sprite:{diffuse:{value:new ot(16777215)},opacity:{value:1},center:{value:new ye(.5,.5)},rotation:{value:0},map:{value:null},mapTransform:{value:new Tt},alphaMap:{value:null},alphaMapTransform:{value:new Tt},alphaTest:{value:0}}},Vi={basic:{uniforms:Bn([We.common,We.specularmap,We.envmap,We.aomap,We.lightmap,We.fog]),vertexShader:It.meshbasic_vert,fragmentShader:It.meshbasic_frag},lambert:{uniforms:Bn([We.common,We.specularmap,We.envmap,We.aomap,We.lightmap,We.emissivemap,We.bumpmap,We.normalmap,We.displacementmap,We.fog,We.lights,{emissive:{value:new ot(0)},envMapIntensity:{value:1}}]),vertexShader:It.meshlambert_vert,fragmentShader:It.meshlambert_frag},phong:{uniforms:Bn([We.common,We.specularmap,We.envmap,We.aomap,We.lightmap,We.emissivemap,We.bumpmap,We.normalmap,We.displacementmap,We.fog,We.lights,{emissive:{value:new ot(0)},specular:{value:new ot(1118481)},shininess:{value:30},envMapIntensity:{value:1}}]),vertexShader:It.meshphong_vert,fragmentShader:It.meshphong_frag},standard:{uniforms:Bn([We.common,We.envmap,We.aomap,We.lightmap,We.emissivemap,We.bumpmap,We.normalmap,We.displacementmap,We.roughnessmap,We.metalnessmap,We.fog,We.lights,{emissive:{value:new ot(0)},roughness:{value:1},metalness:{value:0},envMapIntensity:{value:1}}]),vertexShader:It.meshphysical_vert,fragmentShader:It.meshphysical_frag},toon:{uniforms:Bn([We.common,We.aomap,We.lightmap,We.emissivemap,We.bumpmap,We.normalmap,We.displacementmap,We.gradientmap,We.fog,We.lights,{emissive:{value:new ot(0)}}]),vertexShader:It.meshtoon_vert,fragmentShader:It.meshtoon_frag},matcap:{uniforms:Bn([We.common,We.bumpmap,We.normalmap,We.displacementmap,We.fog,{matcap:{value:null}}]),vertexShader:It.meshmatcap_vert,fragmentShader:It.meshmatcap_frag},points:{uniforms:Bn([We.points,We.fog]),vertexShader:It.points_vert,fragmentShader:It.points_frag},dashed:{uniforms:Bn([We.common,We.fog,{scale:{value:1},dashSize:{value:1},totalSize:{value:2}}]),vertexShader:It.linedashed_vert,fragmentShader:It.linedashed_frag},depth:{uniforms:Bn([We.common,We.displacementmap]),vertexShader:It.depth_vert,fragmentShader:It.depth_frag},normal:{uniforms:Bn([We.common,We.bumpmap,We.normalmap,We.displacementmap,{opacity:{value:1}}]),vertexShader:It.meshnormal_vert,fragmentShader:It.meshnormal_frag},sprite:{uniforms:Bn([We.sprite,We.fog]),vertexShader:It.sprite_vert,fragmentShader:It.sprite_frag},background:{uniforms:{uvTransform:{value:new Tt},t2D:{value:null},backgroundIntensity:{value:1}},vertexShader:It.background_vert,fragmentShader:It.background_frag},backgroundCube:{uniforms:{envMap:{value:null},backgroundBlurriness:{value:0},backgroundIntensity:{value:1},backgroundRotation:{value:new Tt}},vertexShader:It.backgroundCube_vert,fragmentShader:It.backgroundCube_frag},cube:{uniforms:{tCube:{value:null},tFlip:{value:-1},opacity:{value:1}},vertexShader:It.cube_vert,fragmentShader:It.cube_frag},equirect:{uniforms:{tEquirect:{value:null}},vertexShader:It.equirect_vert,fragmentShader:It.equirect_frag},distance:{uniforms:Bn([We.common,We.displacementmap,{referencePosition:{value:new P},nearDistance:{value:1},farDistance:{value:1e3}}]),vertexShader:It.distance_vert,fragmentShader:It.distance_frag},shadow:{uniforms:Bn([We.lights,We.fog,{color:{value:new ot(0)},opacity:{value:1}}]),vertexShader:It.shadow_vert,fragmentShader:It.shadow_frag}};Vi.physical={uniforms:Bn([Vi.standard.uniforms,{clearcoat:{value:0},clearcoatMap:{value:null},clearcoatMapTransform:{value:new Tt},clearcoatNormalMap:{value:null},clearcoatNormalMapTransform:{value:new Tt},clearcoatNormalScale:{value:new ye(1,1)},clearcoatRoughness:{value:0},clearcoatRoughnessMap:{value:null},clearcoatRoughnessMapTransform:{value:new Tt},diffuseRoughness:{value:0},diffuseRoughnessMap:{value:null},diffuseRoughnessMapTransform:{value:new Tt},dispersion:{value:0},retroreflectivity:{value:0},iridescence:{value:0},iridescenceMap:{value:null},iridescenceMapTransform:{value:new Tt},iridescenceIOR:{value:1.3},iridescenceThicknessMinimum:{value:100},iridescenceThicknessMaximum:{value:400},iridescenceThicknessMap:{value:null},iridescenceThicknessMapTransform:{value:new Tt},sheen:{value:0},sheenColor:{value:new ot(0)},sheenColorMap:{value:null},sheenColorMapTransform:{value:new Tt},sheenRoughness:{value:1},sheenRoughnessMap:{value:null},sheenRoughnessMapTransform:{value:new Tt},transmission:{value:0},transmissionMap:{value:null},transmissionMapTransform:{value:new Tt},transmissionSamplerSize:{value:new ye},transmissionSamplerMap:{value:null},thickness:{value:0},thicknessMap:{value:null},thicknessMapTransform:{value:new Tt},attenuationDistance:{value:0},attenuationColor:{value:new ot(0)},specularColor:{value:new ot(1,1,1)},specularColorMap:{value:null},specularColorMapTransform:{value:new Tt},specularIntensity:{value:1},specularIntensityMap:{value:null},specularIntensityMapTransform:{value:new Tt},anisotropyVector:{value:new ye},anisotropyMap:{value:null},anisotropyMapTransform:{value:new Tt}}]),vertexShader:It.meshphysical_vert,fragmentShader:It.meshphysical_frag};var Hl={r:0,b:0,g:0},cy=new rt,Cm=new Tt;Cm.set(-1,0,0,0,1,0,0,0,1);function ly(i,e,t,n,s,r){let o=new ot(0),a=s===!0?0:1,c,l,h=null,f=0,u=null,d=new WeakMap,p=null;function _(A){let S=A.isScene===!0?A.background:null;if(S&&S.isTexture){let x=S.mapping;(x===ms||x===Cs||x===pa||x===ma)&&A.backgroundBlurriness>0&&S.isPMREMTexture===!1?S=g(A):S=e.get(S)}return S}function g(A){let S=A.background,x=d.get(A);x===void 0&&(x={texture:null,version:0,blurriness:0,renderTarget:null,onTextureDispose:function(){x.texture.removeEventListener("dispose",x.onTextureDispose),x.texture=null,x.renderTarget.dispose(),x.renderTarget=null}},d.set(A,x));let b=A.backgroundBlurriness;if(x.texture!==S||x.version!==S.pmremVersion||x.blurriness!==b){let I=S.image;if(!(I&&(S.isCubeTexture===!0?I.length===6&&I.includes(void 0)===!1:I.height>0)))return null;p===null&&(p=new Qu(i)),x.renderTarget=p.fromTexture(S,b,x.renderTarget),x.texture!==S&&(x.texture!==null&&x.texture.removeEventListener("dispose",x.onTextureDispose),S.addEventListener("dispose",x.onTextureDispose),x.texture=S),x.version=S.pmremVersion,x.blurriness=b}return x.renderTarget.texture}function m(A){let S=!1,x=_(A);x===null?M(o,a):x&&x.isColor&&(M(x,1),S=!0);let b=i.xr.getEnvironmentBlendMode();b==="additive"?t.buffers.color.setClear(0,0,0,1,r):b==="alpha-blend"&&t.buffers.color.setClear(0,0,0,0,r),(i.autoClear||S)&&(t.buffers.depth.setTest(!0),t.buffers.depth.setMask(!0),t.buffers.color.setMask(!0),i.clear(i.autoClearColor,i.autoClearDepth,i.autoClearStencil))}function v(A,S){let x=_(S);x&&x.isCubeTexture?(l===void 0&&(l=new vt(new Wn(1,1,1),new bn({name:"BackgroundCubeMaterial",uniforms:ir(Vi.backgroundCube.uniforms),vertexShader:Vi.backgroundCube.vertexShader,fragmentShader:Vi.backgroundCube.fragmentShader,side:Tn,depthTest:!1,depthWrite:!1,fog:!1,allowOverride:!1})),l.geometry.deleteAttribute("normal"),l.geometry.deleteAttribute("uv"),l.onBeforeRender=function(b,I,R){this.matrixWorld.copyPosition(R.matrixWorld)},Object.defineProperty(l.material,"envMap",{get:function(){return this.uniforms.envMap.value}}),n.update(l)),l.material.uniforms.envMap.value=x,l.material.uniforms.backgroundBlurriness.value=S.backgroundBlurriness,l.material.uniforms.backgroundIntensity.value=S.backgroundIntensity,l.material.uniforms.backgroundRotation.value.setFromMatrix4(cy.makeRotationFromEuler(S.backgroundRotation)).transpose(),x.isRenderTargetTexture===!1&&l.material.uniforms.backgroundRotation.value.premultiply(Cm),l.material.toneMapped=Dt.getTransfer(x.colorSpace)!==Kt,(h!==x||f!==x.version||u!==i.toneMapping)&&(l.material.needsUpdate=!0,h=x,f=x.version,u=i.toneMapping),l.layers.enableAll(),A.unshift(l,l.geometry,l.material,0,0,null)):x&&x.isTexture&&(c===void 0&&(c=new vt(new $s(2,2),new bn({name:"BackgroundMaterial",uniforms:ir(Vi.background.uniforms),vertexShader:Vi.background.vertexShader,fragmentShader:Vi.background.fragmentShader,side:Bi,depthTest:!1,depthWrite:!1,fog:!1,allowOverride:!1})),c.geometry.deleteAttribute("normal"),Object.defineProperty(c.material,"map",{get:function(){return this.uniforms.t2D.value}}),n.update(c)),c.material.uniforms.t2D.value=x,c.material.uniforms.backgroundIntensity.value=S.backgroundIntensity,c.material.toneMapped=Dt.getTransfer(x.colorSpace)!==Kt,x.matrixAutoUpdate===!0&&x.updateMatrix(),c.material.uniforms.uvTransform.value.copy(x.matrix),(h!==x||f!==x.version||u!==i.toneMapping)&&(c.material.needsUpdate=!0,h=x,f=x.version,u=i.toneMapping),c.layers.enableAll(),A.unshift(c,c.geometry,c.material,0,0,null))}function M(A,S){A.getRGB(Hl,Ku(i)),t.buffers.color.setClear(Hl.r,Hl.g,Hl.b,S,r)}function y(){l!==void 0&&(l.geometry.dispose(),l.material.dispose(),l=void 0),c!==void 0&&(c.geometry.dispose(),c.material.dispose(),c=void 0),d=new WeakMap,p!==null&&(p.dispose(),p=null)}return{getClearColor:function(){return o},setClearColor:function(A,S=1){o.set(A),a=S,M(o,a)},getClearAlpha:function(){return a},setClearAlpha:function(A){a=A,M(o,a)},render:m,addToRenderList:v,dispose:y}}function hy(i,e){let t=i.getParameter(i.MAX_VERTEX_ATTRIBS),n={},s=u(null),r=s,o=!1;function a(L,B,U,G,W){let Q=!1,k=f(L,G,U,B);r!==k&&(r=k,l(r.object)),Q=d(L,G,U,W),Q&&p(L,G,U,W),W!==null&&e.update(W,i.ELEMENT_ARRAY_BUFFER),(Q||o)&&(o=!1,y(L,B,U,G),W!==null&&i.bindBuffer(i.ELEMENT_ARRAY_BUFFER,e.get(W).buffer))}function c(){return i.createVertexArray()}function l(L){return i.bindVertexArray(L)}function h(L){return i.deleteVertexArray(L)}function f(L,B,U,G){let W=G.wireframe===!0,Q=n[B.id];Q===void 0&&(Q={},n[B.id]=Q);let k=L.isInstancedMesh===!0?L.id:0,J=Q[k];J===void 0&&(J={},Q[k]=J);let j=J[U.id];j===void 0&&(j={},J[U.id]=j);let re=j[W];return re===void 0&&(re=u(c()),j[W]=re),re}function u(L){let B=[],U=[],G=[];for(let W=0;W<t;W++)B[W]=0,U[W]=0,G[W]=0;return{geometry:null,program:null,wireframe:!1,newAttributes:B,enabledAttributes:U,attributeDivisors:G,object:L,attributes:{},index:null}}function d(L,B,U,G){let W=r.attributes,Q=B.attributes,k=0,J=U.getAttributes();for(let j in J)if(J[j].location>=0){let Z=W[j],he=Q[j];if(he===void 0&&(j==="instanceMatrix"&&L.instanceMatrix&&(he=L.instanceMatrix),j==="instanceColor"&&L.instanceColor&&(he=L.instanceColor)),Z===void 0||Z.attribute!==he||he&&Z.data!==he.data)return!0;k++}return r.attributesNum!==k||r.index!==G}function p(L,B,U,G){let W={},Q=B.attributes,k=0,J=U.getAttributes();for(let j in J)if(J[j].location>=0){let Z=Q[j];Z===void 0&&(j==="instanceMatrix"&&L.instanceMatrix&&(Z=L.instanceMatrix),j==="instanceColor"&&L.instanceColor&&(Z=L.instanceColor));let he={};he.attribute=Z,Z&&Z.data&&(he.data=Z.data),W[j]=he,k++}r.attributes=W,r.attributesNum=k,r.index=G}function _(){let L=r.newAttributes;for(let B=0,U=L.length;B<U;B++)L[B]=0}function g(L){m(L,0)}function m(L,B){let U=r.newAttributes,G=r.enabledAttributes,W=r.attributeDivisors;U[L]=1,G[L]===0&&(i.enableVertexAttribArray(L),G[L]=1),W[L]!==B&&(i.vertexAttribDivisor(L,B),W[L]=B)}function v(){let L=r.newAttributes,B=r.enabledAttributes;for(let U=0,G=B.length;U<G;U++)B[U]!==L[U]&&(i.disableVertexAttribArray(U),B[U]=0)}function M(L,B,U,G,W,Q,k){k===!0?i.vertexAttribIPointer(L,B,U,W,Q):i.vertexAttribPointer(L,B,U,G,W,Q)}function y(L,B,U,G){_();let W=G.attributes,Q=U.getAttributes(),k=B.defaultAttributeValues;for(let J in Q){let j=Q[J];if(j.location>=0){let re=W[J];if(re===void 0&&(J==="instanceMatrix"&&L.instanceMatrix&&(re=L.instanceMatrix),J==="instanceColor"&&L.instanceColor&&(re=L.instanceColor)),re!==void 0){let Z=re.normalized,he=re.itemSize,Re=e.get(re);if(Re===void 0)continue;let V=Re.buffer,ue=Re.type,we=Re.bytesPerElement,pe=ue===i.INT||ue===i.UNSIGNED_INT||re.gpuType===il;if(re.isInterleavedBufferAttribute){let _e=re.data,ge=_e.isInterleavedBuffer===!0?_e.stride:_e.itemSize,wt=re.offset;if(_e.isInstancedInterleavedBuffer||_e.isInstancedBufferAttribute){for(let Ve=0;Ve<j.locationSize;Ve++)m(j.location+Ve,_e.meshPerAttribute);L.isInstancedMesh!==!0&&G._maxInstanceCount===void 0&&(G._maxInstanceCount=_e.meshPerAttribute*_e.count)}else for(let Ve=0;Ve<j.locationSize;Ve++)g(j.location+Ve);i.bindBuffer(i.ARRAY_BUFFER,V);for(let Ve=0;Ve<j.locationSize;Ve++)M(j.location+Ve,he/j.locationSize,ue,Z,ge*we,(wt+he/j.locationSize*Ve)*we,pe)}else{if(re.isInstancedBufferAttribute){for(let _e=0;_e<j.locationSize;_e++)m(j.location+_e,re.meshPerAttribute);L.isInstancedMesh!==!0&&G._maxInstanceCount===void 0&&(G._maxInstanceCount=re.meshPerAttribute*re.count)}else for(let _e=0;_e<j.locationSize;_e++)g(j.location+_e);i.bindBuffer(i.ARRAY_BUFFER,V);for(let _e=0;_e<j.locationSize;_e++)M(j.location+_e,he/j.locationSize,ue,Z,he*we,he/j.locationSize*_e*we,pe)}}else if(k!==void 0){let Z=k[J];if(Z!==void 0)switch(Z.length){case 2:i.vertexAttrib2fv(j.location,Z);break;case 3:i.vertexAttrib3fv(j.location,Z);break;case 4:i.vertexAttrib4fv(j.location,Z);break;default:i.vertexAttrib1fv(j.location,Z)}}}}v()}function A(){I();for(let L in n){let B=n[L];for(let U in B){let G=B[U];for(let W in G){let Q=G[W];for(let k in Q)h(Q[k].object),delete Q[k];delete G[W]}}delete n[L]}}function S(L){if(n[L.id]===void 0)return;let B=n[L.id];for(let U in B){let G=B[U];for(let W in G){let Q=G[W];for(let k in Q)h(Q[k].object),delete Q[k];delete G[W]}}delete n[L.id]}function x(L){for(let B in n){let U=n[B];for(let G in U){let W=U[G];if(W[L.id]===void 0)continue;let Q=W[L.id];for(let k in Q)h(Q[k].object),delete Q[k];delete W[L.id]}}}function b(L){for(let B in n){let U=n[B],G=L.isInstancedMesh===!0?L.id:0,W=U[G];if(W!==void 0){for(let Q in W){let k=W[Q];for(let J in k)h(k[J].object),delete k[J];delete W[Q]}delete U[G],Object.keys(U).length===0&&delete n[B]}}}function I(){R(),o=!0,r!==s&&(r=s,l(r.object))}function R(){s.geometry=null,s.program=null,s.wireframe=!1}return{setup:a,reset:I,resetDefaultState:R,dispose:A,releaseStatesOfGeometry:S,releaseStatesOfObject:b,releaseStatesOfProgram:x,initAttributes:_,enableAttribute:g,disableUnusedAttributes:v}}function uy(i,e,t){let n;function s(c){n=c}function r(c,l){i.drawArrays(n,c,l),t.update(l,n,1)}function o(c,l,h){h!==0&&(i.drawArraysInstanced(n,c,l,h),t.update(l,n,h))}function a(c,l,h){if(h===0)return;e.get("WEBGL_multi_draw").multiDrawArraysWEBGL(n,c,0,l,0,h);let u=0;for(let d=0;d<h;d++)u+=l[d];t.update(u,n,1)}this.setMode=s,this.render=r,this.renderInstances=o,this.renderMultiDraw=a}function fy(i,e,t,n){let s;function r(){if(s!==void 0)return s;if(e.has("EXT_texture_filter_anisotropic")===!0){let x=e.get("EXT_texture_filter_anisotropic");s=i.getParameter(x.MAX_TEXTURE_MAX_ANISOTROPY_EXT)}else s=0;return s}function o(x){return!(x!==hi&&n.convert(x)!==i.getParameter(i.IMPLEMENTATION_COLOR_READ_FORMAT))}function a(x){let b=x===ti&&(e.has("EXT_color_buffer_half_float")||e.has("EXT_color_buffer_float"));return!(x!==$n&&x!==wn&&!b&&n.convert(x)!==i.getParameter(i.IMPLEMENTATION_COLOR_READ_TYPE))}function c(x){if(x==="highp"){if(i.getShaderPrecisionFormat(i.VERTEX_SHADER,i.HIGH_FLOAT).precision>0&&i.getShaderPrecisionFormat(i.FRAGMENT_SHADER,i.HIGH_FLOAT).precision>0)return"highp";x="mediump"}return x==="mediump"&&i.getShaderPrecisionFormat(i.VERTEX_SHADER,i.MEDIUM_FLOAT).precision>0&&i.getShaderPrecisionFormat(i.FRAGMENT_SHADER,i.MEDIUM_FLOAT).precision>0?"mediump":"lowp"}let l=t.precision!==void 0?t.precision:"highp",h=c(l);h!==l&&(ut("WebGLRenderer:",l,"not supported, using",h,"instead."),l=h);let f=t.reversedDepthBuffer===!0&&e.has("EXT_clip_control"),u=t.logarithmicDepthBuffer===!0&&f===!1;t.reversedDepthBuffer===!0&&f===!1&&ut("WebGLRenderer: Unable to use reversed depth buffer due to missing EXT_clip_control extension. Fallback to default depth buffer."),t.logarithmicDepthBuffer===!0&&f===!0&&ut("WebGLRenderer: Logarithmic depth buffer is ignored when reversed depth buffer is enabled.");let d=i.getParameter(i.MAX_TEXTURE_IMAGE_UNITS),p=i.getParameter(i.MAX_VERTEX_TEXTURE_IMAGE_UNITS),_=i.getParameter(i.MAX_TEXTURE_SIZE),g=i.getParameter(i.MAX_CUBE_MAP_TEXTURE_SIZE),m=i.getParameter(i.MAX_VERTEX_ATTRIBS),v=i.getParameter(i.MAX_VERTEX_UNIFORM_VECTORS),M=i.getParameter(i.MAX_VARYING_VECTORS),y=i.getParameter(i.MAX_FRAGMENT_UNIFORM_VECTORS),A=i.getParameter(i.MAX_SAMPLES),S=i.getParameter(i.SAMPLES);return{isWebGL2:!0,getMaxAnisotropy:r,getMaxPrecision:c,textureFormatReadable:o,textureTypeReadable:a,precision:l,logarithmicDepthBuffer:u,reversedDepthBuffer:f,maxTextures:d,maxVertexTextures:p,maxTextureSize:_,maxCubemapSize:g,maxAttributes:m,maxVertexUniforms:v,maxVaryings:M,maxFragmentUniforms:y,maxSamples:A,samples:S}}function dy(i){let e=this,t=null,n=0,s=!1,r=!1,o=new vi,a=new Tt,c={value:null,needsUpdate:!1};this.uniform=c,this.numPlanes=0,this.numIntersection=0,this.init=function(f,u){let d=f.length!==0||u||n!==0||s;return s=u,n=f.length,d},this.beginShadows=function(){r=!0,h(null)},this.endShadows=function(){r=!1},this.setGlobalState=function(f,u){t=h(f,u,0)},this.setState=function(f,u,d){let p=f.clippingPlanes,_=f.clipIntersection,g=f.clipShadows,m=i.get(f);if(!s||p===null||p.length===0||r&&!g)r?h(null):l();else{let v=r?0:n,M=v*4,y=m.clippingState||null;c.value=y,y=h(p,u,M,d);for(let A=0;A!==M;++A)y[A]=t[A];m.clippingState=y,this.numIntersection=_?this.numPlanes:0,this.numPlanes+=v}};function l(){c.value!==t&&(c.value=t,c.needsUpdate=n>0),e.numPlanes=n,e.numIntersection=0}function h(f,u,d,p){let _=f!==null?f.length:0,g=null;if(_!==0){if(g=c.value,p!==!0||g===null){let m=d+_*4,v=u.matrixWorldInverse;a.getNormalMatrix(v),(g===null||g.length<m)&&(g=new Float32Array(m));for(let M=0,y=d;M!==_;++M,y+=4)o.copy(f[M]).applyMatrix4(v,a),o.normal.toArray(g,y),g[y+3]=o.constant}c.value=g,c.needsUpdate=!0}return e.numPlanes=_,e.numIntersection=0,g}}var lm=256,py=3,my=20,Rm=256,Im=16,gy=3,xy=new P,_y=new ot,so=class i{constructor(e){this._renderer=e,this._cubeSize=0,this._sourceTarget=null,this._cubeMapGenerator=new Xl(e,"PMREM"),this._blurMaterial=null,this._ggxMaterial=null,this._integrationMaterial=null}fromScene(e,t=0,n=.1,s=100,r={}){let{size:o=256,position:a=xy}=r,c=this._renderer;this._setSize(o);let l=this._allocateTarget(),h=this._getSourceTarget(!0);t>0&&(h.texture.mipmapsAutoUpdate=!1);let f=c.autoClear,u=c.autoClearColor,d=c.autoClearDepth,p=c.autoClearStencil,_=e.background;c.autoClear=!0,c.autoClearColor=!0,c.autoClearDepth=!0,c.autoClearStencil=!0,_===null&&(e.background=c.getClearColor(_y));let g=new Jr(n,s,h);return g.position.copy(a),g.update(c,e),c.autoClear=f,c.autoClearColor=u,c.autoClearDepth=d,c.autoClearStencil=p,e.background=_,t>0&&(h.texture.mipmapsAutoUpdate=!0,this._blur(l,t)),this._applyPMREM(l),l}fromEquirectangular(e,t=null){return this._fromTexture(e,t)}fromCubemap(e,t=null){return this._fromTexture(e,t)}compileCubemapShader(){this._cubeMapGenerator.compileCubemapShader()}compileEquirectangularShader(){this._cubeMapGenerator.compileEquirectangularShader()}dispose(){this._sourceTarget!==null&&this._sourceTarget.dispose(),this._blurMaterial!==null&&this._blurMaterial.dispose(),this._ggxMaterial!==null&&this._ggxMaterial.dispose(),this._integrationMaterial!==null&&this._integrationMaterial.dispose(),this._cubeMapGenerator.dispose()}static lodToRoughness(e,t){return t>0?1-Math.sqrt(1-e/t):0}_setSize(e){this._cubeSize=Math.max(lm,Ta(e))}_fromTexture(e,t){e.mapping===ms||e.mapping===Cs?this._setSize(e.image.length===0?lm:e.image[0].width||e.image[0].image.width):this._setSize(e.image.width/4);let n=t||this._allocateTarget();return this._cubeMapGenerator.fromTexture(e,this._getSourceTarget()),this._applyPMREM(n),n}_allocateTarget(){let e=this._cubeSize,t=ql(e,!1,!1),n=Math.log2(e)-py;for(let s=0;s<=n;s++)t.texture.mipmaps.push({width:e>>s,height:e>>s});return t.texture.name="PMREM",t.texture.isPMREMTexture=!0,t}_getSourceTarget(e=!1){let t=this._cubeSize,n=this._sourceTarget;return(n===null||n.width!==t||e&&n.depthBuffer===!1)&&(n!==null&&n.dispose(),this._sourceTarget=ql(t,!0,e)),this._sourceTarget}_applyPMREM(e){this._ggxMaterial===null&&(this._ggxMaterial=vy(),this._integrationMaterial=yy());let t=this._cubeSize,n=e.texture.mipmaps.length-1,s=this._ggxMaterial.uniforms;s.envMap.value=this._sourceTarget.texture;let r=this._integrationMaterial.uniforms;r.envMap.value=this._sourceTarget.texture,r.sourceLod.value=Math.log2(t/Im);for(let o=0;o<=n;o++){let a=i.lodToRoughness(o,n);if(o>n-gy)r.roughness.value=a,this._cubeMapGenerator.render(e,o,this._integrationMaterial);else{let c=a>0?Math.log2(t)+.5*Math.log2(6/(Rm*Math.pow(a,4)))+.5:0;s.roughness.value=a,s.lodBias.value=c,this._cubeMapGenerator.render(e,o,this._ggxMaterial)}}}_blur(e,t){this._blurMaterial===null&&(this._blurMaterial=My());let n=this._blurMaterial,s=n.uniforms,r=this._sourceTarget;s.sigma.value=Math.min(t,Math.PI)/Math.SQRT2,s.envMap.value=r.texture,this._cubeMapGenerator.render(e,0,n),s.envMap.value=e.texture,this._cubeMapGenerator.render(r,0,n)}};function vy(){return ro("PMREMGGXConvolution",{envMap:{value:null},roughness:{value:0},lodBias:{value:0}},`

		#define GGX_SAMPLES ${Rm}u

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
	`)}function yy(){return ro("PMREMGGXIntegration",{envMap:{value:null},roughness:{value:0},sourceLod:{value:0},sourceSize:{value:Im}},`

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
	`)}function My(){return ro("PMREMSphericalGaussianBlur",{envMap:{value:null},sigma:{value:0}},`

		#define SAMPLES ${my}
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
	`)}function Sy(i){let e=new WeakMap,t=new WeakMap,n=null;function s(u,d=!1){return u==null?null:d?o(u):r(u)}function r(u){if(u&&u.isTexture){let d=u.mapping;if(d===pa||d===ma)if(e.has(u)){let p=e.get(u).texture;return a(p,u.mapping)}else{let p=u.image;if(p&&p.height>0){let _=new Ea(p.height);return _.fromEquirectangularTexture(i,u),e.set(u,_),u.addEventListener("dispose",l),a(_.texture,u.mapping)}else return null}}return u}function o(u){if(u&&u.isTexture&&u.isPMREMTexture!==!0){let d=u.mapping,p=d===pa||d===ma,_=d===ms||d===Cs;if(p||_){let g=t.get(u),m=g!==void 0?g.texture.pmremVersion:0;if(u.isRenderTargetTexture&&u.pmremVersion!==m)return n===null&&(n=new so(i)),g=p?n.fromEquirectangular(u,g):n.fromCubemap(u,g),g.texture.pmremVersion=u.pmremVersion,t.set(u,g),g.texture;if(g!==void 0)return g.texture;{let v=u.image;return p&&v&&v.height>0||_&&v&&c(v)?(n===null&&(n=new so(i)),g=p?n.fromEquirectangular(u):n.fromCubemap(u),g.texture.pmremVersion=u.pmremVersion,t.set(u,g),u.addEventListener("dispose",h),g.texture):null}}}return u}function a(u,d){return d===pa?u.mapping=ms:d===ma&&(u.mapping=Cs),u}function c(u){let d=0,p=6;for(let _=0;_<p;_++)u[_]!==void 0&&d++;return d===p}function l(u){let d=u.target;d.removeEventListener("dispose",l);let p=e.get(d);p!==void 0&&(e.delete(d),p.dispose())}function h(u){let d=u.target;d.removeEventListener("dispose",h);let p=t.get(d);p!==void 0&&(t.delete(d),p.dispose())}function f(){e=new WeakMap,t=new WeakMap,n!==null&&(n.dispose(),n=null)}return{get:s,dispose:f}}function by(i){let e={};function t(n){if(e[n]!==void 0)return e[n];let s=i.getExtension(n);return e[n]=s,s}return{has:function(n){return t(n)!==null},init:function(){t("EXT_color_buffer_float"),t("WEBGL_clip_cull_distance"),t("OES_texture_float_linear"),t("EXT_color_buffer_half_float"),t("WEBGL_multisampled_render_to_texture"),t("WEBGL_render_shared_exponent")},get:function(n){let s=t(n);return s===null&&ci("WebGLRenderer: "+n+" extension not supported."),s}}}function Ty(i,e,t,n){let s={},r=new WeakMap,o=new FinalizationRegistry(p=>delete s[p]);function a(p){c(p.target)}function c(p){p.index!==null&&e.remove(p.index);for(let g in p.attributes)e.remove(p.attributes[g]);p.removeEventListener("dispose",a),delete s[p.id],o.unregister(p);let _=r.get(p);_&&(e.remove(_),r.delete(p)),n.releaseStatesOfGeometry(p),p.isInstancedBufferGeometry===!0&&delete p._maxInstanceCount,t.memory.geometries--}function l(p,_){return s[_.id]!==void 0||(_.addEventListener("dispose",a),s[_.id]=new WeakRef(_),o.register(_,_.id,_),t.memory.geometries++),_}function h(p){let _=p.attributes;for(let g in _)e.update(_[g],i.ARRAY_BUFFER)}function f(p){let _=p.index,g=p.attributes.position,m=0;if(g===void 0)return;let v=_!==null?_.count:g.count-1,M=g.count>=65535?Ur:Dr,y=new M(Math.ceil(v/3)*6,1),A=y.array;if(_!==null){let x=_.array;m=_.version;for(let b=0,I=0;b<v;b+=3){let R=x[b+0],L=x[b+1],B=x[b+2];A[I++]=R,A[I++]=L,A[I++]=L,A[I++]=B,A[I++]=B,A[I++]=R}}else{m=g.version;for(let x=0,b=0;x<v;x+=3){let I=x+0,R=x+1,L=x+2;A[b++]=I,A[b++]=R,A[b++]=R,A[b++]=L,A[b++]=L,A[b++]=I}}y.version=m;let S=r.get(p);S&&e.remove(S),r.set(p,y)}function u(p){let _=r.get(p);if(_){let g=p.index;g!==null&&_.version<g.version&&f(p)}else f(p);return r.get(p)}function d(){for(let p in s){let _=s[p].deref();_!==void 0&&c(_)}}return{get:l,update:h,getWireframeAttribute:u,dispose:d}}function wy(i,e,t){let n;function s(f){n=f}let r,o;function a(f){r=f.type,o=f.bytesPerElement}function c(f,u){i.drawElements(n,u,r,f*o),t.update(u,n,1)}function l(f,u,d){d!==0&&(i.drawElementsInstanced(n,u,r,f*o,d),t.update(u,n,d))}function h(f,u,d){if(d===0)return;e.get("WEBGL_multi_draw").multiDrawElementsWEBGL(n,u,0,r,f,0,d);let _=0;for(let g=0;g<d;g++)_+=u[g];t.update(_,n,1)}this.setMode=s,this.setIndex=a,this.render=c,this.renderInstances=l,this.renderMultiDraw=h}function Ay(i){let e={geometries:0,textures:0},t={frame:0,calls:0,triangles:0,points:0,lines:0};function n(r,o,a){switch(t.calls++,o){case i.TRIANGLES:t.triangles+=a*(r/3);break;case i.LINES:t.lines+=a*(r/2);break;case i.LINE_STRIP:t.lines+=a*(r-1);break;case i.LINE_LOOP:t.lines+=a*r;break;case i.POINTS:t.points+=a*r;break;default:_t("WebGLInfo: Unknown draw mode:",o);break}}function s(){t.calls=0,t.triangles=0,t.points=0,t.lines=0}return{memory:e,render:t,programs:null,autoReset:!0,reset:s,update:n}}function Ey(i,e,t){let n=new WeakMap,s=new Bt;function r(o,a,c){let l=o.morphTargetInfluences,h=a.morphAttributes.position||a.morphAttributes.normal||a.morphAttributes.color,f=h!==void 0?h.length:0,u=n.get(a);if(u===void 0||u.count!==f){let I=function(){x.dispose(),n.delete(a),a.removeEventListener("dispose",I)};u!==void 0&&u.texture.dispose();let d=a.morphAttributes.position!==void 0,p=a.morphAttributes.normal!==void 0,_=a.morphAttributes.color!==void 0,g=a.morphAttributes.position||[],m=a.morphAttributes.normal||[],v=a.morphAttributes.color||[],M=0;d===!0&&(M=1),p===!0&&(M=2),_===!0&&(M=3);let y=a.attributes.position.count*M,A=1;y>e.maxTextureSize&&(A=Math.ceil(y/e.maxTextureSize),y=e.maxTextureSize);let S=new Float32Array(y*A*4*f),x=new Oo(S,y,A,f);x.type=wn,x.needsUpdate=!0;let b=M*4;for(let R=0;R<f;R++){let L=g[R],B=m[R],U=v[R],G=y*A*4*R;for(let W=0;W<L.count;W++){let Q=W*b;d===!0&&(s.fromBufferAttribute(L,W),S[G+Q+0]=s.x,S[G+Q+1]=s.y,S[G+Q+2]=s.z,S[G+Q+3]=0),p===!0&&(s.fromBufferAttribute(B,W),S[G+Q+4]=s.x,S[G+Q+5]=s.y,S[G+Q+6]=s.z,S[G+Q+7]=0),_===!0&&(s.fromBufferAttribute(U,W),S[G+Q+8]=s.x,S[G+Q+9]=s.y,S[G+Q+10]=s.z,S[G+Q+11]=U.itemSize===4?s.w:1)}}u={count:f,texture:x,size:new ye(y,A)},n.set(a,u),a.addEventListener("dispose",I)}if(o.isInstancedMesh===!0&&o.morphTexture!==null)c.getUniforms().setValue(i,"morphTexture",o.morphTexture,t);else{let d=0;for(let _=0;_<l.length;_++)d+=l[_];let p=a.morphTargetsRelative?1:1-d;c.getUniforms().setValue(i,"morphTargetBaseInfluence",p),c.getUniforms().setValue(i,"morphTargetInfluences",l)}c.getUniforms().setValue(i,"morphTargetsTexture",u.texture,t),c.getUniforms().setValue(i,"morphTargetsTextureSize",u.size)}return{update:r}}function Cy(i,e,t,n,s){let r=new WeakMap;function o(l){let h=s.render.frame,f=l.geometry,u=e.get(l,f);if(r.get(u)!==h&&(e.update(u),r.set(u,h)),l.isInstancedMesh&&(l.hasEventListener("dispose",c)===!1&&l.addEventListener("dispose",c),r.get(l)!==h&&(t.update(l.instanceMatrix,i.ARRAY_BUFFER),l.instanceColor!==null&&t.update(l.instanceColor,i.ARRAY_BUFFER),r.set(l,h))),l.isSkinnedMesh){let d=l.skeleton;r.get(d)!==h&&(d.update(),r.set(d,h))}return u}function a(){r=new WeakMap}function c(l){let h=l.target;h.removeEventListener("dispose",c),n.releaseStatesOfObject(h),t.remove(h.instanceMatrix),h.instanceColor!==null&&t.remove(h.instanceColor)}return{update:o,dispose:a}}var Ry={[Su]:"LINEAR_TONE_MAPPING",[bu]:"REINHARD_TONE_MAPPING",[Tu]:"CINEON_TONE_MAPPING",[wu]:"ACES_FILMIC_TONE_MAPPING",[Eu]:"AGX_TONE_MAPPING",[Cu]:"NEUTRAL_TONE_MAPPING",[Au]:"CUSTOM_TONE_MAPPING"};function Iy(i,e,t,n,s,r){let o=new xn(e,t,{type:i,depthBuffer:s,stencilBuffer:r,samples:n?4:0,storeMultisampledDepthBuffer:!1,storeMultisampledStencilBuffer:!1,resolveDepthBuffer:!1,resolveStencilBuffer:!1}),a=null,c=null,l=null,h=new Zt;h.setAttribute("position",new yt([-1,3,0,-1,-1,0,3,-1,0],3)),h.setAttribute("uv",new yt([0,2,0,0,2,0],2));let f=new qc({uniforms:{tDiffuse:{value:null}},vertexShader:`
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
			}`,depthTest:!1,depthWrite:!1}),u=new vt(h,f),d=new bi(-1,1,1,-1,0,1),p=null,_=null,g=!1,m,v=null,M=[],y=!1,A=performance.now();this.setSize=function(S,x){o.setSize(S,x),a!==null&&a.setSize(S,x),c!==null&&c.setSize(S,x);for(let b=0;b<M.length;b++){let I=M[b];I.setSize&&I.setSize(S,x)}},this.setEffects=function(S){M=S,y=M.length>0&&M[0].isRenderPass===!0;let x=o.width,b=o.height;M.length>0&&a===null&&(a=new xn(x,b,{type:ti,depthBuffer:!1,stencilBuffer:!1}),c=new xn(x,b,{type:ti,depthBuffer:!1,stencilBuffer:!1}));let I=s===!0&&M.some(R=>R.needsDepthTexture===!0);I!==(o.depthTexture!==null)&&(I===!0&&l===null&&(l=new Mi(x,b),r===!0&&(l.format=ki,l.type=nr)),o.dispose(),o.depthTexture=I?l:null,o.resolveDepthBuffer=I,o.storeMultisampledDepthBuffer=I);for(let R=0;R<M.length;R++){let L=M[R];L.setSize&&L.setSize(x,b),I&&L.needsDepthTexture===!0&&L.setDepthTexture&&L.setDepthTexture(l)}},this.begin=function(S,x){if(g||S.toneMapping===li&&M.length===0)return!1;if(v=x,x!==null){let b=x.width,I=x.height;(o.width!==b||o.height!==I)&&this.setSize(b,I)}return y===!1&&S.setRenderTarget(o),m=S.toneMapping,S.toneMapping=li,!0},this.hasRenderPass=function(){return y},this.end=function(S){S.toneMapping=m,g=!0;let x=performance.now(),b=(x-A)/1e3;A=x;let I=o,R=a;for(let L=0;L<M.length;L++){let B=M[L];B.enabled!==!1&&(B.render(S,R,I,b),B.needsSwap!==!1&&(I=R,R=R===a?c:a))}if(p!==S.outputColorSpace||_!==S.toneMapping){p=S.outputColorSpace,_=S.toneMapping,f.defines={},Dt.getTransfer(p)===Kt&&(f.defines.SRGB_TRANSFER="");let L=Ry[_];L&&(f.defines[L]=""),f.needsUpdate=!0}f.uniforms.tDiffuse.value=I.texture,S.setRenderTarget(v),S.render(u,d),v=null,g=!1},this.isCompositing=function(){return g},this.dispose=function(){o.dispose(),a!==null&&a.dispose(),c!==null&&c.dispose(),l!==null&&l.dispose(),h.dispose(),f.dispose()}}var Pm=new gn,Lm=new Mi(1,1),Nm=new Ko(1),Dm=new Oo,Um=new Fc,Om=new Xo,hm=[],um=[],fm=new Float32Array(16),dm=new Float32Array(9),pm=new Float32Array(4);function oo(i,e,t){let n=i[0];if(n<=0||n>0)return i;let s=e*t,r=hm[s];if(r===void 0&&(r=new Float32Array(s),hm[s]=r),e!==0){n.toArray(r,0);for(let o=1,a=0;o!==e;++o)a+=t,i[o].toArray(r,a)}return r}function _n(i,e){if(i.length!==e.length)return!1;for(let t=0,n=i.length;t<n;t++)if(i[t]!==e[t])return!1;return!0}function vn(i,e){for(let t=0,n=e.length;t<n;t++)i[t]=e[t]}function Yl(i,e){let t=um[e];t===void 0&&(t=new Int32Array(e),um[e]=t);for(let n=0;n!==e;++n)t[n]=i.allocateTextureUnit();return t}function Py(i,e){let t=this.cache;t[0]!==e&&(i.uniform1f(this.addr,e),t[0]=e)}function Ly(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y)&&(i.uniform2f(this.addr,e.x,e.y),t[0]=e.x,t[1]=e.y);else{if(_n(t,e))return;i.uniform2fv(this.addr,e),vn(t,e)}}function Ny(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y||t[2]!==e.z)&&(i.uniform3f(this.addr,e.x,e.y,e.z),t[0]=e.x,t[1]=e.y,t[2]=e.z);else if(e.r!==void 0)(t[0]!==e.r||t[1]!==e.g||t[2]!==e.b)&&(i.uniform3f(this.addr,e.r,e.g,e.b),t[0]=e.r,t[1]=e.g,t[2]=e.b);else{if(_n(t,e))return;i.uniform3fv(this.addr,e),vn(t,e)}}function Dy(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y||t[2]!==e.z||t[3]!==e.w)&&(i.uniform4f(this.addr,e.x,e.y,e.z,e.w),t[0]=e.x,t[1]=e.y,t[2]=e.z,t[3]=e.w);else{if(_n(t,e))return;i.uniform4fv(this.addr,e),vn(t,e)}}function Uy(i,e){let t=this.cache,n=e.elements;if(n===void 0){if(_n(t,e))return;i.uniformMatrix2fv(this.addr,!1,e),vn(t,e)}else{if(_n(t,n))return;pm.set(n),i.uniformMatrix2fv(this.addr,!1,pm),vn(t,n)}}function Oy(i,e){let t=this.cache,n=e.elements;if(n===void 0){if(_n(t,e))return;i.uniformMatrix3fv(this.addr,!1,e),vn(t,e)}else{if(_n(t,n))return;dm.set(n),i.uniformMatrix3fv(this.addr,!1,dm),vn(t,n)}}function Fy(i,e){let t=this.cache,n=e.elements;if(n===void 0){if(_n(t,e))return;i.uniformMatrix4fv(this.addr,!1,e),vn(t,e)}else{if(_n(t,n))return;fm.set(n),i.uniformMatrix4fv(this.addr,!1,fm),vn(t,n)}}function By(i,e){let t=this.cache;e=Number(e),t[0]!==e&&(i.uniform1i(this.addr,e),t[0]=e)}function zy(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y)&&(i.uniform2i(this.addr,e.x,e.y),t[0]=e.x,t[1]=e.y);else{if(_n(t,e))return;i.uniform2iv(this.addr,e),vn(t,e)}}function ky(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y||t[2]!==e.z)&&(i.uniform3i(this.addr,e.x,e.y,e.z),t[0]=e.x,t[1]=e.y,t[2]=e.z);else{if(_n(t,e))return;i.uniform3iv(this.addr,e),vn(t,e)}}function Gy(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y||t[2]!==e.z||t[3]!==e.w)&&(i.uniform4i(this.addr,e.x,e.y,e.z,e.w),t[0]=e.x,t[1]=e.y,t[2]=e.z,t[3]=e.w);else{if(_n(t,e))return;i.uniform4iv(this.addr,e),vn(t,e)}}function Vy(i,e){let t=this.cache;t[0]!==e&&(i.uniform1ui(this.addr,e),t[0]=e)}function Hy(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y)&&(i.uniform2ui(this.addr,e.x,e.y),t[0]=e.x,t[1]=e.y);else{if(_n(t,e))return;i.uniform2uiv(this.addr,e),vn(t,e)}}function Wy(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y||t[2]!==e.z)&&(i.uniform3ui(this.addr,e.x,e.y,e.z),t[0]=e.x,t[1]=e.y,t[2]=e.z);else{if(_n(t,e))return;i.uniform3uiv(this.addr,e),vn(t,e)}}function Xy(i,e){let t=this.cache;if(e.x!==void 0)(t[0]!==e.x||t[1]!==e.y||t[2]!==e.z||t[3]!==e.w)&&(i.uniform4ui(this.addr,e.x,e.y,e.z,e.w),t[0]=e.x,t[1]=e.y,t[2]=e.z,t[3]=e.w);else{if(_n(t,e))return;i.uniform4uiv(this.addr,e),vn(t,e)}}function Zl(i){return i.version===0&&(i.compareFunction=ku,i.needsUpdate=!0),i}function qy(i,e,t){let n=this.cache,s=t.allocateTextureUnit();n[0]!==s&&(i.uniform1i(this.addr,s),n[0]=s);let r;this.type===i.SAMPLER_2D_SHADOW?r=Zl(Lm):r=Pm,t.setTexture2D(e||r,s)}function Ky(i,e,t){let n=this.cache,s=t.allocateTextureUnit();n[0]!==s&&(i.uniform1i(this.addr,s),n[0]=s),t.setTexture3D(e||Um,s)}function Yy(i,e,t){let n=this.cache,s=t.allocateTextureUnit();n[0]!==s&&(i.uniform1i(this.addr,s),n[0]=s);let r;this.type===i.SAMPLER_CUBE_SHADOW?r=Zl(Nm):r=Om,t.setTextureCube(e||r,s)}function Zy(i,e,t){let n=this.cache,s=t.allocateTextureUnit();n[0]!==s&&(i.uniform1i(this.addr,s),n[0]=s),t.setTexture2DArray(e||Dm,s)}function $y(i){switch(i){case 5126:return Py;case 35664:return Ly;case 35665:return Ny;case 35666:return Dy;case 35674:return Uy;case 35675:return Oy;case 35676:return Fy;case 5124:case 35670:return By;case 35667:case 35671:return zy;case 35668:case 35672:return ky;case 35669:case 35673:return Gy;case 5125:return Vy;case 36294:return Hy;case 36295:return Wy;case 36296:return Xy;case 35678:case 36198:case 36298:case 36306:case 35682:return qy;case 35679:case 36299:case 36307:return Ky;case 35680:case 36300:case 36308:case 36293:return Yy;case 36289:case 36303:case 36311:case 36292:return Zy}}function Jy(i,e){i.uniform1fv(this.addr,e)}function jy(i,e){let t=oo(e,this.size,2);i.uniform2fv(this.addr,t)}function Qy(i,e){let t=oo(e,this.size,3);i.uniform3fv(this.addr,t)}function eM(i,e){let t=oo(e,this.size,4);i.uniform4fv(this.addr,t)}function tM(i,e){let t=oo(e,this.size,4);i.uniformMatrix2fv(this.addr,!1,t)}function nM(i,e){let t=oo(e,this.size,9);i.uniformMatrix3fv(this.addr,!1,t)}function iM(i,e){let t=oo(e,this.size,16);i.uniformMatrix4fv(this.addr,!1,t)}function sM(i,e){i.uniform1iv(this.addr,e)}function rM(i,e){i.uniform2iv(this.addr,e)}function oM(i,e){i.uniform3iv(this.addr,e)}function aM(i,e){i.uniform4iv(this.addr,e)}function cM(i,e){i.uniform1uiv(this.addr,e)}function lM(i,e){i.uniform2uiv(this.addr,e)}function hM(i,e){i.uniform3uiv(this.addr,e)}function uM(i,e){i.uniform4uiv(this.addr,e)}function fM(i,e,t){let n=this.cache,s=e.length,r=Yl(t,s);_n(n,r)||(i.uniform1iv(this.addr,r),vn(n,r));let o;this.type===i.SAMPLER_2D_SHADOW?o=Zl(Lm):o=Pm;for(let a=0;a!==s;++a)t.setTexture2D(e[a]||o,r[a])}function dM(i,e,t){let n=this.cache,s=e.length,r=Yl(t,s);_n(n,r)||(i.uniform1iv(this.addr,r),vn(n,r));for(let o=0;o!==s;++o)t.setTexture3D(e[o]||Um,r[o])}function pM(i,e,t){let n=this.cache,s=e.length,r=Yl(t,s);_n(n,r)||(i.uniform1iv(this.addr,r),vn(n,r));let o;this.type===i.SAMPLER_CUBE_SHADOW?o=Zl(Nm):o=Om;for(let a=0;a!==s;++a)t.setTextureCube(e[a]||o,r[a])}function mM(i,e,t){let n=this.cache,s=e.length,r=Yl(t,s);_n(n,r)||(i.uniform1iv(this.addr,r),vn(n,r));for(let o=0;o!==s;++o)t.setTexture2DArray(e[o]||Dm,r[o])}function gM(i){switch(i){case 5126:return Jy;case 35664:return jy;case 35665:return Qy;case 35666:return eM;case 35674:return tM;case 35675:return nM;case 35676:return iM;case 5124:case 35670:return sM;case 35667:case 35671:return rM;case 35668:case 35672:return oM;case 35669:case 35673:return aM;case 5125:return cM;case 36294:return lM;case 36295:return hM;case 36296:return uM;case 35678:case 36198:case 36298:case 36306:case 35682:return fM;case 35679:case 36299:case 36307:return dM;case 35680:case 36300:case 36308:case 36293:return pM;case 36289:case 36303:case 36311:case 36292:return mM}}var ef=class{constructor(e,t,n){this.id=e,this.addr=n,this.cache=[],this.type=t.type,this.setValue=$y(t.type)}},tf=class{constructor(e,t,n){this.id=e,this.addr=n,this.cache=[],this.type=t.type,this.size=t.size,this.setValue=gM(t.type)}},nf=class{constructor(e){this.id=e,this.seq=[],this.map={}}setValue(e,t,n){let s=this.seq;for(let r=0,o=s.length;r!==o;++r){let a=s[r];a.setValue(e,t[a.id],n)}}},Ju=/(\w+)(\])?(\[|\.)?/g;function mm(i,e){i.seq.push(e),i.map[e.id]=e}function xM(i,e,t){let n=i.name,s=n.length;for(Ju.lastIndex=0;;){let r=Ju.exec(n),o=Ju.lastIndex,a=r[1],c=r[2]==="]",l=r[3];if(c&&(a=a|0),l===void 0||l==="["&&o+2===s){mm(t,l===void 0?new ef(a,i,e):new tf(a,i,e));break}else{let f=t.map[a];f===void 0&&(f=new nf(a),mm(t,f)),t=f}}}var io=class{constructor(e,t){this.seq=[],this.map={};let n=e.getProgramParameter(t,e.ACTIVE_UNIFORMS);for(let o=0;o<n;++o){let a=e.getActiveUniform(t,o),c=e.getUniformLocation(t,a.name);xM(a,c,this)}let s=[],r=[];for(let o of this.seq)o.type===e.SAMPLER_2D_SHADOW||o.type===e.SAMPLER_CUBE_SHADOW||o.type===e.SAMPLER_2D_ARRAY_SHADOW?s.push(o):r.push(o);s.length>0&&(this.seq=s.concat(r))}setValue(e,t,n,s){let r=this.map[t];r!==void 0&&r.setValue(e,n,s)}setOptional(e,t,n){let s=t[n];s!==void 0&&this.setValue(e,n,s)}static upload(e,t,n,s){for(let r=0,o=t.length;r!==o;++r){let a=t[r],c=n[a.id];c.needsUpdate!==!1&&a.setValue(e,c.value,s)}}static seqWithValue(e,t){let n=[];for(let s=0,r=e.length;s!==r;++s){let o=e[s];o.id in t&&n.push(o)}return n}};function gm(i,e,t){let n=i.createShader(e);return i.shaderSource(n,t),i.compileShader(n),n}var _M=37297,vM=0;function yM(i,e){let t=i.split(`
`),n=[],s=Math.max(e-6,0),r=Math.min(e+6,t.length);for(let o=s;o<r;o++){let a=o+1;n.push(`${a===e?">":" "} ${a}: ${t[o]}`)}return n.join(`
`)}var xm=new Tt;function MM(i){Dt._getMatrix(xm,Dt.workingColorSpace,i);let e=`mat3( ${xm.elements.map(t=>t.toFixed(4))} )`;switch(Dt.getTransfer(i)){case Do:return[e,"LinearTransferOETF"];case Kt:return[e,"sRGBTransferOETF"];default:return ut("WebGLProgram: Unsupported color space: ",i),[e,"LinearTransferOETF"]}}function _m(i,e,t){let n=i.getShaderParameter(e,i.COMPILE_STATUS),r=(i.getShaderInfoLog(e)||"").trim();if(n&&r==="")return"";let o=/ERROR: 0:(\d+)/.exec(r);if(o){let a=parseInt(o[1]);return t.toUpperCase()+`

`+r+`

`+yM(i.getShaderSource(e),a)}else return r}function SM(i,e){let t=MM(e);return[`vec4 ${i}( vec4 value ) {`,`	return ${t[1]}( vec4( ${t[0]} * value.rgb, value.a ) );`,"}"].join(`
`)}var bM={[Su]:"Linear",[bu]:"Reinhard",[Tu]:"Cineon",[wu]:"ACESFilmic",[Eu]:"AgX",[Cu]:"Neutral",[Au]:"Custom"};function TM(i,e){let t=bM[e];return t===void 0?(ut("WebGLProgram: Unsupported toneMapping:",e),"vec3 "+i+"( vec3 color ) { return LinearToneMapping( color ); }"):"vec3 "+i+"( vec3 color ) { return "+t+"ToneMapping( color ); }"}var Wl=new P;function wM(){Dt.getLuminanceCoefficients(Wl);let i=Wl.x.toFixed(4),e=Wl.y.toFixed(4),t=Wl.z.toFixed(4);return["float luminance( const in vec3 rgb ) {",`	const vec3 weights = vec3( ${i}, ${e}, ${t} );`,"	return dot( weights, rgb );","}"].join(`
`)}function AM(i){return[i.extensionClipCullDistance?"#extension GL_ANGLE_clip_cull_distance : require":"",i.extensionMultiDraw?"#extension GL_ANGLE_multi_draw : require":""].filter(Aa).join(`
`)}function EM(i){let e=[];for(let t in i){let n=i[t];n!==!1&&e.push("#define "+t+" "+n)}return e.join(`
`)}function CM(i,e){let t={},n=i.getProgramParameter(e,i.ACTIVE_ATTRIBUTES);for(let s=0;s<n;s++){let r=i.getActiveAttrib(e,s),o=r.name,a=1;r.type===i.FLOAT_MAT2&&(a=2),r.type===i.FLOAT_MAT3&&(a=3),r.type===i.FLOAT_MAT4&&(a=4),t[o]={type:r.type,location:i.getAttribLocation(e,o),locationSize:a}}return t}function Aa(i){return i!==""}function vm(i,e){let t=e.numSpotLightShadows+e.numSpotLightMaps-e.numSpotLightShadowsWithMaps;return i.replace(/NUM_SUN_LIGHTS/g,e.numSunLights).replace(/NUM_DIR_LIGHTS/g,e.numDirLights).replace(/NUM_SPOT_LIGHTS/g,e.numSpotLights).replace(/NUM_SPOT_LIGHT_MAPS/g,e.numSpotLightMaps).replace(/NUM_SPOT_LIGHT_COORDS/g,t).replace(/NUM_RECT_AREA_LIGHTS/g,e.numRectAreaLights).replace(/NUM_POINT_LIGHTS/g,e.numPointLights).replace(/NUM_HEMI_LIGHTS/g,e.numHemiLights).replace(/NUM_SUN_LIGHT_SHADOWS/g,e.numSunLightShadows).replace(/NUM_DIR_LIGHT_SHADOWS/g,e.numDirLightShadows).replace(/NUM_SPOT_LIGHT_SHADOWS_WITH_MAPS/g,e.numSpotLightShadowsWithMaps).replace(/NUM_SPOT_LIGHT_SHADOWS/g,e.numSpotLightShadows).replace(/NUM_POINT_LIGHT_SHADOWS/g,e.numPointLightShadows).replace(/NUM_LIGHT_PROBE_GRIDS/g,e.numLightProbeGrids)}function ym(i,e){return i.replace(/NUM_CLIPPING_PLANES/g,e.numClippingPlanes).replace(/UNION_CLIPPING_PLANES/g,e.numClippingPlanes-e.numClipIntersection)}var RM=/^[ \t]*#include +<([\w\d./]+)>/gm;function sf(i){return i.replace(RM,IM)}function IM(i,e){let t=It[e];if(t===void 0)throw new Error("THREE.WebGLProgram: Can not resolve #include <"+e+">");return sf(t)}var PM=/#pragma unroll_loop_start\s+for\s*\(\s*int\s+i\s*=\s*(\d+)\s*;\s*i\s*<\s*(\d+)\s*;\s*i\s*\+\+\s*\)\s*{([\s\S]+?)}\s+#pragma unroll_loop_end/g;function Mm(i){return i.replace(PM,LM)}function LM(i,e,t,n){let s="";for(let r=parseInt(e);r<parseInt(t);r++)s+=n.replace(/\[\s*i\s*\]/g,"[ "+r+" ]").replace(/UNROLLED_LOOP_INDEX/g,r);return s}function Sm(i){let e=`precision ${i.precision} float;
	precision ${i.precision} int;
	precision ${i.precision} sampler2D;
	precision ${i.precision} samplerCube;
	precision ${i.precision} sampler3D;
	precision ${i.precision} sampler2DArray;
	precision ${i.precision} sampler2DShadow;
	precision ${i.precision} samplerCubeShadow;
	precision ${i.precision} sampler2DArrayShadow;
	precision ${i.precision} isampler2D;
	precision ${i.precision} isampler3D;
	precision ${i.precision} isamplerCube;
	precision ${i.precision} isampler2DArray;
	precision ${i.precision} usampler2D;
	precision ${i.precision} usampler3D;
	precision ${i.precision} usamplerCube;
	precision ${i.precision} usampler2DArray;
	`;return i.precision==="highp"?e+=`
#define HIGH_PRECISION`:i.precision==="mediump"?e+=`
#define MEDIUM_PRECISION`:i.precision==="lowp"&&(e+=`
#define LOW_PRECISION`),e}var NM={[Qs]:"SHADOWMAP_TYPE_PCF",[jr]:"SHADOWMAP_TYPE_VSM"};function DM(i){return NM[i.shadowMapType]||"SHADOWMAP_TYPE_BASIC"}var UM={[Cs]:"ENVMAP_MODE_REFRACTION"};function OM(i){return i.envMap===!1?"ENVMAP_MODE_REFLECTION":UM[i.envMapMode]||"ENVMAP_MODE_REFLECTION"}var FM={[Mu]:"ENVMAP_BLENDING_MULTIPLY",[Op]:"ENVMAP_BLENDING_MIX",[Fp]:"ENVMAP_BLENDING_ADD"};function BM(i){return i.envMap===!1?"ENVMAP_BLENDING_NONE":FM[i.combine]||"ENVMAP_BLENDING_NONE"}function zM(i,e,t,n){let s=i.getContext(),r=t.defines,o=t.vertexShader,a=t.fragmentShader,c=DM(t),l=t.envMapPMREM===!0?"ENVMAP_TYPE_PMREM":"ENVMAP_TYPE_CUBE",h=OM(t),f=BM(t),u=AM(t),d=EM(r),p=s.createProgram(),_,g,m=t.glslVersion?"#version "+t.glslVersion+`
`:"";t.isRawShaderMaterial?(_=["#define SHADER_TYPE "+t.shaderType,"#define SHADER_NAME "+t.shaderName,d].filter(Aa).join(`
`),_.length>0&&(_+=`
`),g=["#define SHADER_TYPE "+t.shaderType,"#define SHADER_NAME "+t.shaderName,d].filter(Aa).join(`
`),g.length>0&&(g+=`
`)):(_=[Sm(t),"#define SHADER_TYPE "+t.shaderType,"#define SHADER_NAME "+t.shaderName,d,t.extensionClipCullDistance?"#define USE_CLIP_DISTANCE":"",t.batching?"#define USE_BATCHING":"",t.batchingColor?"#define USE_BATCHING_COLOR":"",t.instancing?"#define USE_INSTANCING":"",t.instancingColor?"#define USE_INSTANCING_COLOR":"",t.instancingMorph?"#define USE_INSTANCING_MORPH":"",t.useFog&&t.fog?"#define USE_FOG":"",t.useFog&&t.fogExp2?"#define FOG_EXP2":"",t.map?"#define USE_MAP":"",t.envMap?"#define USE_ENVMAP":"",t.envMap?"#define "+h:"",t.lightMap?"#define USE_LIGHTMAP":"",t.aoMap?"#define USE_AOMAP":"",t.bumpMap?"#define USE_BUMPMAP":"",t.normalMap?"#define USE_NORMALMAP":"",t.normalMapObjectSpace?"#define USE_NORMALMAP_OBJECTSPACE":"",t.normalMapTangentSpace?"#define USE_NORMALMAP_TANGENTSPACE":"",t.displacementMap?"#define USE_DISPLACEMENTMAP":"",t.emissiveMap?"#define USE_EMISSIVEMAP":"",t.anisotropy?"#define USE_ANISOTROPY":"",t.anisotropyMap?"#define USE_ANISOTROPYMAP":"",t.clearcoatMap?"#define USE_CLEARCOATMAP":"",t.clearcoatRoughnessMap?"#define USE_CLEARCOAT_ROUGHNESSMAP":"",t.clearcoatNormalMap?"#define USE_CLEARCOAT_NORMALMAP":"",t.diffuseRoughnessMap?"#define USE_DIFFUSE_ROUGHNESSMAP":"",t.iridescenceMap?"#define USE_IRIDESCENCEMAP":"",t.iridescenceThicknessMap?"#define USE_IRIDESCENCE_THICKNESSMAP":"",t.specularMap?"#define USE_SPECULARMAP":"",t.specularColorMap?"#define USE_SPECULAR_COLORMAP":"",t.specularIntensityMap?"#define USE_SPECULAR_INTENSITYMAP":"",t.roughnessMap?"#define USE_ROUGHNESSMAP":"",t.metalnessMap?"#define USE_METALNESSMAP":"",t.alphaMap?"#define USE_ALPHAMAP":"",t.alphaHash?"#define USE_ALPHAHASH":"",t.transmission?"#define USE_TRANSMISSION":"",t.transmissionMap?"#define USE_TRANSMISSIONMAP":"",t.thicknessMap?"#define USE_THICKNESSMAP":"",t.sheenColorMap?"#define USE_SHEEN_COLORMAP":"",t.sheenRoughnessMap?"#define USE_SHEEN_ROUGHNESSMAP":"",t.mapUv?"#define MAP_UV "+t.mapUv:"",t.alphaMapUv?"#define ALPHAMAP_UV "+t.alphaMapUv:"",t.lightMapUv?"#define LIGHTMAP_UV "+t.lightMapUv:"",t.aoMapUv?"#define AOMAP_UV "+t.aoMapUv:"",t.emissiveMapUv?"#define EMISSIVEMAP_UV "+t.emissiveMapUv:"",t.bumpMapUv?"#define BUMPMAP_UV "+t.bumpMapUv:"",t.normalMapUv?"#define NORMALMAP_UV "+t.normalMapUv:"",t.displacementMapUv?"#define DISPLACEMENTMAP_UV "+t.displacementMapUv:"",t.metalnessMapUv?"#define METALNESSMAP_UV "+t.metalnessMapUv:"",t.roughnessMapUv?"#define ROUGHNESSMAP_UV "+t.roughnessMapUv:"",t.anisotropyMapUv?"#define ANISOTROPYMAP_UV "+t.anisotropyMapUv:"",t.clearcoatMapUv?"#define CLEARCOATMAP_UV "+t.clearcoatMapUv:"",t.clearcoatNormalMapUv?"#define CLEARCOAT_NORMALMAP_UV "+t.clearcoatNormalMapUv:"",t.clearcoatRoughnessMapUv?"#define CLEARCOAT_ROUGHNESSMAP_UV "+t.clearcoatRoughnessMapUv:"",t.diffuseRoughnessMapUv?"#define DIFFUSE_ROUGHNESSMAP_UV "+t.diffuseRoughnessMapUv:"",t.iridescenceMapUv?"#define IRIDESCENCEMAP_UV "+t.iridescenceMapUv:"",t.iridescenceThicknessMapUv?"#define IRIDESCENCE_THICKNESSMAP_UV "+t.iridescenceThicknessMapUv:"",t.sheenColorMapUv?"#define SHEEN_COLORMAP_UV "+t.sheenColorMapUv:"",t.sheenRoughnessMapUv?"#define SHEEN_ROUGHNESSMAP_UV "+t.sheenRoughnessMapUv:"",t.specularMapUv?"#define SPECULARMAP_UV "+t.specularMapUv:"",t.specularColorMapUv?"#define SPECULAR_COLORMAP_UV "+t.specularColorMapUv:"",t.specularIntensityMapUv?"#define SPECULAR_INTENSITYMAP_UV "+t.specularIntensityMapUv:"",t.transmissionMapUv?"#define TRANSMISSIONMAP_UV "+t.transmissionMapUv:"",t.thicknessMapUv?"#define THICKNESSMAP_UV "+t.thicknessMapUv:"",t.vertexTangents&&t.flatShading===!1?"#define USE_TANGENT":"",t.vertexNormals?"#define HAS_NORMAL":"",t.vertexColors?"#define USE_COLOR":"",t.vertexAlphas?"#define USE_COLOR_ALPHA":"",t.vertexUv1s?"#define USE_UV1":"",t.vertexUv2s?"#define USE_UV2":"",t.vertexUv3s?"#define USE_UV3":"",t.pointsUvs?"#define USE_POINTS_UV":"",t.flatShading?"#define FLAT_SHADED":"",t.skinning?"#define USE_SKINNING":"",t.morphTargets?"#define USE_MORPHTARGETS":"",t.morphNormals&&t.flatShading===!1?"#define USE_MORPHNORMALS":"",t.morphColors?"#define USE_MORPHCOLORS":"",t.morphTargetsCount>0?"#define MORPHTARGETS_TEXTURE_STRIDE "+t.morphTextureStride:"",t.morphTargetsCount>0?"#define MORPHTARGETS_COUNT "+t.morphTargetsCount:"",t.doubleSided?"#define DOUBLE_SIDED":"",t.flipSided?"#define FLIP_SIDED":"",t.shadowMapEnabled?"#define USE_SHADOWMAP":"",t.shadowMapEnabled?"#define "+c:"",t.sizeAttenuation?"#define USE_SIZEATTENUATION":"",t.logarithmicDepthBuffer?"#define USE_LOGARITHMIC_DEPTH_BUFFER":"",t.reversedDepthBuffer?"#define USE_REVERSED_DEPTH_BUFFER":"","uniform mat4 modelMatrix;","uniform mat4 modelViewMatrix;","uniform mat4 projectionMatrix;","uniform mat4 viewMatrix;","uniform mat3 normalMatrix;","uniform vec3 cameraPosition;","uniform bool isOrthographic;","#ifdef USE_INSTANCING","	attribute mat4 instanceMatrix;","#endif","#ifdef USE_INSTANCING_COLOR","	attribute vec3 instanceColor;","#endif","#ifdef USE_INSTANCING_MORPH","	uniform sampler2D morphTexture;","#endif","attribute vec3 position;","attribute vec3 normal;","attribute vec2 uv;","#ifdef USE_UV1","	attribute vec2 uv1;","#endif","#ifdef USE_UV2","	attribute vec2 uv2;","#endif","#ifdef USE_UV3","	attribute vec2 uv3;","#endif","#ifdef USE_TANGENT","	attribute vec4 tangent;","#endif","#if defined( USE_COLOR_ALPHA )","	attribute vec4 color;","#elif defined( USE_COLOR )","	attribute vec3 color;","#endif","#ifdef USE_SKINNING","	attribute vec4 skinIndex;","	attribute vec4 skinWeight;","#endif",`
`].filter(Aa).join(`
`),g=[Sm(t),"#define SHADER_TYPE "+t.shaderType,"#define SHADER_NAME "+t.shaderName,d,t.useFog&&t.fog?"#define USE_FOG":"",t.useFog&&t.fogExp2?"#define FOG_EXP2":"",t.alphaToCoverage?"#define ALPHA_TO_COVERAGE":"",t.map?"#define USE_MAP":"",t.matcap?"#define USE_MATCAP":"",t.envMap?"#define USE_ENVMAP":"",t.envMap?"#define "+l:"",t.envMap?"#define "+h:"",t.envMap?"#define "+f:"",t.envMapPMREM?"#define ENVMAP_MAX_LOD "+t.envMapMaxLod+".0":"",t.envMapPMREM?"#define ENVMAP_SIZE "+t.envMapSize+".0":"",t.lightMap?"#define USE_LIGHTMAP":"",t.aoMap?"#define USE_AOMAP":"",t.bumpMap?"#define USE_BUMPMAP":"",t.normalMap?"#define USE_NORMALMAP":"",t.normalMapObjectSpace?"#define USE_NORMALMAP_OBJECTSPACE":"",t.normalMapTangentSpace?"#define USE_NORMALMAP_TANGENTSPACE":"",t.packedNormalMap?"#define USE_PACKED_NORMALMAP":"",t.emissiveMap?"#define USE_EMISSIVEMAP":"",t.anisotropy?"#define USE_ANISOTROPY":"",t.anisotropyMap?"#define USE_ANISOTROPYMAP":"",t.clearcoat?"#define USE_CLEARCOAT":"",t.clearcoatMap?"#define USE_CLEARCOATMAP":"",t.clearcoatRoughnessMap?"#define USE_CLEARCOAT_ROUGHNESSMAP":"",t.clearcoatNormalMap?"#define USE_CLEARCOAT_NORMALMAP":"",t.diffuseRoughness?"#define USE_DIFFUSE_ROUGHNESS":"",t.diffuseRoughnessMap?"#define USE_DIFFUSE_ROUGHNESSMAP":"",t.dispersion?"#define USE_DISPERSION":"",t.retroreflection?"#define USE_RETROREFLECTION":"",t.iridescence?"#define USE_IRIDESCENCE":"",t.iridescenceMap?"#define USE_IRIDESCENCEMAP":"",t.iridescenceThicknessMap?"#define USE_IRIDESCENCE_THICKNESSMAP":"",t.specularMap?"#define USE_SPECULARMAP":"",t.specularColorMap?"#define USE_SPECULAR_COLORMAP":"",t.specularIntensityMap?"#define USE_SPECULAR_INTENSITYMAP":"",t.roughnessMap?"#define USE_ROUGHNESSMAP":"",t.metalnessMap?"#define USE_METALNESSMAP":"",t.alphaMap?"#define USE_ALPHAMAP":"",t.alphaTest?"#define USE_ALPHATEST":"",t.alphaHash?"#define USE_ALPHAHASH":"",t.sheen?"#define USE_SHEEN":"",t.sheenColorMap?"#define USE_SHEEN_COLORMAP":"",t.sheenRoughnessMap?"#define USE_SHEEN_ROUGHNESSMAP":"",t.transmission?"#define USE_TRANSMISSION":"",t.transmissionMap?"#define USE_TRANSMISSIONMAP":"",t.thicknessMap?"#define USE_THICKNESSMAP":"",t.vertexTangents&&t.flatShading===!1?"#define USE_TANGENT":"",t.vertexColors||t.instancingColor?"#define USE_COLOR":"",t.vertexAlphas||t.batchingColor?"#define USE_COLOR_ALPHA":"",t.vertexUv1s?"#define USE_UV1":"",t.vertexUv2s?"#define USE_UV2":"",t.vertexUv3s?"#define USE_UV3":"",t.pointsUvs?"#define USE_POINTS_UV":"",t.gradientMap?"#define USE_GRADIENTMAP":"",t.flatShading?"#define FLAT_SHADED":"",t.doubleSided?"#define DOUBLE_SIDED":"",t.flipSided?"#define FLIP_SIDED":"",t.shadowMapEnabled?"#define USE_SHADOWMAP":"",t.shadowMapEnabled?"#define "+c:"",t.premultipliedAlpha?"#define PREMULTIPLIED_ALPHA":"",t.decodeVideoTexture?"#define DECODE_VIDEO_TEXTURE":"",t.decodeVideoTextureEmissive?"#define DECODE_VIDEO_TEXTURE_EMISSIVE":"",t.logarithmicDepthBuffer?"#define USE_LOGARITHMIC_DEPTH_BUFFER":"",t.reversedDepthBuffer?"#define USE_REVERSED_DEPTH_BUFFER":"","uniform mat4 viewMatrix;","uniform vec3 cameraPosition;","uniform bool isOrthographic;",t.toneMapping!==li?"#define TONE_MAPPING":"",t.toneMapping!==li?It.tonemapping_pars_fragment:"",t.toneMapping!==li?TM("toneMapping",t.toneMapping):"",t.dithering?"#define DITHERING":"",t.opaque?"#define OPAQUE":"",It.colorspace_pars_fragment,SM("linearToOutputTexel",t.outputColorSpace),wM(),t.useDepthPacking?"#define DEPTH_PACKING "+t.depthPacking:"",`
`].filter(Aa).join(`
`)),o=sf(o),o=vm(o,t),o=ym(o,t),a=sf(a),a=vm(a,t),a=ym(a,t),o=Mm(o),a=Mm(a),t.isRawShaderMaterial!==!0&&(m=`#version 300 es
`,_=[u,"#define attribute in","#define varying out","#define texture2D texture"].join(`
`)+`
`+_,g=["#define varying in",t.glslVersion===Vu?"":"layout(location = 0) out highp vec4 pc_fragColor;",t.glslVersion===Vu?"":"#define gl_FragColor pc_fragColor","#define gl_FragDepthEXT gl_FragDepth","#define texture2D texture","#define textureCube texture","#define texture2DProj textureProj","#define texture2DLodEXT textureLod","#define texture2DProjLodEXT textureProjLod","#define textureCubeLodEXT textureLod","#define texture2DGradEXT textureGrad","#define texture2DProjGradEXT textureProjGrad","#define textureCubeGradEXT textureGrad"].join(`
`)+`
`+g);let v=m+_+o,M=m+g+a,y=gm(s,s.VERTEX_SHADER,v),A=gm(s,s.FRAGMENT_SHADER,M);s.attachShader(p,y),s.attachShader(p,A),t.index0AttributeName!==void 0?s.bindAttribLocation(p,0,t.index0AttributeName):t.hasPositionAttribute===!0&&s.bindAttribLocation(p,0,"position"),s.linkProgram(p);function S(R){if(i.debug.checkShaderErrors){let L=s.getProgramInfoLog(p)||"",B=s.getShaderInfoLog(y)||"",U=s.getShaderInfoLog(A)||"",G=L.trim(),W=B.trim(),Q=U.trim(),k=!0,J=!0;if(s.getProgramParameter(p,s.LINK_STATUS)===!1)if(k=!1,typeof i.debug.onShaderError=="function")i.debug.onShaderError(s,p,y,A);else{let j=_m(s,y,"vertex"),re=_m(s,A,"fragment");_t("WebGLProgram: Shader Error "+s.getError()+" - VALIDATE_STATUS "+s.getProgramParameter(p,s.VALIDATE_STATUS)+`

Material Name: `+R.name+`
Material Type: `+R.type+`

Program Info Log: `+G+`
`+j+`
`+re)}else G!==""?ut("WebGLProgram: Program Info Log:",G):(W===""||Q==="")&&(J=!1);J&&(R.diagnostics={runnable:k,programLog:G,vertexShader:{log:W,prefix:_},fragmentShader:{log:Q,prefix:g}})}s.deleteShader(y),s.deleteShader(A),x=new io(s,p),b=CM(s,p)}let x;this.getUniforms=function(){return x===void 0&&S(this),x};let b;this.getAttributes=function(){return b===void 0&&S(this),b};let I=t.rendererExtensionParallelShaderCompile===!1;return this.isReady=function(){return I===!1&&(I=s.getProgramParameter(p,_M)),I},this.destroy=function(){n.releaseStatesOfProgram(this),s.deleteProgram(p),this.program=void 0},this.type=t.shaderType,this.name=t.shaderName,this.id=vM++,this.cacheKey=e,this.usedTimes=1,this.program=p,this.vertexShader=y,this.fragmentShader=A,this}var kM=0,rf=class{constructor(){this.shaderCache=new Map,this.materialCache=new Map}update(e,t,n){let s=this._getShaderCacheForMaterial(e);return s.has(t)===!1&&(s.add(t),t.usedTimes++),s.has(n)===!1&&(s.add(n),n.usedTimes++),this}remove(e){let t=this.materialCache.get(e);for(let n of t)n.usedTimes--,n.usedTimes===0&&this.shaderCache.delete(n.code);return this.materialCache.delete(e),this}getVertexShaderStage(e){return this._getShaderStage(e.vertexShader)}getFragmentShaderStage(e){return this._getShaderStage(e.fragmentShader)}dispose(){this.shaderCache.clear(),this.materialCache.clear()}_getShaderCacheForMaterial(e){let t=this.materialCache,n=t.get(e);return n===void 0&&(n=new Set,t.set(e,n)),n}_getShaderStage(e){let t=this.shaderCache,n=t.get(e);return n===void 0&&(n=new of(e),t.set(e,n)),n}},of=class{constructor(e){this.id=kM++,this.code=e,this.usedTimes=0}};function GM(i){return i===Rs||i===Ma||i===Sa}function VM(i,e,t,n,s,r){let o=new Fo,a=new rf,c=new Set,l=[],h=new Map,f=n.logarithmicDepthBuffer,u={MeshDepthMaterial:"depth",MeshDistanceMaterial:"distance",MeshNormalMaterial:"normal",MeshBasicMaterial:"basic",MeshLambertMaterial:"lambert",MeshPhongMaterial:"phong",MeshToonMaterial:"toon",MeshStandardMaterial:"physical",MeshPhysicalMaterial:"physical",MeshMatcapMaterial:"matcap",LineBasicMaterial:"basic",LineDashedMaterial:"dashed",PointsMaterial:"points",ShadowMaterial:"shadow",SpriteMaterial:"sprite"};function d(x){return c.add(x),x===0?"uv":`uv${x}`}function p(x,b,I,R,L,B){let U=R.fog,G=L.geometry,W=x.isMeshStandardMaterial||x.isMeshLambertMaterial||x.isMeshPhongMaterial?R.environment:null,Q=x.isMeshStandardMaterial||x.isMeshLambertMaterial&&!x.envMap||x.isMeshPhongMaterial&&!x.envMap,k=e.get(x.envMap||W,Q),J=u[x.type],j=n.precision;x.precision!==null&&(j=n.getMaxPrecision(x.precision),j!==x.precision&&ut("WebGLProgram.getParameters:",x.precision,"not supported, using",j,"instead."));let re=G.morphAttributes.position||G.morphAttributes.normal||G.morphAttributes.color,Z=re!==void 0?re.length:0,he=0;G.morphAttributes.position!==void 0&&(he=1),G.morphAttributes.normal!==void 0&&(he=2),G.morphAttributes.color!==void 0&&(he=3);let Re,V,ue,we;if(J){let be=Vi[J];Re=be.vertexShader,V=be.fragmentShader}else{Re=x.vertexShader,V=x.fragmentShader;let be=a.getVertexShaderStage(x),xt=a.getFragmentShaderStage(x);a.update(x,be,xt),ue=be.id,we=xt.id}let pe=i.getRenderTarget(),_e=i.state.buffers.depth.getReversed(),ge=L.isInstancedMesh===!0,wt=L.isBatchedMesh===!0,Ve=!!x.map,$e=!!x.matcap,dt=!!k,le=dt&&k.isPMREMTexture===!0,Ae=!!x.aoMap,Te=!!x.lightMap,Ne=!!x.bumpMap&&x.wireframe===!1,Se=!!x.normalMap,Be=!!x.displacementMap,ie=!!x.emissiveMap,ze=!!x.metalnessMap,Ue=!!x.roughnessMap,it=x.anisotropy>0,F=x.clearcoat>0,bt=x.diffuseRoughness>0,ke=x.dispersion>0,st=x.retroreflectivity>0,Me=x.iridescence>0,St=x.sheen>0,tt=x.transmission>0,ht=it&&!!x.anisotropyMap,C=F&&!!x.clearcoatMap,w=F&&!!x.clearcoatNormalMap,Y=F&&!!x.clearcoatRoughnessMap,fe=bt&&!!x.diffuseRoughnessMap,oe=Me&&!!x.iridescenceMap,Ie=Me&&!!x.iridescenceThicknessMap,Ce=St&&!!x.sheenColorMap,ae=St&&!!x.sheenRoughnessMap,ce=!!x.specularMap,Pe=!!x.specularColorMap,je=!!x.specularIntensityMap,E=tt&&!!x.transmissionMap,O=tt&&!!x.thicknessMap,te=!!x.gradientMap,se=!!x.alphaMap,me=x.alphaTest>0,xe=!!x.alphaHash,Ze=!!x.extensions,de=li;x.toneMapped&&(pe===null||pe.isXRRenderTarget===!0)&&(de=i.toneMapping);let gt=le?k.isCompressedCubeTexture?k.image[0].mipmaps:k.mipmaps:null,Xe={shaderID:J,shaderType:x.type,shaderName:x.name,vertexShader:Re,fragmentShader:V,defines:x.defines,customVertexShaderID:ue,customFragmentShaderID:we,isRawShaderMaterial:x.isRawShaderMaterial===!0,glslVersion:x.glslVersion,precision:j,batching:wt,batchingColor:wt&&L._colorsTexture!==null,instancing:ge,instancingColor:ge&&L.instanceColor!==null,instancingMorph:ge&&L.morphTexture!==null,outputColorSpace:pe===null?i.outputColorSpace:pe.isXRRenderTarget===!0?pe.texture.colorSpace:Dt.workingColorSpace,alphaToCoverage:!!x.alphaToCoverage,map:Ve,matcap:$e,envMap:dt,envMapMode:dt&&k.mapping,envMapPMREM:le,envMapMaxLod:le?gt.length-1:null,envMapSize:le?gt[0].width:null,aoMap:Ae,lightMap:Te,bumpMap:Ne,normalMap:Se,displacementMap:Be,emissiveMap:ie,normalMapObjectSpace:Se&&x.normalMapType===Gp,normalMapTangentSpace:Se&&x.normalMapType===kl,packedNormalMap:Se&&x.normalMapType===kl&&GM(x.normalMap.format),metalnessMap:ze,roughnessMap:Ue,anisotropy:it,anisotropyMap:ht,clearcoat:F,clearcoatMap:C,clearcoatNormalMap:w,clearcoatRoughnessMap:Y,diffuseRoughness:bt,diffuseRoughnessMap:fe,dispersion:ke,retroreflection:st,iridescence:Me,iridescenceMap:oe,iridescenceThicknessMap:Ie,sheen:St,sheenColorMap:Ce,sheenRoughnessMap:ae,specularMap:ce,specularColorMap:Pe,specularIntensityMap:je,transmission:tt,transmissionMap:E,thicknessMap:O,gradientMap:te,opaque:x.transparent===!1&&x.blending===Qr&&x.alphaToCoverage===!1,alphaMap:se,alphaTest:me,alphaHash:xe,combine:x.combine,mapUv:Ve&&d(x.map.channel),aoMapUv:Ae&&d(x.aoMap.channel),lightMapUv:Te&&d(x.lightMap.channel),bumpMapUv:Ne&&d(x.bumpMap.channel),normalMapUv:Se&&d(x.normalMap.channel),displacementMapUv:Be&&d(x.displacementMap.channel),emissiveMapUv:ie&&d(x.emissiveMap.channel),metalnessMapUv:ze&&d(x.metalnessMap.channel),roughnessMapUv:Ue&&d(x.roughnessMap.channel),anisotropyMapUv:ht&&d(x.anisotropyMap.channel),clearcoatMapUv:C&&d(x.clearcoatMap.channel),clearcoatNormalMapUv:w&&d(x.clearcoatNormalMap.channel),clearcoatRoughnessMapUv:Y&&d(x.clearcoatRoughnessMap.channel),diffuseRoughnessMapUv:fe&&d(x.diffuseRoughnessMap.channel),iridescenceMapUv:oe&&d(x.iridescenceMap.channel),iridescenceThicknessMapUv:Ie&&d(x.iridescenceThicknessMap.channel),sheenColorMapUv:Ce&&d(x.sheenColorMap.channel),sheenRoughnessMapUv:ae&&d(x.sheenRoughnessMap.channel),specularMapUv:ce&&d(x.specularMap.channel),specularColorMapUv:Pe&&d(x.specularColorMap.channel),specularIntensityMapUv:je&&d(x.specularIntensityMap.channel),transmissionMapUv:E&&d(x.transmissionMap.channel),thicknessMapUv:O&&d(x.thicknessMap.channel),alphaMapUv:se&&d(x.alphaMap.channel),vertexTangents:!!G.attributes.tangent&&(Se||it),vertexNormals:!!G.attributes.normal,vertexColors:x.vertexColors,vertexAlphas:x.vertexColors===!0&&!!G.attributes.color&&G.attributes.color.itemSize===4,pointsUvs:L.isPoints===!0&&!!G.attributes.uv&&(Ve||se),fog:!!U,useFog:x.fog===!0,fogExp2:!!U&&U.isFogExp2,flatShading:x.wireframe===!1&&(x.flatShading===!0||G.attributes.normal===void 0&&Se===!1&&(x.isMeshLambertMaterial||x.isMeshPhongMaterial||x.isMeshStandardMaterial||x.isMeshPhysicalMaterial)),sizeAttenuation:x.sizeAttenuation===!0,logarithmicDepthBuffer:f,reversedDepthBuffer:_e,skinning:L.isSkinnedMesh===!0,hasPositionAttribute:G.attributes.position!==void 0,morphTargets:G.morphAttributes.position!==void 0,morphNormals:G.morphAttributes.normal!==void 0,morphColors:G.morphAttributes.color!==void 0,morphTargetsCount:Z,morphTextureStride:he,numSunLights:b.sun.length,numDirLights:b.directional.length,numPointLights:b.point.length,numSpotLights:b.spot.length,numSpotLightMaps:b.spotLightMap.length,numRectAreaLights:b.rectArea.length,numHemiLights:b.hemi.length,numSunLightShadows:b.sunShadowMap.length,numDirLightShadows:b.directionalShadowMap.length,numPointLightShadows:b.pointShadowMap.length,numSpotLightShadows:b.spotShadowMap.length,numSpotLightShadowsWithMaps:b.numSpotLightShadowsWithMaps,numLightProbeGrids:B.filter(be=>be.texture!==null).length,numClippingPlanes:r.numPlanes,numClipIntersection:r.numIntersection,dithering:x.dithering,shadowMapEnabled:i.shadowMap.enabled&&I.length>0,shadowMapType:i.shadowMap.type,toneMapping:de,decodeVideoTexture:Ve&&x.map.isVideoTexture===!0&&Dt.getTransfer(x.map.colorSpace)===Kt,decodeVideoTextureEmissive:ie&&x.emissiveMap.isVideoTexture===!0&&Dt.getTransfer(x.emissiveMap.colorSpace)===Kt,premultipliedAlpha:x.premultipliedAlpha,doubleSided:x.side===cn,flipSided:x.side===Tn,useDepthPacking:x.depthPacking>=0,depthPacking:x.depthPacking||0,index0AttributeName:x.index0AttributeName,extensionClipCullDistance:Ze&&x.extensions.clipCullDistance===!0&&t.has("WEBGL_clip_cull_distance"),extensionMultiDraw:(Ze&&x.extensions.multiDraw===!0||wt)&&t.has("WEBGL_multi_draw"),rendererExtensionParallelShaderCompile:t.has("KHR_parallel_shader_compile"),customProgramCacheKey:x.customProgramCacheKey()};return Xe.vertexUv1s=c.has(1),Xe.vertexUv2s=c.has(2),Xe.vertexUv3s=c.has(3),c.clear(),Xe}function _(x){let b=[];if(x.shaderID?b.push(x.shaderID):(b.push(x.customVertexShaderID),b.push(x.customFragmentShaderID)),x.defines!==void 0)for(let I in x.defines)b.push(I),b.push(x.defines[I]);return x.isRawShaderMaterial===!1&&(g(b,x),m(b,x)),b.push(x.customProgramCacheKey),b.join()}function g(x,b){x.push(b.precision),x.push(b.outputColorSpace),x.push(b.envMapMode),x.push(b.envMapPMREM),x.push(b.envMapMaxLod),x.push(b.envMapSize),x.push(b.mapUv),x.push(b.alphaMapUv),x.push(b.lightMapUv),x.push(b.aoMapUv),x.push(b.bumpMapUv),x.push(b.normalMapUv),x.push(b.displacementMapUv),x.push(b.emissiveMapUv),x.push(b.metalnessMapUv),x.push(b.roughnessMapUv),x.push(b.anisotropyMapUv),x.push(b.clearcoatMapUv),x.push(b.clearcoatNormalMapUv),x.push(b.clearcoatRoughnessMapUv),x.push(b.diffuseRoughnessMapUv),x.push(b.iridescenceMapUv),x.push(b.iridescenceThicknessMapUv),x.push(b.sheenColorMapUv),x.push(b.sheenRoughnessMapUv),x.push(b.specularMapUv),x.push(b.specularColorMapUv),x.push(b.specularIntensityMapUv),x.push(b.transmissionMapUv),x.push(b.thicknessMapUv),x.push(b.combine),x.push(b.fogExp2),x.push(b.sizeAttenuation),x.push(b.morphTargetsCount),x.push(b.numSunLights),x.push(b.numDirLights),x.push(b.numPointLights),x.push(b.numSpotLights),x.push(b.numSpotLightMaps),x.push(b.numHemiLights),x.push(b.numRectAreaLights),x.push(b.numSunLightShadows),x.push(b.numDirLightShadows),x.push(b.numPointLightShadows),x.push(b.numSpotLightShadows),x.push(b.numSpotLightShadowsWithMaps),x.push(b.numLightProbeGrids),x.push(b.shadowMapType),x.push(b.toneMapping),x.push(b.numClippingPlanes),x.push(b.numClipIntersection),x.push(b.depthPacking)}function m(x,b){o.disableAll(),b.instancing&&o.enable(0),b.instancingColor&&o.enable(1),b.instancingMorph&&o.enable(2),b.matcap&&o.enable(3),b.envMap&&o.enable(4),b.normalMapObjectSpace&&o.enable(5),b.normalMapTangentSpace&&o.enable(6),b.clearcoat&&o.enable(7),b.iridescence&&o.enable(8),b.alphaTest&&o.enable(9),b.vertexColors&&o.enable(10),b.vertexAlphas&&o.enable(11),b.vertexUv1s&&o.enable(12),b.vertexUv2s&&o.enable(13),b.vertexUv3s&&o.enable(14),b.vertexTangents&&o.enable(15),b.anisotropy&&o.enable(16),b.alphaHash&&o.enable(17),b.batching&&o.enable(18),b.dispersion&&o.enable(19),b.retroreflection&&o.enable(24),b.diffuseRoughness&&o.enable(25),b.batchingColor&&o.enable(20),b.gradientMap&&o.enable(21),b.packedNormalMap&&o.enable(22),b.vertexNormals&&o.enable(23),x.push(o.mask),o.disableAll(),b.fog&&o.enable(0),b.useFog&&o.enable(1),b.flatShading&&o.enable(2),b.logarithmicDepthBuffer&&o.enable(3),b.reversedDepthBuffer&&o.enable(4),b.skinning&&o.enable(5),b.morphTargets&&o.enable(6),b.morphNormals&&o.enable(7),b.morphColors&&o.enable(8),b.premultipliedAlpha&&o.enable(9),b.shadowMapEnabled&&o.enable(10),b.doubleSided&&o.enable(11),b.flipSided&&o.enable(12),b.useDepthPacking&&o.enable(13),b.dithering&&o.enable(14),b.transmission&&o.enable(15),b.sheen&&o.enable(16),b.opaque&&o.enable(17),b.pointsUvs&&o.enable(18),b.decodeVideoTexture&&o.enable(19),b.decodeVideoTextureEmissive&&o.enable(20),b.alphaToCoverage&&o.enable(21),b.numLightProbeGrids>0&&o.enable(22),b.hasPositionAttribute&&o.enable(23),x.push(o.mask)}function v(x){let b=u[x.type],I;if(b){let R=Vi[b];I=im.clone(R.uniforms)}else I=x.uniforms;return I}function M(x,b){let I=h.get(b);return I!==void 0?++I.usedTimes:(I=new zM(i,b,x,s),l.push(I),h.set(b,I)),I}function y(x){if(--x.usedTimes===0){let b=l.indexOf(x);l[b]=l[l.length-1],l.pop(),h.delete(x.cacheKey),x.destroy()}}function A(x){a.remove(x)}function S(){a.dispose()}return{getParameters:p,getProgramCacheKey:_,getUniforms:v,acquireProgram:M,releaseProgram:y,releaseShaderCache:A,programs:l,dispose:S}}function HM(){let i=new WeakMap;function e(o){return i.has(o)}function t(o){let a=i.get(o);return a===void 0&&(a={},i.set(o,a)),a}function n(o){i.delete(o)}function s(o,a,c){i.get(o)[a]=c}function r(){i=new WeakMap}return{has:e,get:t,remove:n,update:s,dispose:r}}function WM(i,e){return i.groupOrder!==e.groupOrder?i.groupOrder-e.groupOrder:i.renderOrder!==e.renderOrder?i.renderOrder-e.renderOrder:i.material.id!==e.material.id?i.material.id-e.material.id:i.materialVariant!==e.materialVariant?i.materialVariant-e.materialVariant:i.z!==e.z?i.z-e.z:i.id-e.id}function bm(i,e){return i.groupOrder!==e.groupOrder?i.groupOrder-e.groupOrder:i.renderOrder!==e.renderOrder?i.renderOrder-e.renderOrder:i.z!==e.z?e.z-i.z:i.id-e.id}function Tm(){let i=[],e=0,t=[],n=[],s=[];function r(){e=0,t.length=0,n.length=0,s.length=0}function o(u){let d=0;return u.isInstancedMesh&&(d+=2),u.isSkinnedMesh&&(d+=1),d}function a(u,d,p,_,g,m){let v=i[e];return v===void 0?(v={id:u.id,object:u,geometry:d,material:p,materialVariant:o(u),groupOrder:_,renderOrder:u.renderOrder,z:g,group:m},i[e]=v):(v.id=u.id,v.object=u,v.geometry=d,v.material=p,v.materialVariant=o(u),v.groupOrder=_,v.renderOrder=u.renderOrder,v.z=g,v.group=m),e++,v}function c(u,d,p,_,g,m,v){v.reversedDepth===!0&&(g=-g);let M=a(u,d,p,_,g,m);p.transmission>0?n.push(M):p.transparent===!0?s.push(M):t.push(M)}function l(u,d,p,_,g,m){let v=a(u,d,p,_,g,m);p.transmission>0?n.unshift(v):p.transparent===!0?s.unshift(v):t.unshift(v)}function h(u,d){t.length>1&&t.sort(u||WM),n.length>1&&n.sort(d||bm),s.length>1&&s.sort(d||bm)}function f(){for(let u=e,d=i.length;u<d;u++){let p=i[u];if(p.id===null)break;p.id=null,p.object=null,p.geometry=null,p.material=null,p.group=null}}return{opaque:t,transmissive:n,transparent:s,init:r,push:c,unshift:l,finish:f,sort:h}}function XM(){let i=new WeakMap;function e(n,s){let r=i.get(n),o;return r===void 0?(o=new Tm,i.set(n,[o])):s>=r.length?(o=new Tm,r.push(o)):o=r[s],o}function t(){i=new WeakMap}return{get:e,dispose:t}}function qM(){let i={};return{get:function(e){if(i[e.id]!==void 0)return i[e.id];let t;switch(e.type){case"SunLight":case"DirectionalLight":t={direction:new P,color:new ot};break;case"SpotLight":t={position:new P,direction:new P,color:new ot,distance:0,coneCos:0,penumbraCos:0,decay:0};break;case"PointLight":t={position:new P,color:new ot,distance:0,decay:0};break;case"HemisphereLight":t={direction:new P,skyColor:new ot,groundColor:new ot};break;case"RectAreaLight":t={color:new ot,position:new P,halfWidth:new P,halfHeight:new P};break}return i[e.id]=t,t}}}function KM(){let i={};return{get:function(e){if(i[e.id]!==void 0)return i[e.id];let t;switch(e.type){case"SunLight":case"DirectionalLight":t={shadowIntensity:1,shadowBias:0,shadowNormalBias:0,shadowRadius:1,shadowMapSize:new ye};break;case"SpotLight":t={shadowIntensity:1,shadowBias:0,shadowNormalBias:0,shadowRadius:1,shadowMapSize:new ye};break;case"PointLight":t={shadowIntensity:1,shadowBias:0,shadowNormalBias:0,shadowRadius:1,shadowMapSize:new ye,shadowCameraNear:1,shadowCameraFar:1e3};break}return i[e.id]=t,t}}}var YM=0;function ZM(i,e){return(e.castShadow?2:0)-(i.castShadow?2:0)+(e.map?1:0)-(i.map?1:0)}function $M(i){let e=new qM,t=KM(),n={version:0,hash:{sunLength:-1,directionalLength:-1,pointLength:-1,spotLength:-1,rectAreaLength:-1,hemiLength:-1,numSunShadows:-1,numDirectionalShadows:-1,numPointShadows:-1,numSpotShadows:-1,numSpotMaps:-1},ambient:[0,0,0],sun:[],sunShadow:[],sunShadowMap:[],sunShadowMatrix:[],sunShadowCascade:[],directional:[],directionalShadow:[],directionalShadowMap:[],directionalShadowMatrix:[],spot:[],spotLightMap:[],spotShadow:[],spotShadowMap:[],spotLightMatrix:[],rectArea:[],rectAreaLTC1:null,rectAreaLTC2:null,point:[],pointShadow:[],pointShadowMap:[],pointShadowMatrix:[],hemi:[],numSpotLightShadowsWithMaps:0},s=new P,r=new rt,o=new rt;function a(l){let h=0,f=0,u=0,d=0,p=0,_=0,g=0,m=0,v=0,M=0,y=0,A=0,S=0,x=0,b=0,I=0;l.sort(ZM);for(let L=0,B=l.length;L<B;L++){let U=l[L],G=U.color,W=U.intensity,Q=U.distance,k=null;if(U.shadow&&U.shadow.map&&(U.shadow.map.texture.format===Rs?k=U.shadow.map.texture:k=U.shadow.map.depthTexture||U.shadow.map.texture),U.isAmbientLight)h+=G.r*W,f+=G.g*W,u+=G.b*W;else if(U.isSunLight){let J=e.get(U);if(J.color.copy(U.color).multiplyScalar(U.intensity),U.castShadow){let j=U.shadow,re=t.get(U);re.shadowIntensity=j.intensity,re.shadowBias=j.bias,re.shadowNormalBias=j.normalBias,re.shadowRadius=j.radius,re.shadowMapSize.copy(j.mapSize).multiply(j.getFrameExtents()),n.sunShadow[p]=re,n.sunShadowMap[p]=k;let Z=j.getViewportCount();for(let he=0;he<Z;he++)n.sunShadowMatrix[_+he]=j.getMatrix(he),n.sunShadowCascade[_+he]=j._cascadeData[he];_+=Z,p++}n.sun[d]=J,d++}else if(U.isDirectionalLight){let J=e.get(U);if(J.color.copy(U.color).multiplyScalar(U.intensity),U.castShadow){let j=U.shadow,re=t.get(U);re.shadowIntensity=j.intensity,re.shadowBias=j.bias,re.shadowNormalBias=j.normalBias,re.shadowRadius=j.radius,re.shadowMapSize=j.mapSize,n.directionalShadow[g]=re,n.directionalShadowMap[g]=k,n.directionalShadowMatrix[g]=U.shadow.matrix,A++}n.directional[g]=J,g++}else if(U.isSpotLight){let J=e.get(U);J.position.setFromMatrixPosition(U.matrixWorld),J.color.copy(G).multiplyScalar(W),J.distance=Q,J.coneCos=Math.cos(U.angle),J.penumbraCos=Math.cos(U.angle*(1-U.penumbra)),J.decay=U.decay,n.spot[v]=J;let j=U.shadow;if(U.map&&(n.spotLightMap[b]=U.map,b++,j.updateMatrices(U),U.castShadow&&I++),n.spotLightMatrix[v]=j.matrix,U.castShadow){let re=t.get(U);re.shadowIntensity=j.intensity,re.shadowBias=j.bias,re.shadowNormalBias=j.normalBias,re.shadowRadius=j.radius,re.shadowMapSize=j.mapSize,n.spotShadow[v]=re,n.spotShadowMap[v]=k,x++}v++}else if(U.isRectAreaLight){let J=e.get(U);J.color.copy(G).multiplyScalar(W),J.halfWidth.set(U.width*.5,0,0),J.halfHeight.set(0,U.height*.5,0),n.rectArea[M]=J,M++}else if(U.isPointLight){let J=e.get(U);if(J.color.copy(U.color).multiplyScalar(U.intensity),J.distance=U.distance,J.decay=U.decay,U.castShadow){let j=U.shadow,re=t.get(U);re.shadowIntensity=j.intensity,re.shadowBias=j.bias,re.shadowNormalBias=j.normalBias,re.shadowRadius=j.radius,re.shadowMapSize=j.mapSize,re.shadowCameraNear=j.camera.near,re.shadowCameraFar=j.camera.far,n.pointShadow[m]=re,n.pointShadowMap[m]=k,n.pointShadowMatrix[m]=U.shadow.matrix,S++}n.point[m]=J,m++}else if(U.isHemisphereLight){let J=e.get(U);J.skyColor.copy(U.color).multiplyScalar(W),J.groundColor.copy(U.groundColor).multiplyScalar(W),n.hemi[y]=J,y++}}M>0&&(i.has("OES_texture_float_linear")===!0?(n.rectAreaLTC1=We.LTC_FLOAT_1,n.rectAreaLTC2=We.LTC_FLOAT_2):(n.rectAreaLTC1=We.LTC_HALF_1,n.rectAreaLTC2=We.LTC_HALF_2)),n.ambient[0]=h,n.ambient[1]=f,n.ambient[2]=u;let R=n.hash;(R.sunLength!==d||R.directionalLength!==g||R.pointLength!==m||R.spotLength!==v||R.rectAreaLength!==M||R.hemiLength!==y||R.numSunShadows!==p||R.numDirectionalShadows!==A||R.numPointShadows!==S||R.numSpotShadows!==x||R.numSpotMaps!==b)&&(n.sun.length=d,n.directional.length=g,n.spot.length=v,n.rectArea.length=M,n.point.length=m,n.hemi.length=y,n.sunShadow.length=p,n.sunShadowMap.length=p,n.sunShadowMatrix.length=_,n.sunShadowCascade.length=_,n.directionalShadow.length=A,n.directionalShadowMap.length=A,n.directionalShadowMatrix.length=A,n.pointShadow.length=S,n.pointShadowMap.length=S,n.pointShadowMatrix.length=S,n.spotShadow.length=x,n.spotShadowMap.length=x,n.spotLightMatrix.length=x+b-I,n.spotLightMap.length=b,n.numSpotLightShadowsWithMaps=I,R.sunLength=d,R.directionalLength=g,R.pointLength=m,R.spotLength=v,R.rectAreaLength=M,R.hemiLength=y,R.numSunShadows=p,R.numDirectionalShadows=A,R.numPointShadows=S,R.numSpotShadows=x,R.numSpotMaps=b,n.version=YM++)}function c(l,h){let f=0,u=0,d=0,p=0,_=0,g=0,m=h.matrixWorldInverse;for(let v=0,M=l.length;v<M;v++){let y=l[v];if(y.isSunLight){let A=n.sun[f];A.direction.setFromMatrixPosition(y.matrixWorld),A.direction.transformDirection(m),f++}else if(y.isDirectionalLight){let A=n.directional[u];A.direction.setFromMatrixPosition(y.matrixWorld),s.setFromMatrixPosition(y.target.matrixWorld),A.direction.sub(s),A.direction.transformDirection(m),u++}else if(y.isSpotLight){let A=n.spot[p];A.position.setFromMatrixPosition(y.matrixWorld),A.position.applyMatrix4(m),A.direction.setFromMatrixPosition(y.matrixWorld),s.setFromMatrixPosition(y.target.matrixWorld),A.direction.sub(s),A.direction.transformDirection(m),p++}else if(y.isRectAreaLight){let A=n.rectArea[_];A.position.setFromMatrixPosition(y.matrixWorld),A.position.applyMatrix4(m),o.identity(),r.copy(y.matrixWorld),r.premultiply(m),o.extractRotation(r),A.halfWidth.set(y.width*.5,0,0),A.halfHeight.set(0,y.height*.5,0),A.halfWidth.applyMatrix4(o),A.halfHeight.applyMatrix4(o),_++}else if(y.isPointLight){let A=n.point[d];A.position.setFromMatrixPosition(y.matrixWorld),A.position.applyMatrix4(m),d++}else if(y.isHemisphereLight){let A=n.hemi[g];A.direction.setFromMatrixPosition(y.matrixWorld),A.direction.transformDirection(m),g++}}}return{setup:a,setupView:c,state:n}}function wm(i){let e=new $M(i),t=[],n=[],s=[];function r(f){h.camera=f,t.length=0,n.length=0,s.length=0}function o(f){f.isLightProbeGrid?s.push(f):t.push(f)}function a(f){n.push(f)}function c(){e.setup(t),s.sort((f,u)=>f.priority-u.priority||f.id-u.id)}function l(f){e.setupView(t,f)}let h={lightsArray:t,shadowsArray:n,lightProbeGridArray:s,camera:null,lights:e,transmissionRenderTarget:{},textureUnits:0};return{init:r,state:h,setupLights:c,setupLightsView:l,pushLight:o,pushShadow:a}}function JM(i){let e=new WeakMap;function t(s,r=0){let o=e.get(s),a;return o===void 0?(a=new wm(i),e.set(s,[a])):r>=o.length?(a=new wm(i),o.push(a)):a=o[r],a}function n(){e=new WeakMap}return{get:t,dispose:n}}var jM=`void main() {
	gl_Position = vec4( position, 1.0 );
}`,QM=`uniform sampler2D shadow_pass;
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
}`,e1=[new P(1,0,0),new P(-1,0,0),new P(0,1,0),new P(0,-1,0),new P(0,0,1),new P(0,0,-1)],t1=[new P(0,-1,0),new P(0,-1,0),new P(0,0,1),new P(0,0,-1),new P(0,-1,0),new P(0,-1,0)],Am=new rt,wa=new P,ju=new P;function n1(i,e,t){let n=new As,s=new ye,r=new ye,o=new Bt,a=new Kr,c=new Kc,l={},h=t.maxTextureSize,f={[Bi]:Tn,[Tn]:Bi,[cn]:cn},u=new bn({defines:{VSM_SAMPLES:8},uniforms:{shadow_pass:{value:null},resolution:{value:new ye},radius:{value:4}},vertexShader:jM,fragmentShader:QM}),d=u.clone();d.defines.HORIZONTAL_PASS=1;let p=new Zt;p.setAttribute("position",new tn(new Float32Array([-1,-1,.5,3,-1,.5,-1,3,.5]),3));let _=new vt(p,u),g=this;this.enabled=!1,this.autoUpdate=!0,this.needsUpdate=!1,this.type=Qs;let m=this.type;this.render=function(S,x,b){if(g.enabled===!1||g.autoUpdate===!1&&g.needsUpdate===!1||S.length===0)return;this.type===xp&&(ut("WebGLShadowMap: PCFSoftShadowMap has been removed. Using PCFShadowMap instead."),this.type=Qs);let I=i.getRenderTarget(),R=i.getActiveCubeFace(),L=i.getActiveMipmapLevel(),B=i.state;B.setBlending(er),B.buffers.depth.getReversed()===!0?B.buffers.color.setClear(0,0,0,0):B.buffers.color.setClear(1,1,1,1),B.buffers.depth.setTest(!0),B.setScissorTest(!1);let U=m!==this.type;U&&x.traverse(function(G){G.material&&(Array.isArray(G.material)?G.material.forEach(W=>W.needsUpdate=!0):G.material.needsUpdate=!0)});for(let G=0,W=S.length;G<W;G++){let Q=S[G],k=Q.shadow;if(k===void 0){ut("WebGLShadowMap:",Q,"has no shadow.");continue}if(k.autoUpdate===!1&&k.needsUpdate===!1)continue;s.copy(k.mapSize);let J=k.getFrameExtents();s.multiply(J),r.copy(k.mapSize),(s.x>h||s.y>h)&&(s.x>h&&(r.x=Math.floor(h/J.x),s.x=r.x*J.x,k.mapSize.x=r.x),s.y>h&&(r.y=Math.floor(h/J.y),s.y=r.y*J.y,k.mapSize.y=r.y));let j=i.state.buffers.depth.getReversed();if(k.camera._reversedDepth=j,k.map===null||U===!0){if(k.map!==null&&(k.map.depthTexture!==null&&(k.map.depthTexture.dispose(),k.map.depthTexture=null),k.map.dispose()),this.type===jr){if(Q.isPointLight){ut("WebGLShadowMap: VSM shadow maps are not supported for PointLights. Use PCF or BasicShadowMap instead.");continue}k.map=new xn(s.x,s.y,{format:Rs,type:ti,minFilter:mn,magFilter:mn,generateMipmaps:!1}),k.map.texture.name=Q.name+".shadowMap",k.map.depthTexture=new Mi(s.x,s.y,wn),k.map.depthTexture.name=Q.name+".shadowMapDepth",k.map.depthTexture.format=Ni,k.map.depthTexture.compareFunction=null,k.map.depthTexture.minFilter=jt,k.map.depthTexture.magFilter=jt}else Q.isPointLight?(k.map=new Ea(s.x),k.map.depthTexture=new Ko(s.x,Ti)):(k.map=new xn(s.x,s.y),k.map.depthTexture=new Mi(s.x,s.y,Ti)),k.map.depthTexture.name=Q.name+".shadowMap",k.map.depthTexture.format=Ni,this.type===Qs?(k.map.depthTexture.compareFunction=j?zu:Bu,k.map.depthTexture.minFilter=mn,k.map.depthTexture.magFilter=mn):(k.map.depthTexture.compareFunction=null,k.map.depthTexture.minFilter=jt,k.map.depthTexture.magFilter=jt);k.camera.updateProjectionMatrix()}k.map.isWebGLCubeRenderTarget!==!0&&(k.map.width!==s.x||k.map.height!==s.y)&&k.map.setSize(s.x,s.y);let re=k.map.isWebGLCubeRenderTarget?6:k.getViewportCount();Q.isPointLight!==!0&&k.updateMatrices(Q,b);let Z=(k.camera.layers.mask&4294967294)!==0?k.camera.layers:b.layers;for(let he=0;he<re;he++){let Re=k.getCamera(he);if(Q.isPointLight){let V=k.camera,ue=k.matrix,we=Q.distance||V.far;we!==V.far&&(V.far=we,V.updateProjectionMatrix()),wa.setFromMatrixPosition(Q.matrixWorld),V.position.copy(wa),ju.copy(V.position),ju.add(e1[he]),V.up.copy(t1[he]),V.lookAt(ju),V.updateMatrixWorld(),ue.makeTranslation(-wa.x,-wa.y,-wa.z),Am.multiplyMatrices(V.projectionMatrix,V.matrixWorldInverse),k._frustum.setFromProjectionMatrix(Am,V.coordinateSystem,V.reversedDepth)}if(k.map.isWebGLCubeRenderTarget)i.setRenderTarget(k.map,he),i.clear();else{he===0&&(i.setRenderTarget(k.map),i.clear());let V=k.getViewport(he);o.set(r.x*V.x,r.y*V.y,r.x*V.z,r.y*V.w),B.viewport(o)}n=k.getFrustum(he),y(x,b,Re,Q,Z,this.type)}k.isPointLightShadow!==!0&&this.type===jr&&v(k,b),k.needsUpdate=!1}m=this.type,g.needsUpdate=!1,i.setRenderTarget(I,R,L)};function v(S,x){let b=e.update(_);u.defines.VSM_SAMPLES!==S.blurSamples&&(u.defines.VSM_SAMPLES=S.blurSamples,d.defines.VSM_SAMPLES=S.blurSamples,u.needsUpdate=!0,d.needsUpdate=!0),S.mapPass===null?S.mapPass=new xn(s.x,s.y,{format:Rs,type:ti}):(S.mapPass.width!==S.map.width||S.mapPass.height!==S.map.height)&&S.mapPass.setSize(S.map.width,S.map.height),u.uniforms.shadow_pass.value=S.map.depthTexture,u.uniforms.resolution.value.set(S.map.width,S.map.height),u.uniforms.radius.value=S.radius,i.setRenderTarget(S.mapPass),i.clear(),i.renderBufferDirect(x,null,b,u,_,null),d.uniforms.shadow_pass.value=S.mapPass.texture,d.uniforms.resolution.value.set(S.map.width,S.map.height),d.uniforms.radius.value=S.radius,i.setRenderTarget(S.map),i.clear(),i.renderBufferDirect(x,null,b,d,_,null)}function M(S,x,b,I){let R=null,L=b.isPointLight===!0?S.customDistanceMaterial:S.customDepthMaterial;if(L!==void 0)R=L;else if(R=b.isPointLight===!0?c:a,i.localClippingEnabled&&x.clipShadows===!0&&Array.isArray(x.clippingPlanes)&&x.clippingPlanes.length!==0||x.displacementMap&&x.displacementScale!==0||x.alphaMap&&x.alphaTest>0||x.map&&x.alphaTest>0||x.alphaToCoverage===!0){let B=R.uuid,U=x.uuid,G=l[B];G===void 0&&(G={},l[B]=G);let W=G[U];W===void 0&&(W=R.clone(),G[U]=W,x.addEventListener("dispose",A)),R=W}if(R.visible=x.visible,R.wireframe=x.wireframe,I===jr?R.side=x.shadowSide!==null?x.shadowSide:x.side:R.side=x.shadowSide!==null?x.shadowSide:f[x.side],R.alphaMap=x.alphaMap,R.alphaTest=x.alphaToCoverage===!0?.5:x.alphaTest,R.map=x.map,R.clipShadows=x.clipShadows,R.clippingPlanes=x.clippingPlanes,R.clipIntersection=x.clipIntersection,R.displacementMap=x.displacementMap,R.displacementScale=x.displacementScale,R.displacementBias=x.displacementBias,R.wireframeLinewidth=x.wireframeLinewidth,R.linewidth=x.linewidth,b.isPointLight===!0&&R.isMeshDistanceMaterial===!0){let B=i.properties.get(R);B.light=b}return R}function y(S,x,b,I,R,L){if(S.visible===!1)return;if(S.layers.test(R)&&(S.isMesh||S.isLine||S.isPoints)&&(S.castShadow||S.receiveShadow&&L===jr)&&(!S.frustumCulled||S.intersectsFrustum(n))){S.modelViewMatrix.multiplyMatrices(b.matrixWorldInverse,S.matrixWorld);let G=e.update(S),W=S.material;if(Array.isArray(W)){let Q=G.groups;for(let k=0,J=Q.length;k<J;k++){let j=Q[k],re=W[j.materialIndex];if(re&&re.visible){let Z=M(S,re,I,L);S.onBeforeShadow(i,S,x,b,G,Z,j),i.renderBufferDirect(b,null,G,Z,S,j),S.onAfterShadow(i,S,x,b,G,Z,j)}}}else if(W.visible){let Q=M(S,W,I,L);S.onBeforeShadow(i,S,x,b,G,Q,null),i.renderBufferDirect(b,null,G,Q,S,null),S.onAfterShadow(i,S,x,b,G,Q,null)}}let U=S.children;for(let G=0,W=U.length;G<W;G++)y(U[G],x,b,I,R,L)}function A(S){S.target.removeEventListener("dispose",A);for(let b in l){let I=l[b],R=S.target.uuid;R in I&&(I[R].dispose(),delete I[R])}}}function i1(i,e){function t(){let E=!1,O=new Bt,te=null,se=new Bt(0,0,0,0);return{setMask:function(me){te!==me&&!E&&(i.colorMask(me,me,me,me),te=me)},setLocked:function(me){E=me},setClear:function(me,xe,Ze,de,gt){gt===!0&&(me*=de,xe*=de,Ze*=de),O.set(me,xe,Ze,de),se.equals(O)===!1&&(i.clearColor(me,xe,Ze,de),se.copy(O))},reset:function(){E=!1,te=null,se.set(-1,0,0,0)}}}function n(){let E=!1,O=!1,te=null,se=null,me=null;return{setReversed:function(xe){if(O!==xe){let Ze=e.get("EXT_clip_control");xe?Ze.clipControlEXT(Ze.LOWER_LEFT_EXT,Ze.ZERO_TO_ONE_EXT):Ze.clipControlEXT(Ze.LOWER_LEFT_EXT,Ze.NEGATIVE_ONE_TO_ONE_EXT),O=xe;let de=me;me=null,this.setClear(de)}},getReversed:function(){return O},setTest:function(xe){xe?_e(i.DEPTH_TEST):ge(i.DEPTH_TEST)},setMask:function(xe){te!==xe&&!E&&(i.depthMask(xe),te=xe)},setFunc:function(xe){if(O&&(xe=Jp[xe]),se!==xe){switch(xe){case Cc:i.depthFunc(i.NEVER);break;case Rc:i.depthFunc(i.ALWAYS);break;case Ic:i.depthFunc(i.LESS);break;case Er:i.depthFunc(i.LEQUAL);break;case Pc:i.depthFunc(i.EQUAL);break;case Lc:i.depthFunc(i.GEQUAL);break;case Nc:i.depthFunc(i.GREATER);break;case Dc:i.depthFunc(i.NOTEQUAL);break;default:i.depthFunc(i.LEQUAL)}se=xe}},setLocked:function(xe){E=xe},setClear:function(xe){me!==xe&&(me=xe,O&&(xe=1-xe),i.clearDepth(xe))},reset:function(){E=!1,te=null,se=null,me=null,O=!1}}}function s(){let E=!1,O=null,te=null,se=null,me=null,xe=null,Ze=null,de=null,gt=null;return{setTest:function(Xe){E||(Xe?_e(i.STENCIL_TEST):ge(i.STENCIL_TEST))},setMask:function(Xe){O!==Xe&&!E&&(i.stencilMask(Xe),O=Xe)},setFunc:function(Xe,be,xt){(te!==Xe||se!==be||me!==xt)&&(i.stencilFunc(Xe,be,xt),te=Xe,se=be,me=xt)},setOp:function(Xe,be,xt){(xe!==Xe||Ze!==be||de!==xt)&&(i.stencilOp(Xe,be,xt),xe=Xe,Ze=be,de=xt)},setLocked:function(Xe){E=Xe},setClear:function(Xe){gt!==Xe&&(i.clearStencil(Xe),gt=Xe)},reset:function(){E=!1,O=null,te=null,se=null,me=null,xe=null,Ze=null,de=null,gt=null}}}let r=new t,o=new n,a=new s,c={},l=new WeakMap,h={},f={},u={},d=new WeakMap,p=[],_=null,g=!1,m=null,v=null,M=null,y=null,A=null,S=null,x=null,b=new ot(0,0,0),I=0,R=!1,L=null,B=null,U=null,G=null,W=null,Q=i.getParameter(i.MAX_COMBINED_TEXTURE_IMAGE_UNITS),k=!1,J=0,j=i.getParameter(i.VERSION);j.indexOf("WebGL")!==-1?(J=parseFloat(/^WebGL (\d)/.exec(j)[1]),k=J>=1):j.indexOf("OpenGL ES")!==-1&&(J=parseFloat(/^OpenGL ES (\d)/.exec(j)[1]),k=J>=2);let re=null,Z={},he=i.getParameter(i.SCISSOR_BOX),Re=i.getParameter(i.VIEWPORT),V=new Bt().fromArray(he),ue=new Bt().fromArray(Re);function we(E,O,te,se){let me=new Uint8Array(4),xe=i.createTexture();i.bindTexture(E,xe),i.texParameteri(E,i.TEXTURE_MIN_FILTER,i.NEAREST),i.texParameteri(E,i.TEXTURE_MAG_FILTER,i.NEAREST);for(let Ze=0;Ze<te;Ze++)E===i.TEXTURE_3D||E===i.TEXTURE_2D_ARRAY?i.texImage3D(O,0,i.RGBA,1,1,se,0,i.RGBA,i.UNSIGNED_BYTE,me):i.texImage2D(O+Ze,0,i.RGBA,1,1,0,i.RGBA,i.UNSIGNED_BYTE,me);return xe}let pe={};pe[i.TEXTURE_2D]=we(i.TEXTURE_2D,i.TEXTURE_2D,1),pe[i.TEXTURE_CUBE_MAP]=we(i.TEXTURE_CUBE_MAP,i.TEXTURE_CUBE_MAP_POSITIVE_X,6),pe[i.TEXTURE_2D_ARRAY]=we(i.TEXTURE_2D_ARRAY,i.TEXTURE_2D_ARRAY,1,1),pe[i.TEXTURE_3D]=we(i.TEXTURE_3D,i.TEXTURE_3D,1,1),r.setClear(0,0,0,1),o.setClear(1),a.setClear(0),_e(i.DEPTH_TEST),o.setFunc(Er),Se(!1),Be(mu),_e(i.CULL_FACE),Te(er);function _e(E){h[E]!==!0&&(i.enable(E),h[E]=!0)}function ge(E){h[E]!==!1&&(i.disable(E),h[E]=!1)}function wt(E,O){return E===i.FRAMEBUFFER?u[i.DRAW_FRAMEBUFFER]===O&&u[i.READ_FRAMEBUFFER]===O?!1:(i.bindFramebuffer(i.FRAMEBUFFER,O),u[i.DRAW_FRAMEBUFFER]=O,u[i.READ_FRAMEBUFFER]=O,!0):u[E]===O?!1:(i.bindFramebuffer(E,O),u[E]=O,!0)}function Ve(E){return E===i.FRAMEBUFFER&&(E=i.DRAW_FRAMEBUFFER),u[E]||null}function $e(E,O){let te=p,se=!1;if(E){te=d.get(O),te===void 0&&(te=[],d.set(O,te));let me=E.textures;if(te.length!==me.length||te[0]!==i.COLOR_ATTACHMENT0){for(let xe=0,Ze=me.length;xe<Ze;xe++)te[xe]=i.COLOR_ATTACHMENT0+xe;te.length=me.length,se=!0}}else te[0]!==i.BACK&&(te[0]=i.BACK,se=!0);se&&i.drawBuffers(te)}function dt(E){return _!==E?(i.useProgram(E),_=E,!0):!1}let le={[tr]:i.FUNC_ADD,[vp]:i.FUNC_SUBTRACT,[yp]:i.FUNC_REVERSE_SUBTRACT};le[Mp]=i.MIN,le[Sp]=i.MAX;let Ae={[bp]:i.ZERO,[Tp]:i.ONE,[wp]:i.SRC_COLOR,[vu]:i.SRC_ALPHA,[Pp]:i.SRC_ALPHA_SATURATE,[Rp]:i.DST_COLOR,[Ep]:i.DST_ALPHA,[Ap]:i.ONE_MINUS_SRC_COLOR,[yu]:i.ONE_MINUS_SRC_ALPHA,[Ip]:i.ONE_MINUS_DST_COLOR,[Cp]:i.ONE_MINUS_DST_ALPHA,[Lp]:i.CONSTANT_COLOR,[Np]:i.ONE_MINUS_CONSTANT_COLOR,[Dp]:i.CONSTANT_ALPHA,[Up]:i.ONE_MINUS_CONSTANT_ALPHA};function Te(E,O,te,se,me,xe,Ze,de,gt,Xe){if(E===er){g===!0&&(ge(i.BLEND),g=!1);return}if(g===!1&&(_e(i.BLEND),g=!0),E!==_p){if(E!==m||Xe!==R){if((v!==tr||A!==tr)&&(i.blendEquation(i.FUNC_ADD),v=tr,A=tr),Xe)switch(E){case Qr:i.blendFuncSeparate(i.ONE,i.ONE_MINUS_SRC_ALPHA,i.ONE,i.ONE_MINUS_SRC_ALPHA);break;case gu:i.blendFunc(i.ONE,i.ONE);break;case xu:i.blendFuncSeparate(i.ZERO,i.ONE_MINUS_SRC_COLOR,i.ZERO,i.ONE);break;case _u:i.blendFuncSeparate(i.DST_COLOR,i.ONE_MINUS_SRC_ALPHA,i.ZERO,i.ONE);break;default:_t("WebGLState: Invalid blending: ",E);break}else switch(E){case Qr:i.blendFuncSeparate(i.SRC_ALPHA,i.ONE_MINUS_SRC_ALPHA,i.ONE,i.ONE_MINUS_SRC_ALPHA);break;case gu:i.blendFuncSeparate(i.SRC_ALPHA,i.ONE,i.ONE,i.ONE);break;case xu:_t("WebGLState: SubtractiveBlending requires material.premultipliedAlpha = true");break;case _u:_t("WebGLState: MultiplyBlending requires material.premultipliedAlpha = true");break;default:_t("WebGLState: Invalid blending: ",E);break}M=null,y=null,S=null,x=null,b.set(0,0,0),I=0,m=E,R=Xe}return}me=me||O,xe=xe||te,Ze=Ze||se,(O!==v||me!==A)&&(i.blendEquationSeparate(le[O],le[me]),v=O,A=me),(te!==M||se!==y||xe!==S||Ze!==x)&&(i.blendFuncSeparate(Ae[te],Ae[se],Ae[xe],Ae[Ze]),M=te,y=se,S=xe,x=Ze),(de.equals(b)===!1||gt!==I)&&(i.blendColor(de.r,de.g,de.b,gt),b.copy(de),I=gt),m=E,R=!1}function Ne(E,O){E.side===cn?ge(i.CULL_FACE):_e(i.CULL_FACE);let te=E.side===Tn;O&&(te=!te),Se(te),E.blending===Qr&&E.transparent===!1?Te(er):Te(E.blending,E.blendEquation,E.blendSrc,E.blendDst,E.blendEquationAlpha,E.blendSrcAlpha,E.blendDstAlpha,E.blendColor,E.blendAlpha,E.premultipliedAlpha),o.setFunc(E.depthFunc),o.setTest(E.depthTest),o.setMask(E.depthWrite),r.setMask(E.colorWrite);let se=E.stencilWrite;a.setTest(se),se&&(a.setMask(E.stencilWriteMask),a.setFunc(E.stencilFunc,E.stencilRef,E.stencilFuncMask),a.setOp(E.stencilFail,E.stencilZFail,E.stencilZPass)),ze(E.polygonOffset,E.polygonOffsetFactor,E.polygonOffsetUnits),E.alphaToCoverage===!0?_e(i.SAMPLE_ALPHA_TO_COVERAGE):ge(i.SAMPLE_ALPHA_TO_COVERAGE)}function Se(E){L!==E&&(E?i.frontFace(i.CW):i.frontFace(i.CCW),L=E)}function Be(E){E!==mp?(_e(i.CULL_FACE),E!==B&&(E===mu?i.cullFace(i.BACK):E===gp?i.cullFace(i.FRONT):i.cullFace(i.FRONT_AND_BACK))):ge(i.CULL_FACE),B=E}function ie(E){E!==U&&(k&&i.lineWidth(E),U=E)}function ze(E,O,te){E?(_e(i.POLYGON_OFFSET_FILL),(G!==O||W!==te)&&(G=O,W=te,o.getReversed()&&(O=-O,te=-te),i.polygonOffset(O,te))):ge(i.POLYGON_OFFSET_FILL)}function Ue(E){E?_e(i.SCISSOR_TEST):ge(i.SCISSOR_TEST)}function it(E){E===void 0&&(E=i.TEXTURE0+Q-1),re!==E&&(i.activeTexture(E),re=E)}function F(E,O,te){te===void 0&&(re===null?te=i.TEXTURE0+Q-1:te=re);let se=Z[te];se===void 0&&(se={type:void 0,texture:void 0},Z[te]=se),(se.type!==E||se.texture!==O)&&(re!==te&&(i.activeTexture(te),re=te),i.bindTexture(E,O||pe[E]),se.type=E,se.texture=O)}function bt(){let E=Z[re];E!==void 0&&E.type!==void 0&&(i.bindTexture(E.type,null),E.type=void 0,E.texture=void 0)}function ke(){try{i.compressedTexImage2D(...arguments)}catch(E){_t("WebGLState:",E)}}function st(){try{i.compressedTexImage3D(...arguments)}catch(E){_t("WebGLState:",E)}}function Me(){try{i.texSubImage2D(...arguments)}catch(E){_t("WebGLState:",E)}}function St(){try{i.texSubImage3D(...arguments)}catch(E){_t("WebGLState:",E)}}function tt(){try{i.compressedTexSubImage2D(...arguments)}catch(E){_t("WebGLState:",E)}}function ht(){try{i.compressedTexSubImage3D(...arguments)}catch(E){_t("WebGLState:",E)}}function C(){try{i.texStorage2D(...arguments)}catch(E){_t("WebGLState:",E)}}function w(){try{i.texStorage3D(...arguments)}catch(E){_t("WebGLState:",E)}}function Y(){try{i.texImage2D(...arguments)}catch(E){_t("WebGLState:",E)}}function fe(){try{i.texImage3D(...arguments)}catch(E){_t("WebGLState:",E)}}function oe(E){return f[E]!==void 0?f[E]:i.getParameter(E)}function Ie(E,O){f[E]!==O&&(i.pixelStorei(E,O),f[E]=O)}function Ce(E){V.equals(E)===!1&&(i.scissor(E.x,E.y,E.z,E.w),V.copy(E))}function ae(E){ue.equals(E)===!1&&(i.viewport(E.x,E.y,E.z,E.w),ue.copy(E))}function ce(E,O){let te=l.get(O);te===void 0&&(te=new WeakMap,l.set(O,te));let se=te.get(E);se===void 0&&(se=i.getUniformBlockIndex(O,E.name),i.uniformBlockBinding(O,se,se),te.set(E,se))}function Pe(E,O,te){let me=l.get(O).get(E);c[me]!==te&&(i.bindBufferBase(i.UNIFORM_BUFFER,me,te),c[me]=te)}function je(){i.disable(i.BLEND),i.disable(i.CULL_FACE),i.disable(i.DEPTH_TEST),i.disable(i.POLYGON_OFFSET_FILL),i.disable(i.SCISSOR_TEST),i.disable(i.STENCIL_TEST),i.disable(i.SAMPLE_ALPHA_TO_COVERAGE),i.blendEquation(i.FUNC_ADD),i.blendFunc(i.ONE,i.ZERO),i.blendFuncSeparate(i.ONE,i.ZERO,i.ONE,i.ZERO),i.blendColor(0,0,0,0),i.colorMask(!0,!0,!0,!0),i.clearColor(0,0,0,0),i.depthMask(!0),i.depthFunc(i.LESS),o.setReversed(!1),i.clearDepth(1),i.stencilMask(4294967295),i.stencilFunc(i.ALWAYS,0,4294967295),i.stencilOp(i.KEEP,i.KEEP,i.KEEP),i.clearStencil(0),i.cullFace(i.BACK),i.frontFace(i.CCW),i.polygonOffset(0,0),i.activeTexture(i.TEXTURE0),i.bindFramebuffer(i.FRAMEBUFFER,null),i.bindFramebuffer(i.DRAW_FRAMEBUFFER,null),i.bindFramebuffer(i.READ_FRAMEBUFFER,null),i.useProgram(null),i.lineWidth(1),i.scissor(0,0,i.canvas.width,i.canvas.height),i.viewport(0,0,i.canvas.width,i.canvas.height),i.pixelStorei(i.PACK_ALIGNMENT,4),i.pixelStorei(i.UNPACK_ALIGNMENT,4),i.pixelStorei(i.UNPACK_FLIP_Y_WEBGL,!1),i.pixelStorei(i.UNPACK_PREMULTIPLY_ALPHA_WEBGL,!1),i.pixelStorei(i.UNPACK_COLORSPACE_CONVERSION_WEBGL,i.BROWSER_DEFAULT_WEBGL),i.pixelStorei(i.PACK_ROW_LENGTH,0),i.pixelStorei(i.PACK_SKIP_PIXELS,0),i.pixelStorei(i.PACK_SKIP_ROWS,0),i.pixelStorei(i.UNPACK_ROW_LENGTH,0),i.pixelStorei(i.UNPACK_IMAGE_HEIGHT,0),i.pixelStorei(i.UNPACK_SKIP_PIXELS,0),i.pixelStorei(i.UNPACK_SKIP_ROWS,0),i.pixelStorei(i.UNPACK_SKIP_IMAGES,0),h={},f={},re=null,Z={},u={},c={},d=new WeakMap,p=[],_=null,g=!1,m=null,v=null,M=null,y=null,A=null,S=null,x=null,b=new ot(0,0,0),I=0,R=!1,L=null,B=null,U=null,G=null,W=null,V.set(0,0,i.canvas.width,i.canvas.height),ue.set(0,0,i.canvas.width,i.canvas.height),r.reset(),o.reset(),a.reset()}return{buffers:{color:r,depth:o,stencil:a},enable:_e,disable:ge,bindFramebuffer:wt,getBoundFramebuffer:Ve,drawBuffers:$e,useProgram:dt,setBlending:Te,setMaterial:Ne,setFlipSided:Se,setCullFace:Be,setLineWidth:ie,setPolygonOffset:ze,setScissorTest:Ue,activeTexture:it,bindTexture:F,unbindTexture:bt,compressedTexImage2D:ke,compressedTexImage3D:st,texImage2D:Y,texImage3D:fe,pixelStorei:Ie,getParameter:oe,updateUBOMapping:ce,uniformBlockBinding:Pe,texStorage2D:C,texStorage3D:w,texSubImage2D:Me,texSubImage3D:St,compressedTexSubImage2D:tt,compressedTexSubImage3D:ht,scissor:Ce,viewport:ae,reset:je}}function s1(i,e,t,n,s,r,o){let a=e.has("WEBGL_multisampled_render_to_texture")?e.get("WEBGL_multisampled_render_to_texture"):null,c=typeof navigator>"u"?!1:/OculusBrowser/g.test(navigator.userAgent),l=new ye,h=new WeakMap,f=new Set,u,d=new WeakMap,p=new Set,_=new FinalizationRegistry(C=>p.delete(C)),g=!1;try{g=typeof OffscreenCanvas<"u"&&new OffscreenCanvas(1,1).getContext("2d")!==null}catch{}function m(C,w){return g?new OffscreenCanvas(C,w):Ir("canvas")}function v(C,w,Y){let fe=1,oe=ht(C);if((oe.width>Y||oe.height>Y)&&(fe=Y/Math.max(oe.width,oe.height)),fe<1)if(typeof HTMLImageElement<"u"&&C instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&C instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&C instanceof ImageBitmap||typeof VideoFrame<"u"&&C instanceof VideoFrame){let Ie=Math.floor(fe*oe.width),Ce=Math.floor(fe*oe.height);u===void 0&&(u=m(Ie,Ce));let ae=w?m(Ie,Ce):u;return ae.width=Ie,ae.height=Ce,ae.getContext("2d").drawImage(C,0,0,Ie,Ce),ut("WebGLRenderer: Texture has been resized from ("+oe.width+"x"+oe.height+") to ("+Ie+"x"+Ce+")."),ae}else return"data"in C&&ut("WebGLRenderer: Image in DataTexture is too big ("+oe.width+"x"+oe.height+")."),C;return C}function M(C){return C.type===wn&&(e.has("OES_texture_float_linear")===!1||e.has("EXT_color_buffer_float")===!1)?!1:C.generateMipmaps}function y(C){i.generateMipmap(C)}function A(C){return C.isWebGLCubeRenderTarget?i.TEXTURE_CUBE_MAP:C.isWebGL3DRenderTarget?i.TEXTURE_3D:C.isWebGLArrayRenderTarget||C.isCompressedArrayTexture?i.TEXTURE_2D_ARRAY:i.TEXTURE_2D}function S(C,w,Y,fe,oe,Ie=!1){if(C!==null){if(i[C]!==void 0)return i[C];ut("WebGLRenderer: Attempt to use non-existing WebGL internal format '"+C+"'")}let Ce;fe&&(Ce=e.get("EXT_texture_norm16"),Ce||ut("WebGLRenderer: Unable to use normalized textures without EXT_texture_norm16 extension"));let ae=w;if(w===i.RED&&(Y===i.FLOAT&&(ae=i.R32F),Y===i.HALF_FLOAT&&(ae=i.R16F),Y===i.UNSIGNED_BYTE&&(ae=i.R8),Y===i.UNSIGNED_SHORT&&Ce&&(ae=Ce.R16_EXT),Y===i.SHORT&&Ce&&(ae=Ce.R16_SNORM_EXT)),w===i.RED_INTEGER&&(Y===i.UNSIGNED_BYTE&&(ae=i.R8UI),Y===i.UNSIGNED_SHORT&&(ae=i.R16UI),Y===i.UNSIGNED_INT&&(ae=i.R32UI),Y===i.BYTE&&(ae=i.R8I),Y===i.SHORT&&(ae=i.R16I),Y===i.INT&&(ae=i.R32I)),w===i.RG&&(Y===i.FLOAT&&(ae=i.RG32F),Y===i.HALF_FLOAT&&(ae=i.RG16F),Y===i.UNSIGNED_BYTE&&(ae=i.RG8),Y===i.UNSIGNED_SHORT&&Ce&&(ae=Ce.RG16_EXT),Y===i.SHORT&&Ce&&(ae=Ce.RG16_SNORM_EXT)),w===i.RG_INTEGER&&(Y===i.UNSIGNED_BYTE&&(ae=i.RG8UI),Y===i.UNSIGNED_SHORT&&(ae=i.RG16UI),Y===i.UNSIGNED_INT&&(ae=i.RG32UI),Y===i.BYTE&&(ae=i.RG8I),Y===i.SHORT&&(ae=i.RG16I),Y===i.INT&&(ae=i.RG32I)),w===i.RGB_INTEGER&&(Y===i.UNSIGNED_BYTE&&(ae=i.RGB8UI),Y===i.UNSIGNED_SHORT&&(ae=i.RGB16UI),Y===i.UNSIGNED_INT&&(ae=i.RGB32UI),Y===i.BYTE&&(ae=i.RGB8I),Y===i.SHORT&&(ae=i.RGB16I),Y===i.INT&&(ae=i.RGB32I)),w===i.RGBA_INTEGER&&(Y===i.UNSIGNED_BYTE&&(ae=i.RGBA8UI),Y===i.UNSIGNED_SHORT&&(ae=i.RGBA16UI),Y===i.UNSIGNED_INT&&(ae=i.RGBA32UI),Y===i.BYTE&&(ae=i.RGBA8I),Y===i.SHORT&&(ae=i.RGBA16I),Y===i.INT&&(ae=i.RGBA32I)),w===i.RGB&&(Y===i.UNSIGNED_SHORT&&Ce&&(ae=Ce.RGB16_EXT),Y===i.SHORT&&Ce&&(ae=Ce.RGB16_SNORM_EXT),Y===i.UNSIGNED_INT_5_9_9_9_REV&&(ae=i.RGB9_E5),Y===i.UNSIGNED_INT_10F_11F_11F_REV&&(ae=i.R11F_G11F_B10F)),w===i.RGBA){let ce=Ie?Do:Dt.getTransfer(oe);Y===i.FLOAT&&(ae=i.RGBA32F),Y===i.HALF_FLOAT&&(ae=i.RGBA16F),Y===i.UNSIGNED_BYTE&&(ae=ce===Kt?i.SRGB8_ALPHA8:i.RGBA8),Y===i.UNSIGNED_SHORT&&Ce&&(ae=Ce.RGBA16_EXT),Y===i.SHORT&&Ce&&(ae=Ce.RGBA16_SNORM_EXT),Y===i.UNSIGNED_SHORT_4_4_4_4&&(ae=i.RGBA4),Y===i.UNSIGNED_SHORT_5_5_5_1&&(ae=i.RGB5_A1)}return(ae===i.R16F||ae===i.R32F||ae===i.RG16F||ae===i.RG32F||ae===i.RGBA16F||ae===i.RGBA32F)&&e.get("EXT_color_buffer_float"),ae}function x(C,w){let Y;return C?w===null||w===Ti||w===nr?Y=i.DEPTH24_STENCIL8:w===wn?Y=i.DEPTH32F_STENCIL8:w===to&&(Y=i.DEPTH24_STENCIL8,ut("DepthTexture: 16 bit depth attachment is not supported with stencil. Using 24-bit attachment.")):w===null||w===Ti||w===nr?Y=i.DEPTH_COMPONENT24:w===wn?Y=i.DEPTH_COMPONENT32F:w===to&&(Y=i.DEPTH_COMPONENT16),Y}function b(C,w){return M(C)===!0||C.isFramebufferTexture&&C.minFilter!==jt&&C.minFilter!==mn?Math.log2(Math.max(w.width,w.height))+1:C.mipmaps.length>0?C.mipmaps.length:C.isCompressedTexture&&Array.isArray(C.image)?w.mipmaps.length:1}function I(C){let w=new WeakRef(C);n.get(C).__ref=w,p.add(w),_.register(C,w,w)}function R(C){let w=n.get(C).__ref;w!==void 0&&(p.delete(w),_.unregister(w))}function L(C){U(C.target)}function B(C){G(C.target)}function U(C){C.removeEventListener("dispose",L),R(C),Q(C),C.isVideoTexture&&h.delete(C),C.isHTMLTexture&&f.delete(C)}function G(C){C.removeEventListener("dispose",B),R(C),J(C)}function W(){for(let C of p){let w=C.deref();w!==void 0&&(w.isRenderTarget===!0?G(w):U(w))}p.clear(),f.clear()}function Q(C){let w=n.get(C);if(w.__webglInit===void 0)return;let Y=C.source,fe=d.get(Y);if(fe){let oe=fe[w.__cacheKey];oe.usedTimes--,oe.usedTimes===0&&k(C),Object.keys(fe).length===0&&d.delete(Y)}n.remove(C)}function k(C){let w=n.get(C);i.deleteTexture(w.__webglTexture);let Y=C.source,fe=d.get(Y);delete fe[w.__cacheKey],o.memory.textures--}function J(C){let w=n.get(C);w.__depthDisposeCallback&&w.__depthDisposeCallback();let Y=C.depthTexture;if(Y&&Y.renderTarget===C&&U(Y),C.isWebGLCubeRenderTarget)for(let oe=0;oe<6;oe++){if(Array.isArray(w.__webglFramebuffer[oe]))for(let Ie=0;Ie<w.__webglFramebuffer[oe].length;Ie++)i.deleteFramebuffer(w.__webglFramebuffer[oe][Ie]);else i.deleteFramebuffer(w.__webglFramebuffer[oe]);w.__webglDepthbuffer&&i.deleteRenderbuffer(w.__webglDepthbuffer[oe])}else{if(Array.isArray(w.__webglFramebuffer))for(let oe=0;oe<w.__webglFramebuffer.length;oe++)i.deleteFramebuffer(w.__webglFramebuffer[oe]);else i.deleteFramebuffer(w.__webglFramebuffer);if(w.__webglDepthbuffer&&i.deleteRenderbuffer(w.__webglDepthbuffer),w.__webglMultisampledFramebuffer&&i.deleteFramebuffer(w.__webglMultisampledFramebuffer),w.__webglColorRenderbuffer)for(let oe=0;oe<w.__webglColorRenderbuffer.length;oe++)w.__webglColorRenderbuffer[oe]&&i.deleteRenderbuffer(w.__webglColorRenderbuffer[oe]);w.__webglDepthRenderbuffer&&i.deleteRenderbuffer(w.__webglDepthRenderbuffer)}let fe=C.textures;for(let oe=0,Ie=fe.length;oe<Ie;oe++){let Ce=n.get(fe[oe]);Ce.__webglTexture&&(i.deleteTexture(Ce.__webglTexture),o.memory.textures--),n.remove(fe[oe])}n.remove(C)}let j=0;function re(){j=0}function Z(){return j}function he(C){j=C}function Re(){let C=j;return C>=s.maxTextures&&ut("WebGLTextures: Trying to use "+(C+1)+" texture units while this GPU supports only "+s.maxTextures),j+=1,C}function V(C){let w=[];return w.push(C.wrapS),w.push(C.wrapT),w.push(C.wrapR||0),w.push(C.magFilter),w.push(C.minFilter),w.push(C.anisotropy),w.push(C.internalFormat),w.push(C.format),w.push(C.type),w.push(C.generateMipmaps),w.push(C.mipmapsAutoUpdate),w.push(C.premultiplyAlpha),w.push(C.flipY),w.push(C.unpackAlignment),w.push(C.colorSpace),w.join()}function ue(C,w){let Y=n.get(C);if(C.isVideoTexture&&St(C),C.isRenderTargetTexture===!1&&C.isExternalTexture!==!0&&C.version>0&&Y.__version!==C.version){let fe=C.image;if(fe===null)ut("WebGLRenderer: Texture marked for update but no image data found.");else if(fe.complete===!1)ut("WebGLRenderer: Texture marked for update but image is incomplete");else{Te(Y,C,w);return}}else C.isExternalTexture&&(Y.__webglTexture=C.sourceTexture?C.sourceTexture:null);t.bindTexture(i.TEXTURE_2D,Y.__webglTexture,i.TEXTURE0+w)}function we(C,w){let Y=n.get(C);if(C.isRenderTargetTexture===!1&&C.version>0&&Y.__version!==C.version){Te(Y,C,w);return}else C.isExternalTexture&&(Y.__webglTexture=C.sourceTexture?C.sourceTexture:null);t.bindTexture(i.TEXTURE_2D_ARRAY,Y.__webglTexture,i.TEXTURE0+w)}function pe(C,w){let Y=n.get(C);if(C.isRenderTargetTexture===!1&&C.version>0&&Y.__version!==C.version){Te(Y,C,w);return}t.bindTexture(i.TEXTURE_3D,Y.__webglTexture,i.TEXTURE0+w)}function _e(C,w){let Y=n.get(C);if(C.version>0&&Y.__version!==C.version){Ne(Y,C,w);return}t.bindTexture(i.TEXTURE_CUBE_MAP,Y.__webglTexture,i.TEXTURE0+w)}let ge={[Li]:i.REPEAT,[oi]:i.CLAMP_TO_EDGE,[Cr]:i.MIRRORED_REPEAT},wt={[jt]:i.NEAREST,[eo]:i.NEAREST_MIPMAP_NEAREST,[ga]:i.NEAREST_MIPMAP_LINEAR,[mn]:i.LINEAR,[nl]:i.LINEAR_MIPMAP_NEAREST,[zi]:i.LINEAR_MIPMAP_LINEAR},Ve={[Hp]:i.NEVER,[ku]:i.ALWAYS,[Wp]:i.LESS,[Bu]:i.LEQUAL,[Xp]:i.EQUAL,[zu]:i.GEQUAL,[qp]:i.GREATER,[Kp]:i.NOTEQUAL};function $e(C,w){let Y=w.magFilter,fe=w.minFilter;if(w.type===wn&&w.format!==Ni&&w.format!==ki&&e.has("OES_texture_float_linear")===!1&&((Y!==jt||fe!==jt&&fe!==eo)&&ci("WebGLRenderer: Unable to use linear filtering with floating point textures. OES_texture_float_linear not supported on this device. Falling back to nearest filtering."),Y=jt,fe=fe!==jt&&fe!==mn&&w.mipmaps.length>0?eo:jt),i.texParameteri(C,i.TEXTURE_WRAP_S,ge[w.wrapS]),i.texParameteri(C,i.TEXTURE_WRAP_T,ge[w.wrapT]),(C===i.TEXTURE_3D||C===i.TEXTURE_2D_ARRAY)&&i.texParameteri(C,i.TEXTURE_WRAP_R,ge[w.wrapR]),i.texParameteri(C,i.TEXTURE_MAG_FILTER,wt[Y]),i.texParameteri(C,i.TEXTURE_MIN_FILTER,wt[fe]),w.compareFunction&&(i.texParameteri(C,i.TEXTURE_COMPARE_MODE,i.COMPARE_REF_TO_TEXTURE),i.texParameteri(C,i.TEXTURE_COMPARE_FUNC,Ve[w.compareFunction])),e.has("EXT_texture_filter_anisotropic")===!0){if(w.magFilter===jt||w.minFilter!==ga&&w.minFilter!==zi||w.type===wn&&e.has("OES_texture_float_linear")===!1)return;if(w.anisotropy>1||n.get(w).__currentAnisotropy){let oe=e.get("EXT_texture_filter_anisotropic");i.texParameterf(C,oe.TEXTURE_MAX_ANISOTROPY_EXT,Math.min(w.anisotropy,s.getMaxAnisotropy())),n.get(w).__currentAnisotropy=w.anisotropy}}}function dt(C,w){let Y=!1;C.__webglInit===void 0&&(C.__webglInit=!0,w.addEventListener("dispose",L),I(w));let fe=w.source,oe=d.get(fe);oe===void 0&&(oe={},d.set(fe,oe));let Ie=V(w);if(Ie!==C.__cacheKey){oe[Ie]===void 0&&(oe[Ie]={texture:i.createTexture(),usedTimes:0},o.memory.textures++,Y=!0),oe[Ie].usedTimes++;let Ce=oe[C.__cacheKey];Ce!==void 0&&(oe[C.__cacheKey].usedTimes--,Ce.usedTimes===0&&k(w)),C.__cacheKey=Ie,C.__webglTexture=oe[Ie].texture}return Y}function le(C,w,Y){return Math.floor(Math.floor(C/Y)/w)}function Ae(C,w,Y,fe){let Ie=C.updateRanges;if(Ie.length===0)t.texSubImage2D(i.TEXTURE_2D,0,0,0,w.width,w.height,Y,fe,w.data);else{Ie.sort((je,E)=>je.start-E.start);let Ce=0;for(let je=1;je<Ie.length;je++){let E=Ie[Ce],O=Ie[je],te=E.start+E.count,se=le(O.start,w.width,4),me=le(E.start,w.width,4);O.start<=te+1&&se===me&&le(O.start+O.count-1,w.width,4)===se?E.count=Math.max(E.count,O.start+O.count-E.start):(++Ce,Ie[Ce]=O)}Ie.length=Ce+1;let ae=t.getParameter(i.UNPACK_ROW_LENGTH),ce=t.getParameter(i.UNPACK_SKIP_PIXELS),Pe=t.getParameter(i.UNPACK_SKIP_ROWS);t.pixelStorei(i.UNPACK_ROW_LENGTH,w.width);for(let je=0,E=Ie.length;je<E;je++){let O=Ie[je],te=Math.floor(O.start/4),se=Math.ceil(O.count/4),me=te%w.width,xe=Math.floor(te/w.width),Ze=se,de=1;t.pixelStorei(i.UNPACK_SKIP_PIXELS,me),t.pixelStorei(i.UNPACK_SKIP_ROWS,xe),t.texSubImage2D(i.TEXTURE_2D,0,me,xe,Ze,de,Y,fe,w.data)}C.clearUpdateRanges(),t.pixelStorei(i.UNPACK_ROW_LENGTH,ae),t.pixelStorei(i.UNPACK_SKIP_PIXELS,ce),t.pixelStorei(i.UNPACK_SKIP_ROWS,Pe)}}function Te(C,w,Y){let fe=i.TEXTURE_2D;(w.isDataArrayTexture||w.isCompressedArrayTexture)&&(fe=i.TEXTURE_2D_ARRAY),w.isData3DTexture&&(fe=i.TEXTURE_3D);let oe=dt(C,w),Ie=w.source;t.bindTexture(fe,C.__webglTexture,i.TEXTURE0+Y);let Ce=n.get(Ie);if(Ie.version!==Ce.__version||oe===!0){if(t.activeTexture(i.TEXTURE0+Y),(typeof ImageBitmap<"u"&&w.image instanceof ImageBitmap)===!1){let de=Dt.getPrimaries(Dt.workingColorSpace),gt=w.colorSpace===gs?null:Dt.getPrimaries(w.colorSpace),Xe=w.colorSpace===gs||de===gt?i.NONE:i.BROWSER_DEFAULT_WEBGL;t.pixelStorei(i.UNPACK_FLIP_Y_WEBGL,w.flipY),t.pixelStorei(i.UNPACK_PREMULTIPLY_ALPHA_WEBGL,w.premultiplyAlpha),t.pixelStorei(i.UNPACK_COLORSPACE_CONVERSION_WEBGL,Xe)}t.pixelStorei(i.UNPACK_ALIGNMENT,w.unpackAlignment);let ce=v(w.image,!1,s.maxTextureSize);ce=tt(w,ce);let Pe=r.convert(w.format,w.colorSpace),je=r.convert(w.type),E=S(w.internalFormat,Pe,je,w.normalized,w.colorSpace,w.isVideoTexture);$e(fe,w);let O,te=w.mipmaps,se=w.isVideoTexture!==!0,me=Ce.__version===void 0||oe===!0,xe=Ie.dataReady,Ze=b(w,ce);if(w.isDepthTexture)E=x(w.format===ki,w.type),me&&(se?t.texStorage2D(i.TEXTURE_2D,1,E,ce.width,ce.height):t.texImage2D(i.TEXTURE_2D,0,E,ce.width,ce.height,0,Pe,je,null));else if(w.isDataTexture)if(te.length>0){se&&me&&t.texStorage2D(i.TEXTURE_2D,Ze,E,te[0].width,te[0].height);for(let de=0,gt=te.length;de<gt;de++)O=te[de],se?xe&&t.texSubImage2D(i.TEXTURE_2D,de,0,0,O.width,O.height,Pe,je,O.data):t.texImage2D(i.TEXTURE_2D,de,E,O.width,O.height,0,Pe,je,O.data);w.generateMipmaps=!1}else se?(me&&t.texStorage2D(i.TEXTURE_2D,Ze,E,ce.width,ce.height),xe&&Ae(w,ce,Pe,je)):t.texImage2D(i.TEXTURE_2D,0,E,ce.width,ce.height,0,Pe,je,ce.data);else if(w.isCompressedTexture)if(w.isCompressedArrayTexture){se&&me&&t.texStorage3D(i.TEXTURE_2D_ARRAY,Ze,E,te[0].width,te[0].height,ce.depth);for(let de=0,gt=te.length;de<gt;de++)if(O=te[de],w.format!==hi)if(Pe!==null)if(se){if(xe)if(w.layerUpdates.size>0){let Xe=$u(O.width,O.height,w.format,w.type);for(let be of w.layerUpdates){let xt=O.data.subarray(be*Xe/O.data.BYTES_PER_ELEMENT,(be+1)*Xe/O.data.BYTES_PER_ELEMENT);t.compressedTexSubImage3D(i.TEXTURE_2D_ARRAY,de,0,0,be,O.width,O.height,1,Pe,xt)}}else t.compressedTexSubImage3D(i.TEXTURE_2D_ARRAY,de,0,0,0,O.width,O.height,ce.depth,Pe,O.data)}else t.compressedTexImage3D(i.TEXTURE_2D_ARRAY,de,E,O.width,O.height,ce.depth,0,O.data,0,0);else ut("WebGLRenderer: Attempt to load unsupported compressed texture format in .uploadTexture()");else se?xe&&t.texSubImage3D(i.TEXTURE_2D_ARRAY,de,0,0,0,O.width,O.height,ce.depth,Pe,je,O.data):t.texImage3D(i.TEXTURE_2D_ARRAY,de,E,O.width,O.height,ce.depth,0,Pe,je,O.data);w.layerUpdates.size>0&&w.clearLayerUpdates()}else{se&&me&&t.texStorage2D(i.TEXTURE_2D,Ze,E,te[0].width,te[0].height);for(let de=0,gt=te.length;de<gt;de++)O=te[de],w.format!==hi?Pe!==null?se?xe&&t.compressedTexSubImage2D(i.TEXTURE_2D,de,0,0,O.width,O.height,Pe,O.data):t.compressedTexImage2D(i.TEXTURE_2D,de,E,O.width,O.height,0,O.data):ut("WebGLRenderer: Attempt to load unsupported compressed texture format in .uploadTexture()"):se?xe&&t.texSubImage2D(i.TEXTURE_2D,de,0,0,O.width,O.height,Pe,je,O.data):t.texImage2D(i.TEXTURE_2D,de,E,O.width,O.height,0,Pe,je,O.data)}else if(w.isDataArrayTexture)if(se){if(me&&t.texStorage3D(i.TEXTURE_2D_ARRAY,Ze,E,ce.width,ce.height,ce.depth),xe)if(w.layerUpdates.size>0){let de=$u(ce.width,ce.height,w.format,w.type);for(let gt of w.layerUpdates){let Xe=ce.data.subarray(gt*de/ce.data.BYTES_PER_ELEMENT,(gt+1)*de/ce.data.BYTES_PER_ELEMENT);t.texSubImage3D(i.TEXTURE_2D_ARRAY,0,0,0,gt,ce.width,ce.height,1,Pe,je,Xe)}w.clearLayerUpdates()}else t.texSubImage3D(i.TEXTURE_2D_ARRAY,0,0,0,0,ce.width,ce.height,ce.depth,Pe,je,ce.data)}else t.texImage3D(i.TEXTURE_2D_ARRAY,0,E,ce.width,ce.height,ce.depth,0,Pe,je,ce.data);else if(w.isData3DTexture)se?(me&&t.texStorage3D(i.TEXTURE_3D,Ze,E,ce.width,ce.height,ce.depth),xe&&t.texSubImage3D(i.TEXTURE_3D,0,0,0,0,ce.width,ce.height,ce.depth,Pe,je,ce.data)):t.texImage3D(i.TEXTURE_3D,0,E,ce.width,ce.height,ce.depth,0,Pe,je,ce.data);else if(w.isFramebufferTexture){if(me)if(se)t.texStorage2D(i.TEXTURE_2D,Ze,E,ce.width,ce.height);else{let de=ce.width,gt=ce.height;for(let Xe=0;Xe<Ze;Xe++)t.texImage2D(i.TEXTURE_2D,Xe,E,de,gt,0,Pe,je,null),de>>=1,gt>>=1}}else if(w.isHTMLTexture){if(typeof i.texElementSubImage2D=="function"){let de=i.canvas;if(de.getAttribute("content")!=="drawable"&&de.setAttribute("content","drawable"),ce.hasAttribute("drawable")||ce.setAttribute("drawable",""),ce.parentNode!==de){de.appendChild(ce),f.add(w),de.onpaint=xt=>{let Vt=xt.changedElements;for(let Ot of f)Vt.includes(Ot.image)&&(Ot.needsUpdate=!0)},de.requestPaint();return}let gt;try{gt=de.getElementImageDefaultSize(ce)}catch(xt){if(xt.name!=="InvalidStateError")throw xt;de.requestPaint();return}let Xe=Math.ceil(gt.width),be=Math.ceil(gt.height);if(Xe===0||be===0)return;(me||C.__width!==Xe||C.__height!==be)&&(t.texImage2D(i.TEXTURE_2D,0,i.RGBA8,Xe,be,0,i.RGBA,i.UNSIGNED_BYTE,null),C.__width=Xe,C.__height=be),i.texElementSubImage2D(i.TEXTURE_2D,0,0,0,ce,{width:Xe,height:be}),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,i.LINEAR),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_S,i.CLAMP_TO_EDGE),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_T,i.CLAMP_TO_EDGE)}}else if(te.length>0){if(se&&me){let de=ht(te[0]);t.texStorage2D(i.TEXTURE_2D,Ze,E,de.width,de.height)}for(let de=0,gt=te.length;de<gt;de++)O=te[de],se?xe&&t.texSubImage2D(i.TEXTURE_2D,de,0,0,Pe,je,O):t.texImage2D(i.TEXTURE_2D,de,E,Pe,je,O);w.generateMipmaps=!1}else if(se){if(me){let de=ht(ce);t.texStorage2D(i.TEXTURE_2D,Ze,E,de.width,de.height)}xe&&t.texSubImage2D(i.TEXTURE_2D,0,0,0,Pe,je,ce)}else t.texImage2D(i.TEXTURE_2D,0,E,Pe,je,ce);M(w)&&w.mipmapsAutoUpdate===!0&&y(fe),Ce.__version=Ie.version,w.onUpdate&&w.onUpdate(w)}C.__version=w.version}function Ne(C,w,Y){if(w.image.length!==6)return;let fe=dt(C,w),oe=w.source;t.bindTexture(i.TEXTURE_CUBE_MAP,C.__webglTexture,i.TEXTURE0+Y);let Ie=n.get(oe);if(oe.version!==Ie.__version||fe===!0){t.activeTexture(i.TEXTURE0+Y);let Ce=Dt.getPrimaries(Dt.workingColorSpace),ae=w.colorSpace===gs?null:Dt.getPrimaries(w.colorSpace),ce=w.colorSpace===gs||Ce===ae?i.NONE:i.BROWSER_DEFAULT_WEBGL;t.pixelStorei(i.UNPACK_FLIP_Y_WEBGL,w.flipY),t.pixelStorei(i.UNPACK_PREMULTIPLY_ALPHA_WEBGL,w.premultiplyAlpha),t.pixelStorei(i.UNPACK_ALIGNMENT,w.unpackAlignment),t.pixelStorei(i.UNPACK_COLORSPACE_CONVERSION_WEBGL,ce);let Pe=w.isCompressedTexture||w.image[0].isCompressedTexture,je=w.image[0]&&w.image[0].isDataTexture,E=[];for(let be=0;be<6;be++)!Pe&&!je?E[be]=v(w.image[be],!0,s.maxCubemapSize):E[be]=je?w.image[be].image:w.image[be],E[be]=tt(w,E[be]);let O=E[0],te=r.convert(w.format,w.colorSpace),se=r.convert(w.type),me=S(w.internalFormat,te,se,w.normalized,w.colorSpace),xe=w.isVideoTexture!==!0,Ze=Ie.__version===void 0||fe===!0,de=oe.dataReady,gt=b(w,O);$e(i.TEXTURE_CUBE_MAP,w);let Xe;if(w.isDepthTexture){if(me=x(w.format===ki,w.type),Ze)if(xe)t.texStorage2D(i.TEXTURE_CUBE_MAP,1,me,O.width,O.height);else for(let be=0;be<6;be++)t.texImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,0,me,O.width,O.height,0,te,se,null)}else if(Pe){xe&&Ze&&t.texStorage2D(i.TEXTURE_CUBE_MAP,gt,me,O.width,O.height);for(let be=0;be<6;be++){Xe=E[be].mipmaps;for(let xt=0;xt<Xe.length;xt++){let Vt=Xe[xt];w.format!==hi?te!==null?xe?de&&t.compressedTexSubImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt,0,0,Vt.width,Vt.height,te,Vt.data):t.compressedTexImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt,me,Vt.width,Vt.height,0,Vt.data):ut("WebGLRenderer: Attempt to load unsupported compressed texture format in .setTextureCube()"):xe?de&&t.texSubImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt,0,0,Vt.width,Vt.height,te,se,Vt.data):t.texImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt,me,Vt.width,Vt.height,0,te,se,Vt.data)}}}else{if(Xe=w.mipmaps,xe&&Ze){Xe.length>0&&gt++;let be=ht(E[0]);t.texStorage2D(i.TEXTURE_CUBE_MAP,gt,me,be.width,be.height)}for(let be=0;be<6;be++)if(je){xe?de&&t.texSubImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,0,0,0,E[be].width,E[be].height,te,se,E[be].data):t.texImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,0,me,E[be].width,E[be].height,0,te,se,E[be].data);for(let xt=0;xt<Xe.length;xt++){let Ot=Xe[xt].image[be].image;xe?de&&t.texSubImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt+1,0,0,Ot.width,Ot.height,te,se,Ot.data):t.texImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt+1,me,Ot.width,Ot.height,0,te,se,Ot.data)}}else{xe?de&&t.texSubImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,0,0,0,te,se,E[be]):t.texImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,0,me,te,se,E[be]);for(let xt=0;xt<Xe.length;xt++){let Vt=Xe[xt];xe?de&&t.texSubImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt+1,0,0,te,se,Vt.image[be]):t.texImage2D(i.TEXTURE_CUBE_MAP_POSITIVE_X+be,xt+1,me,te,se,Vt.image[be])}}}M(w)&&w.mipmapsAutoUpdate===!0&&y(i.TEXTURE_CUBE_MAP),Ie.__version=oe.version,w.onUpdate&&w.onUpdate(w)}C.__version=w.version}function Se(C,w,Y,fe,oe,Ie){let Ce=r.convert(Y.format,Y.colorSpace),ae=r.convert(Y.type),ce=S(Y.internalFormat,Ce,ae,Y.normalized,Y.colorSpace),Pe=n.get(w),je=n.get(Y);if(je.__renderTarget=w,!Pe.__hasExternalTextures){let E=Math.max(1,w.width>>Ie),O=Math.max(1,w.height>>Ie);oe===i.TEXTURE_3D||oe===i.TEXTURE_2D_ARRAY?t.texImage3D(oe,Ie,ce,E,O,w.depth,0,Ce,ae,null):t.texImage2D(oe,Ie,ce,E,O,0,Ce,ae,null)}t.bindFramebuffer(i.FRAMEBUFFER,C),Me(w)?a.framebufferTexture2DMultisampleEXT(i.FRAMEBUFFER,fe,oe,je.__webglTexture,0,st(w)):(oe===i.TEXTURE_2D||oe>=i.TEXTURE_CUBE_MAP_POSITIVE_X&&oe<=i.TEXTURE_CUBE_MAP_NEGATIVE_Z)&&i.framebufferTexture2D(i.FRAMEBUFFER,fe,oe,je.__webglTexture,Ie),t.bindFramebuffer(i.FRAMEBUFFER,null)}function Be(C,w,Y){if(i.bindRenderbuffer(i.RENDERBUFFER,C),w.depthBuffer){let fe=w.depthTexture,oe=fe&&fe.isDepthTexture?fe.type:null,Ie=x(w.stencilBuffer,oe),Ce=w.stencilBuffer?i.DEPTH_STENCIL_ATTACHMENT:i.DEPTH_ATTACHMENT;Me(w)?a.renderbufferStorageMultisampleEXT(i.RENDERBUFFER,st(w),Ie,w.width,w.height):Y?i.renderbufferStorageMultisample(i.RENDERBUFFER,st(w),Ie,w.width,w.height):i.renderbufferStorage(i.RENDERBUFFER,Ie,w.width,w.height),i.framebufferRenderbuffer(i.FRAMEBUFFER,Ce,i.RENDERBUFFER,C)}else{let fe=w.textures;for(let oe=0;oe<fe.length;oe++){let Ie=fe[oe],Ce=r.convert(Ie.format,Ie.colorSpace),ae=r.convert(Ie.type),ce=S(Ie.internalFormat,Ce,ae,Ie.normalized,Ie.colorSpace);Me(w)?a.renderbufferStorageMultisampleEXT(i.RENDERBUFFER,st(w),ce,w.width,w.height):Y?i.renderbufferStorageMultisample(i.RENDERBUFFER,st(w),ce,w.width,w.height):i.renderbufferStorage(i.RENDERBUFFER,ce,w.width,w.height)}}i.bindRenderbuffer(i.RENDERBUFFER,null)}function ie(C,w,Y){let fe=w.isWebGLCubeRenderTarget===!0;if(t.bindFramebuffer(i.FRAMEBUFFER,C),!(w.depthTexture&&w.depthTexture.isDepthTexture))throw new Error("THREE.WebGLTextures: renderTarget.depthTexture must be an instance of THREE.DepthTexture.");let oe=n.get(w.depthTexture);oe.__renderTarget=w;let Ie=fe?w.depthTexture.image[0]:w.depthTexture.image;(!oe.__webglTexture||Ie.width!==w.width||Ie.height!==w.height)&&(Ie.width=w.width,Ie.height=w.height,w.depthTexture.needsUpdate=!0),fe?_e(w.depthTexture,0):ue(w.depthTexture,0);let Ce=oe.__webglTexture,ae=st(w),ce=fe?i.TEXTURE_CUBE_MAP_POSITIVE_X+Y:i.TEXTURE_2D,Pe=w.depthTexture.format===ki?i.DEPTH_STENCIL_ATTACHMENT:i.DEPTH_ATTACHMENT;if(w.depthTexture.format===Ni)Me(w)?a.framebufferTexture2DMultisampleEXT(i.FRAMEBUFFER,Pe,ce,Ce,0,ae):i.framebufferTexture2D(i.FRAMEBUFFER,Pe,ce,Ce,0);else if(w.depthTexture.format===ki)Me(w)?a.framebufferTexture2DMultisampleEXT(i.FRAMEBUFFER,Pe,ce,Ce,0,ae):i.framebufferTexture2D(i.FRAMEBUFFER,Pe,ce,Ce,0);else throw new Error("THREE.WebGLTextures: Unknown depthTexture format.")}function ze(C){let w=n.get(C),Y=C.isWebGLCubeRenderTarget===!0;if(w.__boundDepthTexture!==C.depthTexture){let fe=C.depthTexture;if(w.__depthDisposeCallback&&w.__depthDisposeCallback(),fe){let oe=()=>{delete w.__boundDepthTexture,delete w.__depthDisposeCallback,fe.removeEventListener("dispose",oe)};fe.addEventListener("dispose",oe),w.__depthDisposeCallback=oe}w.__boundDepthTexture=fe}if(C.depthTexture&&!w.__autoAllocateDepthBuffer)if(Y)for(let fe=0;fe<6;fe++)ie(w.__webglFramebuffer[fe],C,fe);else C.texture.mipmaps.length>0?ie(w.__webglFramebuffer[0],C,0):ie(w.__webglFramebuffer,C,0);else if(Y){w.__webglDepthbuffer=[];for(let fe=0;fe<6;fe++)if(t.bindFramebuffer(i.FRAMEBUFFER,w.__webglFramebuffer[fe]),w.__webglDepthbuffer[fe]===void 0)w.__webglDepthbuffer[fe]=i.createRenderbuffer(),Be(w.__webglDepthbuffer[fe],C,!1);else{let oe=C.stencilBuffer?i.DEPTH_STENCIL_ATTACHMENT:i.DEPTH_ATTACHMENT,Ie=w.__webglDepthbuffer[fe];i.bindRenderbuffer(i.RENDERBUFFER,Ie),i.framebufferRenderbuffer(i.FRAMEBUFFER,oe,i.RENDERBUFFER,Ie)}}else if(C.texture.mipmaps.length>0?t.bindFramebuffer(i.FRAMEBUFFER,w.__webglFramebuffer[0]):t.bindFramebuffer(i.FRAMEBUFFER,w.__webglFramebuffer),w.__webglDepthbuffer===void 0)w.__webglDepthbuffer=i.createRenderbuffer(),Be(w.__webglDepthbuffer,C,!1);else{let oe=C.stencilBuffer?i.DEPTH_STENCIL_ATTACHMENT:i.DEPTH_ATTACHMENT,Ie=w.__webglDepthbuffer;i.bindRenderbuffer(i.RENDERBUFFER,Ie),i.framebufferRenderbuffer(i.FRAMEBUFFER,oe,i.RENDERBUFFER,Ie)}t.bindFramebuffer(i.FRAMEBUFFER,null)}function Ue(C,w,Y){let fe=n.get(C);w!==void 0&&Se(fe.__webglFramebuffer,C,C.texture,i.COLOR_ATTACHMENT0,i.TEXTURE_2D,0),Y!==void 0&&ze(C)}function it(C){let w=C.texture,Y=n.get(C),fe=n.get(w);C.addEventListener("dispose",B),I(C);let oe=C.textures,Ie=C.isWebGLCubeRenderTarget===!0,Ce=oe.length>1;if(Ce||(fe.__webglTexture===void 0&&(fe.__webglTexture=i.createTexture()),fe.__version=w.version,o.memory.textures++),Ie){Y.__webglFramebuffer=[];for(let ae=0;ae<6;ae++)if(w.mipmaps.length>0){Y.__webglFramebuffer[ae]=[];for(let ce=0;ce<w.mipmaps.length;ce++)Y.__webglFramebuffer[ae][ce]=i.createFramebuffer()}else Y.__webglFramebuffer[ae]=i.createFramebuffer()}else{if(w.mipmaps.length>0){Y.__webglFramebuffer=[];for(let ae=0;ae<w.mipmaps.length;ae++)Y.__webglFramebuffer[ae]=i.createFramebuffer()}else Y.__webglFramebuffer=i.createFramebuffer();if(Ce)for(let ae=0,ce=oe.length;ae<ce;ae++){let Pe=n.get(oe[ae]);Pe.__webglTexture===void 0&&(Pe.__webglTexture=i.createTexture(),o.memory.textures++)}if(C.samples>0&&Me(C)===!1){Y.__webglMultisampledFramebuffer=i.createFramebuffer(),Y.__webglColorRenderbuffer=[],t.bindFramebuffer(i.FRAMEBUFFER,Y.__webglMultisampledFramebuffer);for(let ae=0;ae<oe.length;ae++){let ce=oe[ae];Y.__webglColorRenderbuffer[ae]=i.createRenderbuffer(),i.bindRenderbuffer(i.RENDERBUFFER,Y.__webglColorRenderbuffer[ae]);let Pe=r.convert(ce.format,ce.colorSpace),je=r.convert(ce.type),E=S(ce.internalFormat,Pe,je,ce.normalized,ce.colorSpace,C.isXRRenderTarget===!0),O=st(C);i.renderbufferStorageMultisample(i.RENDERBUFFER,O,E,C.width,C.height),i.framebufferRenderbuffer(i.FRAMEBUFFER,i.COLOR_ATTACHMENT0+ae,i.RENDERBUFFER,Y.__webglColorRenderbuffer[ae])}i.bindRenderbuffer(i.RENDERBUFFER,null),C.depthBuffer&&(Y.__webglDepthRenderbuffer=i.createRenderbuffer(),Be(Y.__webglDepthRenderbuffer,C,!0)),t.bindFramebuffer(i.FRAMEBUFFER,null)}}if(Ie){t.bindTexture(i.TEXTURE_CUBE_MAP,fe.__webglTexture),$e(i.TEXTURE_CUBE_MAP,w);for(let ae=0;ae<6;ae++)if(w.mipmaps.length>0)for(let ce=0;ce<w.mipmaps.length;ce++)Se(Y.__webglFramebuffer[ae][ce],C,w,i.COLOR_ATTACHMENT0,i.TEXTURE_CUBE_MAP_POSITIVE_X+ae,ce);else Se(Y.__webglFramebuffer[ae],C,w,i.COLOR_ATTACHMENT0,i.TEXTURE_CUBE_MAP_POSITIVE_X+ae,0);M(w)?y(i.TEXTURE_CUBE_MAP):w.mipmaps.length>0&&i.texParameteri(i.TEXTURE_CUBE_MAP,i.TEXTURE_MAX_LEVEL,w.mipmaps.length-1),t.unbindTexture()}else if(Ce){for(let ae=0,ce=oe.length;ae<ce;ae++){let Pe=oe[ae],je=n.get(Pe),E=i.TEXTURE_2D;(C.isWebGL3DRenderTarget||C.isWebGLArrayRenderTarget)&&(E=C.isWebGL3DRenderTarget?i.TEXTURE_3D:i.TEXTURE_2D_ARRAY),t.bindTexture(E,je.__webglTexture),$e(E,Pe),Se(Y.__webglFramebuffer,C,Pe,i.COLOR_ATTACHMENT0+ae,E,0),M(Pe)&&y(E)}t.unbindTexture()}else{let ae=i.TEXTURE_2D;if((C.isWebGL3DRenderTarget||C.isWebGLArrayRenderTarget)&&(ae=C.isWebGL3DRenderTarget?i.TEXTURE_3D:i.TEXTURE_2D_ARRAY),t.bindTexture(ae,fe.__webglTexture),$e(ae,w),w.mipmaps.length>0)for(let ce=0;ce<w.mipmaps.length;ce++)Se(Y.__webglFramebuffer[ce],C,w,i.COLOR_ATTACHMENT0,ae,ce);else Se(Y.__webglFramebuffer,C,w,i.COLOR_ATTACHMENT0,ae,0);M(w)?y(ae):w.mipmaps.length>0&&i.texParameteri(ae,i.TEXTURE_MAX_LEVEL,w.mipmaps.length-1),t.unbindTexture()}C.depthBuffer&&ze(C)}function F(C){let w=C.textures;for(let Y=0,fe=w.length;Y<fe;Y++){let oe=w[Y];if(M(oe)&&oe.mipmapsAutoUpdate===!0){let Ie=A(C),Ce=n.get(oe).__webglTexture;t.bindTexture(Ie,Ce),y(Ie),t.unbindTexture()}}}let bt=[];function ke(C){if(C.samples>0){if(Me(C)===!1){let w=C.textures,Y=C.width,fe=C.height,oe=i.COLOR_BUFFER_BIT,Ie=C.stencilBuffer?i.DEPTH_STENCIL_ATTACHMENT:i.DEPTH_ATTACHMENT,Ce=n.get(C),ae=w.length>1;if(ae)for(let Pe=0;Pe<w.length;Pe++)t.bindFramebuffer(i.FRAMEBUFFER,Ce.__webglMultisampledFramebuffer),i.framebufferRenderbuffer(i.FRAMEBUFFER,i.COLOR_ATTACHMENT0+Pe,i.RENDERBUFFER,null),t.bindFramebuffer(i.FRAMEBUFFER,Ce.__webglFramebuffer),i.framebufferTexture2D(i.DRAW_FRAMEBUFFER,i.COLOR_ATTACHMENT0+Pe,i.TEXTURE_2D,null,0);t.bindFramebuffer(i.READ_FRAMEBUFFER,Ce.__webglMultisampledFramebuffer),C.texture.mipmaps.length>0?t.bindFramebuffer(i.DRAW_FRAMEBUFFER,Ce.__webglFramebuffer[0]):t.bindFramebuffer(i.DRAW_FRAMEBUFFER,Ce.__webglFramebuffer);for(let Pe=0;Pe<w.length;Pe++){if(C.resolveDepthBuffer&&(C.depthBuffer&&(oe|=i.DEPTH_BUFFER_BIT),C.stencilBuffer&&C.resolveStencilBuffer&&(oe|=i.STENCIL_BUFFER_BIT)),ae){i.framebufferRenderbuffer(i.READ_FRAMEBUFFER,i.COLOR_ATTACHMENT0,i.RENDERBUFFER,Ce.__webglColorRenderbuffer[Pe]);let je=n.get(w[Pe]).__webglTexture;i.framebufferTexture2D(i.DRAW_FRAMEBUFFER,i.COLOR_ATTACHMENT0,i.TEXTURE_2D,je,0)}i.blitFramebuffer(0,0,Y,fe,0,0,Y,fe,oe,i.NEAREST),c===!0&&(bt.length=0,bt.push(i.COLOR_ATTACHMENT0+Pe),C.depthBuffer&&C.storeMultisampledDepthBuffer===!1&&bt.push(Ie),i.invalidateFramebuffer(i.READ_FRAMEBUFFER,bt))}if(t.bindFramebuffer(i.READ_FRAMEBUFFER,null),t.bindFramebuffer(i.DRAW_FRAMEBUFFER,null),ae)for(let Pe=0;Pe<w.length;Pe++){t.bindFramebuffer(i.FRAMEBUFFER,Ce.__webglMultisampledFramebuffer),i.framebufferRenderbuffer(i.FRAMEBUFFER,i.COLOR_ATTACHMENT0+Pe,i.RENDERBUFFER,Ce.__webglColorRenderbuffer[Pe]);let je=n.get(w[Pe]).__webglTexture;t.bindFramebuffer(i.FRAMEBUFFER,Ce.__webglFramebuffer),i.framebufferTexture2D(i.DRAW_FRAMEBUFFER,i.COLOR_ATTACHMENT0+Pe,i.TEXTURE_2D,je,0)}t.bindFramebuffer(i.DRAW_FRAMEBUFFER,Ce.__webglMultisampledFramebuffer)}else if(C.depthBuffer&&C.storeMultisampledDepthBuffer===!1&&c){let w=C.stencilBuffer?i.DEPTH_STENCIL_ATTACHMENT:i.DEPTH_ATTACHMENT;i.invalidateFramebuffer(i.DRAW_FRAMEBUFFER,[w])}}}function st(C){return Math.min(s.maxSamples,C.samples)}function Me(C){let w=n.get(C);return C.samples>0&&e.has("WEBGL_multisampled_render_to_texture")===!0&&w.__useRenderToTexture!==!1}function St(C){let w=o.render.frame;h.get(C)!==w&&(h.set(C,w),C.update())}function tt(C,w){let Y=C.colorSpace,fe=C.format,oe=C.type;return C.isCompressedTexture===!0||C.isVideoTexture===!0||Y!==Hn&&Y!==gs&&(Dt.getTransfer(Y)===Kt?(fe!==hi||oe!==$n)&&ut("WebGLTextures: sRGB encoded textures have to use RGBAFormat and UnsignedByteType."):_t("WebGLTextures: Unsupported texture color space:",Y)),w}function ht(C){return typeof HTMLImageElement<"u"&&C instanceof HTMLImageElement?(l.width=C.naturalWidth||C.width,l.height=C.naturalHeight||C.height):typeof VideoFrame<"u"&&C instanceof VideoFrame?(l.width=C.displayWidth,l.height=C.displayHeight):(l.width=C.width,l.height=C.height),l}this.allocateTextureUnit=Re,this.resetTextureUnits=re,this.getTextureUnits=Z,this.setTextureUnits=he,this.setTexture2D=ue,this.setTexture2DArray=we,this.setTexture3D=pe,this.setTextureCube=_e,this.rebindTextures=Ue,this.setupRenderTarget=it,this.updateRenderTargetMipmap=F,this.updateMultisampleRenderTarget=ke,this.setupDepthRenderbuffer=ze,this.setupFrameBufferTexture=Se,this.useMultisampledRTT=Me,this.dispose=W}function r1(i,e){function t(n,s=gs){let r,o=Dt.getTransfer(s);if(n===$n)return i.UNSIGNED_BYTE;if(n===sl)return i.UNSIGNED_SHORT_4_4_4_4;if(n===rl)return i.UNSIGNED_SHORT_5_5_5_1;if(n===Lu)return i.UNSIGNED_INT_5_9_9_9_REV;if(n===Nu)return i.UNSIGNED_INT_10F_11F_11F_REV;if(n===Iu)return i.BYTE;if(n===Pu)return i.SHORT;if(n===to)return i.UNSIGNED_SHORT;if(n===il)return i.INT;if(n===Ti)return i.UNSIGNED_INT;if(n===wn)return i.FLOAT;if(n===ti)return i.HALF_FLOAT;if(n===Du)return i.ALPHA;if(n===Uu)return i.RGB;if(n===hi)return i.RGBA;if(n===Ni)return i.DEPTH_COMPONENT;if(n===ki)return i.DEPTH_STENCIL;if(n===ol)return i.RED;if(n===al)return i.RED_INTEGER;if(n===Rs)return i.RG;if(n===cl)return i.RG_INTEGER;if(n===ll)return i.RGBA_INTEGER;if(n===xa||n===_a||n===va||n===ya)if(o===Kt)if(r=e.get("WEBGL_compressed_texture_s3tc_srgb"),r!==null){if(n===xa)return r.COMPRESSED_SRGB_S3TC_DXT1_EXT;if(n===_a)return r.COMPRESSED_SRGB_ALPHA_S3TC_DXT1_EXT;if(n===va)return r.COMPRESSED_SRGB_ALPHA_S3TC_DXT3_EXT;if(n===ya)return r.COMPRESSED_SRGB_ALPHA_S3TC_DXT5_EXT}else return null;else if(r=e.get("WEBGL_compressed_texture_s3tc"),r!==null){if(n===xa)return r.COMPRESSED_RGB_S3TC_DXT1_EXT;if(n===_a)return r.COMPRESSED_RGBA_S3TC_DXT1_EXT;if(n===va)return r.COMPRESSED_RGBA_S3TC_DXT3_EXT;if(n===ya)return r.COMPRESSED_RGBA_S3TC_DXT5_EXT}else return null;if(n===hl||n===ul||n===fl||n===dl)if(r=e.get("WEBGL_compressed_texture_pvrtc"),r!==null){if(n===hl)return r.COMPRESSED_RGB_PVRTC_4BPPV1_IMG;if(n===ul)return r.COMPRESSED_RGB_PVRTC_2BPPV1_IMG;if(n===fl)return r.COMPRESSED_RGBA_PVRTC_4BPPV1_IMG;if(n===dl)return r.COMPRESSED_RGBA_PVRTC_2BPPV1_IMG}else return null;if(n===pl||n===ml||n===gl||n===xl||n===_l||n===Ma||n===vl)if(r=e.get("WEBGL_compressed_texture_etc"),r!==null){if(n===pl||n===ml)return o===Kt?r.COMPRESSED_SRGB8_ETC2:r.COMPRESSED_RGB8_ETC2;if(n===gl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ETC2_EAC:r.COMPRESSED_RGBA8_ETC2_EAC;if(n===xl)return r.COMPRESSED_R11_EAC;if(n===_l)return r.COMPRESSED_SIGNED_R11_EAC;if(n===Ma)return r.COMPRESSED_RG11_EAC;if(n===vl)return r.COMPRESSED_SIGNED_RG11_EAC}else return null;if(n===yl||n===Ml||n===Sl||n===bl||n===Tl||n===wl||n===Al||n===El||n===Cl||n===Rl||n===Il||n===Pl||n===Ll||n===Nl)if(r=e.get("WEBGL_compressed_texture_astc"),r!==null){if(n===yl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_4x4_KHR:r.COMPRESSED_RGBA_ASTC_4x4_KHR;if(n===Ml)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_5x4_KHR:r.COMPRESSED_RGBA_ASTC_5x4_KHR;if(n===Sl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_5x5_KHR:r.COMPRESSED_RGBA_ASTC_5x5_KHR;if(n===bl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_6x5_KHR:r.COMPRESSED_RGBA_ASTC_6x5_KHR;if(n===Tl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_6x6_KHR:r.COMPRESSED_RGBA_ASTC_6x6_KHR;if(n===wl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_8x5_KHR:r.COMPRESSED_RGBA_ASTC_8x5_KHR;if(n===Al)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_8x6_KHR:r.COMPRESSED_RGBA_ASTC_8x6_KHR;if(n===El)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_8x8_KHR:r.COMPRESSED_RGBA_ASTC_8x8_KHR;if(n===Cl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x5_KHR:r.COMPRESSED_RGBA_ASTC_10x5_KHR;if(n===Rl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x6_KHR:r.COMPRESSED_RGBA_ASTC_10x6_KHR;if(n===Il)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x8_KHR:r.COMPRESSED_RGBA_ASTC_10x8_KHR;if(n===Pl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_10x10_KHR:r.COMPRESSED_RGBA_ASTC_10x10_KHR;if(n===Ll)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_12x10_KHR:r.COMPRESSED_RGBA_ASTC_12x10_KHR;if(n===Nl)return o===Kt?r.COMPRESSED_SRGB8_ALPHA8_ASTC_12x12_KHR:r.COMPRESSED_RGBA_ASTC_12x12_KHR}else return null;if(n===Dl||n===Ul||n===Ol)if(r=e.get("EXT_texture_compression_bptc"),r!==null){if(n===Dl)return o===Kt?r.COMPRESSED_SRGB_ALPHA_BPTC_UNORM_EXT:r.COMPRESSED_RGBA_BPTC_UNORM_EXT;if(n===Ul)return r.COMPRESSED_RGB_BPTC_SIGNED_FLOAT_EXT;if(n===Ol)return r.COMPRESSED_RGB_BPTC_UNSIGNED_FLOAT_EXT}else return null;if(n===Fl||n===Bl||n===Sa||n===zl)if(r=e.get("EXT_texture_compression_rgtc"),r!==null){if(n===Fl)return r.COMPRESSED_RED_RGTC1_EXT;if(n===Bl)return r.COMPRESSED_SIGNED_RED_RGTC1_EXT;if(n===Sa)return r.COMPRESSED_RED_GREEN_RGTC2_EXT;if(n===zl)return r.COMPRESSED_SIGNED_RED_GREEN_RGTC2_EXT}else return null;return n===nr?i.UNSIGNED_INT_24_8:i[n]!==void 0?i[n]:null}return{convert:t}}var o1=`
void main() {

	gl_Position = vec4( position, 1.0 );

}`,a1=`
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

}`,af=class{constructor(){this.texture=null,this.mesh=null,this.depthNear=0,this.depthFar=0}init(e,t){if(this.texture===null){let n=new Yo(e.texture);(e.depthNear!==t.depthNear||e.depthFar!==t.depthFar)&&(this.depthNear=e.depthNear,this.depthFar=e.depthFar),this.texture=n}}getMesh(e){if(this.texture!==null&&this.mesh===null){let t=e.cameras[0].viewport,n=new bn({vertexShader:o1,fragmentShader:a1,uniforms:{depthColor:{value:this.texture},depthWidth:{value:t.z},depthHeight:{value:t.w}}});this.mesh=new vt(new $s(20,20),n)}return this.mesh}reset(){this.texture=null,this.mesh=null}getDepthTexture(){return this.texture}},cf=class extends Di{constructor(e,t){super();let n=this,s=null,r=1,o=null,a="local-floor",c=1,l=null,h=null,f=null,u=null,d=null,p=null,_=typeof XRWebGLBinding<"u",g=new af,m={},v=t.getContextAttributes(),M=null,y=null,A=[],S=[],x=new ye,b=null,I=null,R=new pn;R.viewport=new Bt;let L=new pn;L.viewport=new Bt;let B=[R,L],U=new tl,G=null,W=null;this.cameraAutoUpdate=!0,this.enabled=!1,this.isPresenting=!1,this.getController=function(V){let ue=A[V];return ue===void 0&&(ue=new Nr,A[V]=ue),ue.getTargetRaySpace()},this.getControllerGrip=function(V){let ue=A[V];return ue===void 0&&(ue=new Nr,A[V]=ue),ue.getGripSpace()},this.getHand=function(V){let ue=A[V];return ue===void 0&&(ue=new Nr,A[V]=ue),ue.getHandSpace()};function Q(V){let ue=S.indexOf(V.inputSource);if(ue===-1)return;let we=A[ue];we!==void 0&&(we.update(V.inputSource,V.frame,l||o),we.dispatchEvent({type:V.type,data:V.inputSource}))}function k(){s.removeEventListener("select",Q),s.removeEventListener("selectstart",Q),s.removeEventListener("selectend",Q),s.removeEventListener("squeeze",Q),s.removeEventListener("squeezestart",Q),s.removeEventListener("squeezeend",Q),s.removeEventListener("end",k),s.removeEventListener("inputsourceschange",J);for(let V=0;V<A.length;V++){let ue=S[V];ue!==null&&(S[V]=null,A[V].disconnect(ue))}G=null,W=null,g.reset();for(let V in m)delete m[V];if(e.setRenderTarget(M),d=null,u=null,f=null,s=null,y=null,Re.stop(),n.isPresenting=!1,e.setPixelRatio(b),e.setSize(x.width,x.height,!1),I!==null){let V=I.camera;V.fov=I.fov,V.zoom=I.zoom,V.updateProjectionMatrix(),I=null}n.dispatchEvent({type:"sessionend"})}this.setFramebufferScaleFactor=function(V){r=V,n.isPresenting===!0&&ut("WebXRManager: Cannot change framebuffer scale while presenting.")},this.setReferenceSpaceType=function(V){a=V,n.isPresenting===!0&&ut("WebXRManager: Cannot change reference space type while presenting.")},this.getReferenceSpace=function(){return l||o},this.setReferenceSpace=function(V){l=V},this.getBaseLayer=function(){return u!==null?u:d},this.getBinding=function(){return f===null&&_&&(f=new XRWebGLBinding(s,t)),f},this.getFrame=function(){return p},this.getSession=function(){return s},this.setSession=async function(V){if(s=V,s!==null){if(M=e.getRenderTarget(),s.addEventListener("select",Q),s.addEventListener("selectstart",Q),s.addEventListener("selectend",Q),s.addEventListener("squeeze",Q),s.addEventListener("squeezestart",Q),s.addEventListener("squeezeend",Q),s.addEventListener("end",k),s.addEventListener("inputsourceschange",J),v.xrCompatible!==!0&&await t.makeXRCompatible(),b=e.getPixelRatio(),e.getSize(x),_&&"createProjectionLayer"in XRWebGLBinding.prototype){let we=null,pe=null,_e=null;v.depth&&(_e=v.stencil?t.DEPTH24_STENCIL8:t.DEPTH_COMPONENT24,we=v.stencil?ki:Ni,pe=v.stencil?nr:Ti);let ge={colorFormat:t.RGBA8,depthFormat:_e,scaleFactor:r};f=this.getBinding(),u=f.createProjectionLayer(ge),s.updateRenderState({layers:[u]}),e.setPixelRatio(1),e.setSize(u.textureWidth,u.textureHeight,!1),y=new xn(u.textureWidth,u.textureHeight,{format:hi,type:$n,depthTexture:new Mi(u.textureWidth,u.textureHeight,pe,void 0,void 0,void 0,void 0,void 0,void 0,we),stencilBuffer:v.stencil,colorSpace:e.outputColorSpace,samples:v.antialias?4:0,resolveDepthBuffer:u.ignoreDepthValues===!1,resolveStencilBuffer:u.ignoreDepthValues===!1,storeMultisampledDepthBuffer:u.ignoreDepthValues===!1,storeMultisampledStencilBuffer:u.ignoreDepthValues===!1})}else{let we={antialias:v.antialias,alpha:!0,depth:v.depth,stencil:v.stencil,framebufferScaleFactor:r};d=new XRWebGLLayer(s,t,we),s.updateRenderState({baseLayer:d}),e.setPixelRatio(1),e.setSize(d.framebufferWidth,d.framebufferHeight,!1),y=new xn(d.framebufferWidth,d.framebufferHeight,{format:hi,type:$n,colorSpace:e.outputColorSpace,stencilBuffer:v.stencil,resolveDepthBuffer:d.ignoreDepthValues===!1,resolveStencilBuffer:d.ignoreDepthValues===!1,storeMultisampledDepthBuffer:d.ignoreDepthValues===!1,storeMultisampledStencilBuffer:d.ignoreDepthValues===!1})}y.isXRRenderTarget=!0,this.setFoveation(c),l=null,o=await s.requestReferenceSpace(a),Re.setContext(s),Re.start(),n.isPresenting=!0,n.dispatchEvent({type:"sessionstart"})}},this.getEnvironmentBlendMode=function(){if(s!==null)return s.environmentBlendMode},this.getDepthTexture=function(){return g.getDepthTexture()};function J(V){for(let ue=0;ue<V.removed.length;ue++){let we=V.removed[ue],pe=S.indexOf(we);pe>=0&&(S[pe]=null,A[pe].disconnect(we))}for(let ue=0;ue<V.added.length;ue++){let we=V.added[ue],pe=S.indexOf(we);if(pe===-1){for(let ge=0;ge<A.length;ge++)if(ge>=S.length){S.push(we),pe=ge;break}else if(S[ge]===null){S[ge]=we,pe=ge;break}if(pe===-1)break}let _e=A[pe];_e&&_e.connect(we)}}function j(V,ue){ue===null?V.matrixWorld.copy(V.matrix):V.matrixWorld.multiplyMatrices(ue.matrixWorld,V.matrix),V.matrixWorldInverse.copy(V.matrixWorld).invert()}this.updateCamera=function(V){if(s===null)return;let ue=V.near,we=V.far;g.texture!==null&&(g.depthNear>0&&(ue=g.depthNear),g.depthFar>0&&(we=g.depthFar)),U.near=L.near=R.near=ue,U.far=L.far=R.far=we,(G!==U.near||W!==U.far)&&(s.updateRenderState({depthNear:U.near,depthFar:U.far}),G=U.near,W=U.far),U.layers.mask=V.layers.mask|6,R.layers.mask=U.layers.mask&-5,L.layers.mask=U.layers.mask&-3;let pe=V.parent,_e=U.cameras;j(U,pe);for(let ge=0;ge<_e.length;ge++)j(_e[ge],pe);U.projectionMatrix.copy(R.projectionMatrix),U.projectionMatrixInverse.copy(R.projectionMatrixInverse),I===null&&V.isPerspectiveCamera&&(I={camera:V,fov:V.fov,zoom:V.zoom}),re(V,U,pe)};function re(V,ue,we){we===null?V.matrix.copy(ue.matrixWorld):(V.matrix.copy(we.matrixWorld),V.matrix.invert(),V.matrix.multiply(ue.matrixWorld)),V.matrix.decompose(V.position,V.quaternion,V.scale),V.updateMatrixWorld(!0),V.projectionMatrix.copy(ue.projectionMatrix),V.projectionMatrixInverse.copy(ue.projectionMatrixInverse),V.isPerspectiveCamera&&(V.fov=qs*2*Math.atan(1/V.projectionMatrix.elements[5]),V.zoom=1)}this.getCamera=function(){return U},this.getFoveation=function(){if(!(u===null&&d===null))return c},this.setFoveation=function(V){c=V,u!==null&&(u.fixedFoveation=V),d!==null&&d.fixedFoveation!==void 0&&(d.fixedFoveation=V)},this.hasDepthSensing=function(){return g.texture!==null},this.getDepthSensingMesh=function(){return g.getMesh(U)},this.getCameraTexture=function(V){return m[V]};let Z=null;function he(V,ue){if(h=ue.getViewerPose(l||o),p=ue,h!==null){let we=h.views;d!==null&&(e.setRenderTargetFramebuffer(y,d.framebuffer),e.setRenderTarget(y));let pe=!1;we.length!==U.cameras.length&&(U.cameras.length=0,pe=!0);for(let Ve=0;Ve<we.length;Ve++){let $e=we[Ve],dt=null;if(d!==null)dt=d.getViewport($e);else{let Ae=f.getViewSubImage(u,$e);dt=Ae.viewport,Ve===0&&(e.setRenderTargetTextures(y,Ae.colorTexture,Ae.depthStencilTexture),e.setRenderTarget(y))}let le=B[Ve];le===void 0&&(le=new pn,le.layers.enable(Ve),le.viewport=new Bt,B[Ve]=le),le.matrix.fromArray($e.transform.matrix),le.matrix.decompose(le.position,le.quaternion,le.scale),le.projectionMatrix.fromArray($e.projectionMatrix),le.projectionMatrixInverse.copy(le.projectionMatrix).invert(),le.viewport.set(dt.x,dt.y,dt.width,dt.height),Ve===0&&(U.matrix.copy(le.matrix),U.matrix.decompose(U.position,U.quaternion,U.scale)),pe===!0&&U.cameras.push(le)}let _e=s.enabledFeatures;if(_e&&_e.includes("depth-sensing")&&s.depthUsage=="gpu-optimized"&&_){f=n.getBinding();let Ve=f.getDepthInformation(we[0]);Ve&&Ve.isValid&&Ve.texture&&g.init(Ve,s.renderState)}if(_e&&_e.includes("camera-access")&&_){e.state.unbindTexture(),f=n.getBinding();for(let Ve=0;Ve<we.length;Ve++){let $e=we[Ve].camera;if($e){let dt=m[$e];dt||(dt=new Yo,m[$e]=dt);let le=f.getCameraImage($e);dt.sourceTexture=le}}}}for(let we=0;we<A.length;we++){let pe=S[we],_e=A[we];pe!==null&&_e!==void 0&&_e.update(pe,ue,l||o)}Z&&Z(V,ue),ue.detectedPlanes&&n.dispatchEvent({type:"planesdetected",data:ue}),p=null}let Re=new Em;Re.setAnimationLoop(he),this.setAnimationLoop=function(V){Z=V},this.dispose=function(){}}},c1=new rt,Fm=new Tt;Fm.set(-1,0,0,0,1,0,0,0,1);function l1(i,e){function t(g,m){g.matrixAutoUpdate===!0&&g.updateMatrix(),m.value.copy(g.matrix)}function n(g,m){m.color.getRGB(g.fogColor.value,Ku(i)),m.isFog?(g.fogNear.value=m.near,g.fogFar.value=m.far):m.isFogExp2&&(g.fogDensity.value=m.density)}function s(g,m,v,M,y){m.isNodeMaterial?m.uniformsNeedUpdate=!1:m.isMeshBasicMaterial?r(g,m):m.isMeshLambertMaterial?(r(g,m),m.envMap&&(g.envMapIntensity.value=m.envMapIntensity)):m.isMeshToonMaterial?(r(g,m),f(g,m)):m.isMeshPhongMaterial?(r(g,m),h(g,m),m.envMap&&(g.envMapIntensity.value=m.envMapIntensity)):m.isMeshStandardMaterial?(r(g,m),u(g,m),m.isMeshPhysicalMaterial&&d(g,m,y)):m.isMeshMatcapMaterial?(r(g,m),p(g,m)):m.isMeshDepthMaterial?r(g,m):m.isMeshDistanceMaterial?(r(g,m),_(g,m)):m.isMeshNormalMaterial?r(g,m):m.isLineBasicMaterial?(o(g,m),m.isLineDashedMaterial&&a(g,m)):m.isPointsMaterial?c(g,m,v,M):m.isSpriteMaterial?l(g,m):m.isShadowMaterial?(g.color.value.copy(m.color),g.opacity.value=m.opacity):m.isShaderMaterial&&(m.uniformsNeedUpdate=!1)}function r(g,m){g.opacity.value=m.opacity,m.color&&g.diffuse.value.copy(m.color),m.emissive&&g.emissive.value.copy(m.emissive).multiplyScalar(m.emissiveIntensity),m.map&&(g.map.value=m.map,t(m.map,g.mapTransform)),m.alphaMap&&(g.alphaMap.value=m.alphaMap,t(m.alphaMap,g.alphaMapTransform)),m.bumpMap&&(g.bumpMap.value=m.bumpMap,t(m.bumpMap,g.bumpMapTransform),g.bumpScale.value=m.bumpScale,m.side===Tn&&(g.bumpScale.value*=-1)),m.normalMap&&(g.normalMap.value=m.normalMap,t(m.normalMap,g.normalMapTransform),g.normalScale.value.copy(m.normalScale),m.side===Tn&&g.normalScale.value.negate()),m.displacementMap&&(g.displacementMap.value=m.displacementMap,t(m.displacementMap,g.displacementMapTransform),g.displacementScale.value=m.displacementScale,g.displacementBias.value=m.displacementBias),m.emissiveMap&&(g.emissiveMap.value=m.emissiveMap,t(m.emissiveMap,g.emissiveMapTransform)),m.specularMap&&(g.specularMap.value=m.specularMap,t(m.specularMap,g.specularMapTransform)),m.alphaTest>0&&(g.alphaTest.value=m.alphaTest);let v=e.get(m),M=v.envMap,y=v.envMapRotation;M&&(g.envMap.value=M,g.envMapRotation.value.setFromMatrix4(c1.makeRotationFromEuler(y)).transpose(),M.isCubeTexture&&M.isRenderTargetTexture===!1&&g.envMapRotation.value.premultiply(Fm),g.reflectivity.value=m.reflectivity,g.ior.value=m.ior,g.refractionRatio.value=m.refractionRatio),m.lightMap&&(g.lightMap.value=m.lightMap,g.lightMapIntensity.value=m.lightMapIntensity,t(m.lightMap,g.lightMapTransform)),m.aoMap&&(g.aoMap.value=m.aoMap,g.aoMapIntensity.value=m.aoMapIntensity,t(m.aoMap,g.aoMapTransform))}function o(g,m){g.diffuse.value.copy(m.color),g.opacity.value=m.opacity,m.map&&(g.map.value=m.map,t(m.map,g.mapTransform))}function a(g,m){g.dashSize.value=m.dashSize,g.totalSize.value=m.dashSize+m.gapSize,g.scale.value=m.scale}function c(g,m,v,M){g.diffuse.value.copy(m.color),g.opacity.value=m.opacity,g.size.value=m.size*v,g.scale.value=M*.5,m.map&&(g.map.value=m.map,t(m.map,g.uvTransform)),m.alphaMap&&(g.alphaMap.value=m.alphaMap,t(m.alphaMap,g.alphaMapTransform)),m.alphaTest>0&&(g.alphaTest.value=m.alphaTest)}function l(g,m){g.diffuse.value.copy(m.color),g.opacity.value=m.opacity,g.rotation.value=m.rotation,m.map&&(g.map.value=m.map,t(m.map,g.mapTransform)),m.alphaMap&&(g.alphaMap.value=m.alphaMap,t(m.alphaMap,g.alphaMapTransform)),m.alphaTest>0&&(g.alphaTest.value=m.alphaTest)}function h(g,m){g.specular.value.copy(m.specular),g.shininess.value=Math.max(m.shininess,1e-4)}function f(g,m){m.gradientMap&&(g.gradientMap.value=m.gradientMap)}function u(g,m){g.metalness.value=m.metalness,m.metalnessMap&&(g.metalnessMap.value=m.metalnessMap,t(m.metalnessMap,g.metalnessMapTransform)),g.roughness.value=m.roughness,m.roughnessMap&&(g.roughnessMap.value=m.roughnessMap,t(m.roughnessMap,g.roughnessMapTransform)),m.envMap&&(g.envMapIntensity.value=m.envMapIntensity)}function d(g,m,v){g.ior.value=m.ior,m.diffuseRoughness>0&&(g.diffuseRoughness.value=m.diffuseRoughness,m.diffuseRoughnessMap&&(g.diffuseRoughnessMap.value=m.diffuseRoughnessMap,t(m.diffuseRoughnessMap,g.diffuseRoughnessMapTransform))),m.sheen>0&&(g.sheenColor.value.copy(m.sheenColor).multiplyScalar(m.sheen),g.sheenRoughness.value=m.sheenRoughness,m.sheenColorMap&&(g.sheenColorMap.value=m.sheenColorMap,t(m.sheenColorMap,g.sheenColorMapTransform)),m.sheenRoughnessMap&&(g.sheenRoughnessMap.value=m.sheenRoughnessMap,t(m.sheenRoughnessMap,g.sheenRoughnessMapTransform))),m.clearcoat>0&&(g.clearcoat.value=m.clearcoat,g.clearcoatRoughness.value=m.clearcoatRoughness,m.clearcoatMap&&(g.clearcoatMap.value=m.clearcoatMap,t(m.clearcoatMap,g.clearcoatMapTransform)),m.clearcoatRoughnessMap&&(g.clearcoatRoughnessMap.value=m.clearcoatRoughnessMap,t(m.clearcoatRoughnessMap,g.clearcoatRoughnessMapTransform)),m.clearcoatNormalMap&&(g.clearcoatNormalMap.value=m.clearcoatNormalMap,t(m.clearcoatNormalMap,g.clearcoatNormalMapTransform),g.clearcoatNormalScale.value.copy(m.clearcoatNormalScale),m.side===Tn&&g.clearcoatNormalScale.value.negate())),m.dispersion>0&&(g.dispersion.value=m.dispersion),m.retroreflectivity>0&&(g.retroreflectivity.value=m.retroreflectivity),m.iridescence>0&&(g.iridescence.value=m.iridescence,g.iridescenceIOR.value=m.iridescenceIOR,g.iridescenceThicknessMinimum.value=m.iridescenceThicknessMinimum,g.iridescenceThicknessMaximum.value=m.iridescenceThicknessMaximum,m.iridescenceMap&&(g.iridescenceMap.value=m.iridescenceMap,t(m.iridescenceMap,g.iridescenceMapTransform)),m.iridescenceThicknessMap&&(g.iridescenceThicknessMap.value=m.iridescenceThicknessMap,t(m.iridescenceThicknessMap,g.iridescenceThicknessMapTransform))),m.transmission>0&&(g.transmission.value=m.transmission,g.transmissionSamplerMap.value=v.texture,g.transmissionSamplerSize.value.set(v.width,v.height),m.transmissionMap&&(g.transmissionMap.value=m.transmissionMap,t(m.transmissionMap,g.transmissionMapTransform)),g.thickness.value=m.thickness,m.thicknessMap&&(g.thicknessMap.value=m.thicknessMap,t(m.thicknessMap,g.thicknessMapTransform)),g.attenuationDistance.value=m.attenuationDistance,g.attenuationColor.value.copy(m.attenuationColor)),m.anisotropy>0&&(g.anisotropyVector.value.set(m.anisotropy*Math.cos(m.anisotropyRotation),m.anisotropy*Math.sin(m.anisotropyRotation)),m.anisotropyMap&&(g.anisotropyMap.value=m.anisotropyMap,t(m.anisotropyMap,g.anisotropyMapTransform))),g.specularIntensity.value=m.specularIntensity,g.specularColor.value.copy(m.specularColor),m.specularColorMap&&(g.specularColorMap.value=m.specularColorMap,t(m.specularColorMap,g.specularColorMapTransform)),m.specularIntensityMap&&(g.specularIntensityMap.value=m.specularIntensityMap,t(m.specularIntensityMap,g.specularIntensityMapTransform))}function p(g,m){m.matcap&&(g.matcap.value=m.matcap)}function _(g,m){let v=e.get(m).light;g.referencePosition.value.setFromMatrixPosition(v.matrixWorld),g.nearDistance.value=v.shadow.camera.near,g.farDistance.value=v.shadow.camera.far}return{refreshFogUniforms:n,refreshMaterialUniforms:s}}function h1(i,e,t,n){let s={},r={};function o(v,M){let y=M.program;n.uniformBlockBinding(v,y,s[v.id])}function a(v,M){let y=s[v.id];y===void 0&&(p(v),y=c(v),s[v.id]=y,v.addEventListener("dispose",g));let A=M.program;n.updateUBOMapping(v,A);let S=e.render.frame;r[v.id]!==S&&(l(v),r[v.id]=S)}function c(v){let M=i.createBuffer(),y=v.__size,A=v.usage;return i.bindBuffer(i.UNIFORM_BUFFER,M),i.bufferData(i.UNIFORM_BUFFER,y,A),i.bindBuffer(i.UNIFORM_BUFFER,null),M}function l(v){let M=s[v.id],y=v.uniforms,A=v.__cache;i.bindBuffer(i.UNIFORM_BUFFER,M);for(let S=0,x=y.length;S<x;S++){let b=y[S];if(Array.isArray(b))for(let I=0,R=b.length;I<R;I++)h(b[I],S,I,A);else h(b,S,0,A)}i.bindBuffer(i.UNIFORM_BUFFER,null)}function h(v,M,y,A){if(u(v,M,y,A)===!0){let S=v.__offset,x=v.value;if(Array.isArray(x)){let b=0;for(let I=0;I<x.length;I++){let R=x[I],L=_(R,!0);f(R,v.__data,b),b+=L.storage/Float32Array.BYTES_PER_ELEMENT}}else f(x,v.__data,0);i.bufferSubData(i.UNIFORM_BUFFER,S,v.__data)}}function f(v,M,y){typeof v=="number"||typeof v=="boolean"?M[y]=v:v.isMatrix3?(M[y]=v.elements[0],M[y+1]=v.elements[1],M[y+2]=v.elements[2],M[y+3]=0,M[y+4]=v.elements[3],M[y+5]=v.elements[4],M[y+6]=v.elements[5],M[y+7]=0,M[y+8]=v.elements[6],M[y+9]=v.elements[7],M[y+10]=v.elements[8],M[y+11]=0):ArrayBuffer.isView(v)?M.set(v.subarray(0,M.length-y),y):v.toArray(M,y)}function u(v,M,y,A){let S=v.value,x=M+"_"+y;if(Array.isArray(S)){A[x]===void 0&&(A[x]=[]);let b=A[x],I=!1;for(let R=0;R<S.length;R++)d(S[R],b,R)===!0&&(I=!0);return I}return d(S,A,x)}function d(v,M,y){if(M[y]===void 0)return typeof v=="number"||typeof v=="boolean"?M[y]=v:ArrayBuffer.isView(v)?M[y]=v.slice():M[y]=v.clone(),!0;{let A=M[y];if(typeof v=="number"||typeof v=="boolean"){if(A!==v)return M[y]=v,!0}else{if(ArrayBuffer.isView(v))return!0;if(A.equals(v)===!1)return A.copy(v),!0}}return!1}function p(v){let M=v.uniforms,y=0,A=16;for(let x=0,b=M.length;x<b;x++){let I=Array.isArray(M[x])?M[x]:[M[x]];for(let R=0,L=I.length;R<L;R++){let B=I[R],U=Array.isArray(B.value)?B.value:[B.value],G=Array.isArray(M[x])||Array.isArray(B.value),W=y;for(let k=0,J=U.length;k<J;k++){let j=U[k],re=_(j,G),Z=y%A,he=Z%re.boundary,Re=Z+he;y+=he,Re!==0&&A-Re<re.storage&&(y+=A-Re),k===0&&(W=y),y+=re.storage}let Q=B.type==="int"?Int32Array:B.type==="uint"?Uint32Array:Float32Array;B.__data=new Q((y-W)/Float32Array.BYTES_PER_ELEMENT),B.__offset=W}}let S=y%A;return S>0&&(y+=A-S),v.__size=y,v.__cache={},this}function _(v,M){let y={boundary:0,storage:0};return typeof v=="number"||typeof v=="boolean"?(y.boundary=4,y.storage=4):v.isVector2?(y.boundary=8,y.storage=8):v.isVector3||v.isColor?(y.boundary=16,y.storage=12):v.isVector4?(y.boundary=16,y.storage=16):v.isMatrix3?(y.boundary=16,y.storage=48):v.isMatrix4?(y.boundary=16,y.storage=64):v.isTexture?ut("WebGLRenderer: Texture samplers can not be part of an uniforms group."):ArrayBuffer.isView(v)?(y.boundary=16,y.storage=v.byteLength):ut("WebGLRenderer: Unsupported uniform value type.",v),M===!0&&(y.boundary=16,y.storage=Math.ceil(y.storage/16)*16),y}function g(v){let M=v.target;M.removeEventListener("dispose",g),i.deleteBuffer(s[M.id]),delete s[M.id],delete r[M.id]}function m(){for(let v in s)i.deleteBuffer(s[v]);s={},r={}}return{bind:o,update:a,dispose:m}}var u1=new Uint16Array([12469,15057,12620,14925,13266,14620,13807,14376,14323,13990,14545,13625,14713,13328,14840,12882,14931,12528,14996,12233,15039,11829,15066,11525,15080,11295,15085,10976,15082,10705,15073,10495,13880,14564,13898,14542,13977,14430,14158,14124,14393,13732,14556,13410,14702,12996,14814,12596,14891,12291,14937,11834,14957,11489,14958,11194,14943,10803,14921,10506,14893,10278,14858,9960,14484,14039,14487,14025,14499,13941,14524,13740,14574,13468,14654,13106,14743,12678,14818,12344,14867,11893,14889,11509,14893,11180,14881,10751,14852,10428,14812,10128,14765,9754,14712,9466,14764,13480,14764,13475,14766,13440,14766,13347,14769,13070,14786,12713,14816,12387,14844,11957,14860,11549,14868,11215,14855,10751,14825,10403,14782,10044,14729,9651,14666,9352,14599,9029,14967,12835,14966,12831,14963,12804,14954,12723,14936,12564,14917,12347,14900,11958,14886,11569,14878,11247,14859,10765,14828,10401,14784,10011,14727,9600,14660,9289,14586,8893,14508,8533,15111,12234,15110,12234,15104,12216,15092,12156,15067,12010,15028,11776,14981,11500,14942,11205,14902,10752,14861,10393,14812,9991,14752,9570,14682,9252,14603,8808,14519,8445,14431,8145,15209,11449,15208,11451,15202,11451,15190,11438,15163,11384,15117,11274,15055,10979,14994,10648,14932,10343,14871,9936,14803,9532,14729,9218,14645,8742,14556,8381,14461,8020,14365,7603,15273,10603,15272,10607,15267,10619,15256,10631,15231,10614,15182,10535,15118,10389,15042,10167,14963,9787,14883,9447,14800,9115,14710,8665,14615,8318,14514,7911,14411,7507,14279,7198,15314,9675,15313,9683,15309,9712,15298,9759,15277,9797,15229,9773,15166,9668,15084,9487,14995,9274,14898,8910,14800,8539,14697,8234,14590,7790,14479,7409,14367,7067,14178,6621,15337,8619,15337,8631,15333,8677,15325,8769,15305,8871,15264,8940,15202,8909,15119,8775,15022,8565,14916,8328,14804,8009,14688,7614,14569,7287,14448,6888,14321,6483,14088,6171,15350,7402,15350,7419,15347,7480,15340,7613,15322,7804,15287,7973,15229,8057,15148,8012,15046,7846,14933,7611,14810,7357,14682,7069,14552,6656,14421,6316,14251,5948,14007,5528,15356,5942,15356,5977,15353,6119,15348,6294,15332,6551,15302,6824,15249,7044,15171,7122,15070,7050,14949,6861,14818,6611,14679,6349,14538,6067,14398,5651,14189,5311,13935,4958,15359,4123,15359,4153,15356,4296,15353,4646,15338,5160,15311,5508,15263,5829,15188,6042,15088,6094,14966,6001,14826,5796,14678,5543,14527,5287,14377,4985,14133,4586,13869,4257,15360,1563,15360,1642,15358,2076,15354,2636,15341,3350,15317,4019,15273,4429,15203,4732,15105,4911,14981,4932,14836,4818,14679,4621,14517,4386,14359,4156,14083,3795,13808,3437,15360,122,15360,137,15358,285,15355,636,15344,1274,15322,2177,15281,2765,15215,3223,15120,3451,14995,3569,14846,3567,14681,3466,14511,3305,14344,3121,14037,2800,13753,2467,15360,0,15360,1,15359,21,15355,89,15346,253,15325,479,15287,796,15225,1148,15133,1492,15008,1749,14856,1882,14685,1886,14506,1783,14324,1608,13996,1398,13702,1183]),Gi=null;function f1(){return Gi===null&&(Gi=new zr(u1,16,16,Rs,ti),Gi.name="DFG_LUT",Gi.minFilter=mn,Gi.magFilter=mn,Gi.wrapS=oi,Gi.wrapT=oi,Gi.generateMipmaps=!1,Gi.needsUpdate=!0),Gi}var Kl=class{constructor(e={}){let{canvas:t=Yp(),context:n=null,depth:s=!0,stencil:r=!1,alpha:o=!1,antialias:a=!1,premultipliedAlpha:c=!0,preserveDrawingBuffer:l=!1,powerPreference:h="default",failIfMajorPerformanceCaveat:f=!1,reversedDepthBuffer:u=!1,outputBufferType:d=$n}=e;this.isWebGLRenderer=!0;let p;if(n!==null){if(typeof WebGLRenderingContext<"u"&&n instanceof WebGLRenderingContext)throw new Error("THREE.WebGLRenderer: WebGL 1 is not supported since r163.");p=n.getContextAttributes().alpha}else p=o;let _=d,g=new Set([ll,cl,al]),m=new Set([$n,Ti,to,nr,sl,rl]),v=new Uint32Array(4),M=new Int32Array(4),y={textures:[],min:[],max:[],resolution:[],intensity:[]},A=null,S=null,x=[],b=[],I=null;this.domElement=t,this.debug={checkShaderErrors:!0,diagnostics:{keywords:!1},onShaderError:null},this.autoClear=!0,this.autoClearColor=!0,this.autoClearDepth=!0,this.autoClearStencil=!0,this.sortObjects=!0,this.clippingPlanes=[],this.localClippingEnabled=!1,this.toneMapping=li,this.toneMappingExposure=1,this.transmissionResolutionScale=1;let R=this,L=!1,B=null,U=null,G=null,W=null;this._outputColorSpace=Yt;let Q=0,k=0,J=null,j=-1,re=null,Z=new Bt,he=new Bt,Re=null,V=new ot(0),ue=0,we=t.width,pe=t.height,_e=1,ge=null,wt=null,Ve=new Bt(0,0,we,pe),$e=new Bt(0,0,we,pe),dt=!1,le=new As,Ae=new Bc,Te=!1,Ne=!1,Se=new rt,Be=new P,ie=new Bt,ze={background:null,fog:null,environment:null,overrideMaterial:null,isScene:!0},Ue=!1;function it(){return J===null?_e:1}let F=n;function bt(T,D){return t.getContext(T,D)}let ke,st,Me,St,tt,ht,C,w,Y,fe,oe,Ie,Ce,ae,ce,Pe,je,E,O,te,se,me,xe;try{let T={alpha:!0,depth:s,stencil:r,antialias:a,premultipliedAlpha:c,preserveDrawingBuffer:l,powerPreference:h,failIfMajorPerformanceCaveat:f};if("setAttribute"in t&&t.setAttribute("data-engine",`three.js r${"188"}`),t.addEventListener("webglcontextlost",gt,!1),t.addEventListener("webglcontextrestored",Xe,!1),t.addEventListener("webglcontextcreationerror",be,!1),F===null){let D="webgl2";if(F=bt(D,T),F===null)throw bt(D)?new Error("THREE.WebGLRenderer: Error creating WebGL context with your selected attributes."):new Error("THREE.WebGLRenderer: Error creating WebGL context.")}Ze()}catch(T){throw t.removeEventListener("webglcontextlost",gt,!1),t.removeEventListener("webglcontextrestored",Xe,!1),t.removeEventListener("webglcontextcreationerror",be,!1),_t("WebGLRenderer: "+T.message),T}function Ze(){ke=new by(F),ke.init(),se=new r1(F,ke),st=new fy(F,ke,e,se),Me=new i1(F,ke),st.reversedDepthBuffer&&u&&Me.buffers.depth.setReversed(!0),U=F.createFramebuffer(),G=F.createFramebuffer(),W=F.createFramebuffer(),St=new Ay(F),tt=new HM,ht=new s1(F,ke,Me,tt,st,se,St),C=new Sy(R),w=new wx(F),me=new hy(F,w),Y=new Ty(F,w,St,me),fe=new Cy(F,Y,w,me,St),E=new Ey(F,st,ht),ce=new dy(tt),oe=new VM(R,C,ke,st,me,ce),Ie=new l1(R,tt),Ce=new XM,ae=new JM(ke),je=new ly(R,C,Me,fe,p,c),Pe=new n1(R,fe,st),xe=new h1(F,St,st,Me),O=new uy(F,ke,St),te=new wy(F,ke,St),St.programs=oe.programs,R.capabilities=st,R.extensions=ke,R.properties=tt,R.renderLists=Ce,R.shadowMap=Pe,R.state=Me,R.info=St}_!==$n&&(I=new Iy(_,t.width,t.height,a,s,r));let de=new cf(R,F);this.xr=de,this.getContext=function(){return F},this.getContextAttributes=function(){return F.getContextAttributes()},this.forceContextLoss=function(){let T=ke.get("WEBGL_lose_context");T&&T.loseContext()},this.forceContextRestore=function(){let T=ke.get("WEBGL_lose_context");T&&T.restoreContext()},this.getPixelRatio=function(){return _e},this.setPixelRatio=function(T){T===void 0||T===_e||(_e=T,this.setSize(we,pe,!1))},this.getSize=function(T){return T.set(we,pe)},this.setSize=function(T,D,q=!0){if(de.isPresenting){ut("WebGLRenderer: Can't change size while VR device is presenting.");return}we=T,pe=D,t.width=Math.floor(T*_e),t.height=Math.floor(D*_e),q===!0&&(t.style.width=T+"px",t.style.height=D+"px"),I!==null&&I.setSize(t.width,t.height),this.setViewport(0,0,T,D)},this.getDrawingBufferSize=function(T){return T.set(we*_e,pe*_e).floor()},this.setDrawingBufferSize=function(T,D,q){we=T,pe=D,_e=q,t.width=Math.floor(T*q),t.height=Math.floor(D*q),I!==null&&I.setSize(t.width,t.height),this.setViewport(0,0,T,D)},this.setEffects=function(T){if(_===$n){_t("WebGLRenderer: setEffects() requires outputBufferType set to HalfFloatType or FloatType.");return}if(T){for(let D=0;D<T.length;D++)if(T[D].isOutputPass===!0){ut("WebGLRenderer: OutputPass is not needed in setEffects(). Tone mapping and color space conversion are applied automatically.");break}}I.setEffects(T||[])},this.getCurrentViewport=function(T){return T.copy(Z)},this.getViewport=function(T){return T.copy(Ve)},this.setViewport=function(T,D,q,X){T.isVector4?Ve.set(T.x,T.y,T.z,T.w):Ve.set(T,D,q,X),Me.viewport(Z.copy(Ve).multiplyScalar(it()).round())},this.getScissor=function(T){return T.copy($e)},this.setScissor=function(T,D,q,X){T.isVector4?$e.set(T.x,T.y,T.z,T.w):$e.set(T,D,q,X),Me.scissor(he.copy($e).multiplyScalar(it()).round())},this.getScissorTest=function(){return dt},this.setScissorTest=function(T){Me.setScissorTest(dt=T)},this.setOpaqueSort=function(T){ge=T},this.setTransparentSort=function(T){wt=T},this.getClearColor=function(T){return T.copy(je.getClearColor())},this.setClearColor=function(){je.setClearColor(...arguments)},this.getClearAlpha=function(){return je.getClearAlpha()},this.setClearAlpha=function(){je.setClearAlpha(...arguments)},this.clear=function(T=!0,D=!0,q=!0){let X=0;if(T){let K=!1;if(J!==null){let Ee=J.texture.format;K=g.has(Ee)}if(K){let Ee=J.texture.type,Je=m.has(Ee),Fe=je.getClearColor(),He=je.getClearAlpha(),lt=Fe.r,pt=Fe.g,Ct=Fe.b;Je?(v[0]=lt,v[1]=pt,v[2]=Ct,v[3]=He,F.clearBufferuiv(F.COLOR,0,v)):(M[0]=lt,M[1]=pt,M[2]=Ct,M[3]=He,F.clearBufferiv(F.COLOR,0,M))}else X|=F.COLOR_BUFFER_BIT}D&&(X|=F.DEPTH_BUFFER_BIT,this.state.buffers.depth.setMask(!0)),q&&(X|=F.STENCIL_BUFFER_BIT,this.state.buffers.stencil.setMask(4294967295)),X!==0&&F.clear(X)},this.clearColor=function(){this.clear(!0,!1,!1)},this.clearDepth=function(){this.clear(!1,!0,!1)},this.clearStencil=function(){this.clear(!1,!1,!0)},this.setNodesHandler=function(T){T.setRenderer(this),B=T},this.dispose=function(){t.removeEventListener("webglcontextlost",gt,!1),t.removeEventListener("webglcontextrestored",Xe,!1),t.removeEventListener("webglcontextcreationerror",be,!1),I!==null&&I.dispose(),je.dispose(),Ce.dispose(),ae.dispose(),ht.dispose(),tt.dispose(),C.dispose(),fe.dispose(),Y.dispose(),me.dispose(),xe.dispose(),oe.dispose(),de.dispose(),de.removeEventListener("sessionstart",Ls),de.removeEventListener("sessionend",Ns),Rn.stop()};function gt(T){T.preventDefault(),Uo("WebGLRenderer: Context Lost."),L=!0}function Xe(){Uo("WebGLRenderer: Context Restored."),L=!1;let T=St.autoReset,D=Pe.enabled,q=Pe.autoUpdate,X=Pe.needsUpdate,K=Pe.type;Ze(),St.autoReset=T,Pe.enabled=D,Pe.autoUpdate=q,Pe.needsUpdate=X,Pe.type=K}function be(T){_t("WebGLRenderer: A WebGL context could not be created. Reason: ",T.statusMessage)}function xt(T){let D=T.target;D.removeEventListener("dispose",xt),Vt(D)}function Vt(T){Ot(T),tt.remove(T)}function Ot(T){let D=tt.get(T).programs;D!==void 0&&(D.forEach(function(q){oe.releaseProgram(q)}),(T.isShaderMaterial||T.isNodeMaterial)&&oe.releaseShaderCache(T))}this.renderBufferDirect=function(T,D,q,X,K,Ee){D===null&&(D=ze);let Je=K.isMesh&&K.matrixWorld.determinantAffine()<0,Fe=Ge(T,D,q,X,K);Me.setMaterial(X,Je);let He=q.index,lt=1;if(X.wireframe===!0){if(He=Y.getWireframeAttribute(q),He===void 0)return;lt=2}let pt=q.drawRange,Ct=q.attributes.position,Qe=pt.start*lt,At=(pt.start+pt.count)*lt;Ee!==null&&(Qe=Math.max(Qe,Ee.start*lt),At=Math.min(At,(Ee.start+Ee.count)*lt)),He!==null?(Qe=Math.max(Qe,0),At=Math.min(At,He.count)):Ct!=null&&(Qe=Math.max(Qe,0),At=Math.min(At,Ct.count));let $t=At-Qe;if($t<0||$t===1/0)return;me.setup(K,X,Fe,q,He);let Rt,qt=O;if(He!==null&&(Rt=w.get(He),qt=te,qt.setIndex(Rt)),K.isMesh)X.wireframe===!0?(Me.setLineWidth(X.wireframeLinewidth*it()),qt.setMode(F.LINES)):qt.setMode(F.TRIANGLES);else if(K.isLine){let Dn=X.linewidth;Dn===void 0&&(Dn=1),Me.setLineWidth(Dn*it()),K.isLineSegments?qt.setMode(F.LINES):K.isLineLoop?qt.setMode(F.LINE_LOOP):qt.setMode(F.LINE_STRIP)}else K.isPoints?qt.setMode(F.POINTS):K.isSprite&&qt.setMode(F.TRIANGLES);if(K.isBatchedMesh)if(ke.get("WEBGL_multi_draw"))qt.renderMultiDraw(K._multiDrawStarts,K._multiDrawCounts,K._multiDrawCount);else{let Dn=K._multiDrawStarts,at=K._multiDrawCounts,Gn=K._multiDrawCount,Wt=He?w.get(He).bytesPerElement:1,Fs=tt.get(X).currentProgram.getUniforms();for(let Un=0;Un<Gn;Un++)Fs.setValue(F,"_gl_DrawID",Un),qt.render(Dn[Un]/Wt,at[Un])}else if(K.isInstancedMesh)qt.renderInstances(Qe,$t,K.count);else if(q.isInstancedBufferGeometry){let Dn=q._maxInstanceCount!==void 0?q._maxInstanceCount:1/0,at=Math.min(q.instanceCount,Dn);qt.renderInstances(Qe,$t,at)}else qt.render(Qe,$t)};function zn(T,D,q,X){B!==null&&T.isNodeMaterial&&B.setObject(X,T),Te===!0&&ce.setState(T,q,!1),T.transparent===!0&&T.side===cn&&T.forceSinglePass===!1?(T.side=Tn,T.needsUpdate=!0,z(T,D,X),T.side=Bi,T.needsUpdate=!0,z(T,D,X),T.side=cn):z(T,D,X)}this.compile=function(T,D,q=null){q===null&&(q=T),B!==null&&B.renderStart(T,D,q),S=ae.get(q),S.init(D),b.push(S),q.traverseVisible(function(K){K.isLight&&K.layers.test(D.layers)&&(S.pushLight(K),K.castShadow&&S.pushShadow(K))}),T!==q&&T.traverseVisible(function(K){K.isLight&&K.layers.test(D.layers)&&(S.pushLight(K),K.castShadow&&S.pushShadow(K))}),S.setupLights(),B!==null&&B.updateLights(S.state.lightsArray),Ne=this.localClippingEnabled,Te=ce.init(this.clippingPlanes,Ne),Te===!0&&ce.setGlobalState(this.clippingPlanes,D),B!==null&&Pe.render(S.state.shadowsArray,q,D);let X=new Set;return T.traverse(function(K){if(!(K.isMesh||K.isPoints||K.isLine||K.isSprite))return;let Ee=K.material;if(Ee)if(Array.isArray(Ee))for(let Je=0;Je<Ee.length;Je++){let Fe=Ee[Je];zn(Fe,q,D,K),X.add(Fe)}else zn(Ee,q,D,K),X.add(Ee)}),S=b.pop(),B!==null&&B.renderEnd(),X},this.compileAsync=function(T,D,q=null){let X=this.compile(T,D,q);return new Promise(K=>{function Ee(){if(X.forEach(function(Je){let He=tt.get(Je).currentProgram;(He===void 0||He.isReady())&&X.delete(Je)}),X.size===0){K(T);return}setTimeout(Ee,10)}ke.get("KHR_parallel_shader_compile")!==null?Ee():setTimeout(Ee,10)})};let kn=null;function Qt(T){kn&&kn(T)}function Ls(){Rn.stop()}function Ns(){Rn.start()}let Rn=new Em;Rn.setAnimationLoop(Qt),typeof self<"u"&&Rn.setContext(self),this.setAnimationLoop=function(T){kn=T,de.setAnimationLoop(T),T===null?Rn.stop():Rn.start()},de.addEventListener("sessionstart",Ls),de.addEventListener("sessionend",Ns),this.render=function(T,D){if(D!==void 0&&D.isCamera!==!0){_t("WebGLRenderer.render: camera is not an instance of THREE.Camera.");return}if(L===!0)return;B!==null&&B.renderStart(T,D);let q=de.enabled===!0&&de.isPresenting===!0,X=I!==null&&(J===null||q)&&I.begin(R,J);if(T.matrixWorldAutoUpdate===!0&&T.updateMatrixWorld(),D.parent===null&&D.matrixWorldAutoUpdate===!0&&D.updateMatrixWorld(),de.enabled===!0&&de.isPresenting===!0&&(I===null||I.isCompositing()===!1)&&(de.cameraAutoUpdate===!0&&de.updateCamera(D),D=de.getCamera()),T.isScene===!0&&T.onBeforeRender(R,T,D,J),S=ae.get(T,b.length),S.init(D),S.state.textureUnits=ht.getTextureUnits(),b.push(S),Se.multiplyMatrices(D.projectionMatrix,D.matrixWorldInverse),D.isArrayCamera?Ae.setFromArrayCamera(D):le.setFromProjectionMatrix(Se,ai,D.reversedDepth),Ne=this.localClippingEnabled,Te=ce.init(this.clippingPlanes,Ne),A=Ce.get(T,x.length),A.init(),x.push(A),this.info.render.frame++,de.enabled===!0&&de.isPresenting===!0){let Je=R.xr.getDepthSensingMesh();Je!==null&&Ji(Je,D,-1/0,R.sortObjects)}Ji(T,D,0,R.sortObjects),A.finish(),B!==null&&B.updateLights(S.state.lightsArray),R.sortObjects===!0&&A.sort(ge,wt),Ue=de.enabled===!1||de.isPresenting===!1||de.hasDepthSensing()===!1,Ue&&je.addToRenderList(A,T),this.info.autoReset===!0&&this.info.reset(),Te===!0&&ce.beginShadows();let K=S.state.shadowsArray;if(Pe.render(K,T,D),Te===!0&&ce.endShadows(),(X&&I.hasRenderPass())===!1){let Je=A.opaque,Fe=A.transmissive;if(S.setupLights(),D.isArrayCamera){let He=D.cameras;if(Fe.length>0)for(let lt=0,pt=He.length;lt<pt;lt++){let Ct=He[lt];Us(Je,Fe,T,Ct)}Ue&&je.render(T);for(let lt=0,pt=He.length;lt<pt;lt++){let Ct=He[lt];Ds(A,T,Ct,Ct.viewport)}}else Fe.length>0&&Us(Je,Fe,T,D),Ue&&je.render(T),Ds(A,T,D)}J!==null&&k===0&&(ht.updateMultisampleRenderTarget(J),ht.updateRenderTargetMipmap(J)),X&&I.end(R),T.isScene===!0&&T.onAfterRender(R,T,D),me.resetDefaultState(),j=-1,re=null,b.pop(),b.length>0?(S=b[b.length-1],ht.setTextureUnits(S.state.textureUnits),Te===!0&&ce.setGlobalState(R.clippingPlanes,S.state.camera)):S=null,x.pop(),x.length>0?A=x[x.length-1]:A=null,B!==null&&B.renderEnd()};function Ji(T,D,q,X){if(T.visible===!1)return;if(T.layers.test(D.layers)){if(T.isGroup)q=T.renderOrder;else if(T.isLOD)T.autoUpdate===!0&&T.update(D);else if(T.isLight)S.pushLight(T),T.castShadow&&S.pushShadow(T);else if(T.isSprite){let Je=D.isArrayCamera?Ae:le;if(!T.frustumCulled||T.intersectsFrustum(Je)){X&&ie.setFromMatrixPosition(T.matrixWorld).applyMatrix4(Se);let Fe=fe.update(T),He=T.material;He.visible&&A.push(T,Fe,He,q,ie.z,null,D)}}else if(T.isMesh||T.isLine||T.isPoints){let Je=D.isArrayCamera?Ae:le;if(!T.frustumCulled||T.intersectsFrustum(Je)){let Fe=fe.update(T),He=T.material;if(X&&(T.boundingSphere!==void 0?(T.boundingSphere===null&&T.computeBoundingSphere(),ie.copy(T.boundingSphere.center)):(Fe.boundingSphere===null&&Fe.computeBoundingSphere(),ie.copy(Fe.boundingSphere.center)),ie.applyMatrix4(T.matrixWorld).applyMatrix4(Se)),Array.isArray(He)){let lt=Fe.groups;for(let pt=0,Ct=lt.length;pt<Ct;pt++){let Qe=lt[pt],At=He[Qe.materialIndex];At&&At.visible&&A.push(T,Fe,At,q,ie.z,Qe,D)}}else He.visible&&A.push(T,Fe,He,q,ie.z,null,D)}}}let Ee=T.children;for(let Je=0,Fe=Ee.length;Je<Fe;Je++)Ji(Ee[Je],D,q,X)}function Ds(T,D,q,X){let{opaque:K,transmissive:Ee,transparent:Je}=T;S.setupLightsView(q),Te===!0&&ce.setGlobalState(R.clippingPlanes,q),X&&Me.viewport(Z.copy(X)),K.length>0&&ji(K,D,q),Ee.length>0&&ji(Ee,D,q),Je.length>0&&ji(Je,D,q),Me.buffers.depth.setTest(!0),Me.buffers.depth.setMask(!0),Me.buffers.color.setMask(!0),Me.setPolygonOffset(!1)}function Us(T,D,q,X){if((q.isScene===!0?q.overrideMaterial:null)!==null)return;if(S.state.transmissionRenderTarget[X.id]===void 0){let Qe=ke.has("EXT_color_buffer_half_float")||ke.has("EXT_color_buffer_float");S.state.transmissionRenderTarget[X.id]=new xn(1,1,{generateMipmaps:!0,type:Qe?ti:$n,minFilter:zi,samples:Math.max(4,st.samples),stencilBuffer:r,resolveDepthBuffer:!1,resolveStencilBuffer:!1,storeMultisampledDepthBuffer:!1,storeMultisampledStencilBuffer:!1,colorSpace:Dt.workingColorSpace})}let Ee=S.state.transmissionRenderTarget[X.id],Je=X.viewport||Z;Ee.setSize(Je.z*R.transmissionResolutionScale,Je.w*R.transmissionResolutionScale);let Fe=R.getRenderTarget(),He=R.getActiveCubeFace(),lt=R.getActiveMipmapLevel();R.setRenderTarget(Ee),R.getClearColor(V),ue=R.getClearAlpha(),ue<1&&R.setClearColor(16777215,.5),R.clear(),Ue&&je.render(q);let pt=R.toneMapping;R.toneMapping=li;let Ct=X.viewport;if(X.viewport!==void 0&&(X.viewport=void 0),S.setupLightsView(X),Te===!0&&ce.setGlobalState(R.clippingPlanes,X),ji(T,q,X),ht.updateMultisampleRenderTarget(Ee),ht.updateRenderTargetMipmap(Ee),ke.has("WEBGL_multisampled_render_to_texture")===!1){let Qe=!1;for(let At=0,$t=D.length;At<$t;At++){let Rt=D[At],{object:qt,geometry:Dn,material:at,group:Gn}=Rt;if(at.side===cn&&qt.layers.test(X.layers)){let Wt=at.side;at.side=Tn,at.needsUpdate=!0,Os(qt,q,X,Dn,at,Gn),at.side=Wt,at.needsUpdate=!0,Qe=!0}}Qe===!0&&(ht.updateMultisampleRenderTarget(Ee),ht.updateRenderTargetMipmap(Ee))}R.setRenderTarget(Fe,He,lt),R.setClearColor(V,ue),Ct!==void 0&&(X.viewport=Ct),R.toneMapping=pt}function ji(T,D,q){let X=D.isScene===!0?D.overrideMaterial:null;for(let K=0,Ee=T.length;K<Ee;K++){let Je=T[K],{object:Fe,geometry:He,group:lt}=Je,pt=Je.material;pt.allowOverride===!0&&X!==null&&(pt=X),Fe.layers.test(q.layers)&&Os(Fe,D,q,He,pt,lt)}}function Os(T,D,q,X,K,Ee){B!==null&&K.isNodeMaterial&&B.setObject(T,K),T.onBeforeRender(R,D,q,X,K,Ee),T.modelViewMatrix.multiplyMatrices(q.matrixWorldInverse,T.matrixWorld),T.normalMatrix.getNormalMatrix(T.modelViewMatrix),K.onBeforeRender(R,D,q,X,T,Ee),K.transparent===!0&&K.side===cn&&K.forceSinglePass===!1?(K.side=Tn,K.needsUpdate=!0,R.renderBufferDirect(q,D,X,K,T,Ee),K.side=Bi,K.needsUpdate=!0,R.renderBufferDirect(q,D,X,K,T,Ee),K.side=cn):R.renderBufferDirect(q,D,X,K,T,Ee),T.onAfterRender(R,D,q,X,K,Ee)}function N(T){let D=0;for(let q of T)q.texture!==null&&D++;return D}function z(T,D,q){D.isScene!==!0&&(D=ze);let X=tt.get(T),K=S.state.lights,Ee=S.state.shadowsArray,Je=K.state.version,Fe=oe.getParameters(T,K.state,Ee,D,q,S.state.lightProbeGridArray),He=oe.getProgramCacheKey(Fe),lt=X.programs;X.environment=T.isMeshStandardMaterial||T.isMeshLambertMaterial||T.isMeshPhongMaterial?D.environment:null,X.fog=D.fog;let pt=T.isMeshStandardMaterial||T.isMeshLambertMaterial&&!T.envMap||T.isMeshPhongMaterial&&!T.envMap;X.envMap=C.get(T.envMap||X.environment,pt),X.envMapRotation=X.environment!==null&&T.envMap===null?D.environmentRotation:T.envMapRotation,lt===void 0&&(T.addEventListener("dispose",xt),lt=new Map,X.programs=lt,X.programVariants=new Map);let Ct=lt.get(He);if(Ct!==void 0){if(X.currentProgram===Ct&&X.lightsStateVersion===Je)return ne(T,Fe),Ct}else Fe.uniforms=oe.getUniforms(T),B!==null&&T.isNodeMaterial&&B.build(T,q,Fe),T.onBeforeCompile(Fe,R),Ct=oe.acquireProgram(Fe,He),lt.set(He,Ct),X.uniforms=Fe.uniforms;let Qe=X.uniforms;return(!T.isShaderMaterial&&!T.isRawShaderMaterial||T.clipping===!0)&&(Qe.clippingPlanes=ce.uniform),ne(T,Fe),X.needsLights=ct(T),X.lightsStateVersion=Je,X.needsLights&&(Qe.ambientLightColor.value=K.state.ambient,Qe.sunLights.value=K.state.sun,Qe.sunLightShadows.value=K.state.sunShadow,Qe.directionalLights.value=K.state.directional,Qe.directionalLightShadows.value=K.state.directionalShadow,Qe.spotLights.value=K.state.spot,Qe.spotLightShadows.value=K.state.spotShadow,Qe.rectAreaLights.value=K.state.rectArea,Qe.ltc_1.value=K.state.rectAreaLTC1,Qe.ltc_2.value=K.state.rectAreaLTC2,Qe.pointLights.value=K.state.point,Qe.pointLightShadows.value=K.state.pointShadow,Qe.hemisphereLights.value=K.state.hemi,Qe.sunShadowMatrix.value=K.state.sunShadowMatrix,Qe.sunShadowCascade.value=K.state.sunShadowCascade,Qe.directionalShadowMatrix.value=K.state.directionalShadowMatrix,Qe.spotLightMatrix.value=K.state.spotLightMatrix,Qe.spotLightMap.value=K.state.spotLightMap,Qe.pointShadowMatrix.value=K.state.pointShadowMatrix),X.numLightProbeGrids=N(S.state.lightProbeGridArray),X.currentProgram=Ct,X.uniformsList=null,Ct}function ee(T,D,q,X,K){let Ee=tt.get(T),Je=Ee.currentProgram.id+","+X+","+K,Fe=Ee.programVariants.get(Je);return Fe===void 0?(Fe=z(T,D,q),Ee.programVariants.set(Je,Fe)):(Ee.currentProgram=Fe,Ee.uniformsList=null,Ee.outputColorSpace=X,Ee.toneMapping=K),Fe}function ve(T){if(T.uniformsList===null){let D=T.currentProgram.getUniforms();T.uniformsList=io.seqWithValue(D.seq,T.uniforms)}return T.uniformsList}function ne(T,D){let q=tt.get(T);q.outputColorSpace=D.outputColorSpace,q.batching=D.batching,q.batchingColor=D.batchingColor,q.instancing=D.instancing,q.instancingColor=D.instancingColor,q.instancingMorph=D.instancingMorph,q.skinning=D.skinning,q.morphTargets=D.morphTargets,q.morphNormals=D.morphNormals,q.morphColors=D.morphColors,q.morphTargetsCount=D.morphTargetsCount,q.numClippingPlanes=D.numClippingPlanes,q.numIntersection=D.numClipIntersection,q.vertexAlphas=D.vertexAlphas,q.vertexTangents=D.vertexTangents,q.toneMapping=D.toneMapping}function Ge(T,D,q,X,K){D.isScene!==!0&&(D=ze),ht.resetTextureUnits();let Ee=D.fog,Je=X.isMeshStandardMaterial||X.isMeshLambertMaterial||X.isMeshPhongMaterial?D.environment:null,Fe=J===null?R.outputColorSpace:J.isXRRenderTarget===!0?J.texture.colorSpace:Dt.workingColorSpace,He=X.isMeshStandardMaterial||X.isMeshLambertMaterial&&!X.envMap||X.isMeshPhongMaterial&&!X.envMap,lt=C.get(X.envMap||Je,He),pt=X.vertexColors===!0&&!!q.attributes.color&&q.attributes.color.itemSize===4,Ct=!!q.attributes.tangent&&(!!X.normalMap||X.anisotropy>0),Qe=!!q.morphAttributes.position,At=!!q.morphAttributes.normal,$t=!!q.morphAttributes.color,Rt=li;X.toneMapped&&(J===null||J.isXRRenderTarget===!0)&&(Rt=R.toneMapping);let qt=q.morphAttributes.position||q.morphAttributes.normal||q.morphAttributes.color,Dn=qt!==void 0?qt.length:0,at=tt.get(X),Gn=S.state.lights;if(Te===!0&&(Ne===!0||T!==re)){let en=T===re&&X.id===j;ce.setState(X,T,en)}let Wt=!1,Fs=!1;X.version===at.__version?at.needsLights&&at.lightsStateVersion!==Gn.state.version||K.isBatchedMesh&&at.batching===!1||!K.isBatchedMesh&&at.batching===!0||K.isBatchedMesh&&at.batchingColor===!0&&K._colorsTexture===null||K.isBatchedMesh&&at.batchingColor===!1&&K._colorsTexture!==null||K.isInstancedMesh&&at.instancing===!1||!K.isInstancedMesh&&at.instancing===!0||K.isSkinnedMesh&&at.skinning===!1||!K.isSkinnedMesh&&at.skinning===!0||K.isInstancedMesh&&at.instancingColor===!0&&K.instanceColor===null||K.isInstancedMesh&&at.instancingColor===!1&&K.instanceColor!==null||K.isInstancedMesh&&at.instancingMorph===!0&&K.morphTexture===null||K.isInstancedMesh&&at.instancingMorph===!1&&K.morphTexture!==null||at.envMap!==lt||X.fog===!0&&at.fog!==Ee||at.numClippingPlanes!==void 0&&(at.numClippingPlanes!==ce.numPlanes||at.numIntersection!==ce.numIntersection)||at.vertexAlphas!==pt||at.vertexTangents!==Ct||at.morphTargets!==Qe||at.morphNormals!==At||at.morphColors!==$t||at.morphTargetsCount!==Dn||at.numLightProbeGrids!==N(S.state.lightProbeGridArray)?Wt=!0:(at.outputColorSpace!==Fe||at.toneMapping!==Rt)&&(Fs=!0):(Wt=!0,at.__version=X.version);let Un=at.currentProgram;(Wt===!0||Fs===!0)&&(Un=Fs===!0?ee(X,D,K,Fe,Rt):z(X,D,K),B&&X.isNodeMaterial&&B.onUpdateProgram(X,Un,at));let Ka=!1,ys=!1,Bs=!1,Ht=Un.getUniforms(),Mn=at.uniforms;if(Me.useProgram(Un.program)&&(Ka=!0,ys=!0,Bs=!0),X.id!==j&&(j=X.id,ys=!0),Ka||re!==T){Me.buffers.depth.getReversed()&&T.reversedDepth!==!0&&(T._reversedDepth=!0,T.updateProjectionMatrix()),Ht.setValue(F,"projectionMatrix",T.projectionMatrix),Ht.setValue(F,"viewMatrix",T.matrixWorldInverse);let dn=Ht.map.cameraPosition;dn!==void 0&&dn.setValue(F,Be.setFromMatrixPosition(T.matrixWorld)),st.logarithmicDepthBuffer&&Ht.setValue(F,"logDepthBufFC",2/(Math.log(T.far+1)/Math.LN2)),(X.isMeshPhongMaterial||X.isMeshToonMaterial||X.isMeshLambertMaterial||X.isMeshBasicMaterial||X.isMeshStandardMaterial||X.isShaderMaterial)&&Ht.setValue(F,"isOrthographic",T.isOrthographicCamera===!0),re!==T&&(re=T,ys=!0,Bs=!0)}if(at.needsLights&&(Gn.state.sunShadowMap.length>0&&Ht.setValue(F,"sunShadowMap",Gn.state.sunShadowMap,ht),Gn.state.directionalShadowMap.length>0&&Ht.setValue(F,"directionalShadowMap",Gn.state.directionalShadowMap,ht),Gn.state.spotShadowMap.length>0&&Ht.setValue(F,"spotShadowMap",Gn.state.spotShadowMap,ht),Gn.state.pointShadowMap.length>0&&Ht.setValue(F,"pointShadowMap",Gn.state.pointShadowMap,ht)),K.isSkinnedMesh){Ht.setOptional(F,K,"bindMatrix"),Ht.setOptional(F,K,"bindMatrixInverse");let en=K.skeleton;en&&(en.boneTexture===null&&en.computeBoneTexture(),Ht.setValue(F,"boneTexture",en.boneTexture,ht))}K.isBatchedMesh&&(Ht.setOptional(F,K,"batchingTexture"),Ht.setValue(F,"batchingTexture",K._matricesTexture,ht),Ht.setOptional(F,K,"batchingIdTexture"),Ht.setValue(F,"batchingIdTexture",K._indirectTexture,ht),Ht.setOptional(F,K,"batchingColorTexture"),K._colorsTexture!==null&&Ht.setValue(F,"batchingColorTexture",K._colorsTexture,ht));let pi=q.morphAttributes;if((pi.position!==void 0||pi.normal!==void 0||pi.color!==void 0)&&E.update(K,q,Un),(ys||at.receiveShadow!==K.receiveShadow)&&(at.receiveShadow=K.receiveShadow,Ht.setValue(F,"receiveShadow",K.receiveShadow)),(X.isMeshStandardMaterial||X.isMeshLambertMaterial||X.isMeshPhongMaterial)&&X.envMap===null&&D.environment!==null&&(Mn.envMapIntensity.value=D.environmentIntensity),Mn.dfgLUT!==void 0&&(Mn.dfgLUT.value=f1()),ys){if(Ht.setValue(F,"toneMappingExposure",R.toneMappingExposure),at.needsLights&&De(Mn,Bs),Ee&&X.fog===!0&&Ie.refreshFogUniforms(Mn,Ee),Ie.refreshMaterialUniforms(Mn,X,_e,pe,S.state.transmissionRenderTarget[T.id]),at.needsLights&&at.numLightProbeGrids>0){let en=y,dn=0;for(let Ei of S.state.lightProbeGridArray)Ei.texture!==null&&(en.textures[dn]=Ei.texture,en.min[dn]=Ei.boundingBox.min,en.max[dn]=Ei.boundingBox.max,en.resolution[dn]=Ei.resolution,en.intensity[dn]=Ei.intensity,dn++);for(let Ei in en)en[Ei].length=dn;Mn.probesSH.value=en.textures,Mn.probesMin.value=en.min,Mn.probesMax.value=en.max,Mn.probesResolution.value=en.resolution,Mn.probesIntensity.value=en.intensity}io.upload(F,ve(at),Mn,ht)}if(X.isShaderMaterial&&X.uniformsNeedUpdate===!0&&(io.upload(F,ve(at),Mn,ht),X.uniformsNeedUpdate=!1),X.isSpriteMaterial&&Ht.setValue(F,"center",K.center),Ht.setValue(F,"modelViewMatrix",K.modelViewMatrix),Ht.setValue(F,"normalMatrix",K.normalMatrix),Ht.setValue(F,"modelMatrix",K.matrixWorld),X.uniformsGroups!==void 0){let en=X.uniformsGroups;for(let dn=0,Ei=en.length;dn<Ei;dn++){let vd=en[dn];xe.update(vd,Un),xe.bind(vd,Un)}}return Un}function De(T,D){T.ambientLightColor.needsUpdate=D,T.sunLights.needsUpdate=D,T.sunLightShadows.needsUpdate=D,T.directionalLights.needsUpdate=D,T.directionalLightShadows.needsUpdate=D,T.pointLights.needsUpdate=D,T.pointLightShadows.needsUpdate=D,T.spotLights.needsUpdate=D,T.spotLightShadows.needsUpdate=D,T.rectAreaLights.needsUpdate=D,T.hemisphereLights.needsUpdate=D}function ct(T){return T.isMeshLambertMaterial||T.isMeshToonMaterial||T.isMeshPhongMaterial||T.isMeshStandardMaterial||T.isShadowMaterial||T.isShaderMaterial&&T.lights===!0}this.getActiveCubeFace=function(){return Q},this.getActiveMipmapLevel=function(){return k},this.getRenderTarget=function(){return J},this.setRenderTargetTextures=function(T,D,q){let X=tt.get(T);X.__autoAllocateDepthBuffer=T.resolveDepthBuffer===!1,X.__autoAllocateDepthBuffer===!1&&(X.__useRenderToTexture=!1),tt.get(T.texture).__webglTexture=D,tt.get(T.depthTexture).__webglTexture=X.__autoAllocateDepthBuffer?void 0:q,X.__hasExternalTextures=!0},this.setRenderTargetFramebuffer=function(T,D){let q=tt.get(T);q.__webglFramebuffer=D,q.__useDefaultFramebuffer=D===void 0},this.setRenderTarget=function(T,D=0,q=0){J=T,Q=D,k=q;let X=null,K=!1,Ee=!1;if(T){let Fe=tt.get(T);if(Fe.__useDefaultFramebuffer!==void 0){Me.bindFramebuffer(F.FRAMEBUFFER,Fe.__webglFramebuffer),Z.copy(T.viewport),he.copy(T.scissor),Re=T.scissorTest,Me.viewport(Z),Me.scissor(he),Me.setScissorTest(Re),j=-1;return}else if(Fe.__webglFramebuffer===void 0)ht.setupRenderTarget(T);else if(Fe.__hasExternalTextures)ht.rebindTextures(T,tt.get(T.texture).__webglTexture,tt.get(T.depthTexture).__webglTexture);else if(T.depthBuffer){let pt=T.depthTexture;if(Fe.__boundDepthTexture!==pt){if(pt!==null&&tt.has(pt)&&(T.width!==pt.image.width||T.height!==pt.image.height))throw new Error("THREE.WebGLRenderer: Attached DepthTexture is initialized to the incorrect size.");ht.setupDepthRenderbuffer(T)}}let He=T.texture;(He.isData3DTexture||He.isDataArrayTexture||He.isCompressedArrayTexture)&&(Ee=!0);let lt=tt.get(T).__webglFramebuffer;T.isWebGLCubeRenderTarget?(Array.isArray(lt[D])?X=lt[D][q]:X=lt[D],K=!0):T.samples>0&&ht.useMultisampledRTT(T)===!1?X=tt.get(T).__webglMultisampledFramebuffer:Array.isArray(lt)?X=lt[q]:X=lt,Z.copy(T.viewport),he.copy(T.scissor),Re=T.scissorTest}else Z.copy(Ve).multiplyScalar(_e).round(),he.copy($e).multiplyScalar(_e).round(),Re=dt;if(q!==0&&(X=U),Me.bindFramebuffer(F.FRAMEBUFFER,X)&&Me.drawBuffers(T,X),Me.viewport(Z),Me.scissor(he),Me.setScissorTest(Re),K){let Fe=tt.get(T.texture);F.framebufferTexture2D(F.FRAMEBUFFER,F.COLOR_ATTACHMENT0,F.TEXTURE_CUBE_MAP_POSITIVE_X+D,Fe.__webglTexture,q)}else if(Ee){let Fe=D;for(let He=0;He<T.textures.length;He++){let lt=tt.get(T.textures[He]);F.framebufferTextureLayer(F.FRAMEBUFFER,F.COLOR_ATTACHMENT0+He,lt.__webglTexture,q,Fe)}}else if(T!==null&&q!==0){let Fe=tt.get(T.texture);F.framebufferTexture2D(F.FRAMEBUFFER,F.COLOR_ATTACHMENT0,F.TEXTURE_2D,Fe.__webglTexture,q)}j=-1};function Oe(T){let D=tt.get(T);return(D.__readFormat!==T.format||D.__readType!==T.type)&&(D.__readFormat=T.format,D.__readType=T.type,D.__formatReadable=st.textureFormatReadable(T.format),D.__typeReadable=st.textureTypeReadable(T.type)),D}this.readRenderTargetPixels=function(T,D,q,X,K,Ee,Je,Fe=0){if(!(T&&T.isWebGLRenderTarget)){_t("WebGLRenderer.readRenderTargetPixels: renderTarget is not THREE.WebGLRenderTarget.");return}let He=tt.get(T).__webglFramebuffer;if(T.isWebGLCubeRenderTarget&&Je!==void 0&&(He=He[Je]),Array.isArray(He)&&(He=He[0]),He){let lt=Me.getBoundFramebuffer(F.READ_FRAMEBUFFER);Me.bindFramebuffer(F.READ_FRAMEBUFFER,He);try{let pt=T.textures[Fe],Ct=pt.format,Qe=pt.type;T.textures.length>1&&F.readBuffer(F.COLOR_ATTACHMENT0+Fe);let At=Oe(pt);if(At.__formatReadable===!1){_t("WebGLRenderer.readRenderTargetPixels: renderTarget is not in RGBA or implementation defined format.");return}if(At.__typeReadable===!1){_t("WebGLRenderer.readRenderTargetPixels: renderTarget is not in UnsignedByteType or implementation defined type.");return}D>=0&&D<=T.width-X&&q>=0&&q<=T.height-K&&F.readPixels(D,q,X,K,se.convert(Ct),se.convert(Qe),Ee)}finally{Me.bindFramebuffer(F.READ_FRAMEBUFFER,lt)}}},this.readRenderTargetPixelsAsync=async function(T,D,q,X,K,Ee,Je,Fe=0){if(!(T&&T.isWebGLRenderTarget))throw new Error("THREE.WebGLRenderer.readRenderTargetPixels: renderTarget is not THREE.WebGLRenderTarget.");let He=tt.get(T).__webglFramebuffer;if(T.isWebGLCubeRenderTarget&&Je!==void 0&&(He=He[Je]),Array.isArray(He)&&(He=He[0]),He)if(D>=0&&D<=T.width-X&&q>=0&&q<=T.height-K){let lt=Me.getBoundFramebuffer(F.READ_FRAMEBUFFER);Me.bindFramebuffer(F.READ_FRAMEBUFFER,He);let pt=T.textures[Fe],Ct=pt.format,Qe=pt.type;T.textures.length>1&&F.readBuffer(F.COLOR_ATTACHMENT0+Fe);let At=Oe(pt);if(At.__formatReadable===!1)throw new Error("THREE.WebGLRenderer.readRenderTargetPixelsAsync: renderTarget is not in RGBA or implementation defined format.");if(At.__typeReadable===!1)throw new Error("THREE.WebGLRenderer.readRenderTargetPixelsAsync: renderTarget is not in UnsignedByteType or implementation defined type.");let $t=F.createBuffer();F.bindBuffer(F.PIXEL_PACK_BUFFER,$t),F.bufferData(F.PIXEL_PACK_BUFFER,Ee.byteLength,F.STREAM_READ),F.readPixels(D,q,X,K,se.convert(Ct),se.convert(Qe),0),F.bindBuffer(F.PIXEL_PACK_BUFFER,null),Me.bindFramebuffer(F.READ_FRAMEBUFFER,lt);let Rt=F.fenceSync(F.SYNC_GPU_COMMANDS_COMPLETE,0);return F.flush(),await $p(F,Rt,4),F.bindBuffer(F.PIXEL_PACK_BUFFER,$t),F.getBufferSubData(F.PIXEL_PACK_BUFFER,0,Ee),F.bindBuffer(F.PIXEL_PACK_BUFFER,null),F.deleteBuffer($t),F.deleteSync(Rt),Ee}else throw new Error("THREE.WebGLRenderer.readRenderTargetPixelsAsync: requested read bounds are out of range.")},this.copyFramebufferToTexture=function(T,D=null,q=0){let X=Math.pow(2,-q),K=Math.floor(T.image.width*X),Ee=Math.floor(T.image.height*X),Je=D!==null?D.x:0,Fe=D!==null?D.y:0;ht.setTexture2D(T,0),Me.activeTexture(F.TEXTURE0),F.copyTexSubImage2D(F.TEXTURE_2D,q,0,0,Je,Fe,K,Ee),Me.unbindTexture()},this.copyTextureToTexture=function(T,D,q=null,X=null,K=0,Ee=0){let Je,Fe,He,lt,pt,Ct,Qe,At,$t,Rt=T.isCompressedTexture?T.mipmaps[Ee]:T.image;if(q!==null)Je=q.max.x-q.min.x,Fe=q.max.y-q.min.y,He=q.isBox3?q.max.z-q.min.z:1,lt=q.min.x,pt=q.min.y,Ct=q.isBox3?q.min.z:0;else{let Ht=Math.pow(2,-K);Je=Math.floor(T.width*Ht),Fe=Math.floor(T.height*Ht),T.isDataArrayTexture?He=Rt.depth:T.isData3DTexture?He=Math.floor(Rt.depth*Ht):He=1,lt=0,pt=0,Ct=0}X!==null?(Qe=X.x,At=X.y,$t=X.z):(Qe=0,At=0,$t=0);let qt=se.convert(D.format),Dn=se.convert(D.type),at;D.isData3DTexture?(ht.setTexture3D(D,0),at=F.TEXTURE_3D):D.isDataArrayTexture||D.isCompressedArrayTexture?(ht.setTexture2DArray(D,0),at=F.TEXTURE_2D_ARRAY):(ht.setTexture2D(D,0),at=F.TEXTURE_2D),Me.activeTexture(F.TEXTURE0),Me.pixelStorei(F.UNPACK_FLIP_Y_WEBGL,D.flipY),Me.pixelStorei(F.UNPACK_PREMULTIPLY_ALPHA_WEBGL,D.premultiplyAlpha),Me.pixelStorei(F.UNPACK_ALIGNMENT,D.unpackAlignment);let Gn=Me.getParameter(F.UNPACK_ROW_LENGTH),Wt=Me.getParameter(F.UNPACK_IMAGE_HEIGHT),Fs=Me.getParameter(F.UNPACK_SKIP_PIXELS),Un=Me.getParameter(F.UNPACK_SKIP_ROWS),Ka=Me.getParameter(F.UNPACK_SKIP_IMAGES);Me.pixelStorei(F.UNPACK_ROW_LENGTH,Rt.width),Me.pixelStorei(F.UNPACK_IMAGE_HEIGHT,Rt.height),Me.pixelStorei(F.UNPACK_SKIP_PIXELS,lt),Me.pixelStorei(F.UNPACK_SKIP_ROWS,pt),Me.pixelStorei(F.UNPACK_SKIP_IMAGES,Ct);let ys=T.isDataArrayTexture||T.isData3DTexture,Bs=D.isDataArrayTexture||D.isData3DTexture;if(T.isDepthTexture){let Ht=tt.get(T),Mn=tt.get(D),pi=tt.get(Ht.__renderTarget),en=tt.get(Mn.__renderTarget);Me.bindFramebuffer(F.READ_FRAMEBUFFER,pi.__webglFramebuffer),Me.bindFramebuffer(F.DRAW_FRAMEBUFFER,en.__webglFramebuffer);for(let dn=0;dn<He;dn++)ys&&(F.framebufferTextureLayer(F.READ_FRAMEBUFFER,F.COLOR_ATTACHMENT0,tt.get(T).__webglTexture,K,Ct+dn),F.framebufferTextureLayer(F.DRAW_FRAMEBUFFER,F.COLOR_ATTACHMENT0,tt.get(D).__webglTexture,Ee,$t+dn)),F.blitFramebuffer(lt,pt,lt+Je,pt+Fe,Qe,At,Qe+Je,At+Fe,F.DEPTH_BUFFER_BIT,F.NEAREST);Me.bindFramebuffer(F.READ_FRAMEBUFFER,null),Me.bindFramebuffer(F.DRAW_FRAMEBUFFER,null)}else if(K!==0||T.isRenderTargetTexture||tt.has(T)){let Ht=tt.get(T),Mn=tt.get(D);Me.bindFramebuffer(F.READ_FRAMEBUFFER,G),Me.bindFramebuffer(F.DRAW_FRAMEBUFFER,W);for(let pi=0;pi<He;pi++)ys?F.framebufferTextureLayer(F.READ_FRAMEBUFFER,F.COLOR_ATTACHMENT0,Ht.__webglTexture,K,Ct+pi):F.framebufferTexture2D(F.READ_FRAMEBUFFER,F.COLOR_ATTACHMENT0,F.TEXTURE_2D,Ht.__webglTexture,K),Bs?F.framebufferTextureLayer(F.DRAW_FRAMEBUFFER,F.COLOR_ATTACHMENT0,Mn.__webglTexture,Ee,$t+pi):F.framebufferTexture2D(F.DRAW_FRAMEBUFFER,F.COLOR_ATTACHMENT0,F.TEXTURE_2D,Mn.__webglTexture,Ee),K!==0?F.blitFramebuffer(lt,pt,lt+Je,pt+Fe,Qe,At,Qe+Je,At+Fe,F.COLOR_BUFFER_BIT,F.NEAREST):Bs?F.copyTexSubImage3D(at,Ee,Qe,At,$t+pi,lt,pt,Je,Fe):F.copyTexSubImage2D(at,Ee,Qe,At,lt,pt,Je,Fe);Me.bindFramebuffer(F.READ_FRAMEBUFFER,null),Me.bindFramebuffer(F.DRAW_FRAMEBUFFER,null)}else Bs?T.isDataTexture||T.isData3DTexture?F.texSubImage3D(at,Ee,Qe,At,$t,Je,Fe,He,qt,Dn,Rt.data):D.isCompressedArrayTexture?F.compressedTexSubImage3D(at,Ee,Qe,At,$t,Rt.width,Rt.height,He,qt,Rt.data):F.texSubImage3D(at,Ee,Qe,At,$t,Je,Fe,He,qt,Dn,Rt):T.isDataTexture?F.texSubImage2D(F.TEXTURE_2D,Ee,Qe,At,Je,Fe,qt,Dn,Rt.data):T.isCompressedTexture?F.compressedTexSubImage2D(F.TEXTURE_2D,Ee,Qe,At,Rt.width,Rt.height,qt,Rt.data):F.texSubImage2D(F.TEXTURE_2D,Ee,Qe,At,Je,Fe,qt,Dn,Rt);Me.pixelStorei(F.UNPACK_ROW_LENGTH,Gn),Me.pixelStorei(F.UNPACK_IMAGE_HEIGHT,Wt),Me.pixelStorei(F.UNPACK_SKIP_PIXELS,Fs),Me.pixelStorei(F.UNPACK_SKIP_ROWS,Un),Me.pixelStorei(F.UNPACK_SKIP_IMAGES,Ka),Ee===0&&D.generateMipmaps===!0&&D.mipmapsAutoUpdate===!0&&F.generateMipmap(at),Me.unbindTexture()},this.initRenderTarget=function(T){tt.get(T).__webglFramebuffer===void 0&&ht.setupRenderTarget(T)},this.initTexture=function(T){T.isCubeTexture?ht.setTextureCube(T,0):T.isData3DTexture?ht.setTexture3D(T,0):T.isDataArrayTexture||T.isCompressedArrayTexture?ht.setTexture2DArray(T,0):ht.setTexture2D(T,0),Me.unbindTexture()},this.resetState=function(){Q=0,k=0,J=null,Me.reset(),me.reset()},typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}get coordinateSystem(){return ai}get outputColorSpace(){return this._outputColorSpace}set outputColorSpace(e){this._outputColorSpace=e;let t=this.getContext();t.drawingBufferColorSpace=Dt._getDrawingBufferColorSpace(e),t.unpackColorSpace=Dt._getUnpackColorSpace()}};var ao=`float h21(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
float vn(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h21(i),h21(i+vec2(1,0)),f.x),mix(h21(i+vec2(0,1)),h21(i+vec2(1,1)),f.x),f.y);}
float fbm(vec2 p){float a=.5,v=0.;for(int i=0;i<5;i++){v+=a*vn(p);p=p*2.03+17.1;a*=.5;}return v;}`;var Ca=new P;function ui(i,e,t,n,s,r){let o=2*Math.PI*s/4,a=Math.max(r-2*s,0),c=Math.PI/4;Ca.copy(e),Ca[n]=0,Ca.normalize();let l=.5*o/(o+a),h=1-Ca.angleTo(i)/c;return Math.sign(Ca[t])===1?h*l:a/(o+a)+l+l*(1-h)}var $l=class i extends Wn{constructor(e=1,t=1,n=1,s=2,r=.1){let o=s*2+1;if(r=Math.min(e/2,t/2,n/2,r),super(1,1,1,o,o,o),this.type="RoundedBoxGeometry",this.parameters={width:e,height:t,depth:n,segments:s,radius:r},o===1)return;let a=this.toNonIndexed();this.index=null,this.attributes.position=a.attributes.position,this.attributes.normal=a.attributes.normal,this.attributes.uv=a.attributes.uv;let c=new P,l=new P,h=new P(e,t,n).divideScalar(2).subScalar(r),f=this.attributes.position.array,u=this.attributes.normal.array,d=this.attributes.uv.array,p=f.length/6,_=new P,g=.5/o;for(let m=0,v=0;m<f.length;m+=3,v+=2)switch(c.fromArray(f,m),l.copy(c),l.x-=Math.sign(l.x)*g,l.y-=Math.sign(l.y)*g,l.z-=Math.sign(l.z)*g,l.normalize(),f[m+0]=h.x*Math.sign(c.x)+l.x*r,f[m+1]=h.y*Math.sign(c.y)+l.y*r,f[m+2]=h.z*Math.sign(c.z)+l.z*r,u[m+0]=l.x,u[m+1]=l.y,u[m+2]=l.z,Math.floor(m/p)){case 0:_.set(1,0,0),d[v+0]=ui(_,l,"z","y",r,n),d[v+1]=1-ui(_,l,"y","z",r,t);break;case 1:_.set(-1,0,0),d[v+0]=1-ui(_,l,"z","y",r,n),d[v+1]=1-ui(_,l,"y","z",r,t);break;case 2:_.set(0,1,0),d[v+0]=1-ui(_,l,"x","z",r,e),d[v+1]=ui(_,l,"z","x",r,n);break;case 3:_.set(0,-1,0),d[v+0]=1-ui(_,l,"x","z",r,e),d[v+1]=1-ui(_,l,"z","x",r,n);break;case 4:_.set(0,0,1),d[v+0]=1-ui(_,l,"x","y",r,e),d[v+1]=1-ui(_,l,"y","x",r,t);break;case 5:_.set(0,0,-1),d[v+0]=ui(_,l,"x","y",r,e),d[v+1]=1-ui(_,l,"y","x",r,t);break}}static fromJSON(e){return new i(e.width,e.height,e.depth,e.segments,e.radius)}};function lf(i,e=!1){let t=i[0].index!==null,n=new Set(Object.keys(i[0].attributes)),s=new Set(Object.keys(i[0].morphAttributes)),r={},o={},a=i[0].morphTargetsRelative,c=new Zt;c.morphTargetsRelative=a;let l=0;for(let h=0;h<i.length;++h){let f=i[h],u=0,d=0;if(t!==(f.index!==null))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". All geometries must have compatible attributes; make sure index attribute exists among all geometries, or in none of them."),null;for(let p in f.attributes){if(!n.has(p))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+'. All geometries must have compatible attributes; make sure "'+p+'" attribute exists among all geometries, or in none of them.'),null;r[p]===void 0&&(r[p]=[]),r[p].push(f.attributes[p]),u++}if(u!==n.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". Make sure all geometries have the same number of attributes."),null;if(a!==f.morphTargetsRelative)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". .morphTargetsRelative must be consistent throughout all geometries."),null;for(let p in f.morphAttributes){if(!s.has(p))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+".  .morphAttributes must be consistent throughout all geometries."),null;if(f.morphAttributes[p].length!==i[0].morphAttributes[p].length)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+'. All geometries must have the same number of morph targets for the "'+p+'" morph attribute.'),null;o[p]===void 0&&(o[p]=[]),o[p].push(f.morphAttributes[p]),d++}if(d!==s.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". Make sure all geometries have the same number of morph attributes."),null;if(e){let p;if(t)p=f.index.count;else if(f.attributes.position!==void 0)p=f.attributes.position.count;else return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+h+". The geometry must have either an index or a position attribute"),null;c.addGroup(l,p,h),l+=p}}if(t){let h=0,f=[];for(let u=0;u<i.length;++u){let d=i[u].index;for(let p=0;p<d.count;++p)f.push(d.getX(p)+h);h+=i[u].attributes.position.count}c.setIndex(f)}for(let h in r){let f=Bm(r[h]);if(!f)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+h+" attribute."),null;c.setAttribute(h,f)}for(let h in o){let f=o[h][0].length;if(f!==0){c.morphAttributes=c.morphAttributes||{},c.morphAttributes[h]=[];for(let u=0;u<f;++u){let d=[];for(let _=0;_<o[h].length;++_)d.push(o[h][_][u]);let p=Bm(d);if(!p)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+h+" morphAttribute."),null;c.morphAttributes[h].push(p)}}}return c}function Bm(i){let e,t,n,s=-1,r=0;for(let l=0;l<i.length;++l){let h=i[l];if(e===void 0&&(e=h.array.constructor),e!==h.array.constructor)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.array must be of consistent array types across matching attributes."),null;if(t===void 0&&(t=h.itemSize),t!==h.itemSize)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.itemSize must be consistent across matching attributes."),null;if(n===void 0&&(n=h.normalized),n!==h.normalized)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.normalized must be consistent across matching attributes."),null;let f=h.isInterleavedBufferAttribute?wn:h.gpuType;if(s===-1&&(s=f),s!==f)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.gpuType must be consistent across matching attributes."),null;r+=h.count*t}let o=new e(r),a=new tn(o,t,n),c=0;for(let l=0;l<i.length;++l){let h=i[l];if(h.isInterleavedBufferAttribute){let f=c/t;for(let u=0,d=h.count;u<d;u++)for(let p=0;p<t;p++){let _=h.getComponent(u,p);a.setComponent(u+f,p,_)}}else o.set(h.array,c);c+=h.count*t}return s!==void 0&&(a.gpuType=s),a}var d1=new Float64Array(1),Xw=new Int32Array(d1.buffer);function hf(i,e){if(e===Ou)return console.warn("THREE.BufferGeometryUtils.toTrianglesDrawMode(): Geometry already defined as triangles."),i;if(e===no||e===ba){let t=i.getIndex();if(t===null){let r=[],o=i.getAttribute("position");if(o!==void 0){for(let a=0;a<o.count;a++)r.push(a);i.setIndex(r),t=i.getIndex()}else return console.error("THREE.BufferGeometryUtils.toTrianglesDrawMode(): Undefined position attribute. Processing not possible."),i}let n=t.count-2,s=[];if(e===no)for(let r=1;r<=n;r++)s.push(t.getX(0)),s.push(t.getX(r)),s.push(t.getX(r+1));else for(let r=0;r<n;r++)r%2===0?(s.push(t.getX(r)),s.push(t.getX(r+1)),s.push(t.getX(r+2))):(s.push(t.getX(r+2)),s.push(t.getX(r+1)),s.push(t.getX(r)));return s.length/3!==n&&console.error("THREE.BufferGeometryUtils.toTrianglesDrawMode(): Unable to generate correct amount of triangles."),i.setIndex(s),i.clearGroups(),i}else return console.error("THREE.BufferGeometryUtils.toTrianglesDrawMode(): Unknown draw mode:",e),i}var on=(i,e,t,n=.5,s=0,r={})=>new Ln({color:new ot().setRGB(i/255,e/255,t/255,Yt),roughness:n,metalness:s,...r}),$={vang:on(242,168,24,.38),vangDam:on(214,140,14,.45),den:on(38,40,43,.6),xam:on(98,102,106,.5,.3),xamNhat:on(168,172,176,.45,.3),cao:on(30,31,33,.92),kinh:on(36,52,62,.06,.5),trang:on(236,238,238,.35),xanh:on(28,92,168,.35),do:on(196,44,34,.42),cam:on(238,106,24,.42),thep:on(196,200,204,.22,.95),dat:on(118,88,60,.95),den2:on(255,240,205,.2,0,{emissive:5588002}),denDo:on(190,20,16,.3),dam:on(52,82,124,.42,.2),go:on(196,152,92,.8),ong:on(186,190,194,.4,.75),xanhLa:on(52,132,72,.5),cocMoi:on(188,186,178,.85),beTong:on(150,148,142,.9),dam2:on(120,72,46,.7,.3),vanEp:on(174,142,106,.85)};var Le=(i,e,t,n,s,r,o,a,c=.04,l=0)=>{let h=new $l(t,n,s,1,Math.min(c,t*.45,n*.45,s*.45)),f=new vt(h,e);return f.position.set(r,o,a),f.rotation.z=l,i.add(f),f},Ye=(i,e,t,n,s,r=8)=>{let o=new P(...t),a=new P(...n),c=o.distanceTo(a),l=new vt(new Pn(s,s,c,r),e);return l.position.copy(o).add(a).multiplyScalar(.5),l.quaternion.setFromUnitVectors(new P(0,1,0),a.clone().sub(o).normalize()),i.add(l),l},An=(i,e,t,n,s=0,r=.03)=>{let o=new Ui(t.map(l=>new ye(l[0],l[1]))),a=new Xr(o,{depth:Math.max(.01,n-2*r),bevelEnabled:r>0,bevelThickness:r,bevelSize:r,bevelOffset:-r,bevelSegments:1,curveSegments:10});a.translate(0,0,-n/2+r+s);let c=new vt(a,e);return i.add(c),c},Ft=(i,e=0,t=0,n=0)=>{let s=new Et;return s.position.set(e,t,n),i.add(s),s};function nn(i){i.updateMatrixWorld(!0);let e=t=>{let n=t.children.slice(),s=new Map;for(let r of n)if(r.isMesh&&!r.isInstancedMesh&&!r.userData.rieng){r.updateMatrix();let o=r.geometry.clone().applyMatrix4(r.matrix);o.index&&(o=o.toNonIndexed());for(let a of Object.keys(o.attributes))a!="position"&&a!="normal"&&o.deleteAttribute(a);s.has(r.material)||s.set(r.material,[]),s.get(r.material).push(o),t.remove(r)}else r.isMesh||e(r);for(let[r,o]of s){let a=new vt(lf(o),r);a.castShadow=a.receiveShadow=!0,t.add(a)}};return e(i),i}var zm=[],Ra=new P,Ia=new P,p1=new P(0,1,0);function Ai(i,e,t,n,s,r,o,a){let c=new vt(new Pn(r,r,1,8),o);c.castShadow=!0,i.add(c);let l=null;a&&(l=new vt(new Pn(a,a,1,8),$.vangDam),l.castShadow=!0,i.add(l)),zm.push({A:e,a:new P(...t),B:n,b:new P(...s),c,d:l})}function km(){for(let i of zm){let e=r=>{for(;r;){if(!r.visible)return!1;r=r.parent}return!0},t=e(i.A)&&e(i.B);if(i.c.visible=t,i.d&&(i.d.visible=t),!t)continue;Ra.copy(i.a).applyMatrix4(i.A.matrixWorld),Ia.copy(i.b).applyMatrix4(i.B.matrixWorld);let n=Ra.distanceTo(Ia),s=new In().setFromUnitVectors(p1,Ia.clone().sub(Ra).normalize());i.c.position.copy(Ra).lerp(Ia,.5),i.c.scale.y=n,i.c.quaternion.copy(s),i.d&&(i.d.position.copy(Ra).lerp(Ia,.27),i.d.scale.y=n*.54,i.d.quaternion.copy(s))}}function Gm(i,e,t,n,s){let r=Ft(i,0,0,s),o=t/2,a=new Ui;a.absarc(e/2-o,o,o,-Math.PI/2,Math.PI/2),a.absarc(-e/2+o,o,o,Math.PI/2,Math.PI*1.5);let c=new Xr(a,{depth:n,bevelEnabled:!1,curveSegments:10}).translate(0,0,-n/2);r.add(new vt(c,$.den));let l=2*(e-2*o)+2*Math.PI*o,h=Math.round(l/.22);for(let f=0;f<h;f++){let u=f/h*l,d,p,_,g=e-2*o;u<g?(d=-e/2+o+u,p=0,_=0):(u-=g)<Math.PI*o?(_=u/o,d=e/2-o+Math.sin(_)*o,p=o-Math.cos(_)*o):(u-=Math.PI*o)<g?(d=e/2-o-u,p=t,_=0):(u-=g,_=u/o,d=-e/2+o-Math.sin(_)*o,p=o+Math.cos(_)*o),Le(r,$.cao,.12,.07,n+.06,d,p,0,.01,_)}for(let f of[-1,1]){An(r,$.xam,[[-e/2+o,o-.22],[e/2-o,o-.22],[e/2-o,o+.16],[-e/2+o,o+.16]],.06,f*(n/2+.02),.01);for(let d of[-e/2+o,e/2-o])Ye(r,$.vangDam,[d,o,f*(n/2-.05)],[d,o,f*(n/2+.05)],o*.66,18);let u=Math.floor((e-2*o)/.6);for(let d=1;d<u;d++)Ye(r,$.xam,[-e/2+o+d*(e-2*o)/u,.2,f*(n/2-.05)],[-e/2+o+d*(e-2*o)/u,.2,f*(n/2+.04)],.14,12)}}function co(i,e,t,n,s,r,o,a){let c=Ft(i,e,t,n);An(c,$.kinh,[[.04,.1],[s-.05,.1],[s-.05,r*.55],[s-.28,r-.07],[.04,r-.07]],o-.06,0,.02),An(c,a,[[0,0],[s,0],[s,.32],[0,.32]],o,0,.03),Le(c,a,s-.2,.1,o+.06,s/2-.12,r,0,.04);for(let l of[-1,1]){let h=l*(o/2-.03);Ye(c,a,[.05,.2,h],[.05,r,h],.05,6),Ye(c,a,[s*.48,.2,h],[s*.48,r,h],.045,6),Ye(c,a,[s-.04,.3,h],[s-.04,r*.55,h],.045,6),Ye(c,a,[s-.04,r*.55,h],[s-.28,r,h],.045,6)}return Le(c,$.den2,.08,.12,.2,s-.3,r+.1,o/2-.2),Le(c,$.den2,.08,.12,.2,s-.3,r+.1,-o/2+.2),c}function Pa(i,e,t,n=.52,s=.32,r=1){for(let o=0;o<r;o++){let a=t-Math.sign(t)*o*(s+.03),c=new qr([[n*.56,-s/2],[n*.94,-s/2],[n,-s/2+.05],[n,s/2-.05],[n*.94,s/2],[n*.56,s/2]].map(f=>new ye(...f)),24).rotateX(Math.PI/2),l=new vt(c,$.cao);l.position.set(e,n,a),i.add(l);let h=new vt(new Pn(n*.57,n*.57,s*.7,18).rotateX(Math.PI/2),$.xamNhat);if(h.position.set(e,n,a),i.add(h),!o){let f=new vt(new Pn(n*.2,n*.26,.12,12).rotateX(Math.PI/2),$.xam);f.position.set(e,n,a+Math.sign(t)*s*.38),i.add(f)}}}function La(i,e,t=8.4,n=[2.9,-1.3,-2.65]){Le(i,$.den,t,.28,.85,-.2,.98,0);for(let r of n)for(let o of[-1,1])Pa(i,r,o*1.08,.52,.3,r>1?1:2);for(let r of n)Ye(i,$.xam,[r,.52,-1],[r,.52,1],.09);let s=Ft(i,2.05,.75,0);An(s,e,[[0,.25],[.35,.25],[.42,.6],[1.25,.62],[1.42,.28],[1.98,.28],[2.02,1.35],[1.78,2.5],[1.62,2.62],[0,2.62]],2.44,0,.05),An(s,$.kinh,[[1.95,1.42],[2.035,1.42],[1.815,2.42],[1.73,2.42]],2.1,0,.01);for(let r of[-1,1])An(s,$.kinh,[[.5,1.42],[1.72,1.42],[1.5,2.32],[.5,2.32]],.05,r*1.215,.01),Le(s,$.den,.12,.55,.22,1.95,1.75,r*1.42),Ye(s,$.den,[1.9,2.1,r*1.2],[1.95,2,r*1.4],.03,6),Le(s,$.den2,.06,.2,.36,2.02,.62,r*.88),Le(s,$.den,.9,.1,.4,.9,.72,r*1.12);Le(s,$.den,.05,.55,1.5,2.02,1,0);for(let r=0;r<4;r++)Le(s,$.xamNhat,.04,.05,1.4,2.05,.82+r*.13,0,.01);Le(s,$.den,.26,.34,2.44,1.95,.2,0,.06),Le(s,e,1.1,.12,2.1,.75,2.72,0);for(let r of[-1,1])Ye(i,$.xamNhat,[.55,.72,r*.85],[1.55,.72,r*.85],.3,16),Le(i,$.denDo,.05,.14,.3,-4.42,1,r*.95);return s}function Vm(i){let e=new Et;for(let c of[-1,1])Gm(e,4.5,.98,.6,c*1.2);Le(e,$.xam,2.2,.35,2,0,.72,0),Ye(e,$.den,[0,.8,0],[0,1.15,0],.72,24);let t=Ft(e,0,1.12,0);Le(t,$.den,4,.18,2.6,-.55,.1,0);let n=Le(t,$.vang,2.6,1.15,2.75,-1.35,.78,0,.14);An(t,$.vangDam,[[-3.05,.15],[-2.45,.15],[-2.45,1.3],[-2.85,1.3],[-3.05,1]],2.75,0,.09),Le(t,$.vang,1.5,.95,1.05,.65,.66,-.82,.1);for(let c=0;c<6;c++)for(let l of[-1,1])Le(t,$.den,.75,.05,.03,-1.55,.55+c*.11,l*1.385,.01);Le(t,$.den,1.1,.12,1.3,-1.6,1.42,0),Ye(t,$.den,[-2,1.3,-.8],[-2,2.05,-.8],.07);for(let[c,l]of[[-.1,-1.3],[-2.4,-1.3],[-2.4,1.3],[-.6,1.3]])Ye(t,$.xam,[c,1.3,l],[c,1.85,l],.025,6);Ye(t,$.xam,[-.1,1.85,-1.3],[-2.4,1.85,-1.3],.025,6),Ye(t,$.xam,[-2.4,1.85,-1.3],[-2.4,1.85,1.3],.025,6),Ye(t,$.xam,[-2.4,1.85,1.3],[-.6,1.85,1.3],.025,6),co(t,-.15,.2,.86,1.65,1.75,1.02,$.vang);let s=Ft(t,.55,.6,0);An(s,$.vang,[[-.18,-.2],[.25,-.28],[2.9,.62],[5.75,-.2],[5.9,.02],[5.75,.2],[3.2,1.2],[2.3,1.2],[-.1,.22]],.62,0,.05);let r=Ft(s,5.72,0,0);An(r,$.vang,[[-.75,.12],[-.65,.42],[.3,.36],[2.85,.14],[2.95,-.02],[2.8,-.14],[.1,-.24],[-.2,-.12]],.42,0,.04);let o=Ft(r,2.82,0,0);An(o,$.den,[[-.1,-.1],[.1,-.42],[.25,-.45],[.3,-.38],[.2,-.1],[.35,.35],[.8,.62],[1.25,.42],[1.5,-.3],[1.56,-.28],[1.42,.55],[.85,.82],[.25,.55],[-.08,.15]],1.3,0,.02);for(let c of[-1,1])An(o,$.den,[[0,-.05],[.25,-.42],[1.5,-.3],[1.25,.42],[.8,.62],[.35,.35]],.05,c*.62,.01);for(let c=0;c<5;c++)Le(o,$.xamNhat,.32,.07,.13,1.62,-.34,-.52+c*.26,.02);let a=Ft(o);An(a,$.dat,[[.2,-.5],[.7,-.68],[1.4,-.45],[1.25,.35],[.8,.55],[.35,.3]],1.16,0,.1),nn(e);for(let c of[-1,1])Ai(i,t,[.95,.35,c*.42],s,[2.5,.55,c*.42],.07,$.thep,.12);return Ai(i,s,[2.5,1.2,0],r,[-.66,.3,0],.075,$.thep,.12),Ai(i,r,[.35,.38,0],o,[.1,.38,0],.06,$.thep,.1),{g:e,t,b:s,c:r,d:o,dat:a,dat_(c){t.rotation.y=c.q,s.rotation.z=c.a,r.rotation.z=c.b,o.rotation.z=c.c,a.visible=c.f>.5}}}function uf(i,e=$.xanh){let t=new Et;La(t,e);let n=Ft(t,-4.15,1.25,0),s=2.46;Le(n,$.vangDam,5.9,.14,s,2.95,.1,0);for(let c of[-1,1]){An(n,$.vangDam,[[.15,.1],[5.9,.1],[5.9,1.55],[0,1.55]],.09,c*(s/2-.05),.01);for(let l=0;l<7;l++)Le(n,$.vangDam,.12,1.4,.12,.35+l*.88,.85,c*(s/2+.02),.02);Le(n,$.vangDam,6,.14,.2,2.95,1.55,c*(s/2),.03)}Le(n,$.vangDam,.1,1.75,s,5.88,.98,0),Le(n,$.vangDam,1,.08,s,6.35,1.88,0),Le(n,$.vangDam,.1,1.35,s,.05,.85,0,.02);let r=Ft(n,2.95,.2,0),o=new Si(1,20,10,0,Math.PI*2,0,Math.PI/2),a=o.attributes.position;for(let c=0;c<a.count;c++){let l=.88+.2*Math.abs(Math.sin(a.getX(c)*9+a.getZ(c)*7));a.setY(c,a.getY(c)*l)}return o.computeVertexNormals(),o.scale(2.75,.8,1.1),o.translate(0,1.15,0),r.add(new vt(o,$.dat)),Le(r,$.dat,5.6,1.15,2.2,0,.6,0,.02),nn(t),{g:t,t:n,dat:r,day(c){r.visible=c>.02,r.scale.y=Math.max(.02,c)}}}function Hm(i){let e=new Et;La(e,$.trang,9);let t=Ft(e,-1.5,2.35,0);t.rotation.z=.2;let n=Ft(t),s=[[0,-2.95],[.62,-2.95],[.75,-2.7],[1.2,-.9],[1.24,.3],[.95,1.75],[.55,2.25],[0,2.25]].map(a=>new ye(...a)),r=new qr(s,28).rotateZ(-Math.PI/2);n.add(new vt(r,$.trang));let o=a=>{a=-0+a;let c=[[-2.7,.75],[-.9,1.2],[.3,1.24],[1.75,.95],[2.2,.58]];for(let l=0;l<4;l++)if(a<=c[l+1][0]){let h=(a-c[l][0])/(c[l+1][0]-c[l][0]);return c[l][1]+(c[l+1][1]-c[l][1])*h}return .55};for(let a=0;a<2;a++){let c=[];for(let l=0;l<=40;l++){let h=-2.6+4.7*l/40,f=o(h)+.015,u=l*.28+a*Math.PI;c.push(new P(h,f*Math.cos(u),f*Math.sin(u)))}n.add(new vt(new aa(new Hr(c),80,.085,5),$.xanh))}for(let a of[-1,1])An(e,$.xam,[[-4.4,1.1],[-3.4,1.1],[-3.7,2.4],[-4.1,2.4]],.1,a*.7,.01),Le(e,$.xam,.5,1.3,.12,1,1.75,a*.6);return An(e,$.trang,[[-4.75,2.75],[-3.95,2.6],[-3.9,3.5],[-5,3.6]],1.1,0,.03),An(e,$.xamNhat,[[-4.5,2.3],[-4.3,2.4],[-5.5,1.35],[-5.65,1.45]],.5,0,.02),Ye(e,$.trang,[.95,1.6,.75],[.95,2.7,.75],.28,14),nn(e),{g:e,quay(a){n.rotation.x=a}}}function Wm(i){let e=new Et;La(e,$.trang,10.5,[2.9,-1.2,-2.5,-3.8]),Le(e,$.do,5.2,.55,2.3,-1.8,1.5,0,.06),An(e,$.xam,[[-5.6,1],[-4.7,1],[-4.5,1.8],[-5.8,1.8]],1.7,0,.04);for(let a of[-1,1])for(let c of[1.2,-3.4])Le(e,$.do,.32,.34,2.2,c,1.15,a*2.1),Ye(e,$.xamNhat,[c,.08,a*3.1],[c,1.2,a*3.1],.09),Le(e,$.go,.8,.12,.8,c,.06,a*3.1);let t=Ft(e,1.1,1.8,0);Ye(t,$.do,[0,0,0],[0,1.1,0],.42,18);let n=[10,9,8.5,8],s=[],r=Ft(t,0,1.1,0);for(let a=0;a<4;a++){let c=.52-.08*a,l=n[a];if(An(r,a%2?$.trang:$.do,[[-.2,-c/2],[l,-c*.32],[l+.15,0],[l,c*.32],[-.2,c/2]],.42-.06*a,a%2?.42:0,.03),Ye(r,$.xamNhat,[0,c/2+.1,.28],[l,c/2+.05,.28],.065),s.push(r),a<3)r=Ft(r,l,0,0);else{let h=Ft(r,l,0,0);s.push(h)}}let o=Ft(s[4]);return Ye(o,$.cao,[0,0,0],[0,-3.6,0],.075),nn(e),{g:e,t,k:s,voi:o,toi(a,c,l){t.rotation.y=a;let h=(p,_)=>{let g=0,m=0,v=p;for(let M=0;M<4;M++)g+=n[M]*Math.cos(v),m+=n[M]*Math.sin(v),v-=_;return[g,m]},f=.9,u=1.2;for(let p=0;p<40;p++){let[_,g]=h(u,f),m=Math.hypot(_,g),v=Math.hypot(c,l);f+=(m-v)*.03,f=Math.min(1.5,Math.max(.02,f));let[M,y]=h(u,f);u+=Math.atan2(l,c)-Math.atan2(y,M)}let d=0;s[0].rotation.z=u;for(let p=1;p<4;p++)s[p].rotation.z=-f;o.rotation.z=-(u-3*f)}}}function m1(i,e,t,n,s,r,o=.055){for(let c of[-1,1])for(let l of[-1,1])Ye(i,e,[0,c*s*.12,l*n*.25],[1.8,c*s/2,l*n/2],o,6),Ye(i,e,[1.8,c*s/2,l*n/2],[t-1.8,c*s/2,l*n/2],o,6),Ye(i,e,[t-1.8,c*s/2,l*n/2],[t,c*s*.15,l*n*.3],o,6);let a=Math.round((t-3.6)/r);for(let c=0;c<a;c++){let l=1.8+c*(t-3.6)/a,h=1.8+(c+1)*(t-3.6)/a,f=c%2?1:-1;for(let u of[-1,1])Ye(i,e,[l,f*s/2,u*n/2],[h,-f*s/2,u*n/2],o*.55,5),Ye(i,e,[l,u*s/2,f*n/2],[h,u*s/2,-f*n/2],o*.55,5)}}var Hi=38;function Jl(i,e=$.vang){let t=new Et;for(let f of[-1,1])Gm(t,7.2,1.15,.95,f*2.35);Le(t,$.xam,3,.5,4,0,.95,0),Ye(t,$.den,[0,1.1,0],[0,1.6,0],1.15,28);let n=Ft(t,0,1.6,0);Le(n,$.den,7,.25,3,-1.3,.12,0),Le(n,e,3.9,1.7,2.9,-1.9,1.1,0,.12);for(let f=0;f<7;f++)for(let u of[-1,1])Le(n,$.den,1.2,.06,.03,-2.2,.75+f*.14,u*1.46,.01);for(let f=0;f<4;f++)Le(n,$.xam,1.25,.52,3.9,-4.65,.45+f*.55,0,.06);co(n,.35,.25,1.55,1.9,1.9,1.1,e),Ye(n,$.xam,[-.2,1.35,-.9],[-.2,1.35,.9],.42,18);let s=Ft(n,1.35,.7,0);m1(s,e,Hi,1.5,1.5,1.7),Ye(s,$.den,[Hi,-.1,-.5],[Hi,-.1,.5],.36,16);let r=Ft(n,-1.2,1.9,0);for(let f of[-1,1])Ye(r,e,[1.2,-.5,f*.9],[-1.6,4.4,f*.55],.12),Ye(r,e,[-1.6,-.3,f*.9],[-1.6,4.4,f*.55],.1);Ye(r,$.den,[-1.6,4.4,-.7],[-1.6,4.4,.7],.2,12);let o=new Et;i.add(o),Le(o,$.vang,.34,.75,.5,0,.4,0,.08),Ye(o,$.den,[0,.45,-.28],[0,.45,.28],.34,14);let a=new vt(new oa(.2,.055,6,14,4.4),$.den);a.position.y=-.2,o.add(a);let c=Ft(o),l=.6,h=8.5;Le(c,$.dam,h,.045,.3,0,-3.2,0,.01),Le(c,$.dam,h,.045,.3,0,-3.2-l,0,.01),Le(c,$.dam,h,l,.03,0,-3.2-l/2,0,.01);for(let f of[-1,1])Ye(c,$.den,[0,-.3,0],[f*2.8,-3.15,0],.035,5);nn(t),nn(o);for(let f of[-1,1])Ai(i,r,[-1.6,4.4,f*.5],s,[Hi-.4,.2,f*.4],.045,$.den);return Ai(i,s,[Hi,-.35,-.12],o,[0,.7,-.12],.035,$.den),Ai(i,s,[Hi,-.35,.12],o,[0,.7,.12],.035,$.den),{g:t,t:n,c:s,mc:o,tai:c,an(f){t.visible=o.visible=f},ha(f){s.rotation.z=.05+f},toi(f,u,d,p,_){n.rotation.y=f,s.rotation.z=Math.acos(Math.min(.97,Math.max(.12,(u-1.35)/Hi))),t.updateMatrixWorld(!0);let g=new P(Hi+.1,-.35,0).applyMatrix4(s.matrixWorld);o.position.set(g.x,d,g.z),o.rotation.y=_,c.visible=p}}}function Xm(i){let e=new Et;Le(e,$.cam,2.6,.55,1.7,0,.72,0,.08);for(let l of[-1,1])for(let h of[-1,1])Pa(e,l*1.15,h*1,.45,.34);let t=Ft(e,0,1.05,0);Le(t,$.cam,2.4,.75,1.6,-.6,.4,0,.1),Le(t,$.den,.7,.8,1.7,-1.75,.42,0,.08);let n=7,s=8,r=Ft(t,-1.1,.85,0);Le(r,$.cam,n,.36,.32,n/2,0,0);let o=Ft(r,n,0,0);Le(o,$.trang,s,.28,.24,s/2,0,.3);let a=Ft(o,s,0,.3),c=Ft(a);Le(c,$.xam,1,.08,2,.65,-.2,0);for(let l of[.35,.9])for(let h of[-1,1])Ye(c,$.cam,[.15,l,h],[1.15,l,h],.03,6),Ye(c,$.cam,[.65+h*.5,l,-1],[.65+h*.5,l,1],.03,6);for(let l of[.15,1.15])for(let h of[-1,0,1])Ye(c,$.cam,[l,-.2,h],[l,.9,h],.03,6);return nn(e),Ai(i,t,[.4,.5,0],r,[3,-.15,0],.07,$.thep,.11),{g:e,ro:c,toi(l,h,f){t.rotation.y=l,r.rotation.z=h,o.rotation.z=f,c.rotation.z=-h-f}}}function qm(i){let e=new Et,t=[],n=Ft(e,1.7,.75,0);Ye(n,$.xamNhat,[0,0,-1.05],[0,0,1.05],.75,32);for(let s of[-1,1])Le(e,$.vang,2,.22,.14,1.4,.8,s*1.18);Le(e,$.vang,.25,.4,2.4,.55,.85,0),Le(e,$.vang,2.3,.95,1.5,-1.55,1.25,0,.12);for(let s of[-1,1])Pa(e,-1.5,s*.95,.72,.55);return co(e,-.75,1,0,1.4,1.75,1.5,$.vang),nn(e),{g:e,trong:n}}function Km(i=5,e=3,t=9){let n=new Et;for(let s=0;s<e;s++)for(let r=0;r<i;r++){let o=(r-(i-1)/2)*.5,a=.25+s*.55;Le(n,$.dam,t,.05,.36,0,a,o,.01),Le(n,$.dam,t,.05,.36,0,a+.42,o,.01),Le(n,$.dam,t,.42,.04,0,a+.21,o,.01)}for(let s of[-3,0,3])for(let r=0;r<e;r++)Le(n,$.go,.16,.12,i*.5+.3,s,.14+r*.55,0,.01);return nn(n)}function Ym(){let i=new Et;for(let e=0;e<9;e++)Le(i,e%2?$.trang:$.xamNhat,7,.09,1.15,0,.22+e*.1,0,.01);for(let e of[-2.4,0,2.4])Le(i,$.go,.16,.14,1.3,e,.1,0,.01);return nn(i)}function Zm(i){let e=(r,o,a)=>new ot().setRGB(r/255,o/255,a/255,Yt),t=[],n=(r,o,a,c,l,h=0,f=0)=>{r=r.index?r.toNonIndexed():r,r.rotateZ(h),r.rotateX(f),r.translate(a,c,l),r.deleteAttribute("uv");let u=r.attributes.position.count,d=new Float32Array(u*3);for(let p=0;p<u;p++)d.set([o.r,o.g,o.b],p*3);r.setAttribute("color",new tn(d,3)),t.push(r)},s=e(42,52,78);return n(new ls(.085,.62,2,7),s,.07,.42,.1,.1),n(new ls(.085,.62,2,7),s,-.07,.42,-.1,-.1),n(new ls(.17,.36,3,9),i,0,1.12,0),n(new Pn(.18,.18,.06,10),e(236,238,220),0,1.12,0),n(new ls(.055,.5,2,6),i,.14,1.14,.22,.5),n(new ls(.055,.5,2,6),i,.12,1.14,-.22,.4),n(new Si(.11,10,8),e(206,160,126),0,1.56,0),n(new Si(.14,12,6,0,Math.PI*2,0,Math.PI/2),e(246,206,40),0,1.6,0),n(new Pn(.17,.17,.02,12),e(246,206,40),.03,1.61,0),lf(t)}function $m(){let n=new Et;for(let r of[0,1.2]){Ye(n,$.ong,[0,0,r],[0,1.9,r],.045,6);for(let o of[1,1.9])Ye(n,$.ong,[0,o,r],[2.4,o,r],.032,5)}Ye(n,$.ong,[0,1.9,0],[0,1.9,1.2],.032,5),Ye(n,$.vang,[0,0,1.2],[2.4,1.9,1.2],.03,5);let s=new Et;return Le(s,$.go,2.4,.07,1.2-.12,2.4/2,1.9-.02,1.2/2,.01),Le(s,$.vang,2.4,.17,.03,2.4/2,1.9+.1,1.2+.02,.005),nn(n),nn(s),[...n.children,...s.children].map(r=>[r.geometry,r.material])}function Jm(i,e=38,t=55){let n=new Et;Le(n,$.beTong,5,.9,5,0,.45,0);let s=Ft(n,0,.9,0);for(let u of[-.9,.9])for(let d of[-.9,.9])Ye(s,$.vang,[u,0,d],[u,e,d],.1,6);let r=20;for(let u=0;u<r;u++){let d=u*e/r,p=(u+1)*e/r,_=u%2?.9:-.9;for(let g of[-.9,.9])Ye(s,$.vang,[_,d,g],[-_,p,g],.05,5),Ye(s,$.vang,[g,d,_],[g,p,-_],.05,5),Ye(s,$.vang,[-.9,p,g],[.9,p,g],.045,5),Ye(s,$.vang,[g,p,-.9],[g,p,.9],.045,5)}let o=Ft(n,0,.9+e,0);Ye(o,$.den,[0,0,0],[0,.8,0],1.25,24),Le(o,$.vang,2,1,2,0,1.2,0),co(o,.7,.5,1.75,1.7,1.9,1.3,$.trang);for(let u of[-.6,.6])for(let d of[-.6,.6])Ye(o,$.vang,[u,1.6,d],[0,9,0],.09,6);let a=Ft(o,.8,2,0);for(let u of[-.65,.65])Ye(a,$.vang,[0,0,u],[t,0,u],.08,6);Ye(a,$.vang,[0,1.4,0],[t-1.5,1.2,0],.08,6);let c=30;for(let u=0;u<c;u++){let d=u*t/c,p=(u+1)*t/c;for(let _ of[-.65,.65])Ye(a,$.vang,[d,0,_],[(d+p)/2,1.35,0],.04,5),Ye(a,$.vang,[(d+p)/2,1.35,0],[p,0,_],.04,5);Ye(a,$.vang,[d,0,u%2?.65:-.65],[p,0,u%2?-.65:.65],.035,5)}for(let u of[-.6,.6])Ye(o,$.vang,[-.8,2,u],[-15,2,u],.1,6);Le(o,$.xam,3,2.4,1.5,-13.6,1.2,0,.06),Le(o,$.xamNhat,2.2,1.2,1.2,-9.5,2.7,0,.06),Le(o,$.xam,14,.06,1.2,-8,2.05,0,.01),Ye(o,$.den,[0,9,0],[t*.36,3.4,0],.05),Ye(o,$.den,[0,9,0],[t*.76,3.3,0],.05),Ye(o,$.den,[0,9,0],[-14,2.2,0],.06);let l=Ft(o,20,1.85,0);Le(l,$.den,1.5,.3,1.3,0,0,0);let h=new Et;i.add(h),Le(h,$.vang,.34,.7,.5,0,.4,0,.08),Ye(h,$.den,[0,.4,-.25],[0,.4,.25],.3,14);let f=[Ft(h),Ft(h)];for(let u=0;u<9;u++)Ye(f[0],$.dam2,[-4,-2.6+.07*(u%3),-.2+.05*u],[4,-2.6+.07*(u%3),-.2+.05*u],.035,5);for(let u=0;u<8;u++)Le(f[1],$.vanEp,2.5,.05,1.25,0,-2.9+u*.075,0,.005);for(let u of f)for(let d of[-1,1])Ye(u,$.den,[0,-.1,0],[d*(u==f[0]?2.6:1),-2.5,0],.03,5);nn(n),nn(h);for(let u of[-.15,.15])Ai(i,l,[0,-.1,u],h,[0,.6,u],.035,$.den);return{g:n,m:s,t:o,mc:h,H:e,moc(u){s.scale.y=Math.max(.01,u),o.position.y=.9+e*u},an(u){n.visible=h.visible=u},toi(u,d,p,_,g){o.rotation.y=u,l.position.x=Math.min(t-1,Math.max(4,d)),n.updateMatrixWorld(!0);let m=new P().setFromMatrixPosition(l.matrixWorld);h.position.set(m.x,p,m.z),h.rotation.y=g,f[0].visible=_==1,f[1].visible=_==2}}}var Lt=(i,e=0,t=1)=>Math.min(t,Math.max(e,i)),nt=(i,e,t)=>Lt((i-e)/(t-e)),ft=i=>i*i*(3-2*i),qe=(i,e,t)=>i+(e-i)*t;function jl(i,e){let t=e.length;if(t===1)return e[0][1];let n=0;for(;n<t-2&&i>e[n+1][0];)n++;let s=_=>e[Math.max(0,Math.min(t-1,_))],[r,o,a,c]=[s(n-1),s(n),s(n+1),s(n+2)],l=a[0]-o[0],h=Lt((i-o[0])/l),f=h*h,u=f*h,d=n===0?(a[1]-o[1])/l:(a[1]-r[1])/(a[0]-r[0]),p=n===t-2?(a[1]-o[1])/l:(c[1]-o[1])/(c[0]-o[0]);return(2*u-3*f+1)*o[1]+(u-2*f+h)*l*d+(-2*u+3*f)*a[1]+(u-f)*l*p}function ni(i){let e=[0];for(let s=1;s<i.length;s++)e.push(e[s-1]+Math.hypot(i[s][0]-i[s-1][0],i[s][1]-i[s-1][1]));let t=e[e.length-1],n=s=>{let r=1;for(;r<i.length-1&&s>e[r];)r++;let o=e[r]>e[r-1]?(s-e[r-1])/(e[r]-e[r-1]):0;return[qe(i[r-1][0],i[r][0],o),qe(i[r-1][1],i[r][1],o)]};return s=>{let r=s*t,o=Math.min(6,Math.max(.01,r),Math.max(.01,t-r)),a=0,c=0;for(let f of[-1,-.5,0,.5,1]){let u=n(r+f*o);a+=u[0]/5,c+=u[1]/5}let l=n(r-o),h=n(r+o);return[a,c,Math.atan2(-(h[1]-l[1]),h[0]-l[0])]}}var lo=(i,e,t)=>1-Math.pow(1-nt(i,e,t),1.55),Is=(i,e,t)=>Math.pow(nt(i,e,t),1.55),un=(i,e)=>{i.g.position.x=e[0],i.g.position.z=e[1],i.g.rotation.y=e[2]};var Ql=3.5,g1=6.5,Qm=.25,Na=14.2,Da=3.9,ff=6.6,th=.29,zt=$;function e0(i,{canh:e,tron:t},n,s){let r=new P(...n),o=new P(...s).sub(r),a=o.length(),c=new In().setFromUnitVectors(new P(0,1,0),o.clone().normalize()),l=(f,u,d)=>{let p=new vt(f,u);p.quaternion.copy(c),p.position.copy(r).addScaledVector(o,d/a),i.add(p)},h=(f,u)=>t?new Pn(f,f,u,28):new Wn(2*f,u,2*f);l(h(e/2,a),zt.cocMoi,a/2);for(let f of[.08,a-.08])l(h(e/2+.008,.17),zt.xam,f);if(t)for(let f of[0,a])l(new Pn(e*th,e*th,.02,24),zt.den,f)}function x1(i,e){let{canh:t,dai:n,tron:s}=e,r=new Et;for(let v of[-2.75,2.75]){Le(r,zt.den,11.6,.42,1.05,0,.22,v,.08);for(let M of[-4.3,4.3])Ye(r,zt.thep,[M,.4,v],[M,1.5,v],.17,12)}for(let v of[-2.7,2.7])Le(r,zt.xam,1.3,.36,4,v,.19,0,.06);for(let v of[-1.9,1.9])Le(r,zt.xanh,11,.55,2.5,0,1.6,v,.05);for(let v of[-3.1,3.1])Le(r,zt.xanh,4.8,.55,1.5,v,1.6,0,.05);for(let v of[-2.35,2.35])for(let M=0;M<2;M++)for(let y=0;y<6-M;y++)Le(r,zt.xamNhat,.94,.9,1.45,-4.6+y+M*.5,2.35+M*.93,v,.05);for(let v of[-3.12,3.12]){Ye(r,zt.vang,[2,2.9,v],[5.4,2.9,v],.03,5);for(let M of[2,3.1,4.2,5.4])Ye(r,zt.vang,[M,1.85,v],[M,2.9,v],.03,5)}for(let v of[-.95,.95])for(let M of[-.95,.95])Ye(r,zt.vang,[v,1.8,M],[v,6,M],.13,10);for(let v of[-.95,.95])Le(r,zt.vang,.3,.34,2.3,v,6,0,.04),Le(r,zt.vang,2.3,.34,.3,0,6,v,.04);co(r,-5.4,1.9,0,1.6,1.9,1.7,zt.trang),Ye(r,zt.den,[Da,1.85,0],[Da,2.5,0],.75,20);let o=Ft(r),a=t/2+.03,c=.75-a;for(let v of[-1,1])Le(o,zt.vangDam,1.5,.85,c,0,0,v*(a+c/2),.05),Le(o,zt.vangDam,c,.85,2*a,v*(a+c/2),0,0,.01);let l=Ft(r,Da,2.5,0);Le(l,zt.xanh,2.4,.9,1.5,-.4,.5,0,.08);let h=Ft(l,0,.9,0);Le(h,zt.xanh,8,.5,.44,4,0,0),Le(h,zt.trang,Na-7.5,.34,.3,(Na+7.5)/2,0,0),nn(r),Ai(i,l,[1,.3,0],h,[4.6,-.2,0],.08,zt.thep,.13);let f=()=>{let v=new Et;return e0(v,e,[0,0,0],[0,-n,0]),nn(v),i.add(v),v},u=f(),d=f(),p=new Et,_=new vt(new $o(t*(s?.5:.7),t*1.1,s?28:4).rotateX(Math.PI),zt.xam);s||(_.rotation.y=Math.PI/4),_.position.y=-n-t*.55,_.castShadow=!0,u.add(_),Le(p,zt.den,.26,.42,.26,0,.25,0,.05),i.add(p),Ai(i,h,[Na-.1,-.2,0],p,[0,.4,0],.03,zt.den);let g=new vt(new Si(.22,10,8),new Yn({color:new ot(14,15,18)}));i.add(g);let m=new P;return{g:r,hien(v){r.visible=p.visible=v,v||(u.visible=d.visible=g.visible=!1)},ep(v,M,y,A){let{x:S,y:x,z:b}=r.position,I=v<0,R=Lt(v),L=ft(nt(R,0,.24)),B=ft(nt(R,.24,.36)),U=ft(nt(R,.36,.45)),G=ft(nt(R,.6,.85)),W=M?.58:.46,Q=y?Qm:Ql,k=M?Ql:t,J=Lt((R-W)/(.99-W))*4,j=Math.min(3,Math.floor(J)),re=J-j,Z=Lt(re/.72),he=R>=.99?1:(j+ft(Z))/4;o.position.y=4.6-(R>W&&R<.99?1.5*(re<.72?ft(Z):1-ft((re-.72)/.28)):0);let Re=k+n,V=qe(qe(.95,n+g1,L),Re,U);R>W&&(V=qe(Re,Q,he));let ue=qe(-Math.PI/2,-Math.PI,B*(1-G)),we=B>0?qe(ff,Da,B*(1-G)):ff;l.rotation.y=ue,h.rotation.z=Math.acos(Lt(we/Na,.05,.98)),r.updateMatrixWorld(!0),m.set(Na-.1,-.2,0).applyMatrix4(h.matrixWorld);let pe=Math.acos(Lt((V-.95)/n));u.visible=!I,_.visible=!M,U>0?u.position.set(S,x+V,b):u.position.set(m.x,x+V,m.z),u.rotation.z=R<.24?pe:0,p.position.set(m.x,R<.52&&!I?x+V:x+qe(Re,4,G),m.z),I&&(p.position.y=x+9),d.visible=!I&&M,d.position.set(S,u.position.y-n,b),R<=W&&(d.position.y=x+Ql);let _e=!I&&M&&R>.45&&R<W;g.visible=_e&&Math.sin(A*47)>-.35,g.position.set(S-.2,x+Ql,b+.2*Math.sign(Math.sin(A*9)))}}}function _1(i,e){let{canh:t,dai:n}=e,s=new Et;La(s,i);let r=Math.max(8.4,n+.6),o=1.7-r/2;Le(s,zt.xam,r,.24,2.4,o,1.24,0,.03);for(let c of[1.5,2.8])for(let l of[-1.08,1.08])Pa(s,1.7-r+c,l,.5,.3,2);nn(s);let a=[0,1,2,3].map(c=>{let l=eh(e);return l.position.set(o,1.42+(c>>1)*(t+.12),(c%2?1:-1)*.58),s.add(l),l});return{g:s,tai:[o,1.42],cho:c=>a.forEach((l,h)=>l.visible=h<c)}}function eh(i){let{canh:e,dai:t}=i,n=new Et;for(let s of[-.6,.6])e0(n,i,[-t/2,e/2+.06,s*(e+.14)],[t/2,e/2+.06,s*(e+.14)]);for(let s of[-.3,.3])Le(n,zt.go,.12,.08,2.6*e+.4,s*t,.03,0,.01);return nn(n)}function t0(i,e,t,{them:n,vaoRa:s,DS:r,XA:o},a){let{x0:c,x1:l,z0:h,z1:f,yd:u,yh:d,coc:p}=e;if(!p.length)return null;let{ep:_,dap:g}=t.coc,m=l-c,v=f-h,M=p[0].canh,y=Math.max(1,Math.ceil(p[0].dai/11.7)),A=Lt(p[0].dai/y,4,11.7),S=p[0].tron,x={canh:M,dai:A,tron:S},b=Lt(Math.round(v/22),1,3),I=Lt(Math.round(m/20),2,5),R=5.2,L=Array.from({length:b},(ie,ze)=>{let Ue=f-v*(ze+.5)/b,it=Array.from({length:I},(ke,st)=>{let Me=qe(c+1.5,l-Math.min(7,m*.15),st/(I-1));return p.reduce((St,tt)=>Math.hypot(tt.x-Me,(tt.z-Ue)*1.5)<Math.hypot(St.x-Me,(St.z-Ue)*1.5)?tt:St)}),F=n(x1(i,x)),bt=it.map(ke=>{let st=new Et,Me=[0,1,2,3].map(St=>{let tt=eh(x);return tt.position.set(0,(St>>1)*(M+.12),(St%2?1:-1)*.58),st.add(tt),tt});return st.position.set(ke.x+Da+A/2,u,ke.z+ff),i.add(st),{g:st,bo:Me}});return{m:F,dung:it,dong:bt,lech:ze*.22}}),B=_[0],U=_[1]-.5,G=ie=>ie===0?B:B+R+(U-B-R)*(ie-1)/(I-1),W=(ie,ze)=>{let Ue=Lt(ze-ie.lech,B,U-.001),it=0;for(;it<I-1&&Ue>=G(it+1);)it++;let F=ie.dung[it],bt=(Ue-G(it))/(G(it+1)-G(it));if(it===0){let Me=bt*y,St=Math.floor(Me);return{x:F.x,z:F.z,u:Me-St,noi:St>0,cuoi:St===y-1,k:it}}let ke=ie.dung[it-1],st=ft(nt(bt,0,.26));return{x:qe(ke.x,F.x,st),z:qe(ke.z,F.z,st),u:bt<.26?-1:(bt-.26)/.74,noi:y>1,cuoi:!0,k:it}},Q=(ie,ze)=>{let Ue=new Qn(ie,ze,p.length);return Ue.castShadow=Ue.receiveShadow=!0,Ue.frustumCulled=!1,i.add(Ue),Ue},k=()=>S?new Pn(.5,.5,1,20):new Wn(1,1,1),J=Q(k().translate(0,-.5,0),zt.cocMoi),j=Q(k(),zt.cocMoi),re=S?Q(new Pn(th,th,.01,20),zt.den):null,Z=new Et,he=S?[0,1,2,3,4,5].map(ie=>[Math.cos(ie*Math.PI/3)*.24,Math.sin(ie*Math.PI/3)*.24]):[-.36,.36].flatMap(ie=>[-.36,.36].map(ze=>[ie,ze]));for(let[ie,ze]of he)Ye(Z,zt.dam2,[ie*M,0,ze*M],[ie*M*1.3,.5,ze*M*1.3],.016,5);nn(Z);let Re=Q(Z.children[0].geometry,zt.dam2),V=ie=>Lt(Math.floor((f-ie.z)/v*b),0,b-1),ue=p.map((ie,ze)=>{let Ue=Math.sin(ze*12.9898)*43758.5453,it=Ue-Math.floor(Ue);return{...ie,m:L[V(ie)],ng:it,dap:qe(g[0],g[1]-.5,Lt((ie.x-c)/m))+it*.25}}),we=c+Math.min(m*.42,34),pe=f+11,_e=n(Jl(i,zt.vang)),ge=eh(x);ge.position.y=-3.6;for(let ie of[-1,1])Ye(ge,zt.den,[ie*A*.3,.4,0],[0,3.4,0],.03,5);nn(ge),_e.mc.add(ge);let wt=s(_e,we,pe,t.dau-3,t.dau-1,_[1]-1.2,g[0],9),Ve=13,$e=[];for(let ie=0;ie<8;ie++){let ze=eh(x);ze.position.set(we-Ve,u+(ie>>2)*(M+.12),pe-1.9+ie%4*1.25),i.add(ze),$e.push(ze)}let dt=1.05,le=[t.dau+1.3,t.dau+7.4],Ae=le.map((ie,ze)=>{let Ue=n(_1(ze?zt.trang:zt.xanh,x));return{m:Ue,t:ie,di:s(Ue,we+Ve-Ue.tai[0],pe,ie-(ze?1.9:5),ie-.1,ie+4*dt,ie+4*dt+1.7,11)}}),Te=new rt().makeScale(0,0,0),Ne=new rt,Se=new rt;for(let ie of L)ie.dung.forEach((ze,Ue)=>{for(let[it,F]of[[-3.4,4.6],[2,-4.9],[7.4,4.9]])a(ze.x+it,ze.z+F,u,G(Ue)+ie.lech,(Ue<I-1?G(Ue+1):U)+ie.lech,.5);a(ze.x+1.5,ze.z+.5,u+1.9,G(Ue)+ie.lech+(Ue?.5:0),(Ue<I-1?G(Ue+1):U)+ie.lech-.1,.1)});for(let[ie,ze]of[[Ve-5,-2.6],[Ve+4,2.8],[-Ve+5.2,-3.4],[-Ve-5,3.6]])a(we+ie,pe+ze,u,t.dau,_[1]-1.5,.7);let Be=Math.max(1,Math.round(p.length/46));return ue.forEach((ie,ze)=>{ze%Be===0&&a(ie.x+.75,ie.z+.3,d+.05,ie.dap-.55,ie.dap+.75,.12)}),(ie,ze)=>{for(let C of L){let w=W(C,ie),Y=ie>U+C.lech;if(C.m.hien(ie<g[0]),C.x=Y?1e3:w.x-.05,!Y)un(C.m,[w.x,w.z,0]);else{let fe=C.dung[I-1];un(C.m,[...ni([[fe.x,fe.z],[r,fe.z],[r,o]])(Is(ie,U+C.lech,g[0])).slice(0,2),0])}ie<g[0]&&C.m.ep(Y?-1:w.u,w.noi,w.cuoi,ze),C.dong.forEach((fe,oe)=>{fe.g.visible=ie<U+.4&&oe>=w.k&&!Y;let Ie=oe>w.k?4:oe?3:4-(w.cuoi&&y>1?1:0);fe.bo.forEach((Ce,ae)=>Ce.visible=ae<Ie)})}if(J.visible=j.visible=ie<5.2,re&&(re.visible=ie<5.2),Re.visible=ie>g[0]&&ie<5.2,J.visible){ue.forEach((C,w)=>{let Y=u+Qm,fe=ie>C.dap+.3,oe=fe?C.dinh:Y;C.x<C.m.x&&ie>B+C.ng*R?(Ne.makeScale(C.canh,Math.max(.1,oe-d+.5),C.canh),Ne.setPosition(C.x,oe,C.z),J.setMatrixAt(w,Ne)):J.setMatrixAt(w,Te),re?.setMatrixAt(w,C.x<C.m.x&&ie>B+C.ng*R&&!fe?Ne.makeScale(C.canh,1,C.canh).setPosition(C.x,oe,C.z):Te);let Ie=fe&&ie<5.2;Re.setMatrixAt(w,Ie?Ne.makeTranslation(C.x,C.dinh,C.z):Te);let Ce=Y-C.dinh,ae=ft(nt(ie,C.dap+.3,C.dap+.55));if(Ce>.05&&fe&&ie<C.dap+1.25){let ce=ae*Math.PI*.5;Ne.makeRotationY(C.ng*6.28).multiply(Se.makeRotationZ(-ce)).scale(new P(C.canh,Ce,C.canh));let Pe=ae*.75;Ne.setPosition(C.x+Math.cos(C.ng*6.28)*Pe,qe(C.dinh+Ce/2,d+C.canh/2,ae),C.z-Math.sin(C.ng*6.28)*Pe),j.setMatrixAt(w,Ne)}else j.setMatrixAt(w,Te)});for(let C of[J,j,Re,re])C&&(C.instanceMatrix.needsUpdate=!0)}let Ue=0;Ae.forEach((C,w)=>{C.di(ie);let Y=Lt((ie-C.t)/dt,0,4);C.m.cho(4-Math.min(4,Math.floor(Y+.78))),Ue+=Math.floor(Y+.34),w===0&&(Ue=Math.min(4,Ue))}),$e.forEach((C,w)=>C.visible=w<Math.min(8,Ue)*(1-nt(ie,_[1]-2.4,_[1]-.2)));let it=wt(ie)||ie<=_[1]-1.2&&ie>=t.dau;if(ie>=g[0])return;if(!it){let C=1-nt(ie,_[1]-1.2,_[1]);_e.toi(0,qe(30,9.5,C),u+14,!1,0),ge.visible=!1;return}let F=Ae[ie<le[1]-.4?0:1],bt=(ie-F.t)/dt,ke=bt>=0&&bt<4?bt-Math.floor(bt):0,st=bt>=0&&bt<4,Me=u+5.6,St=u+10,tt=ft(nt(ke,.32,.56))*(1-ft(nt(ke,.72,.98))),ht=ke<.2?qe(St,Me,ft(ke/.2)):ke<.32?qe(Me,St,ft(nt(ke,.2,.32))):ke<.66?qe(St,Me-1,ft(nt(ke,.56,.66))):qe(Me-1,St,ft(nt(ke,.68,.78)));_e.toi(-Math.PI*(st?tt:0),Ve,st?ht:St,!1,0),ge.visible=st&&ke>.22&&ke<.66}}var n0=i=>{let e=Math.sin(i*127.1+3.7)*43758.5;return e-Math.floor(e)};function i0(i,e,t,n){let{x0:s,x1:r,z0:o,z1:a,yd:c,yh:l,ex:h,cot:f,san:u,TV:d}=e,{d:p}=t,_=r-s,g=a-o,m=(o+a)/2,v=(s+r)/2,M=N=>(N.g.position.y=c,i.add(N.g),N),y=s-38,A=r+11,S=o-180,x=(N,z,ee,ve,ne,Ge,De,ct=0)=>{let Oe=ni(ct?[[y,S],[y,ee+ct],[z-14,ee+ct],[z-5,ee],[z,ee]]:[[y,S],[y,ee],[z,ee]]),T=ni(ct?[[z,ee],[z+5,ee],[z+14,ee+ct],[Math.max(A,z+16),ee+ct],[Math.max(A,z+16),S]]:[[z,ee],[A,ee],[A,S]]);return D=>{let q=D>ve&&D<De;return N.an?N.an(q):N.g.visible=q,q?(D<ne?un(N,Oe(lo(D,ve,ne))):D>Ge?un(N,T(Is(D,Ge,De))):un(N,[z,ee,0]),D>=ne&&D<=Ge):!1}},b=g>28?[1,-1]:[1],I=N=>Array.from({length:N},(z,ee)=>s+_*(N-ee-.5)/N),R=(N,z)=>b.length===1?qe(a-2,o+2,z):N>0?qe(a-3,m+2,z):qe(o+3,m-2,z),L=Lt(Math.round((g+2*h)/16),1,5),B=(g+2*h)/L,U=s-h,G=r+h,W=[],Q=[],k=[];for(let N=0;N<L;N++){let z=new vt(new Wn(1,1,1),e.dat);z.receiveShadow=z.castShadow=!0,i.add(z),W.push(z),Q.push(M(Vm(i))),k.push(M(uf(i,N%2?$.do:$.xanh)))}let J=-5.6,j=-.3,re=(N,z)=>qe(U,G,Math.pow(nt(z,J+N*.12,j-(L-1-N)*.12),.92)),Z=[[0,0,.02,-1.02,-.35,0],[.2,0,-.03,-1.35,-.75,0],[.38,0,.06,-1.95,-1.5,1],[.5,0,.62,-1.75,-1.45,1],[.68,1.75,.72,-1.35,-1.4,1],[.78,1.75,.74,-1.1,-.1,0],[.9,.4,.45,-.95,-.2,0],[1,0,.02,-1.02,-.35,0]],he=(N,z)=>{let ee=0;for(;ee<Z.length-2&&N>Z[ee+1][0];)ee++;let ve=Z[ee],ne=Z[ee+1],Ge=ft(nt(N,ve[0],ne[0]));z.dat_({q:qe(ve[1],ne[1],Ge),a:qe(ve[2],ne[2],Ge),b:qe(ve[3],ne[3],Ge),c:qe(ve[4],ne[4],Ge),f:Ge<.5?ve[5]:ne[5]})},Re={q:0,a:.75,b:-2.1,c:-1.3,f:0},V=n&&u.length>0,ue=Lt(Math.ceil(_/110),1,3),we=Math.max(24,e.cao+19),pe=Lt(Math.hypot(_/2/ue,g*.55)+8,28,60),_e=V?b.flatMap(N=>I(ue).map(z=>({x:z,z:N>0?a+7.6:o-7.4,b:N}))).map((N,z)=>{let ee=M(Jm(i,we,pe));return un(ee,[N.x,N.z,0]),{...N,c:ee,i:z,ds:new Map}}):[],ge=[];V&&(t.cot.forEach((N,z)=>ge.push([N.thep,N.thep+1.5,(z?u[z-1][1]:0)+.2,1])),t.san.forEach((N,z)=>{let ee=N.mai?e.caoCot:u[z][1];ge.push([N.lap[0],N.lap[1],ee,2]),N.thep&&ge.push([N.thep[0],N.thep[1],ee,1])}),ge.push([17.2+p,19+p,e.cao-2.5,1],[19+p,21.6+p,e.cao-1.5,2]));let wt=Lt(Math.round(_/48),1,4),Ve=V?[]:b.flatMap(N=>I(wt).map(z=>({x:z,z:N>0?a+9.8:o-9.8,b:N}))).map((N,z)=>{let ee=M(Jl(i,$.vang)),ve=d.filter(De=>Math.abs(De.c.x-N.x)<Math.max(27,_/wt/2)&&Math.hypot(De.c.x-N.x,De.c.z-N.z)<35),ne=(ve.length?ve:d).slice().sort((De,ct)=>De.xong-ct.xong),Ge=[N.x-(_<40?11:16),N.z];return{...N,c:ee,i:z,ds:ne,pile:Ge,nho:new Map,di:x(ee,N.x,N.z,4.1+z%4*.15,5.7,21.6+p+z%4*.12,24+p,7.5*N.b)}}),$e=(N,z,ee)=>{if(!N.nho.has(z)){let ve=N.ds[0],ne=1e9;for(let Ge of N.ds)Math.abs(Ge.xong-ee)<ne&&([ne,ve]=[Math.abs(Ge.xong-ee),Ge]);N.nho.set(z,ve)}return N.nho.get(z)},dt=Ve.map(N=>[Km(),Ym()].map(z=>(z.position.set(N.pile[0],c,N.pile[1]),i.add(z),z))),le=V?[]:b.flatMap(N=>(_>50?[s+_*.48,r-3]:[s+_*.55]).map(z=>[z-(N>0?0:Math.min(40,_*.4)),N>0?a+4.4:o-4.4,N])).map(([N,z,ee],ve)=>{let ne=M(Xm(i));return{m:ne,i:ve,p:ee,dv:x(ne,N,z,6.3+ve*.15,7.8,16.2+p+ve*.1,18+p)}}),Ae=Math.min(23,_/wt/2-2),Te=V?ue*(_>50?2:1):wt,Ne=n?t.cotCuoi+3.5:4.75,Se=b.flatMap(N=>I(Te).map(z=>({x:V?Te===ue?z+Math.min(15,_*.3):z:z+Ae,z:N>0?a+8.5:o-8.7,b:N}))).map((N,z)=>{let ee=M(Wm(i)),ve=M(Hm(i)),ne=z%4*.12;return{...N,m:ee,t:ve,i:z,dv:x(ee,N.x,N.z,-1.5+ne,.5,Ne+ne,Ne+1.8+ne,V?0:7.5*N.b),dt:x(ve,N.x-11,N.z,-1.3+ne,.7,Ne-.2+ne,Ne+1.6+ne,V?0:7.5*N.b)}}),Be=[[.6,4.6,l+2.2]];n&&t.cot.forEach((N,z)=>{let ee=z?u[z-1][1]:0,ve=z<u.length?u[z][0]:e.caoCot;Be.push([N.do_,N.do_+1.1,Math.max(3,ee+(ve-ee)*.5)]);let ne=t.san[z];ne&&Be.push([...ne.do_,(ne.mai?e.caoCot:u[z][1])+3.4])}),Be.sort((N,z)=>N[0]-z[0]);let ie=N=>{let z=Be[0][2];for(let ee=1;ee<Be.length;ee++)z=qe(z,Be[ee][2],ft(nt(N,Be[ee][0]-.6,Be[ee][0])));return z},ze=(N,z)=>N.children.map(ee=>{let ve=new Qn(ee.geometry,ee.material,z);return ve.castShadow=ve.receiveShadow=!0,ve.frustumCulled=!1,i.add(ve),ve}),Ue=[],it=[],F=[],bt=[],ke=3,st=3;if(n&&t.san.length){let N=Math.max(1,Math.floor(_/3)),z=Math.max(1,Math.floor(g/3));ke=_/N,st=g/z;let ee=new Et,ve=new Et,ne=new Et,Ge=new Et,De=new Et;for(let Oe of[.25,.75])for(let T of[.25,.75])Ye(ee,$.ong,[Oe*ke,0,T*st],[Oe*ke,1,T*st],.05,6);for(let Oe of[.33,.7])Ye(ve,$.ong,[0,Oe,.25*st],[ke,Oe,.25*st],.03,5),Ye(ve,$.ong,[.25*ke,Oe,0],[.25*ke,Oe,st],.03,5);Le(ne,$.vanEp,ke-.03,.03,st-.03,ke/2,-.02,st/2,.004);for(let Oe of[.15,.5,.85])Le(ne,$.go,ke,.12,.09,ke/2,-.1,st*Oe,.01);for(let Oe=0;Oe<12;Oe++)Le(Ge,$.dam2,ke,.025,.025,ke/2,.06,(Oe+.5)*st/12,.004),Le(Ge,$.dam2,.025,.025,st,(Oe+.5)*ke/12,.085,st/2,.004);Le(De,$.vanEp,2.95,.85,.05,1.5,-.32,0,.01);for(let Oe of[.3,1.5,2.7])Le(De,$.go,.09,.95,.1,Oe,-.32,.07,.01);for(let Oe of[ee,ve,ne,Ge,De])nn(Oe);for(let Oe=0;Oe<N;Oe++)for(let T=0;T<z;T++)F.push([s+Oe*ke,o+T*st,1-(Oe+.5)/N,Oe]);let ct=(Oe,T,D,q)=>{let X=Math.floor(q/3);for(let K=0;K<X;K++){let Ee=Oe+Math.cos(D)*K*q/X,Je=T-Math.sin(D)*K*q/X;bt.push([Ee,Je,D,1-Lt((Ee-s)/_)])}};ct(s,a+.08,0,_),ct(r+.08,a,Math.PI/2,g),ct(r,o-.08,Math.PI,_),ct(s-.08,o,-Math.PI/2,g),t.san.forEach((Oe,T)=>{let D=F.length;Ue.push({...Oe,y0:T?u[T-1][1]:c,y:Oe.mai?e.caoCot-.25:u[T][0],c:ze(ee,D),g:ze(ve,D),v:ze(ne,D),t:Oe.thep?ze(Ge,D):[],b:ze(De,bt.length)})})}let Me=.9;if(n&&f.length){let N=new Et,z=new Et;for(let ee of[-.4,0,.4])for(let ve of[-.4,0,.4])(ee||ve)&&Ye(N,$.dam2,[ee,0,ve],[ee,1,ve],.035,5);for(let ee=0;ee<14;ee++)for(let ve of[-.42,.42])Le(N,$.dam2,.86,.005,.04,0,ee/14,ve,.001),Le(N,$.dam2,.04,.005,.86,ve,ee/14,0,.001);Le(z,$.vanEp,1.12,1,1.12,0,.5,0,.01);for(let ee=0;ee<6;ee++)Le(z,$.xam,1.3,.018,1.3,0,.08+ee*.16,0,.002);nn(N),nn(z),t.cot.forEach((ee,ve)=>it.push({...ee,y0:ve?u[ve-1][1]:-.3,y1:ve<u.length?u[ve][0]-.5:null,l:ze(N,f.length),k:ze(z,f.length)}))}let St=e.sanTruoc,tt=(St>22?[0,1]:[0]).map(()=>M(qm(i))),ht=M(uf(i,$.xanh)),C=s-Math.min(14.5,St*.6),w=[],Y=2.4,fe=1.9,oe=Math.max(2,Math.floor((e.caoTuong-c-.6)/fe)),Ie=(N,z)=>{if(!n)return 17.6+p+z*2.2+(N-c)/fe*(1.8/oe);let ee=0;for(;ee<u.length&&N>u[ee][1]-1;)ee++;let ve=t.cot[Math.min(ee,t.cot.length-1)].thep,ne=ee?u[ee-1][1]:c;return ve+(ee?.6:1.5)+z*1.5+Lt((N-ne)/6)*.5},Ce=(N,z,ee,ve,ne,Ge,De)=>{let ct=Math.floor(ne/Y);for(let Oe=0;Oe<ct;Oe++)for(let T=0;T<oe;T++){let D=N+ee*Oe*Y,q=z+ve*Oe*Y,X=c+.05+T*fe,K=1-Lt((D-s)/_);w.push({x:D,z:q,y:X,dx:ee,dz:ve,nx:Ge,nz:De,t:T,dung:Ie(X,K),thao:25+p+K*2.1+(oe-1-T)*1.6/oe})}},ae=.75;Ce(r+ae,a,0,-1,g,1,0),Ce(s,a+ae,1,0,_,0,1),Ce(r,o-ae,-1,0,_,0,-1),Ce(s-1.35,o,0,1,g,-1,0);let ce=$m().map(([N,z])=>{let ee=new Qn(N,z,w.length);return ee.castShadow=ee.receiveShadow=!0,ee.frustumCulled=!1,i.add(ee),ee}),Pe=new P(0,1,0),je=w.map(N=>{let z=new P(N.dx,0,N.dz),ee=new P(N.nx,0,N.nz);return z.clone().cross(Pe).dot(ee)>0?new rt().makeBasis(z,Pe,ee).setPosition(N.x,N.y,N.z):new rt().makeBasis(z.negate(),Pe,ee).setPosition(N.x+N.dx*Y,N.y,N.z+N.dz*Y)}),E=Math.min(...w.map(N=>N.dung))-.1,O=(()=>{let N=7;return()=>(N=N*16807%2147483647)/2147483647})(),te=[],se=(N,z,ee,ve,ne,Ge=1.2)=>te.push({x:N,z,y:ee,a:ve+O()*.5,b:ne-O()*.5,p:O()*6.3,bk:Ge*(.5+O()),v:.5+O()}),me=Lt(_*g/5400,.3,2),xe=(N,z)=>{for(let ee=0;ee<Math.ceil(N*me);ee++)z(ee/Math.ceil(N*me))},Ze=()=>[qe(s+3,r-3,O()),qe(o+3,a-3,O())];xe(14,()=>se(...Ze(),c,t.dau,-5.6)),xe(34,N=>se(qe(s,r,O()),qe(o,a,O()),l+.05,.1+.2*N,4.9,2)),xe(14,()=>se(qe(s,r,O()),O()<.5?a+5.3:o-5.2,c,5,17+p,2)),xe(22,()=>se(qe(s-Math.min(26,St),s-5,O()),qe(o,a,O()),c+.02,23.5+p,29+p,3)),n?t.san.forEach((N,z)=>{let ee=N.mai?e.caoCot-.2:u[z][0]+.03;xe(34,()=>se(...Ze(),ee,N.lap[1]-.3,N.do_[1]-.1,2)),N.mai||xe(20,()=>se(...Ze(),u[z][1],N.do_[1],N.do_[1]+1.1,2))}):u.length&&xe(26,()=>se(...Ze(),u[u.length-1][1]+.02,15.6+p+O(),18.2+p,2)),xe(60,()=>{let N=w[Math.floor(O()*w.length)];!N||N.t>oe-2||te.push({x:N.x+N.dx*1.2+N.nx*.6,z:N.z+N.dz*1.2+N.nz*.6,y:N.y+fe+.03,a:N.dung+1,b:N.thao-.7,p:O()*6.3,bk:0,dx:N.dx,dz:N.dz,v:1+O()})});let de=t0(i,e,t,{them:M,vaoRa:x,DS:A,XA:S},(N,z,ee,ve,ne,Ge)=>te.push({x:N,z,y:ee,a:ve,b:ne,p:O()*6.3,bk:Ge,v:.5+O()})),gt=new Ln({vertexColors:!0,roughness:.7}),Xe=[15229980,14209056,2780352].map((N,z)=>{let ee=te.filter((ne,Ge)=>Ge%3===z),ve=new Qn(Zm(new ot(N)),gt,ee.length);return ve.castShadow=!0,ve.frustumCulled=!1,i.add(ve),[ve,ee]}),be=new rt,xt=new rt().makeScale(0,0,0),Vt=new rt,Ot=new rt;function zn(N,z){for(let ee=0;ee<L;ee++){let ve=a+h-B*(ee+.5),ne=re(ee,N),Ge=W[ee],De=Q[ee],ct=k[ee];Ge.visible=G-ne>.05,Ge.scale.set(Math.max(.01,G-ne),c-l,B),Ge.position.set((ne+G)/2,(c+l)/2,ve);let Oe=N>-7.4&&N<2.4;if(De.g.visible=ct.g.visible=Oe,!Oe)continue;let T=ve-2.2,D=ve+3.6;if(N<J){let q=lo(N,-7.4+ee*.1,J);De.g.visible=N>-7.4+ee*.1,un(De,q<.985?ni([[y,S],[y,T],[U+4.7,T]])(q):[U+4.7,T,qe(0,Math.PI,nt(q,.985,1))]),De.dat_(Re),un(ct,ni([[y,S],[y,D],[U+5.5,D]])(lo(N,-7+ee*.1,J+.1))),ct.day(0)}else if(ne<G-.1)un(De,[ne+4.7,T,Math.PI]),he((z/1.35+ee*.27)%1,De),un(ct,[ne+6.2,D,0]),ct.day(nt((N-J)%2.65,.1,2.5));else{let q=j-(L-1-ee)*.12,X=Is(N,q+.15+ee*.15,2.3);un(De,X<=0?[G+4.7,T,Math.PI]:ni([[G+4.7,T],[A+.01,T],[A,S]])(X)),De.dat_(Re),un(ct,ni([[G+6.2,D],[A+3,D],[A+3,S]])(Is(N,q+ee*.15,2))),ct.day(1)}}}function kn(N,z){let ee=Be[0];for(let De of Be)N>De[0]-.5&&(ee=De);let ve=qe(r,s,nt(N,ee[0],ee[1])),ne=ft(nt(N,.45,1.1))*(1-ft(nt(N,Ne-.35,Ne+.05))),Ge=ie(N);for(let De of Se){let ct=De.dv(N);De.t.quay(z*2.2),De.dt(N)&&(De.t.g.rotation.y=Math.PI);let Oe=R(De.b,.5+.5*Math.sin(z*2+De.i)),T=Lt(ve,De.x-24,De.x+24)-(De.x+1.1),D=Oe-De.z;if(ct&&ne>0)De.m.toi(Math.atan2(-D,T)*ne,qe(9,Math.min(34,Math.hypot(T,D)),ne),qe(2,Ge,ne)),De.m.voi.visible=!0;else{De.m.toi(0,1.5,.35),De.m.k[0].rotation.z=2.95;for(let q of[1,2,3])De.m.k[q].rotation.z=q%2?-Math.PI+.02:Math.PI-.02;De.m.voi.visible=!1}}}function Qt(N,z,ee,ve,ne,Ge,De,ct,Oe){if(N<Oe[0])return[z,ee,qe(Ge+4,Ge,ft(N/Oe[0])),!1];if(N<Oe[1])return[z,ee,qe(Ge,De,ft((N-Oe[0])/(Oe[1]-Oe[0]))),!0];if(N<Oe[2]){let D=ft((N-Oe[1])/(Oe[2]-Oe[1]));return[qe(z,ve,D),qe(ee,ne,D),De,!0]}if(N<.72)return[ve,ne,qe(De,ct,ft((N-Oe[2])/(.72-Oe[2]))),!0];let T=ft((N-.72)/.28);return[qe(ve,z,T),qe(ne,ee,T),qe(ct,Ge+4,T)+Math.sin(T*Math.PI)*6,!1]}function Ls(N,z){let ve=24+p;for(let ne of Ve){let Ge=ne.di(N);if(N<4.1||N>ve)continue;let De=ft(nt(N,5.5,6.3))*(1-ft(nt(N,21+p,21.7+p)));if(!Ge||De<.999){ne.c.t.rotation.y=0,ne.c.ha(De*.95),ne.c.mc.visible=De>.6,ne.c.tai.visible=!1,ne.c.g.updateMatrixWorld(!0);let Rt=new P(Hi,-.3,0).applyMatrix4(ne.c.c.matrixWorld);ne.c.mc.position.set(Rt.x,Rt.y-6,Rt.z);continue}if(!ne.ds.length)continue;let ct=ne.i%4*.27,Oe=z/3.1+ct,T=Math.floor(Oe),D=Oe-T,q=$e(ne,T,N+((T+.72-ct)*3.1-z)*.86),X=(Rt,qt)=>[Math.atan2(-(qt-ne.z),Rt-ne.x),Lt(Math.hypot(Rt-ne.x,qt-ne.z),9.5,34)],[K,Ee]=X(...ne.pile),[Je,Fe]=X(q.c.x,q.c.z),He=Rt=>{for(;Rt*ne.b<-1.2;)Rt+=2*Math.PI*ne.b;for(;Rt*ne.b>Math.PI+.3;)Rt-=2*Math.PI*ne.b;return Rt},lt=q.dinh+4.3,pt=Math.min(26+Math.max(0,e.cao-19),Math.max(23,lt+2)),[Ct,Qe,At,$t]=Qt(D,He(K),Ee,He(Je),Fe,c+4.6,pt,Math.min(pt,lt),[.1,.22,.55]);ne.c.toi(Ct,Qe,At,$t,qe(0,q.doc?0:Math.PI/2,ft(nt(D,.22,.55))))}dt.forEach(([ne,Ge])=>{let De=ft(nt(N,5.4,6))*(1-nt(N,14.6+p,15.2+p)),ct=ft(nt(N,15+p,15.6+p))*(1-nt(N,20.6+p,21.2+p));ne.visible=De>.01,Ge.visible=ct>.01,ne.scale.set(1,Math.max(.01,De),1),Ge.scale.set(1,Math.max(.01,ct),1)});for(let ne of le){let Ge=ne.dv(N)?ft(nt(N,7.8,8.5))*(1-ft(nt(N,15.4+p,16.1+p))):0;ne.m.toi(ne.p*(Math.PI/2+.5*Math.sin(z*.5+ne.i))*Ge,qe(.05,.95+.25*Math.sin(z*.7+ne.i*2),Ge),qe(-.05,-.75+.35*Math.sin(z*.6+ne.i),Ge))}}function Ns(N,z){let ve=21.7+p;for(let ne of _e){let Ge=N>4.2&&N<23.4+p;if(ne.c.an(Ge),!Ge)continue;let De=ft(nt(N,4.2,5.4))*(1-ft(nt(N,22+p,23.4+p)));if(ne.c.moc(De),ne.c.mc.visible=De>.95,N<5.5||N>ve){ne.c.toi(0,18,ne.c.H*De*.75,0,0);continue}let ct=ne.i%2*.5+ne.i*.13,Oe=z/2.7+ct,T=Math.floor(Oe),D=Oe-T;if(!ne.ds.has(T)){let pt=Lt(N+((T+.72-ct)*2.7-z)*.86,5.4,21.6+p),Ct=ge.filter(Rt=>pt>=Rt[0]&&pt<=Rt[1]),Qe=Ct.length?Ct[Math.floor(n0(T+ne.i*50)*Ct.length)]:ge[0],At=Lt(qe(r-3,s+3,nt(pt,Qe[0],Qe[1])),ne.x-_/ue/2-6,ne.x+_/ue/2+6),$t=R(ne.b,n0(T*3+ne.i));ne.ds.set(T,{q:Math.atan2(-($t-ne.z),At-ne.x),r:Math.min(pe-1,Math.hypot(At-ne.x,$t-ne.z)),y:Qe[2]+3.4,l:Qe[3]})}let q=ne.ds.get(T),X=ne.b*Math.PI*.93,K=q.q;for(;K*ne.b<-.6;)K+=2*Math.PI*ne.b;for(;K*ne.b>Math.PI+.6;)K-=2*Math.PI*ne.b;let[Ee,Je,Fe,He]=Qt(D,X,16,K,q.r,c+4.4,Math.min(ne.c.H-6,Math.max(e.cao+6,q.y+5)),q.y,[.1,.24,.54]),lt=ft(nt(N,5.5,6))*(1-ft(nt(N,21.2+p,ve)));ne.c.toi(Ee*lt,qe(18,Je,lt),qe(ne.c.H*.75,Math.min(Fe,ne.c.H-3),lt),He?q.l:0,.5*ne.i)}}let Rn=(N,z,ee,ve,ne,Ge,De,ct,Oe)=>{ee&&(be.makeScale(De,ct,Oe),be.setPosition(ve,ne,Ge));for(let T of N)T.setMatrixAt(z,ee?be:xt)},Ji=(N,z)=>{for(let ee of N)for(let ve of ee)ve.visible=z,ve.instanceMatrix.needsUpdate=!0};function Ds(N){for(let z of Ue){let ee=N>z.lap[0]-.1&&N<z.thao[1]+.1;if(Ji([z.c,z.g,z.v,z.t,z.b],ee),!ee)continue;let ve=z.y-.16-z.y0;F.forEach(([ne,Ge,De,ct],Oe)=>{let T=Ee=>Ee[0]+(Ee[1]-Ee[0]-.25)*De,D=ft(nt(N,T(z.lap),T(z.lap)+.25)),q=1-ft(nt(N,T(z.thao),T(z.thao)+.25)),X=!(z.mai&&ct%3);Rn(z.c,Oe,D>.01&&q>.01&&X,ne,z.y0,Ge,1,Math.max(.01,ve*D*q),1),Rn(z.g,Oe,D>.6&&q>.6&&X,ne,z.y0,Ge,1,ve,1);let K=ft(nt(N,T(z.lap)+.2,T(z.lap)+.4));if(Rn(z.v,Oe,K>.01&&q>.6&&X,ne,z.y+(1-K)*1.5,Ge,1,1,1),z.thep){let Ee=ft(nt(N,T(z.thep),T(z.thep)+.2));Rn(z.t,Oe,Ee>.01&&N<z.do_[1]+.1,ne,z.y+(1-Ee),Ge,1,1,1)}}),bt.forEach(([ne,Ge,De,ct],Oe)=>{let T=N>z.lap[0]+.35+(z.lap[1]-z.lap[0]-.3)*ct&&N<z.do_[1]+.2+ct*.5;T&&(be.makeRotationY(De),be.setPosition(ne,z.y+.12,Ge));for(let D of z.b)D.setMatrixAt(Oe,T?be:xt)})}for(let z of it){let ee=N>z.thep-.1&&N<z.thao+Me+.4;Ji([z.l,z.k],ee),ee&&f.forEach((ve,ne)=>{let Ge=ve.u*Me,De=z.y1??ve.dinh-.7,ct=ft(nt(N,z.thep+Ge,z.thep+Ge+.2)),Oe=ft(nt(N,z.van+Ge,z.van+Ge+.2));Rn(z.l,ne,ct>.01&&N<z.do_+Ge+.5,ve.x,z.y0+(1-ct)*2,ve.z,ve.bx*.86,De-z.y0+(z.y1===null?1:1.6),ve.bz*.86),Rn(z.k,ne,Oe>.01&&N<=z.thao+Ge,ve.x,z.y0+(1-Oe)*2.5,ve.z,ve.bx,De-z.y0,ve.bz)})}}function Us(N){let z=N-p,ee=m,ve=Math.max(3,g*.43);tt.forEach((T,D)=>{let q=z>23.4&&z<30;if(T.g.visible=q,!q)return;let X=s-Math.min(10,St*.45)-D*9,K=Ee=>ee+(D?-1:1)*ve*Math.cos((Ee-24.6)*1.7);z<24.6?un(T,ni([[y,S],[y,K(24.6)],[X,K(24.6)]])(lo(z,23.4+D*.1,24.6))):z<28.2?un(T,[X,K(z),Math.PI/2]):un(T,ni([[X,K(28.2)],[y,K(28.2)],[y,S]])(Is(z,28.2,30))),T.trong.rotation.z=-T.g.position.z/.75});let ne=z>23.6&&z<29.6;if(ht.g.visible=ne,!ne)return;let Ge=25,De=27.4,ct=a+8,Oe=o+9;z<Ge?un(ht,ni([[y,S],[y,ct],[C,ct]])(lo(z,23.6,Ge))):z<De?un(ht,[C,qe(ct,Oe,nt(z,Ge+.3,De)),qe(0,Math.PI/2,ft(nt(z,Ge,Ge+.3)))]):un(ht,ni([[C,Oe],[C,Oe-22],[y,Oe-22],[y,S]])(Is(z,De,29.6))),ht.t.rotation.z=.75*ft(nt(z,Ge+.3,Ge+.8))*(1-ft(nt(z,De-.5,De))),ht.day(1-nt(z,Ge+.6,De-.4))}function ji(N){let z=N>E&&N<29.5+p;for(let ee of ce)ee.visible=z;if(z){w.forEach((ee,ve)=>{let ne=nt(N,ee.dung,ee.dung+.35),Ge=nt(N,ee.thao,ee.thao+.3),De=xt;if(ne>0&&Ge<1){let ct=ft(ne)*(1-ft(Ge));De=Vt.copy(je[ve]),De.elements[13]+=(1-ct)*1.4,De.multiply(Ot.makeScale(1,Math.max(.02,ct),1))}for(let ct of ce)ct.setMatrixAt(ve,De)});for(let ee of ce)ee.instanceMatrix.needsUpdate=!0}}function Os(N,z){for(let[ee,ve]of Xe)ve.forEach((ne,Ge)=>{if(N<ne.a||N>ne.b)return ee.setMatrixAt(Ge,xt);let De=z*ne.v*.6+ne.p,{x:ct,z:Oe}=ne;ne.bk?(ct+=Math.cos(De)*ne.bk,Oe+=Math.sin(De*.83)*ne.bk):(ct+=ne.dx*Math.sin(De)*1.1,Oe+=ne.dz*Math.sin(De)*1.1),be.makeRotationY(De*1.3+ne.p),be.setPosition(ct,ne.y,Oe),ee.setMatrixAt(Ge,be)}),ee.instanceMatrix.needsUpdate=!0}return(N,z)=>{de?.(N,z),zn(N,z),kn(N,z),Ls(N,z),Ns(N,z),Ds(N),Us(N),ji(N),Os(N,z),i.updateMatrixWorld(!0),km()}}var Ua=Math.PI/180,s0=30,df="varying vec2 v;void main(){v=uv;gl_Position=vec4(position.xy,0.,1.);}";function nh(i,e,t){let{d:n,cuoi:s}=i.L,r=e<=5?e:e>=21+n?e-n:5+(e-5)*16/(16+n),o=(...L)=>jl(r,L),a=o([-21,2],[-10,18],[-5.5,26],[0,44],[6,82],[16,165],[24,238],[31,304],[36,322],[42,334])*Ua,c=o([-21,13],[-16,17],[-10,23],[-5.5,22],[0,28],[8,24],[16,21],[24,19],[31,15.5],[36,11.5],[42,8])*Ua,l=o([0,.84],[16,.84],[28,.8],[34,.82],[42,.9]),h=o([0,-1.5],[18,-1],[30,-.2],[42,-.2]),f=Math.max(0,o([0,0],[26,0],[33,1],[42,.8])),u=Math.max(0,i.thap?o([4,0],[7,17],[21,17],[23.4,0]):o([4,0],[7,13],[20,13],[23,0])),d=Math.max(0,o([-21,1],[-16.5,.93],[-12.5,.12],[-9,.12],[-6,.72],[-3,.38],[.6,0]));i.datNang(o([-10,-35],[0,-15],[8,45],[16,110],[24,185],[31,262],[36,305],[42,322])*Ua,o([-10,34],[0,38],[14,52],[28,46],[42,36])*Ua);let{hop:p,lo:_,nen:g}=i,m=new P(-Math.cos(a)*Math.cos(c),Math.sin(c),Math.sin(a)*Math.cos(c)),v=[];for(let L of[p.min.x,p.max.x])for(let B of[h,p.max.y])for(let U of[p.min.z,p.max.z])v.push(new P(L,B,U));let M=p.getCenter(new P);if(u>0&&v.push(M.clone().setY(p.max.y+u)),f>0)for(let L of[-1,1])v.push(new P(p.min.x-(p.min.x-_[0])*f,0,M.z+L*Lt((p.max.z-p.min.z)*.45,13,26)));let y=m.clone().negate(),A=y.clone().cross(new P(0,1,0)).normalize(),S=A.clone().cross(y),x=Math.tan(s0*Ua/2),b=x*t,I=60;for(let L=0;L<30;L++){let B=9,U=-9,G=9,W=-9,Q=M.clone().addScaledVector(m,I);for(let k of v){let J=k.clone().sub(Q),j=Math.max(1,J.dot(y)),re=J.dot(A)/j/b,Z=J.dot(S)/j/x;B=Math.min(B,re),U=Math.max(U,re),G=Math.min(G,Z),W=Math.max(W,Z)}M.addScaledVector(A,(B+U)/2*b*I).addScaledVector(S,(G+W)/2*x*I),I*=1+(Math.max((U-B)/2/l,(W-G)/2/(l*.86))-1)*.7}if(f>0&&(I=Math.max(I,qe(I,(M.x-_[0]+36)/Math.max(.3,-m.x),nt(r,31,37)))),d>0){let L=1-nt(r,-13,-9);I+=(Math.min(I,qe(58,47,L))-I)*d,M.lerp(new P(g.min.x+Math.min(qe(14,4,L),(g.max.x-g.min.x)/2),qe(2,5,L),g.max.z-Math.min(17,(g.max.z-g.min.z)/2)),d)}let R=i.thap||p.max.y>9?Math.max(0,o([30.5,0],[33.4,.93],[34.4,.93],[37.4,0])):0;return R>0&&(I+=(Math.min(I,34)-I)*R,M.lerp(new P(g.min.x+Math.min(15,(g.max.x-g.min.x)/2),p.max.y*.55,g.min.z),R)),{mat:M.clone().addScaledVector(m,I),dich:M}}function r0(i,e,t){i.setPixelRatio(1),i.setSize(e,t,!1);let n=new xn(e,t,{type:ti,samples:4});n.depthTexture=new Mi(e,t,wn);let s=new xn(e>>1,t>>1),r=new xn(e>>1,t>>1),o=new yi,a=new bi(-1,1,1,-1,0,1),c=new vt(new $s(2,2));o.add(c);let l=new bn({vertexShader:df,depthTest:!1,uniforms:{d:{value:n.depthTexture},iP:{value:new rt},P:{value:new rt},px:{value:new ye(1/e,1/t)}},fragmentShader:`varying vec2 v;uniform sampler2D d;uniform mat4 iP,P;uniform vec2 px;
 vec3 vp(vec2 u){float z=texture2D(d,u).r;vec4 q=iP*vec4(vec3(u,z)*2.-1.,1.);return q.xyz/q.w;}
 void main(){float z=texture2D(d,v).r;if(z>.99999){gl_FragColor=vec4(1.);return;}vec3 p=vp(v);vec3 dx1=vp(v+vec2(px.x,0.))-p,dx2=p-vp(v-vec2(px.x,0.)),dy1=vp(v+vec2(0.,px.y))-p,dy2=p-vp(v-vec2(0.,px.y));vec3 dx=abs(dx1.z)<abs(dx2.z)?dx1:dx2,dy=abs(dy1.z)<abs(dy2.z)?dy1:dy2;vec3 n=normalize(cross(dx,dy));
 float r0=fract(52.9829189*fract(dot(gl_FragCoord.xy,vec2(.06711056,.00583715))))*6.2831;float o=0.;const float R=2.6;float sc=R*P[1][1]*.5/-p.z;
 for(int i=0;i<11;i++){float a=(float(i)+.5)/11.;float g=r0+float(i)*2.39996;vec2 u=v+vec2(cos(g)*px.x/px.y,sin(g))*sc*sqrt(a);vec3 q=vp(u)-p;float l=length(q);o+=max(dot(q,n)/(l+.001)-.06,0.)*smoothstep(R*1.6,0.,l);}
 gl_FragColor=vec4(vec3(clamp(1.-o/11.*2.1,0.,1.)),1.);}`}),h=new bn({vertexShader:df,depthTest:!1,uniforms:{a:{value:s.texture},px:{value:new ye(2/e,2/t)}},fragmentShader:"varying vec2 v;uniform sampler2D a;uniform vec2 px;void main(){float s=0.;for(int i=-2;i<2;i++)for(int j=-2;j<2;j++)s+=texture2D(a,v+(vec2(i,j)+.5)*px).r;gl_FragColor=vec4(vec3(s/16.),1.);}"}),f=new bn({vertexShader:df,depthTest:!1,uniforms:{c:{value:n.texture},a:{value:r.texture},mo:{value:1},mua:{value:0},t:{value:0},tl:{value:e/t},px:{value:new ye(1/e,1/t)}},fragmentShader:`varying vec2 v;uniform sampler2D c,a;uniform float mo,mua,t,tl;uniform vec2 px;
 float hs(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
 float giot(vec2 u,float n,float v){u.x+=u.y*.07;u*=vec2(n,n*.09);float c=floor(u.x);u.y+=t*v+hs(vec2(c,n))*17.;vec2 i=vec2(c,floor(u.y)),f=fract(u);float k=hs(i+n);return step(.45,k)*smoothstep(.16,.0,abs(f.x-.2-.6*hs(i.yx+n)))*smoothstep(.0,.55,f.y)*smoothstep(1.,.8,f.y);}
 vec3 aces(vec3 x){x*=.62;return clamp((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0.,1.);}
 void main(){vec3 k=texture2D(c,v).rgb;vec3 lx=min(k,vec3(4.)),lc=(min(texture2D(c,v+vec2(px.x,0.)).rgb,vec3(4.))+min(texture2D(c,v-vec2(px.x,0.)).rgb,vec3(4.))+min(texture2D(c,v+vec2(0.,px.y)).rgb,vec3(4.))+min(texture2D(c,v-vec2(0.,px.y)).rgb,vec3(4.)))*.25;k=max(k*.6,min(k*1.5,k+(lx-lc)*.42));k*=mix(1.,texture2D(a,v).r,.8)*.92;k*=vec3(1.035,1.,.955);k=aces(k*1.35);float l=dot(k,vec3(.3,.59,.11));k=mix(vec3(l),k,1.16);k=pow(k,vec3(1./2.2));k=mix(k,k*k*(3.-2.*k),.22);if(mua>0.){vec2 w=vec2(v.x*tl,v.y);float g=giot(w,58.,5.5)*.30+giot(w+3.1,105.,7.5)*.24;k=mix(k,vec3(.70,.74,.78),(g+.09)*mua);}vec2 q=v-.5;k*=1.-dot(q,q)*.22;gl_FragColor=vec4(k*mo,1.);}`}),u=new pn(s0,e/t,.8,4e3),d=(p,_)=>{c.material=p,i.setRenderTarget(_),i.render(o,a)};return(p,_,g,m,v)=>{u.far=Math.max(2600,1600*Math.max(1,p.s.fog.near/300)+_.mat.distanceTo(_.dich)*1.2),u.near=Math.max(.8,_.mat.distanceTo(_.dich)*.08),u.position.copy(_.mat),u.lookAt(_.dich),u.updateProjectionMatrix(),u.updateMatrixWorld(),i.setRenderTarget(n),i.render(p.s,u),i.shadowMap.autoUpdate=!1,l.uniforms.iP.value.copy(u.projectionMatrixInverse),l.uniforms.P.value.copy(u.projectionMatrix),d(l,s),d(h,r),f.uniforms.mo.value=Lt(g),f.uniforms.mua.value=m,f.uniforms.t.value=v,d(f,null),i.shadowMap.autoUpdate=!0}}var Ke={TRON:0,TON:1,MAI:2,KINH:3,SAN:4,CUON:5,NHUA:6,PIN:7,CO:8,MAI_SANG:9,RAO:10},o0=[15329248,14672868,13883610,15130575,12831695,15790058],v1=[9279389,5205384,10134944,7635082,11773325],a0=[2056094,11680302,2062933,14256671,2832968,2788e3],y1=[9413552,6260390,11843766,10115914,7049094,12830404],c0=[8668730,4481404,5207138,11054253,11040842,5922918,9132620,4084328,12764352],M1=10263188,ho=3493994,ih=5989225,uo=15658730,S1=2303787,sh=5593179,rh=14211282,pf=11907238,mf=6124608,Oa=["NHÀ MÁY SỐ 1","KHO VẬN A2","XƯỞNG CƠ KHÍ","KHO LẠNH","NHÀ MÁY BAO BÌ","XƯỞNG GỖ","NHÀ MÁY NHỰA","TRUNG TÂM KHO","XƯỞNG MAY","LẮP RÁP ĐIỆN TỬ","VẬT LIỆU XÂY DỰNG","THỰC PHẨM"];function gf(){let i=[],e=[],t=[],n=new ot,s=0,r=0,o=1,a=(f,u,...d)=>{n.setHex(u);for(let p=1;p+1<d.length;p++)for(let _ of[d[0],d[p],d[p+1]])i.push(s+o*_[0],_[1],r+o*_[2]),e.push(n.r,n.g,n.b),t.push(f)};return{hop:(f,u,d,p,_,g,m,v,M=Ke.TRON,y=u)=>{a(f,u,[d,p,_],[d,p,v],[d,m,v],[d,m,_]),a(f,u,[g,p,v],[g,p,_],[g,m,_],[g,m,v]),a(f,u,[g,p,_],[d,p,_],[d,m,_],[g,m,_]),a(f,u,[d,p,v],[g,p,v],[g,m,v],[d,m,v]),a(M,y,[d,m,_],[d,m,v],[g,m,v],[g,m,_])},phang:(f,u,d,p,_,g,m)=>a(f,u,[d,m,p],[d,m,g],[_,m,g],[_,m,p]),mat:a,tru:(f,u,d,p,_,g,m=0,v=10,M=p)=>{let y=(A,S)=>[u+S*Math.cos(A*2*Math.PI/v),d-S*Math.sin(A*2*Math.PI/v)];for(let A=0;A<v;A++){let S=y(A,p),x=y(A+1,p),b=y(A,M),I=y(A+1,M);a(Ke.TRON,f,[S[0],_,S[1]],[x[0],_,x[1]],[I[0],g,I[1]],[b[0],g,b[1]]),a(Ke.TRON,f,[b[0],g,b[1]],[I[0],g,I[1]],[u,g+m,d])}},datGoc(f,u,d=1){s=f,r=u,o=d},raNgoai:(f,u)=>[s+o*f,r+o*u,o],luoi(){let f=new Zt;return f.setAttribute("position",new yt(i,3)),f.setAttribute("color",new yt(e,3)),f.setAttribute("kieu",new yt(t,1)),f.computeVertexNormals(),f}}}function xf(i,e){let t=new Ln({vertexColors:!0,roughness:.82});return t.onBeforeCompile=n=>{n.uniforms.y0={value:i},n.vertexShader=n.vertexShader.replace("#include <common>",`#include <common>
attribute float kieu;varying float vK;varying vec3 vP;varying vec3 vNg;`).replace("#include <begin_vertex>",`#include <begin_vertex>
vP=position;vK=kieu;vNg=normal;`),n.fragmentShader=n.fragmentShader.replace("#include <common>",ao+`
#include <common>
varying float vK;varying vec3 vP;varying vec3 vNg;uniform float y0;
float tR,tM;vec3 tN;
float soc(float u,float p,float a,float b){float r=fract(u/p);return smoothstep(0.,a,r)-smoothstep(b,b+a,r);}
float vach(float u,float p,float w,float f){float r=abs(fract(u/p+.5)-.5)*p;return (1.-smoothstep(w,w+max(f,.004),r))*min(1.,w*3./max(f,.0001));}`).replace("#include <color_fragment>",`#include <color_fragment>
{int k=int(vK+.5);vec3 n=normalize(vNg);vec2 t=abs(n.y)>.995?vec2(1.,0.):normalize(vec2(-n.z,n.x));
float u=dot(vP.xz,t),y=vP.y-y0,f=fwidth(u),fy=fwidth(y);vec3 c=diffuseColor.rgb;tR=.82;tM=0.;tN=vec3(0.);
if(k==1||k==2||k==9){float p=k==1?.3:.42,mo=1.-smoothstep(.12,.36,f/p),r=fract(u/p);
 c*=1.+(soc(u,p,.16,.42)-.45)*.16*mo;tN=vec3(t.x,0.,t.y)*((step(.42,r)-step(.58,r))-(1.-step(.16,r)))*.55*mo;
 float tam=h21(vec2(floor(u/1.08),k==1?floor(y/7.):0.));c*=.965+.07*tam;tR=k==1?.55:.5;tM=.12;
 if(k==1){c*=mix(1.,.80,smoothstep(.52,.86,fbm(vec2(u*1.1,y*.10+3.)))*smoothstep(12.,0.,y)*.8);c*=mix(.80,1.,smoothstep(.9,2.6,y+fbm(vec2(u*.7,1.))*.8));}
 else{float d=dot(vP.xz,vec2(t.y,-t.x));c*=1.-.16*vach(d,11.8,.05,fwidth(d));c*=mix(.80,1.08,fbm(vec2(u*.5,d*.06)));c=mix(c,vec3(.42,.36,.30)*c*2.,smoothstep(.62,.85,fbm(vP.xz*.09))*.28);
  if(k==9){float s=step(.5,fract(u/9.))*step(fract(u/9.),.62);s*=smoothstep(.10,.12,fract(d/11.8))*smoothstep(.92,.9,fract(d/11.8));c=mix(c,vec3(.72,.80,.82),s*.8);}}}
else if(k==3){vec2 o=vec2(u/1.45,y/1.8),i=floor(o);float kh=max(vach(u,1.45,.035,f),vach(y,1.8,.035,fy));float h=h21(i);
 c=mix(c*(.55+.7*h),vec3(.60,.60,.56),step(.80,h)*.55);tR=.10+.12*h;tM=.55;c=mix(c,vec3(.72,.74,.75),kh);tR=mix(tR,.5,kh);tM=mix(tM,.1,kh);
 tN=vec3(h21(i+3.)-.5,h21(i+7.)-.5,h21(i+9.)-.5)*.035;}
else if(k==4){vec2 g=vP.xz;c*=mix(.80,1.12,fbm(g*.16))*mix(.93,1.05,vn(g*2.3));float j=max(vach(g.x,5.,.035,fwidth(g.x)),vach(g.y,5.,.035,fwidth(g.y)));c*=1.-.32*j;c*=mix(1.,.72,smoothstep(.60,.82,fbm(g*.42+11.)));tR=.9;}
else if(k==5){float mo=1.-smoothstep(.25,.6,fy/.2);c*=1.-.22*mo*step(.8,fract(y/.2));tR=.5;tM=.2;}
else if(k==6){vec2 g=vP.xz;c*=mix(.74,1.16,fbm(g*.11))*mix(.90,1.08,vn(g*5.));c=mix(c,vec3(.33,.31,.28),smoothstep(.55,.85,fbm(g*.05+5.))*.22);tR=.88;}
else if(k==7){float d=dot(vP.xz,vec2(t.y,-t.x));float g=max(vach(u,1.05,.03,f),vach(d,1.9,.03,fwidth(d)));c=mix(c*(.8+.4*h21(floor(vec2(u/1.05,d/1.9)))),vec3(.55,.58,.60),g);tR=.18;tM=.35;}
else if(k==8){vec2 g=vP.xz;c*=mix(.68,1.25,fbm(g*.22))*mix(.80,1.16,vn(g*3.1));tR=.96;}
else if(k==10){c*=1.-.14*vach(u,3.2,.14,f);c*=mix(1.,.72,smoothstep(.45,.8,fbm(vec2(u*.8,y*.5)))*.8)*mix(.75,1.,smoothstep(0.,.5,y));}
else{c*=mix(.92,1.05,fbm(vP.xz*.5+y*.4));}
if(k!=4&&k!=6&&k!=8&&abs(n.y)<.5)c*=mix(.72,1.,smoothstep(-.1,1.1,y));
diffuseColor.rgb=c;}`).replace("#include <roughnessmap_fragment>",`#include <roughnessmap_fragment>
roughnessFactor=tR;`).replace("#include <metalnessmap_fragment>",`#include <metalnessmap_fragment>
metalnessFactor=tM;`).replace("#include <normal_fragment_maps>",`#include <normal_fragment_maps>
normal=normalize(normal+(viewMatrix*vec4(tN,0.)).xyz);`),e?.(n)},t.customProgramCacheKey=()=>"lanCan"+!!e,t}function l0(){let i=document.createElement("canvas");i.width=1024,i.height=128*Oa.length;let e=i.getContext("2d");e.font="800 92px 'Segoe UI', Inter, Arial, sans-serif",e.textBaseline="middle",e.fillStyle="#fff";let t=Oa.map((c,l)=>{let h=Math.min(1e3,e.measureText(c).width);return e.fillText(c,8,128*l+66,1e3),(h+16)/1024}),n=new qo(i);n.colorSpace=Yt,n.anisotropy=8;let s=[],r=[],o=[],a=new ot;return{so:Oa.length,ve(c,l,h,f,u,d,p){let _=p*8*t[l],g=1-l/Oa.length,m=1-(l+1)/Oa.length,v=(M,y)=>{let[A,S]=c.raNgoai(f,M);return[A,y,S]};a.setHex(h);for(let[M,y,A,S]of[[d,u,0,m],[d+_,u,t[l],m],[d+_,u+p,t[l],g],[d,u,0,m],[d+_,u+p,t[l],g],[d,u+p,0,g]])s.push(...v(M,y)),r.push(A,S),o.push(a.r,a.g,a.b);return _},luoi(){let c=new Zt;return c.setAttribute("position",new yt(s,3)),c.setAttribute("uv",new yt(r,2)),c.setAttribute("color",new yt(o,3)),c.computeVertexNormals(),new vt(c,new Ln({map:n,vertexColors:!0,alphaTest:.35,alphaToCoverage:!0,side:cn,roughness:.5}))}}}function h0(i,e,t,n){let{hop:s,mat:r,tru:o}=i,a=m=>m[Math.floor(t()*m.length)],c=(m,v,M,y,A,S,x,b)=>{let I=Math.max(1,Math.floor((y-M)/x)),R=(y-M-I*x)/2,L=.07;for(let B=0;B<I;B++){let U=M+R+(B+.5)*x-b/2;m?(s(Ke.TRON,uo,v-L,A-.12,U-.12,v+L,A+S+.12,U+b+.12),s(Ke.KINH,ho,v-L*1.8,A,U,v+L*1.8,A+S,U+b)):(s(Ke.TRON,uo,U-.12,A-.12,v-L,U+b+.12,A+S+.12,v+L),s(Ke.KINH,ho,U,A,v-L*1.8,U+b,A+S,v+L*1.8))}},l=(m,v,M,y,A,S,x)=>{let b=x==="x",I=b?M:v,R=b?A:y,L=b?v:M,B=b?y:A,U=R-I,G=U>40?2:1,W=U/G,Q=W/2*.12,k=.45,J=t()<.6?Ke.MAI_SANG:Ke.MAI,j=t()<.45,re=t()<.22,Z=(Re,V,ue)=>b?[ue,V,Re]:[Re,V,ue],he=(Re,V,...ue)=>r(Re,V,...b?ue.reverse():ue);for(let Re=0;Re<G;Re++){let V=I+Re*W-(Re===0?k:0),ue=I+(Re+1)*W+(Re===G-1?k:0),we=I+(Re+.5)*W,pe=n+S+.06,_e=ge=>pe+Q*(1-Math.abs(ge-we)/(W/2));he(J,m,Z(V,pe,L-k),Z(V,pe,B+k),Z(we,pe+Q,B+k),Z(we,pe+Q,L-k)),he(J,m,Z(ue,pe,B+k),Z(ue,pe,L-k),Z(we,pe+Q,L-k),Z(we,pe+Q,B+k));for(let[ge,wt]of[[L-k,1],[B+k,-1]]){let Ve=[Z(V,pe-.25,ge),Z(ue,pe-.25,ge),Z(ue,pe,ge),Z(we,pe+Q,ge),Z(V,pe,ge)];he(Ke.TON,14146267,...wt>0?Ve.reverse():Ve)}if(j){let ge=[Z(we-1.1,0,L+4),Z(we+1.1,0,B-4)];s(Ke.CUON,13225422,Math.min(ge[0][0],ge[1][0]),pe+Q-.3,Math.min(ge[0][2],ge[1][2]),Math.max(ge[0][0],ge[1][0]),pe+Q+1,Math.max(ge[0][2],ge[1][2]),Ke.MAI,m)}else for(let ge=L+6;ge<B-4;ge+=9.5)for(let wt of[-.22,.22]){let Ve=Z(we+wt*W,0,ge),$e=_e(we+wt*W);o(13028301,Ve[0],Ve[2],.28,$e-.1,$e+.4,0,8),o(14277853,Ve[0],Ve[2],.46,$e+.4,$e+.85,.22,8,.4)}if(re)for(let[ge,wt]of[[.14,.42],[.58,.86]]){let Ve=V+(ue-V)*ge,$e=V+(ue-V)*wt;he(Ke.PIN,1451594,Z(Ve,_e(Ve)+.18,L+5),Z(Ve,_e(Ve)+.18,B-5),Z($e,_e($e)+.18,B-5),Z($e,_e($e)+.18,L+5))}}for(let Re of[I-k,R+k]){let V=[Z(Re-.13,0,L-k),Z(Re+.13,0,B+k)];s(Ke.TRON,14672611,Math.min(V[0][0],V[1][0]),n+S-.2,Math.min(V[0][2],V[1][2]),Math.max(V[0][0],V[1][0]),n+S+.1,Math.max(V[0][2],V[1][2]));let ue=Re<I?I-.1:R+.1;for(let we=L+.4;we<B;we+=12){let pe=Z(ue,0,we);s(Ke.TRON,13225423,pe[0]-.09,n,pe[2]-.09,pe[0]+.09,n+S,pe[2]+.09)}}},h=(m,v,M,y,A)=>{s(Ke.TRON,ih,m-.1,n,v-M/2-.2,m+.1,n+y+.25,v+M/2+.2),s(Ke.CUON,12173250,m-.16,n,v-M/2,m+.1,n+y,v+M/2),A!==void 0&&s(Ke.TRON,A,m-2.2,n+y+.45,v-M/2-.6,m,n+y+.68,v+M/2+.6)},f=(m,v,M)=>{s(Ke.TON,M,m-12.4,n+1.25,v-1.22,m,n+3.95,v+1.22),s(Ke.TRON,S1,m-12.2,n+.95,v-.5,m-.2,n+1.25,v+.5);let y=t()<.75;if(y){let A=a([15263972,10957354,2907026,15263972]);s(Ke.TRON,A,m-15.2,n+.75,v-1.2,m-13.1,n+2.1,v+1.2),s(Ke.TRON,A,m-14.9,n+2.1,v-1.15,m-13.1,n+3.3,v+1.15),s(Ke.KINH,1911349,m-15.02,n+2.12,v-1.05,m-14.4,n+2.95,v+1.18)}for(let A of[m-1.6,m-2.9,...y?[m-11.6,m-14.4]:[]])for(let S of[-1.1,.8])s(Ke.TRON,1513755,A-.5,n,v+S,A+.5,n+1,v+S+.3)};return{xuong:(m,v,M,y,A,{cong:S=2,kho:x=!1,truoc:b=!0}={})=>{let I=a(o0),R=a(v1),L=a(a0),B=a(y1),U=M-m>y-v?"x":"z";s(Ke.TRON,M1,m,n,v,M,n+1.1,y);let G=t(),W=G<.5?A*.62:A-1.4;s(Ke.TON,I,m,n+1.1,v,M,n+W,y),s(Ke.TON,R,m,n+W,v,M,n+A,y),l(B,m,v,M,y,A,U);let Q=A+(U==="x"?Math.min(4,(y-v)/(y-v>40?4:2)*.12):0)+1;if(b){s(Ke.TON,I,m-.35,n+A-2.2,v-.3,m+.25,n+Q,y+.3),s(Ke.TRON,L,m-.42,n+Q-.45,v-.38,m+.32,n+Q,y+.38);let J=Math.min(1.7,(y-v)/13);e.ve(i,Math.floor(t()*e.so),L,m-.45,n+A-1.9+(Q-A)*.35,v+2.2,J)}let k=n+A*.6;for(let J of[v,y])c(!1,J,m+2,M-2,n+2,1.4,7.5,3.4);for(let J of[v,y])s(Ke.CUON,11186870,m+3,k,J-.05,M-3,k+.9,J+.05);if(c(!0,M,v+2,y-2,n+2,1.4,7.5,3.4),x){let J=Math.max(2,Math.floor((y-v-6)/5.4));s(Ke.TRON,L,m-3,n+4.9,v+2.5,m,n+5.15,y-2.5);for(let j=0;j<J;j++){let re=v+3+(j+.5)*(y-v-6)/J;h(m,re,3.2,4.2),t()<.45&&f(m-.7,re,a(c0))}}else{for(let J=0;J<S;J++)h(m,v+(J+.5)*(y-v)/S,4.4,4.8,L);b&&c(!0,m,v+1,y-1,n+6,1.1,6,2.6)}return{tuong:I,nhan:L}},vanPhong:(m,v,M,y,A,{kieu:S=t(),nhan:x=a(a0),ten:b=!0}={})=>{let R=A*3.6,L=a(o0);s(Ke.TRON,L,m,n,v,M,n+R+.9,y,Ke.SAN,11119529);let B=.14;if(S<.35){s(Ke.KINH,ho,m-B,n+.5,v+1.2,m+.1,n+R-.1,y-1.2);for(let k=1;k<A;k++)s(Ke.TRON,uo,m-B-.1,n+k*3.6-.18,v+1,m,n+k*3.6+.18,y-1);for(let k=0;k<A;k++)for(let J of[v,y])c(!1,J,m+1,M-1,n+k*3.6+1,1.7,3.8,2.4)}else if(S<.7)for(let k=0;k<A;k++)s(Ke.KINH,ho,m-B,n+k*3.6+1,v-B,M+B,n+k*3.6+2.75,y+B),s(Ke.TRON,uo,m-.4,n+k*3.6+2.85,v-.4,M+.4,n+k*3.6+3.05,y+.4);else for(let k=0;k<A;k++){c(!0,m,v+.6,y-.6,n+k*3.6+1,1.75,3.3,2),c(!0,M,v+.6,y-.6,n+k*3.6+1,1.75,3.3,2);for(let J of[v,y])c(!1,J,m+.6,M-.6,n+k*3.6+1,1.75,3.3,2)}s(Ke.TRON,x,m-.2,n+R+.5,v-.2,M+.2,n+R+.95,y+.2,Ke.SAN,11119529);let U=(v+y)/2;s(Ke.KINH,ho,m-.25,n,U-2.2,m+.1,n+3,U+2.2),s(Ke.TRON,uo,m-3,n+3.1,U-3.4,m,n+3.4,U+3.4);for(let k of[-3.1,3.1])s(Ke.TRON,uo,m-2.8,n,U+k-.15,m-2.5,n+3.1,U+k+.15);let G=M-m,W=y-v,Q=n+R+.95;for(let k=0;k<Math.min(8,G*W/90);k++){let J=m+1.5+t()*(G-4.5),j=v+1.5+t()*(W-4.5);s(Ke.CUON,12896457,J,Q-.3,j,J+1.8,Q+1.1,j+1.3)}for(let k of[0,2])o(13883610,M-2,y-2-k,.75,Q-.3,Q+1.7,.3,12);b&&W>16&&e.ve(i,Math.floor(t()*e.so),16777215,m-.22,n+R-.9,v+1.6,1.15)},bon:(m,v,M,y)=>{o(14804196,m,v,M,n,n+y,M*.2,24);for(let A of[.33,.66,.99])o(12172992,m,v,M+.06,n+y*A-.12,n+y*A,0,24);s(Ke.TRON,ih,m-M-.5,n,v-.3,m-M,n+y+1,v+.3)},thungHang:(m,v,M,y)=>{for(let A=0;A<M;A++)s(Ke.TON,a(c0),m,n+A*2.6,v,m+(y?12.2:2.44),n+A*2.6+2.56,v+(y?2.44:12.2),Ke.TON)},xeThung:f,rao:(m,v,M)=>{for(let S of[.1,v-.3])s(Ke.RAO,14276042,0,n,S,m,n+2,S+.2);s(Ke.RAO,14276042,m-.3,n,0,m-.1,n+2,v);for(let[S,x]of[[0,M-4.5],[M+4.5,v]]){s(Ke.TRON,13683647,0,n,S,.22,n+.6,x);for(let b of[.9,1.75])s(Ke.TRON,ih,.08,n+b,S,.14,n+b+.06,x);for(let b=S+.4;b<x;b+=.4)s(Ke.TRON,ih,.095,n+.6,b,.125,n+1.9,b+.03);for(let b=S;b<=x+.01;b+=(x-S)/Math.max(1,Math.round((x-S)/4)))s(Ke.TRON,15131094,-.08,n,b-.2,.32,n+2.15,b+.2)}for(let S of[M-4.5,M+4.5])s(Ke.TRON,15131094,-.35,n,S-.4,.5,n+2.9,S+.4);s(Ke.TRON,14277852,.05,n+.1,M-4.5+.4,.15,n+1.6,M-1.5);let A=M+4.5+.8;s(Ke.TRON,15723747,1.4,n,A,4.4,n+2.8,A+3),s(Ke.KINH,ho,1.34,n+1,A-.06,4.46,n+2.1,A+2.2),s(Ke.TRON,13223096,1,n+2.8,A-.4,4.8,n+3,A+3.4)},chon:a}}var u0=2048,sr=62;function b1({nen:i,lo:e},t,n){let s=i.min.x-40,r=Math.max(i.max.x+31,e[2]+12),o=330+Math.max(i.max.x-i.min.x,i.max.z-i.min.z)/2,a=[],c=[r],l=[],h=(x,b)=>{let I=[];for(let R=x,L=0;Math.abs(R-t.z)<o;L++){let B=50+n()*34;I.push(b>0?[R,R+B]:[R-B,R]),R+=b*B,L%2===0&&l.push(R+b*9),R+=b*(L%2===0?18:1.5)}return I},f=h(e[3]+28,1),u=h(e[1]-28,-1),d=e[1]-26.5,p=e[3]+26.5,_=Math.max(1,Math.round((p-d)/66)),g=Array.from({length:_},(x,b)=>[qe(d,p,b/_)+.75,qe(d,p,(b+1)/_)-.75]),m=(x,b,I)=>I.forEach(([R,L])=>a.push([x,R,x+sr,L,b])),v=s+13,M=r-9,y=Math.max(1,Math.round((M-v)/66)),A=(M-v)/y;for(let x=0;x<y;x++)for(let[b,I]of[...f,...u])a.push([v+x*A,b,v+(x+1)*A-(x<y-1?1.5:0),I,x===y-1&&y>1?-1:1]);let S=[...f,...g,...u];for(let x=r+9;x<t.x+o;)m(x,1,S),x+=sr+1.5,m(x,-1,S),x+=sr+9,c.push(x),x+=9;for(let x=s-13;x>t.x-o;)m(x-sr,-1,S),x-=sr+1.5,m(x-sr,1,S),x-=sr+9,c.push(x),x-=9;return{lots:a,doc:c,ngang:l,xd:s,x0:t.x-o-140,x1:t.x+o+140,z0:t.z-o-120,z1:t.z+o+120}}function T1(i,e){let{L:t,nen:n,hop:s,lo:r}=i,o=[];for(let h=0;h<=90;h++){let f=qe(t.dau,t.cuoi,h/90),{mat:u}=nh({...i,datNang(){}},f,e),d=f>27+t.d?r[0]:n.min.x-8,p=[];for(let _ of[0,.25,.5,.75,1]){let g=qe(d,n.max.x+5,_),m=qe(n.min.z-5,n.max.z+5,_);p.push([g,n.min.z-5],[g,n.max.z+5],[d,m],[n.max.x+5,m])}o.push([u,p.flatMap(([_,g])=>[new P(_,0,g),new P(_,s.max.y,g)])])}let a=new Sn,c=new as,l=new P;return([h,f,u,d],p,_=48)=>(a.min.set(h,-1,f),a.max.set(u,p,d),o.some(([g,m])=>a.distanceToPoint(g)<_?!0:m.some(v=>(c.origin.copy(g),c.direction.subVectors(v,g).normalize(),c.intersectBox(a,l)&&l.distanceTo(g)<v.distanceTo(g)))))}function f0(i,e,t,n,s,r){let o=20261,a=()=>(o=o*16807%2147483647)/2147483647,c=T1(t,r),l=gf(),h=gf(),f=l0(),u=s+.12,d=b1(t,n,a),p=h0(l,f,a,u),_=[],g=[],m=0,v=([Z,he,Re,V])=>Math.hypot((Z+Re)/2-n.x,(he+V)/2-n.z);d.lots.sort((Z,he)=>v(Z)-v(he));for(let[Z,he,Re,V,ue]of d.lots){let we=Re-Z,pe=V-he,_e=[Z+6,he+5,Re-6,V-5],ge=7.5+a()*3.5;c(_e,u+ge+4)&&(ge=5.4),ge<6&&c(_e,u+ge+3)&&(ge=0);let wt=!ge&&c(_e,u+3,30);if(wt&&c(_e,u+1.7,14))continue;m++;let Ve=[ue>0?Z:Re,ue>0?he:V,ue];l.datGoc(...Ve),h.datGoc(...Ve);let $e=pe*(.3+a()*.4),dt=a()<.4;h.phang(dt?Ke.NHUA:Ke.SAN,dt?6974830:11644840,0,0,we,pe,u);for(let[Be,ie]of[[.4,$e-5.5],[$e+9,pe-.5]])ie>Be&&h.phang(Ke.CO,mf,.4,Be,3.6,ie,u+.04);h.phang(Ke.CO,mf,we-3,.5,we-.4,pe-.5,u+.04),h.phang(Ke.SAN,pf,-3.4,-1,-.6,$e-5.5,u),h.phang(Ke.SAN,pf,-3.4,$e+5.5,-.6,pe+1,u),h.phang(Ke.NHUA,sh,-7.2,$e-5.5,.3,$e+5.5,u+.015),p.rao(we,pe,$e);let le=Math.hypot((Z+Re)/2-n.x,(he+V)/2-n.z)<210,Ae=(Be,ie,ze)=>{for(let Ue=0;Ue<=ze;Ue++)h.phang(Ke.TRON,15000798,Be,ie+Ue*2.6-.05,Be+5,ie+Ue*2.6+.05,u+.05);if(le){for(let Ue=0;Ue<ze;Ue++)if(a()<.5&&_.length<130){let[it,F,bt]=l.raNgoai(Be+2.5,ie+(Ue+.5)*2.6);_.push(new rt().makeRotationY(bt>0==a()<.7?Math.PI:0).setPosition(it,u+.02,F))}}},Te=a(),Ne=we-4.5,Se=4.5;if(ge)if(Te<.42){let Be=$e<pe/2?[pe-Se-Math.min(26,pe*.45),pe-Se]:[Se,Se+Math.min(26,pe*.45)];p.xuong(21,Se,Ne,pe-Se,ge,{cong:3}),p.vanPhong(11.5,Be[0],21,Be[1],ge>7.4?2:1),Ae(5,Be[0],Math.floor((Be[1]-Be[0])/2.6))}else if(Te<.68)p.xuong(25,Se,Ne,pe-Se,ge,{kho:!0}),$e>pe/2+6&&Ae(5,2,5);else if(Te<.84&&ge>6)p.vanPhong(16,Se+2,we*.62,pe-Se-2,ge>9.4?3:2,{kieu:a()}),p.xuong(we*.62+2,Se,Ne,pe-Se,6.5,{truoc:!1,cong:0}),Ae(5,$e>pe/2?5:$e+11,Math.floor(Math.min(pe-$e-14,26)/2.6));else{let Be=pe*(.46+a()*.08);p.xuong(18,Se,Ne,Be-3,ge,{cong:1}),p.xuong(26,Be+3,Ne,pe-Se,ge*.9,{cong:2});for(let ie of[9,16.5])p.bon(ie,$e>pe/2?8:pe-8,2.8,Math.min(8,ge))}else if(Te<.5&&!wt)for(let Be=20;Be<we-17;Be+=15)for(let ie=6;ie<pe-9;ie+=a()<.2?6:2.7)p.thungHang(Be,ie,1,!0);else for(let Be=9;Be<we-12;Be+=17)Ae(Be,5,Math.floor((pe-10)/2.6))}for(let Z of[l,h])Z.datGoc(0,0);let M=s+.05,{xd:y}=d,A=(Z,he,Re)=>Z.some(V=>Math.abs(V-he)<Re),S=(Z,he,Re)=>{Math.hypot(Z-n.x,he-n.z)>420||c([Z-.5,he-.5,Z+.5,he+.5],u+8.6,26)||(l.hop(Ke.TRON,10199718,Z-.07,u,he-.07,Z+.07,u+8.5,he+.07),l.hop(Ke.TRON,10199718,Math.min(Z,Z+Re),u+8.4,he-.05,Math.max(Z,Z+Re),u+8.5,he+.05),l.hop(Ke.TRON,15329764,Z+Re*.98-.35,u+8.3,he-.14,Z+Re*.98+.35,u+8.42,he+.14))},x=(Z,he)=>{h.phang(Ke.NHUA,sh,Z-he,d.z0-400,Z+he,d.z1+400,M);for(let V of he>5?[-he+.4,he-.6]:[])h.phang(Ke.TRON,rh,Z+V,d.z0-400,Z+V+.2,d.z1+400,M+.025);for(let V=d.z0-300;V<d.z1+300;V+=7.5)A(d.ngang,V+1.5,8)||h.phang(Ke.TRON,rh,Z-.08,V,Z+.08,V+3,M+.025);let Re=(V,ue)=>A(d.ngang,V,9)||Z===y&&ue>0&&V>t.lo[1]-6&&V<t.lo[3]+6;for(let V=d.z0+60;V<d.z1-60;V+=36)for(let ue of[-1,1])Re(V,ue)||S(Z+ue*(he+.9),V,-ue*2)};x(y,6);for(let Z of d.doc)x(Z,4);for(let[Z,he,Re]of[[y,2.9,7],[d.doc[0],2,3],...d.doc.slice(1,4).map(V=>[V,2,2])])for(let V of[-1,1])for(let ue=0;ue<Re;ue++)g.push([Z-V*he,(ue+a()*.7)/Re*700,9+a()*3,V]);for(let Z of d.ngang){h.phang(Ke.NHUA,sh,d.x0,Z-4,d.x1,Z+4,M+.005);for(let he=d.x0;he<d.x1;he+=7.5)A([y,...d.doc],he+1.5,9)||h.phang(Ke.TRON,rh,he,Z-.08,he+3,Z+.08,M+.03)}let b=l.luoi(),I=new vt(b,xf(u));I.receiveShadow=!0;let R=f.luoi(),L=330+Math.max(t.nen.max.x-t.nen.min.x,t.nen.max.z-t.nen.min.z)/2+60,B=new xn(u0,u0,{depthBuffer:!1}),U={bongLc:{value:B.texture},ovLc:{value:new P(n.x,n.z,L)},damLc:{value:.6}},G=new yi,W=new bi(-1,1,1,-1,0,1),Q={value:new P(0,1,0)},k=new bn({side:cn,depthTest:!1,uniforms:{h:Q,ov:U.ovLc,y:{value:u}},vertexShader:"uniform vec3 h,ov;uniform float y;void main(){vec2 q=position.xz-h.xz/max(h.y,.2)*(position.y-y);gl_Position=vec4((q-ov.xy)/ov.z,0.,1.);}",fragmentShader:"void main(){gl_FragColor=vec4(1.);}"});for(let Z of[b]){let he=new vt(Z,k);he.frustumCulled=!1,G.add(he)}let J=Z=>{Object.assign(Z.uniforms,U),Z.fragmentShader=Z.fragmentShader.replace("#include <common>",`#include <common>
uniform sampler2D bongLc;uniform vec3 ovLc;uniform float damLc;`).replace("#include <roughnessmap_fragment>",`#include <roughnessmap_fragment>
diffuseColor.rgb*=1.-damLc*texture2D(bongLc,(vP.xz-ovLc.xy)/ovLc.z*.5+.5).r;`)},j=xf(u,J),re=new vt(h.luoi(),j);return re.receiveShadow=!0,re.frustumCulled=I.frustumCulled=!1,e.add(I,re,R),{so:m,xe:_,chay:g,nhanBong:J,datNang(Z,he){Q.value.copy(Z),U.damLc.value=qe(.62,.12,he),i.setRenderTarget(B),i.clear(),i.render(G,W),i.setRenderTarget(null)}}}var d0=4.3;function p0(i){let e=i.soTang,t=5.5+d0*(e-1),n=i.btct?t-14.1:e>1?2.2*(e-3):-2.6,s=i.coc?-21:-5.75,r=42+n,o=[],a=[];if(i.btct)for(let S=0;S<e;S++){let x=5.5+d0*S;o.push({thep:x,van:x+.45,do_:x+.85,thao:x+1.55}),S<e-1?a.push({lap:[x+1.6,x+3],thep:[x+2.6,x+3.8],do_:[x+3.6,x+4.9],thao:[Math.min(x+9.2,t+3.6),Math.min(x+10.4,t+4.5)]}):i.keoThep||a.push({mai:!0,lap:[x+1.1,x+2.4],thep:null,do_:[x+2.1,x+3.4],thao:[x+4.3,x+5.2]})}let c={ep:[-19.4,-6.9],dap:[-4.6,.55]},l=(S,x)=>[S+n,x+n],h=(S,x,...b)=>[S+n,x+n,...b],f={Cọc:0,Móng:[.6,4.6,1,0],"Chân cột, bu lông neo":[3.6,6.4,0,.6],Cột:i.btct?[6.5,16,4,0]:[5.8,9,0,6],"Cột phụ":i.btct?[t+.6,t+2.4,1,0]:[6.2,9.2,0,5],"Dầm cầu trục":h(9.5,12.5,0,5),"Kèo, dầm mái":i.btct?i.keoThep?[t+1.8,t+3.4,0,6]:[t+2.1,t+3.4,3,0]:h(10,13.6,0,7),Giằng:i.btct?h(17.4,18.6,0,3):h(11.8,14.6,0,2),"Xà gồ":i.btct?h(17.8,19.4,0,4):h(12.4,16.6,0,4),"Kết cấu khác":i.btct?h(17.6,19,0,3):h(12,14,0,3),Nền:i.btct?h(16.4,18.6,3,0):h(14.8,17.4,3,0),"Dốc xe":h(16,18.4,1,0),"Cầu thang":i.btct?h(16.4,18.4,1,0):h(15.6,17.8,1,0),"Tường bao":i.btct?h(18.6,20.4,1,0):h(17,19.4,1,0),"Tường ngăn":h(17,20,1,0),"Vách WC":h(17.6,20,1,0),"Panel tường":h(19.4,24,1,0),"Tôn tường":h(19.4,24,1,0),Cửa:h(22,25.8,0,"ngoai"),"Ốp mặt ngoài":h(23,27.6,0,"ngoai"),"Mái hiên":h(26.4,28.4,0,"ngoai"),"Tôn mái":i.btct?h(19,21.8,0,6):h(17,20.6,0,6),"Cửa trời":h(19.6,21,0,3),"Nóc gió":i.btct?h(20.4,22,0,4):h(19.2,21.4,0,4),"Thoát nước mái":h(24,26,0,2),"Thang lên mái":h(27.6,29,0,"ngoai"),Sân:h(27.6,30.2,2,9),"Ram dốc, tam cấp":h(28.4,29.8,0,-.4),"Cảnh quan":h(28.4,31.6,2,140),"Hàng rào, nhà bảo vệ":h(28.6,32,1,0,"ra"),xe:h(30.6,32.4,0,2),"*":h(27,29,0,3)},u=(S,x)=>x===0&&i.btct?S==="Sàn"?[t+2.6,t+4.2,3,0]:[t+1.8,t+3.2,3,0]:x===0?S==="Sàn"?h(13,15.4,3,0):h(10.6,13.2,0,4):i.btct?[...a[x-2].do_,3,0]:S==="Sàn"?h(13.6,16.6,3,0):[7.6,12.4+n,0,5,"cao"],d=i.coMua===!1?[]:[[-4.2,-2.2],...a.filter(S=>S.thep).map(S=>[S.thep[0]-.4,S.thep[1]-.2]),l(22.4,24.8)];d.length>1&&!(i.btct&&e>1)&&d.splice(1,0,i.btct?l(17.4,18.8):l(11.4,13.6));let p=S=>{let x={mua:0,may:0,uot:0};for(let[b,I]of d)x.mua=Math.max(x.mua,ft(nt(S,b,b+.35))*(1-ft(nt(S,I-.35,I)))),x.may=Math.max(x.may,ft(nt(S,b-.7,b+.1))*(1-ft(nt(S,I-.2,I+.7)))),x.uot=Math.max(x.uot,ft(nt(S,b+.1,b+.8))*(1-ft(nt(S,I+.2,I+2.2))));return x},_=w1(i,{d:n,dau:s,coc:c,cot:o,san:a,D:l,cotCuoi:t}),g=i.tienDo.tongNgay,m=[[s,1]];for(let S of[..._].sort((x,b)=>x.o[0]-b.o[0])){let x=m[m.length-1];S.o[0]>x[0]+.3&&S.a>x[1]&&m.push([S.o[0],S.a])}m.push([36+n,g]);let v=S=>{for(let x=1;x<m.length;x++){let[b,I]=m[x-1],[R,L]=m[x];if(S<=R)return I+(L-I)*Lt((S-b)/(R-b))}return g},M=[[0,s]],y=(S,x)=>M.push([M[M.length-1][0]+S,x]);i.coc&&y(16,-5.5),y(i.coc?7:6.4,0),y(6,5),y((11.6+n)*1.165,16.6+n),y(5,21+n),y(10.5,30+n),y(13.5,r);let A=M[M.length-1][0];return{troi:p,khoiCong:i.tienDo.khoiCong,d:n,dau:s,coc:c,cuoi:r,cotCuoi:t,cot:o,san:a,hien:f,hienSan:u,viec:_,tongNgay:g,ngay:v,dai:A,gio:S=>jl(S,M)}}function w1(i,{d:e,dau:t,coc:n,cot:s,san:r,D:o,cotCuoi:a}){let c=[],l=i.tienDo.viec,h=(f,u,d,p)=>{let _=l.filter(g=>d.includes(g.ma)&&(p===void 0||g.tang===0||g.tang===p));_.length&&c.push({ten:f,o:u,a:Math.min(..._.map(g=>g.a)),b:Math.max(..._.map(g=>g.b))})};return i.coc&&(h("Định vị tim, chở cọc tới",[t+.1,n.ep[0]+.6],["CB_DV"]),h(i.coc.ten,[n.ep[0],-5.6],["COC_EP","COC_LT"])),h("Đào đất móng",[-5.7,-.2],["DAO"]),i.coc&&h(i.coc.tron?"Cắt đầu cọc, đặt lồng thép":"Đập đầu cọc",[n.dap[0]-.3,n.dap[1]],["DAUCOC","LONGCOC"]),h("Bê tông móng, giằng móng",[.4,4.7],["LOT","MONG","GIANG"]),h("Lấp đất móng",[4.7,6],["LAP"]),i.btct?(s.forEach((f,u)=>h(s.length>1?`Cột bê tông tầng ${u+1}`:"Cột bê tông",[f.thep,f.thao+.95],["COT_CT","COT_BT"],u+1)),r.forEach((f,u)=>{f.mai?(h("Cốp pha dầm mái",f.lap,["DS_VK"],u+2),h(s.length>1?"Đổ bê tông dầm mái":"Dầm mái bê tông",f.do_,s.length>1?["SAN","DAM_BT"]:["DAM_BT"],u+2)):(h(`Cốp pha sàn tầng ${u+2}`,f.lap,["DS_VK"],u+2),h(`Cốt thép sàn tầng ${u+2}`,f.thep,["DS_CT"],u+2),h(`Đổ bê tông sàn tầng ${u+2}`,f.do_,["SAN"],u+2))}),i.keoThep&&h("Lắp kèo thép",[a+1.8,a+3.4],["LD_KEO"]),h("Lắp giằng, xà gồ mái",o(17.4,19.4),["LD_GIANG","LD_XG"]),h("Lợp mái, nóc gió",o(19,22),["MAI"])):(h("Lắp cột thép",[6,9],["LD_COT"]),i.soTang>1&&h("Lắp dầm sàn thép",[8,12.4+e],["LD_DAM"]),h("Lắp kèo, xà gồ",o(10.4,16.6),["LD_KEO","LD_GIANG","LD_XG"]),i.soTang>1?h("Sàn các tầng, cầu thang",o(13.6,17.4),["SAN","THANG"]):i.vanPhong&&h("Khung, sàn văn phòng",o(10.6,15.4),["COT_BT","DAM_BT","SAN","THANG"]),h("Lợp mái, nóc gió",o(17,21.4),["MAI"]),h("Lắp dàn giáo ngoài",o(17.8,20.4),["GIAO_LAP"])),h("Lắp tường bao che",o(19.6,24),["VACH"]),l.some(f=>f.ma==="MATTIEN")?h("Vách kính, mặt tiền",o(i.btct?23:22.4,27.6),["MATTIEN"]):h("Lắp cửa",o(22.4,27),["CUA"]),h("Tháo dàn giáo",o(25.2,28.8),["GIAO_THAO"]),h("Sân đường, hàng rào",o(27.8,32),["NGOAI"]),h("Hoàn thiện, nghiệm thu",o(32,36),["VESINH","CHAYTHU","BANGIAO"]),c}function m0(i){let e=new Map,t=new Map,n=i.clone();return g0(i,n,function(s,r){e.set(r,s),t.set(s,r)}),n.traverse(function(s){if(!s.isSkinnedMesh)return;let r=s,o=e.get(s),a=o.skeleton.bones;r.skeleton=o.skeleton.clone(),r.bindMatrix.copy(o.bindMatrix),r.skeleton.bones=a.map(function(c){return t.get(c)}),r.bind(r.skeleton,r.bindMatrix)}),n}function g0(i,e,t){t(i,e);for(let n=0;n<i.children.length;n++)g0(i.children[n],e.children[n],t)}var oh=class extends Fi{constructor(e){super(e),this.dracoLoader=null,this.ktx2Loader=null,this.meshoptDecoder=null,this.pluginCallbacks=[],this.register(function(t){return new Tf(t)}),this.register(function(t){return new wf(t)}),this.register(function(t){return new Af(t)}),this.register(function(t){return new Uf(t)}),this.register(function(t){return new Of(t)}),this.register(function(t){return new Ff(t)}),this.register(function(t){return new Cf(t)}),this.register(function(t){return new Rf(t)}),this.register(function(t){return new If(t)}),this.register(function(t){return new Pf(t)}),this.register(function(t){return new bf(t)}),this.register(function(t){return new Lf(t)}),this.register(function(t){return new Ef(t)}),this.register(function(t){return new Df(t)}),this.register(function(t){return new Nf(t)}),this.register(function(t){return new Mf(t)}),this.register(function(t){return new ah(t,Ut.EXT_MESHOPT_COMPRESSION)}),this.register(function(t){return new ah(t,Ut.KHR_MESHOPT_COMPRESSION)}),this.register(function(t){return new Bf(t)})}load(e,t,n,s){let r=this,o;if(this.resourcePath!=="")o=this.resourcePath;else if(this.path!==""){let l=ps.extractUrlBase(e);o=ps.resolveURL(l,this.path)}else o=ps.extractUrlBase(e);this.manager.itemStart(e);let a=function(l){s?s(l):console.error(l),r.manager.itemError(e),r.manager.itemEnd(e)},c=new Yr(this.manager);c.setPriority(this.priority),c.setCache(this.cache),c.setPath(this.path),c.setResponseType("arraybuffer"),c.setRequestHeader(this.requestHeader),c.setWithCredentials(this.withCredentials),c.load(e,function(l){try{r.parse(l,o,function(h){t(h),r.manager.itemEnd(e)},a)}catch(h){a(h)}},n,a)}setDRACOLoader(e){return this.dracoLoader=e,this}setKTX2Loader(e){return this.ktx2Loader=e,this}setMeshoptDecoder(e){return this.meshoptDecoder=e,this}register(e){return this.pluginCallbacks.indexOf(e)===-1&&this.pluginCallbacks.push(e),this}unregister(e){return this.pluginCallbacks.indexOf(e)!==-1&&this.pluginCallbacks.splice(this.pluginCallbacks.indexOf(e),1),this}parse(e,t,n,s){let r,o={},a={},c=new TextDecoder;if(typeof e=="string")r=JSON.parse(e);else if(e instanceof ArrayBuffer)if(c.decode(new Uint8Array(e,0,4))===M0){try{o[Ut.KHR_BINARY_GLTF]=new zf(e)}catch(f){s&&s(f);return}r=JSON.parse(o[Ut.KHR_BINARY_GLTF].content)}else r=JSON.parse(c.decode(e));else r=e;if(r.asset===void 0||r.asset.version[0]<2){s&&s(new Error("THREE.GLTFLoader: Unsupported asset. glTF versions >=2.0 are supported."));return}let l=new qf(r,{path:t||this.resourcePath||"",crossOrigin:this.crossOrigin,priority:this.priority,cache:this.cache,withCredentials:this.withCredentials,requestHeader:this.requestHeader,manager:this.manager,ktx2Loader:this.ktx2Loader,meshoptDecoder:this.meshoptDecoder});l.fileLoader.setRequestHeader(this.requestHeader);for(let h=0;h<this.pluginCallbacks.length;h++){let f=this.pluginCallbacks[h](l);f.name||console.error("THREE.GLTFLoader: Invalid plugin found: missing name"),a[f.name]=f,o[f.name]=!0}if(r.extensionsUsed)for(let h=0;h<r.extensionsUsed.length;++h){let f=r.extensionsUsed[h],u=r.extensionsRequired||[];switch(f){case Ut.KHR_MATERIALS_UNLIT:o[f]=new Sf;break;case Ut.KHR_DRACO_MESH_COMPRESSION:o[f]=new kf(r,this.dracoLoader);break;case Ut.KHR_TEXTURE_TRANSFORM:o[f]=new Gf;break;case Ut.KHR_MESH_QUANTIZATION:o[f]=new Vf;break;default:u.indexOf(f)>=0&&a[f]===void 0&&console.warn('THREE.GLTFLoader: Unknown extension "'+f+'".')}}l.setExtensions(o),l.setPlugins(a),l.parse(n,s)}parseAsync(e,t){let n=this;return new Promise(function(s,r){n.parse(e,t,s,r)})}};function A1(){let i={};return{get:function(e){return i[e]},add:function(e,t){i[e]=t},remove:function(e){delete i[e]},removeAll:function(){i={}}}}function an(i,e,t){let n=i.json.materials[e];return n.extensions&&n.extensions[t]?n.extensions[t]:null}var Ut={KHR_BINARY_GLTF:"KHR_binary_glTF",KHR_DRACO_MESH_COMPRESSION:"KHR_draco_mesh_compression",KHR_LIGHTS_PUNCTUAL:"KHR_lights_punctual",KHR_MATERIALS_CLEARCOAT:"KHR_materials_clearcoat",KHR_MATERIALS_DIFFUSE_ROUGHNESS:"KHR_materials_diffuse_roughness",KHR_MATERIALS_DISPERSION:"KHR_materials_dispersion",KHR_MATERIALS_IOR:"KHR_materials_ior",KHR_MATERIALS_SHEEN:"KHR_materials_sheen",KHR_MATERIALS_SPECULAR:"KHR_materials_specular",KHR_MATERIALS_TRANSMISSION:"KHR_materials_transmission",KHR_MATERIALS_IRIDESCENCE:"KHR_materials_iridescence",KHR_MATERIALS_ANISOTROPY:"KHR_materials_anisotropy",KHR_MATERIALS_UNLIT:"KHR_materials_unlit",KHR_MATERIALS_VOLUME:"KHR_materials_volume",KHR_TEXTURE_BASISU:"KHR_texture_basisu",KHR_TEXTURE_TRANSFORM:"KHR_texture_transform",KHR_MESH_QUANTIZATION:"KHR_mesh_quantization",KHR_MATERIALS_EMISSIVE_STRENGTH:"KHR_materials_emissive_strength",EXT_MATERIALS_BUMP:"EXT_materials_bump",EXT_TEXTURE_WEBP:"EXT_texture_webp",EXT_TEXTURE_AVIF:"EXT_texture_avif",EXT_MESHOPT_COMPRESSION:"EXT_meshopt_compression",KHR_MESHOPT_COMPRESSION:"KHR_meshopt_compression",EXT_MESH_GPU_INSTANCING:"EXT_mesh_gpu_instancing"},Mf=class{constructor(e){this.parser=e,this.name=Ut.KHR_LIGHTS_PUNCTUAL,this.cache={refs:{},uses:{}}}_markDefs(){let e=this.parser,t=this.parser.json.nodes||[];for(let n=0,s=t.length;n<s;n++){let r=t[n];r.extensions&&r.extensions[this.name]&&r.extensions[this.name].light!==void 0&&e._addNodeRef(this.cache,r.extensions[this.name].light)}}_loadLight(e){let t=this.parser,n="light:"+e,s=t.cache.get(n);if(s)return s;let r=t.json,c=((r.extensions&&r.extensions[this.name]||{}).lights||[])[e],l,h=new ot(16777215);c.color!==void 0&&h.setRGB(c.color[0],c.color[1],c.color[2],Hn);let f=c.range!==void 0?c.range:0;switch(c.type){case"directional":l=new js(h),l.target.position.set(0,0,-1),l.add(l.target);break;case"point":l=new fa(h),l.distance=f;break;case"spot":l=new ua(h),l.distance=f,c.spot=c.spot||{},c.spot.innerConeAngle=c.spot.innerConeAngle!==void 0?c.spot.innerConeAngle:0,c.spot.outerConeAngle=c.spot.outerConeAngle!==void 0?c.spot.outerConeAngle:Math.PI/4,l.angle=c.spot.outerConeAngle,l.penumbra=1-c.spot.innerConeAngle/c.spot.outerConeAngle,l.target.position.set(0,0,-1),l.add(l.target);break;default:throw new Error("THREE.GLTFLoader: Unexpected light type: "+c.type)}return l.position.set(0,0,0),Wi(l,c),c.intensity!==void 0&&(l.intensity=c.intensity),l.name=t.createUniqueName(c.name||"light_"+e),s=Promise.resolve(l),t.cache.add(n,s),s}getDependency(e,t){if(e==="light")return this._loadLight(t)}createNodeAttachment(e){let t=this,n=this.parser,r=n.json.nodes[e],a=(r.extensions&&r.extensions[this.name]||{}).light;return a===void 0?null:this._loadLight(a).then(function(c){return n._getNodeRef(t.cache,a,c)})}},Sf=class{constructor(){this.name=Ut.KHR_MATERIALS_UNLIT}getMaterialType(){return Yn}extendParams(e,t,n){let s=[];e.color=new ot(1,1,1),e.opacity=1;let r=t.pbrMetallicRoughness;if(r){if(Array.isArray(r.baseColorFactor)){let o=r.baseColorFactor;e.color.setRGB(o[0],o[1],o[2],Hn),e.opacity=o[3]}r.baseColorTexture!==void 0&&s.push(n.assignTexture(e,"map",r.baseColorTexture,Yt))}return Promise.all(s)}},bf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_EMISSIVE_STRENGTH}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);return n===null||n.emissiveStrength!==void 0&&(t.emissiveIntensity=n.emissiveStrength),Promise.resolve()}},Tf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_CLEARCOAT}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];if(n.clearcoatFactor!==void 0&&(t.clearcoat=n.clearcoatFactor),n.clearcoatTexture!==void 0&&s.push(this.parser.assignTexture(t,"clearcoatMap",n.clearcoatTexture)),n.clearcoatRoughnessFactor!==void 0&&(t.clearcoatRoughness=n.clearcoatRoughnessFactor),n.clearcoatRoughnessTexture!==void 0&&s.push(this.parser.assignTexture(t,"clearcoatRoughnessMap",n.clearcoatRoughnessTexture)),n.clearcoatNormalTexture!==void 0&&(s.push(this.parser.assignTexture(t,"clearcoatNormalMap",n.clearcoatNormalTexture)),n.clearcoatNormalTexture.scale!==void 0)){let r=n.clearcoatNormalTexture.scale;t.clearcoatNormalScale=new ye(r,r)}return Promise.all(s)}},wf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_DIFFUSE_ROUGHNESS}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];return t.diffuseRoughness=n.diffuseRoughnessFactor!==void 0?n.diffuseRoughnessFactor:0,n.diffuseRoughnessTexture!==void 0&&s.push(this.parser.assignTexture(t,"diffuseRoughnessMap",n.diffuseRoughnessTexture)),Promise.all(s)}},Af=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_DISPERSION}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);return n===null||(t.dispersion=n.dispersion!==void 0?n.dispersion:0),Promise.resolve()}},Ef=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_IRIDESCENCE}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];return n.iridescenceFactor!==void 0&&(t.iridescence=n.iridescenceFactor),n.iridescenceTexture!==void 0&&s.push(this.parser.assignTexture(t,"iridescenceMap",n.iridescenceTexture)),n.iridescenceIor!==void 0&&(t.iridescenceIOR=n.iridescenceIor),n.iridescenceThicknessMinimum!==void 0&&(t.iridescenceThicknessMinimum=n.iridescenceThicknessMinimum),n.iridescenceThicknessMaximum!==void 0&&(t.iridescenceThicknessMaximum=n.iridescenceThicknessMaximum),n.iridescenceThicknessTexture!==void 0&&s.push(this.parser.assignTexture(t,"iridescenceThicknessMap",n.iridescenceThicknessTexture)),Promise.all(s)}},Cf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_SHEEN}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];if(t.sheenColor=new ot(0,0,0),t.sheenRoughness=0,t.sheen=1,n.sheenColorFactor!==void 0){let r=n.sheenColorFactor;t.sheenColor.setRGB(r[0],r[1],r[2],Hn)}return n.sheenRoughnessFactor!==void 0&&(t.sheenRoughness=n.sheenRoughnessFactor),n.sheenColorTexture!==void 0&&s.push(this.parser.assignTexture(t,"sheenColorMap",n.sheenColorTexture,Yt)),n.sheenRoughnessTexture!==void 0&&s.push(this.parser.assignTexture(t,"sheenRoughnessMap",n.sheenRoughnessTexture)),Promise.all(s)}},Rf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_TRANSMISSION}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];return n.transmissionFactor!==void 0&&(t.transmission=n.transmissionFactor),n.transmissionTexture!==void 0&&s.push(this.parser.assignTexture(t,"transmissionMap",n.transmissionTexture)),Promise.all(s)}},If=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_VOLUME}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];t.thickness=n.thicknessFactor!==void 0?n.thicknessFactor:0,n.thicknessTexture!==void 0&&s.push(this.parser.assignTexture(t,"thicknessMap",n.thicknessTexture)),t.attenuationDistance=n.attenuationDistance||1/0;let r=n.attenuationColor||[1,1,1];return t.attenuationColor=new ot().setRGB(r[0],r[1],r[2],Hn),Promise.all(s)}},Pf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_IOR}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);return n===null||(t.ior=n.ior!==void 0?n.ior:1.5,t.ior===0&&(t.ior=1e3)),Promise.resolve()}},Lf=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_SPECULAR}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];t.specularIntensity=n.specularFactor!==void 0?n.specularFactor:1,n.specularTexture!==void 0&&s.push(this.parser.assignTexture(t,"specularIntensityMap",n.specularTexture));let r=n.specularColorFactor||[1,1,1];return t.specularColor=new ot().setRGB(r[0],r[1],r[2],Hn),n.specularColorTexture!==void 0&&s.push(this.parser.assignTexture(t,"specularColorMap",n.specularColorTexture,Yt)),Promise.all(s)}},Nf=class{constructor(e){this.parser=e,this.name=Ut.EXT_MATERIALS_BUMP}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];return t.bumpScale=n.bumpFactor!==void 0?n.bumpFactor:1,n.bumpTexture!==void 0&&s.push(this.parser.assignTexture(t,"bumpMap",n.bumpTexture)),Promise.all(s)}},Df=class{constructor(e){this.parser=e,this.name=Ut.KHR_MATERIALS_ANISOTROPY}getMaterialType(e){return an(this.parser,e,this.name)!==null?Xn:null}extendMaterialParams(e,t){let n=an(this.parser,e,this.name);if(n===null)return Promise.resolve();let s=[];return n.anisotropyStrength!==void 0&&(t.anisotropy=n.anisotropyStrength),n.anisotropyRotation!==void 0&&(t.anisotropyRotation=n.anisotropyRotation),n.anisotropyTexture!==void 0&&s.push(this.parser.assignTexture(t,"anisotropyMap",n.anisotropyTexture)),Promise.all(s)}},Uf=class{constructor(e){this.parser=e,this.name=Ut.KHR_TEXTURE_BASISU}loadTexture(e){let t=this.parser,n=t.json,s=n.textures[e];if(!s.extensions||!s.extensions[this.name])return null;let r=s.extensions[this.name],o=t.options.ktx2Loader;if(!o){if(n.extensionsRequired&&n.extensionsRequired.indexOf(this.name)>=0)throw new Error("THREE.GLTFLoader: setKTX2Loader must be called before loading KTX2 textures");return null}return t.loadTextureImage(e,r.source,o)}},Of=class{constructor(e){this.parser=e,this.name=Ut.EXT_TEXTURE_WEBP}loadTexture(e){let t=this.name,n=this.parser,s=n.json,r=s.textures[e];if(!r.extensions||!r.extensions[t])return null;let o=r.extensions[t],a=s.images[o.source],c=n.textureLoader;if(a.uri){let l=n.options.manager.getHandler(a.uri);l!==null&&(c=l)}return n.loadTextureImage(e,o.source,c)}},Ff=class{constructor(e){this.parser=e,this.name=Ut.EXT_TEXTURE_AVIF}loadTexture(e){let t=this.name,n=this.parser,s=n.json,r=s.textures[e];if(!r.extensions||!r.extensions[t])return null;let o=r.extensions[t],a=s.images[o.source],c=n.textureLoader;if(a.uri){let l=n.options.manager.getHandler(a.uri);l!==null&&(c=l)}return n.loadTextureImage(e,o.source,c)}},ah=class{constructor(e,t){this.name=t,this.parser=e}loadBufferView(e){let t=this.parser.json,n=t.bufferViews[e];if(n.extensions&&n.extensions[this.name]){let s=n.extensions[this.name],r=this.parser.getDependency("buffer",s.buffer),o=this.parser.options.meshoptDecoder;if(!o||!o.supported){if(t.extensionsRequired&&t.extensionsRequired.indexOf(this.name)>=0)throw new Error("THREE.GLTFLoader: setMeshoptDecoder must be called before loading compressed files");return null}return r.then(function(a){let c=s.byteOffset||0,l=s.byteLength||0,h=s.count,f=s.byteStride,u=new Uint8Array(a,c,l);return o.decodeGltfBufferAsync?o.decodeGltfBufferAsync(h,f,u,s.mode,s.filter).then(function(d){return d.buffer}):o.ready.then(function(){let d=new ArrayBuffer(h*f);return o.decodeGltfBuffer(new Uint8Array(d),h,f,u,s.mode,s.filter),d})})}else return null}},Bf=class{constructor(e){this.name=Ut.EXT_MESH_GPU_INSTANCING,this.parser=e}createNodeMesh(e){let t=this.parser.json,n=t.nodes[e];if(!n.extensions||!n.extensions[this.name]||n.mesh===void 0)return null;let s=t.meshes[n.mesh];for(let l of s.primitives)if(l.mode!==fi.TRIANGLES&&l.mode!==fi.TRIANGLE_STRIP&&l.mode!==fi.TRIANGLE_FAN&&l.mode!==void 0)return null;let o=n.extensions[this.name].attributes,a=[],c={};for(let l in o)a.push(this.parser.getDependency("accessor",o[l]).then(h=>(c[l]=h,c[l])));return a.length<1?null:(a.push(this.parser.createNodeMesh(e)),Promise.all(a).then(l=>{let h=l.pop(),f=h.isGroup?h.children:[h],u=l[0].count,d=[];for(let p of f){let _=new rt,g=new P,m=new In,v=new P(1,1,1),M=new Qn(p.geometry,p.material,u);for(let A=0;A<u;A++)c.TRANSLATION&&g.fromBufferAttribute(c.TRANSLATION,A),c.ROTATION&&m.fromBufferAttribute(c.ROTATION,A),c.SCALE&&v.fromBufferAttribute(c.SCALE,A),M.setMatrixAt(A,_.compose(g,m,v));let y=null;for(let A in c)if(A==="_COLOR_0"){let S=c[A];M.instanceColor=new cs(S.array,S.itemSize,S.normalized)}else if(A!=="TRANSLATION"&&A!=="ROTATION"&&A!=="SCALE"){if(y===null){let x=M.geometry;y=new Zt,y.name=x.name;for(let b in x.attributes)y.setAttribute(b,x.attributes[b]);for(let b in x.morphAttributes)y.morphAttributes[b]=x.morphAttributes[b];x.index!==null&&y.setIndex(x.index),y.morphTargetsRelative=x.morphTargetsRelative;for(let b of x.groups)y.addGroup(b.start,b.count,b.materialIndex);x.boundingBox!==null&&(y.boundingBox=x.boundingBox.clone()),x.boundingSphere!==null&&(y.boundingSphere=x.boundingSphere.clone()),y.drawRange.start=x.drawRange.start,y.drawRange.count=x.drawRange.count,y.userData=Object.assign({},x.userData),M.geometry=y}let S=c[A];y.setAttribute(A,new cs(S.array,S.itemSize,S.normalized))}ln.prototype.copy.call(M,p),this.parser.assignFinalMaterial(M),d.push(M)}return h.isGroup?(h.clear(),h.add(...d),h):d[0]}))}},M0="glTF",Fa=12,x0={JSON:1313821514,BIN:5130562},zf=class{constructor(e){this.name=Ut.KHR_BINARY_GLTF,this.content=null,this.body=null;let t=new DataView(e,0,Fa),n=new TextDecoder;if(this.header={magic:n.decode(new Uint8Array(e.slice(0,4))),version:t.getUint32(4,!0),length:t.getUint32(8,!0)},this.header.magic!==M0)throw new Error("THREE.GLTFLoader: Unsupported glTF-Binary header.");if(this.header.version<2)throw new Error("THREE.GLTFLoader: Legacy binary file detected.");let s=this.header.length-Fa,r=new DataView(e,Fa),o=0;for(;o<s;){let a=r.getUint32(o,!0);o+=4;let c=r.getUint32(o,!0);if(o+=4,c===x0.JSON){let l=new Uint8Array(e,Fa+o,a);this.content=n.decode(l)}else if(c===x0.BIN){let l=Fa+o;this.body=e.slice(l,l+a)}o+=a}if(this.content===null)throw new Error("THREE.GLTFLoader: JSON content not found.")}},kf=class{constructor(e,t){if(!t)throw new Error("THREE.GLTFLoader: No DRACOLoader instance provided.");this.name=Ut.KHR_DRACO_MESH_COMPRESSION,this.json=e,this.dracoLoader=t,this.dracoLoader.preload()}decodePrimitive(e,t){let n=this.json,s=this.dracoLoader,r=e.extensions[this.name].bufferView,o=e.extensions[this.name].attributes,a={},c={},l={};for(let h in o){let f=Wf[h]||h.toLowerCase();a[f]=o[h]}for(let h in e.attributes){let f=Wf[h]||h.toLowerCase();if(o[h]!==void 0){let u=n.accessors[e.attributes[h]],d=fo[u.componentType];l[f]=d.name,c[f]=u.normalized===!0}}return t.getDependency("bufferView",r).then(function(h){return new Promise(function(f,u){s.decodeDracoFile(h,function(d){for(let p in d.attributes){let _=d.attributes[p],g=c[p];g!==void 0&&(_.normalized=g)}f(d)},a,l,Hn,u)})})}},Gf=class{constructor(){this.name=Ut.KHR_TEXTURE_TRANSFORM}extendTexture(e,t){if((t.texCoord===void 0||t.texCoord===e.channel)&&t.offset===void 0&&t.rotation===void 0&&t.scale===void 0)return e;if(e=e.clone(),t.texCoord!==void 0&&(e.channel=t.texCoord),t.offset!==void 0&&e.offset.fromArray(t.offset),t.rotation!==void 0&&(e.rotation=t.rotation),t.scale!==void 0&&e.repeat.fromArray(t.scale),t.rotation!==void 0){let n=Math.cos(e.rotation),s=Math.sin(e.rotation);e.matrix.set(e.repeat.x*n,e.repeat.y*s,e.offset.x,-e.repeat.x*s,e.repeat.y*n,e.offset.y,0,0,1),e.matrixAutoUpdate=!1}return e.needsUpdate=!0,e}},Vf=class{constructor(){this.name=Ut.KHR_MESH_QUANTIZATION}},ch=class extends Oi{constructor(e,t,n,s){super(e,t,n,s)}copySampleValue_(e){let t=this.resultBuffer,n=this.sampleValues,s=this.valueSize,r=e*s*3+s;for(let o=0;o!==s;o++)t[o]=n[r+o];return t}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,c=a*2,l=a*3,h=s-t,f=(n-t)/h,u=f*f,d=u*f,p=e*l,_=p-l,g=-2*d+3*u,m=d-u,v=1-g,M=m-u+f;for(let y=0;y!==a;y++){let A=o[_+y+a],S=o[_+y+c]*h,x=o[p+y+a],b=o[p+y]*h;r[y]=v*A+M*S+g*x+m*b}return r}},E1=new In,Hf=class extends ch{interpolate_(e,t,n,s){let r=super.interpolate_(e,t,n,s);return E1.fromArray(r).normalize().toArray(r),r}},fi={FLOAT:5126,FLOAT_MAT3:35675,FLOAT_MAT4:35676,FLOAT_VEC2:35664,FLOAT_VEC3:35665,FLOAT_VEC4:35666,LINEAR:9729,REPEAT:10497,SAMPLER_2D:35678,POINTS:0,LINES:1,LINE_LOOP:2,LINE_STRIP:3,TRIANGLES:4,TRIANGLE_STRIP:5,TRIANGLE_FAN:6,UNSIGNED_BYTE:5121,UNSIGNED_SHORT:5123},fo={5120:Int8Array,5121:Uint8Array,5122:Int16Array,5123:Uint16Array,5125:Uint32Array,5126:Float32Array},_0={9728:jt,9729:mn,9984:eo,9985:nl,9986:ga,9987:zi},v0={33071:oi,33648:Cr,10497:Li},_f={SCALAR:1,VEC2:2,VEC3:3,VEC4:4,MAT2:4,MAT3:9,MAT4:16},Wf={POSITION:"position",NORMAL:"normal",TANGENT:"tangent",TEXCOORD_0:"uv",TEXCOORD_1:"uv1",TEXCOORD_2:"uv2",TEXCOORD_3:"uv3",COLOR_0:"color",WEIGHTS_0:"skinWeight",JOINTS_0:"skinIndex"},Ps={scale:"scale",translation:"position",rotation:"quaternion",weights:"morphTargetInfluences"},C1={CUBICSPLINE:void 0,LINEAR:Xs,STEP:Ws},vf={OPAQUE:"OPAQUE",MASK:"MASK",BLEND:"BLEND"};function R1(i){return i.DefaultMaterial===void 0&&(i.DefaultMaterial=new Ln({color:16777215,emissive:0,metalness:1,roughness:1,transparent:!1,depthTest:!0,side:Bi})),i.DefaultMaterial}function rr(i,e,t){for(let n in t.extensions)i[n]===void 0&&(e.userData.gltfExtensions=e.userData.gltfExtensions||{},e.userData.gltfExtensions[n]=t.extensions[n])}function Wi(i,e){e.extras!==void 0&&(typeof e.extras=="object"?Object.assign(i.userData,e.extras):console.warn("THREE.GLTFLoader: Ignoring primitive type .extras, "+e.extras))}function I1(i,e,t){let n=!1,s=!1,r=!1;for(let l=0,h=e.length;l<h;l++){let f=e[l];if(f.POSITION!==void 0&&(n=!0),f.NORMAL!==void 0&&(s=!0),f.COLOR_0!==void 0&&(r=!0),n&&s&&r)break}if(!n&&!s&&!r)return Promise.resolve(i);let o=[],a=[],c=[];for(let l=0,h=e.length;l<h;l++){let f=e[l];if(n){let u=f.POSITION!==void 0?t.getDependency("accessor",f.POSITION):i.attributes.position;o.push(u)}if(s){let u=f.NORMAL!==void 0?t.getDependency("accessor",f.NORMAL):i.attributes.normal;a.push(u)}if(r){let u=f.COLOR_0!==void 0?t.getDependency("accessor",f.COLOR_0):i.attributes.color;c.push(u)}}return Promise.all([Promise.all(o),Promise.all(a),Promise.all(c)]).then(function(l){let h=l[0],f=l[1],u=l[2];return n&&(i.morphAttributes.position=h),s&&(i.morphAttributes.normal=f),r&&(i.morphAttributes.color=u),i.morphTargetsRelative=!0,i})}function P1(i,e){if(i.updateMorphTargets(),e.weights!==void 0)for(let t=0,n=e.weights.length;t<n;t++)i.morphTargetInfluences[t]=e.weights[t];if(e.extras&&Array.isArray(e.extras.targetNames)){let t=e.extras.targetNames;if(i.morphTargetInfluences.length===t.length){i.morphTargetDictionary={};for(let n=0,s=t.length;n<s;n++)i.morphTargetDictionary[t[n]]=n}else console.warn("THREE.GLTFLoader: Invalid extras.targetNames length. Ignoring names.")}}function L1(i){let e,t=i.extensions&&i.extensions[Ut.KHR_DRACO_MESH_COMPRESSION];if(t?e="draco:"+t.bufferView+":"+t.indices+":"+yf(t.attributes):e=i.indices+":"+yf(i.attributes)+":"+i.mode,i.targets!==void 0)for(let n=0,s=i.targets.length;n<s;n++)e+=":"+yf(i.targets[n]);return e}function yf(i){let e="",t=Object.keys(i).sort();for(let n=0,s=t.length;n<s;n++)e+=t[n]+":"+i[t[n]]+";";return e}function Xf(i){switch(i){case Int8Array:return 1/127;case Uint8Array:return 1/255;case Int16Array:return 1/32767;case Uint16Array:return 1/65535;default:throw new Error("THREE.GLTFLoader: Unsupported normalized accessor component type.")}}function N1(i){return i.search(/\.jpe?g($|\?)/i)>0||i.search(/^data\:image\/jpeg/)===0?"image/jpeg":i.search(/\.webp($|\?)/i)>0||i.search(/^data\:image\/webp/)===0?"image/webp":i.search(/\.ktx2($|\?)/i)>0||i.search(/^data\:image\/ktx2/)===0?"image/ktx2":"image/png"}var D1=new rt,qf=class{constructor(e={},t={}){this.json=e,this.extensions={},this.plugins={},this.options=t,this.cache=new A1,this.associations=new Map,this.primitiveCache={},this.nodeCache={},this.meshCache={refs:{},uses:{}},this.cameraCache={refs:{},uses:{}},this.lightCache={refs:{},uses:{}},this.sourceCache={},this.textureCache={},this.nodeNamesUsed=new Map;let n=!1,s=-1,r=!1,o=-1;if(typeof navigator<"u"&&typeof navigator.userAgent<"u"){let a=navigator.userAgent;n=/^((?!chrome|android).)*safari/i.test(a)===!0;let c=a.match(/Version\/(\d+)/);s=n&&c?parseInt(c[1],10):-1,r=a.indexOf("Firefox")>-1,o=r?a.match(/Firefox\/([0-9]+)\./)[1]:-1}typeof createImageBitmap>"u"||n&&s<17||r&&o<98?(this.textureLoader=new Js(this.options.manager),this.textureLoader.setPriority(this.options.priority),this.textureLoader.setCache(this.options.cache)):(this.textureLoader=new da(this.options.manager),this.textureLoader.setPriority(this.options.priority),this.textureLoader.setCache(this.options.cache)),this.textureLoader.setCrossOrigin(this.options.crossOrigin),this.textureLoader.setWithCredentials(this.options.withCredentials),this.textureLoader.setRequestHeader(this.options.requestHeader),this.fileLoader=new Yr(this.options.manager),this.fileLoader.setPriority(this.options.priority),this.fileLoader.setCache(this.options.cache),this.fileLoader.setResponseType("arraybuffer"),(this.options.withCredentials||this.options.crossOrigin==="use-credentials")&&this.fileLoader.setWithCredentials(!0)}setExtensions(e){this.extensions=e}setPlugins(e){this.plugins=e}parse(e,t){let n=this,s=this.json,r=this.extensions;this.cache.removeAll(),this.nodeCache={},this._invokeAll(function(o){return o._markDefs&&o._markDefs()}),Promise.all(this._invokeAll(function(o){return o.beforeRoot&&o.beforeRoot()})).then(function(){return Promise.all([n.getDependencies("scene"),n.getDependencies("animation"),n.getDependencies("camera")])}).then(function(o){let a={scene:o[0][s.scene||0],scenes:o[0],animations:o[1],cameras:o[2],asset:s.asset,parser:n,userData:{}};return rr(r,a,s),Wi(a,s),Promise.all(n._invokeAll(function(c){return c.afterRoot&&c.afterRoot(a)})).then(function(){for(let c of a.scenes)c.updateMatrixWorld();e(a)})}).catch(t)}_markDefs(){let e=this.json.nodes||[],t=this.json.skins||[],n=this.json.meshes||[];for(let s=0,r=t.length;s<r;s++){let o=t[s].joints;for(let a=0,c=o.length;a<c;a++)e[o[a]].isBone=!0}for(let s=0,r=e.length;s<r;s++){let o=e[s];o.mesh!==void 0&&(this._addNodeRef(this.meshCache,o.mesh),o.skin!==void 0&&(n[o.mesh].isSkinnedMesh=!0)),o.camera!==void 0&&this._addNodeRef(this.cameraCache,o.camera)}}_addNodeRef(e,t){t!==void 0&&(e.refs[t]===void 0&&(e.refs[t]=e.uses[t]=0),e.refs[t]++)}_getNodeRef(e,t,n){if(e.refs[t]<=1)return n;let s=n.clone(),r=(o,a)=>{let c=this.associations.get(o);c!=null&&this.associations.set(a,c);for(let[l,h]of o.children.entries())r(h,a.children[l])};return r(n,s),s.name+="_instance_"+e.uses[t]++,s}_invokeOne(e){let t=Object.values(this.plugins);t.push(this);for(let n=0;n<t.length;n++){let s=e(t[n]);if(s)return s}return null}_invokeAll(e){let t=Object.values(this.plugins);t.unshift(this);let n=[];for(let s=0;s<t.length;s++){let r=e(t[s]);r&&n.push(r)}return n}getDependency(e,t){let n=e+":"+t,s=this.cache.get(n);if(!s){switch(e){case"scene":s=this.loadScene(t);break;case"node":s=this._invokeOne(function(r){return r.loadNode&&r.loadNode(t)});break;case"mesh":s=this._invokeOne(function(r){return r.loadMesh&&r.loadMesh(t)});break;case"accessor":s=this.loadAccessor(t);break;case"bufferView":s=this._invokeOne(function(r){return r.loadBufferView&&r.loadBufferView(t)});break;case"buffer":s=this.loadBuffer(t);break;case"material":s=this._invokeOne(function(r){return r.loadMaterial&&r.loadMaterial(t)});break;case"texture":s=this._invokeOne(function(r){return r.loadTexture&&r.loadTexture(t)});break;case"skin":s=this.loadSkin(t);break;case"animation":s=this._invokeOne(function(r){return r.loadAnimation&&r.loadAnimation(t)});break;case"camera":s=this.loadCamera(t);break;default:if(s=this._invokeOne(function(r){return r!=this&&r.getDependency&&r.getDependency(e,t)}),!s)throw new Error("Unknown type: "+e);break}this.cache.add(n,s)}return s}getDependencies(e){let t=this.cache.get(e);if(!t){let n=this,s=this.json[e+(e==="mesh"?"es":"s")]||[];t=Promise.all(s.map(function(r,o){return n.getDependency(e,o)})),this.cache.add(e,t)}return t}loadBuffer(e){let t=this.json.buffers[e],n=this.fileLoader;if(t.type&&t.type!=="arraybuffer")throw new Error("THREE.GLTFLoader: "+t.type+" buffer type is not supported.");if(t.uri===void 0&&e===0)return Promise.resolve(this.extensions[Ut.KHR_BINARY_GLTF].body);let s=this.options;return new Promise(function(r,o){n.load(ps.resolveURL(t.uri,s.path),r,void 0,function(){o(new Error('THREE.GLTFLoader: Failed to load buffer "'+t.uri+'".'))})})}loadBufferView(e){let t=this.json.bufferViews[e];return this.getDependency("buffer",t.buffer).then(function(n){let s=t.byteLength||0,r=t.byteOffset||0;return n.slice(r,r+s)})}loadAccessor(e){let t=this,n=this.json,s=this.json.accessors[e];if(s.bufferView===void 0&&s.sparse===void 0){let o=_f[s.type],a=fo[s.componentType],c=s.normalized===!0,l=new a(s.count*o);return Promise.resolve(new tn(l,o,c))}let r=[];return s.bufferView!==void 0?r.push(this.getDependency("bufferView",s.bufferView)):r.push(null),s.sparse!==void 0&&(r.push(this.getDependency("bufferView",s.sparse.indices.bufferView)),r.push(this.getDependency("bufferView",s.sparse.values.bufferView))),Promise.all(r).then(function(o){let a=o[0],c=_f[s.type],l=fo[s.componentType],h=l.BYTES_PER_ELEMENT,f=h*c,u=s.byteOffset||0,d=s.bufferView!==void 0?n.bufferViews[s.bufferView].byteStride:void 0,p=s.normalized===!0,_,g;if(d&&d!==f){let m=Math.floor(u/d),v="InterleavedBuffer:"+s.bufferView+":"+s.componentType+":"+m+":"+s.count,M=t.cache.get(v);M||(_=new l(a,m*d,s.count*d/h),M=new Or(_,d/h),t.cache.add(v,M)),g=new Fr(M,c,u%d/h,p)}else a===null?_=new l(s.count*c):_=new l(a,u,s.count*c),g=new tn(_,c,p);if(s.sparse!==void 0){let m=_f.SCALAR,v=fo[s.sparse.indices.componentType],M=s.sparse.indices.byteOffset||0,y=s.sparse.values.byteOffset||0,A=new v(o[1],M,s.sparse.count*m),S=new l(o[2],y,s.sparse.count*c);a!==null&&(g=new tn(g.array.slice(),g.itemSize,g.normalized)),g.normalized=!1;for(let x=0,b=A.length;x<b;x++){let I=A[x];if(g.setX(I,S[x*c]),c>=2&&g.setY(I,S[x*c+1]),c>=3&&g.setZ(I,S[x*c+2]),c>=4&&g.setW(I,S[x*c+3]),c>=5)throw new Error("THREE.GLTFLoader: Unsupported itemSize in sparse BufferAttribute.")}g.normalized=p}return g})}loadTexture(e){let t=this.json,n=this.options,r=t.textures[e].source,o=t.images[r],a=this.textureLoader;if(o.uri){let c=n.manager.getHandler(o.uri);c!==null&&(a=c)}return this.loadTextureImage(e,r,a)}loadTextureImage(e,t,n){let s=this,r=this.json,o=r.textures[e],a=r.images[t],c=(a.uri||a.bufferView)+":"+o.sampler;if(this.textureCache[c])return this.textureCache[c];let l=this.loadImageSource(t,n).then(function(h){h.flipY=!1,h.name=o.name||a.name||"",h.name===""&&typeof a.uri=="string"&&a.uri.startsWith("data:image/")===!1&&(h.name=a.uri);let u=(r.samplers||{})[o.sampler]||{};return h.magFilter=_0[u.magFilter]||mn,h.minFilter=_0[u.minFilter]||zi,h.wrapS=v0[u.wrapS]||Li,h.wrapT=v0[u.wrapT]||Li,h.generateMipmaps=!h.isCompressedTexture&&h.minFilter!==jt&&h.minFilter!==mn,s.associations.set(h,{textures:e}),h}).catch(function(){return null});return this.textureCache[c]=l,l}loadImageSource(e,t){let n=this,s=this.json,r=this.options;if(this.sourceCache[e]!==void 0)return this.sourceCache[e].then(u=>u.clone());let o=s.images[e],a=self.URL||self.webkitURL,c=o.uri||"",l=!1,h;if(t.isKTX2Loader===!0&&o.bufferView!==void 0)h=n.getDependency("bufferView",o.bufferView).then(function(u){return new Promise(function(d,p){t.parse(u,d,p)})});else{if(o.bufferView!==void 0)c=n.getDependency("bufferView",o.bufferView).then(function(u){l=!0;let d=new Blob([u],{type:o.mimeType});return c=a.createObjectURL(d),c});else if(o.uri===void 0)throw new Error("THREE.GLTFLoader: Image "+e+" is missing URI and bufferView");h=Promise.resolve(c).then(function(u){return new Promise(function(d,p){let _=d;t.isImageBitmapLoader===!0&&(_=function(g){let m=new gn(g);m.needsUpdate=!0,d(m)}),t.load(ps.resolveURL(u,r.path),_,void 0,p)})})}let f=h.then(function(u){return l===!0&&a.revokeObjectURL(c),Wi(u,o),u.userData.mimeType=o.mimeType||N1(o.uri),u}).catch(function(u){throw console.error("THREE.GLTFLoader: Couldn't load texture",c),u});return this.sourceCache[e]=f,f}assignTexture(e,t,n,s){let r=this;return this.getDependency("texture",n.index).then(function(o){if(!o)return null;if(n.texCoord!==void 0&&n.texCoord>0&&(o=o.clone(),o.channel=n.texCoord),r.extensions[Ut.KHR_TEXTURE_TRANSFORM]){let a=n.extensions!==void 0?n.extensions[Ut.KHR_TEXTURE_TRANSFORM]:void 0;if(a){let c=r.associations.get(o);o=r.extensions[Ut.KHR_TEXTURE_TRANSFORM].extendTexture(o,a),r.associations.set(o,c)}}return s!==void 0&&(o.colorSpace=s),e[t]=o,o})}assignFinalMaterial(e){let t=e.geometry,n=e.material,s=t.attributes.tangent===void 0,r=t.attributes.color!==void 0,o=t.attributes.normal===void 0;if(e.isPoints){let a="PointsMaterial:"+n.uuid,c=this.cache.get(a);c||(c=new Gr,Kn.prototype.copy.call(c,n),c.color.copy(n.color),c.map=n.map,c.sizeAttenuation=!1,this.cache.add(a,c)),n=c}else if(e.isLine){let a="LineBasicMaterial:"+n.uuid,c=this.cache.get(a);c||(c=new kr,Kn.prototype.copy.call(c,n),c.color.copy(n.color),c.map=n.map,this.cache.add(a,c)),n=c}if(s||r||o){let a="ClonedMaterial:"+n.uuid+":";s&&(a+="derivative-tangents:"),r&&(a+="vertex-colors:"),o&&(a+="flat-shading:");let c=this.cache.get(a);c||(c=n.clone(),r&&(c.vertexColors=!0),o&&(c.flatShading=!0),s&&(c.normalScale&&(c.normalScale.y*=-1),c.clearcoatNormalScale&&(c.clearcoatNormalScale.y*=-1)),this.cache.add(a,c),this.associations.set(c,this.associations.get(n))),n=c}e.material=n}getMaterialType(){return Ln}loadMaterial(e){let t=this,n=this.json,s=this.extensions,r=n.materials[e],o,a={},c=r.extensions||{},l=[];if(c[Ut.KHR_MATERIALS_UNLIT]){let f=s[Ut.KHR_MATERIALS_UNLIT];o=f.getMaterialType(),l.push(f.extendParams(a,r,t))}else{let f=r.pbrMetallicRoughness||{};if(a.color=new ot(1,1,1),a.opacity=1,Array.isArray(f.baseColorFactor)){let u=f.baseColorFactor;a.color.setRGB(u[0],u[1],u[2],Hn),a.opacity=u[3]}f.baseColorTexture!==void 0&&l.push(t.assignTexture(a,"map",f.baseColorTexture,Yt)),a.metalness=f.metallicFactor!==void 0?f.metallicFactor:1,a.roughness=f.roughnessFactor!==void 0?f.roughnessFactor:1,f.metallicRoughnessTexture!==void 0&&(l.push(t.assignTexture(a,"metalnessMap",f.metallicRoughnessTexture)),l.push(t.assignTexture(a,"roughnessMap",f.metallicRoughnessTexture))),o=this._invokeOne(function(u){return u.getMaterialType&&u.getMaterialType(e)}),l.push(Promise.all(this._invokeAll(function(u){return u.extendMaterialParams&&u.extendMaterialParams(e,a)})))}r.doubleSided===!0&&(a.side=cn);let h=r.alphaMode||vf.OPAQUE;if(h===vf.BLEND?(a.transparent=!0,a.depthWrite=!1):(a.transparent=!1,h===vf.MASK&&(a.alphaTest=r.alphaCutoff!==void 0?r.alphaCutoff:.5)),r.normalTexture!==void 0&&o!==Yn&&(l.push(t.assignTexture(a,"normalMap",r.normalTexture)),a.normalScale=new ye(1,1),r.normalTexture.scale!==void 0)){let f=r.normalTexture.scale;a.normalScale.set(f,f)}if(r.occlusionTexture!==void 0&&o!==Yn&&(l.push(t.assignTexture(a,"aoMap",r.occlusionTexture)),r.occlusionTexture.strength!==void 0&&(a.aoMapIntensity=r.occlusionTexture.strength)),r.emissiveFactor!==void 0&&o!==Yn){let f=r.emissiveFactor;a.emissive=new ot().setRGB(f[0],f[1],f[2],Hn)}return r.emissiveTexture!==void 0&&o!==Yn&&l.push(t.assignTexture(a,"emissiveMap",r.emissiveTexture,Yt)),Promise.all(l).then(function(){let f=new o(a);return r.name&&(f.name=r.name),Wi(f,r),t.associations.set(f,{materials:e}),r.extensions&&rr(s,f,r),f})}createUniqueName(e){let t=Jt.sanitizeNodeName(e||"");if(this.nodeNamesUsed.has(t)){let n=this.nodeNamesUsed.get(t)+1;return this.nodeNamesUsed.set(t,n),t+"_"+n}else return this.nodeNamesUsed.set(t,0),t}loadGeometries(e){let t=this,n=this.extensions,s=this.primitiveCache;function r(a){return n[Ut.KHR_DRACO_MESH_COMPRESSION].decodePrimitive(a,t).then(function(c){return y0(c,a,t)})}let o=[];for(let a=0,c=e.length;a<c;a++){let l=e[a],h=L1(l),f=s[h];if(f)o.push(f.promise);else{let u;l.extensions&&l.extensions[Ut.KHR_DRACO_MESH_COMPRESSION]?u=r(l):u=y0(new Zt,l,t),l.mode===fi.TRIANGLE_STRIP?u=u.then(d=>hf(d,ba)):l.mode===fi.TRIANGLE_FAN&&(u=u.then(d=>hf(d,no))),s[h]={primitive:l,promise:u},o.push(u)}}return Promise.all(o)}loadMesh(e){let t=this,n=this.json,s=this.extensions,r=n.meshes[e],o=r.primitives,a=[];for(let c=0,l=o.length;c<l;c++){let h=o[c].material===void 0?R1(this.cache):this.getDependency("material",o[c].material);a.push(h)}return a.push(t.loadGeometries(o)),Promise.all(a).then(async function(c){let l=c.slice(0,c.length-1),h=c[c.length-1],f=[];for(let d=0,p=h.length;d<p;d++){let _=h[d],g=o[d],m,v=l[d];if(g.mode===fi.TRIANGLES||g.mode===fi.TRIANGLE_STRIP||g.mode===fi.TRIANGLE_FAN||g.mode===void 0){let M=r.isSkinnedMesh===!0,y=_.hasAttribute("skinIndex")&&_.hasAttribute("skinWeight");M&&y===!1&&console.warn("THREE.GLTFLoader: Missing skinIndex or skinWeight attributes. Skinning disabled."),m=M&&y?new ko(_,v):new vt(_,v),m.isSkinnedMesh===!0&&m.normalizeSkinWeights()}else if(g.mode===fi.LINES)m=new Vo(_,v);else if(g.mode===fi.LINE_STRIP)m=new Ks(_,v);else if(g.mode===fi.LINE_LOOP)m=new Ho(_,v);else if(g.mode===fi.POINTS)m=new Wo(_,v);else throw new Error("THREE.GLTFLoader: Primitive mode unsupported: "+g.mode);Object.keys(m.geometry.morphAttributes).length>0&&P1(m,r),m.name=t.createUniqueName(r.name||"mesh_"+e),Wi(m,r),g.extensions&&rr(s,m,g),t.assignFinalMaterial(m),f.push(m)}for(let d=0,p=f.length;d<p;d++)t.associations.set(f[d],{meshes:e,primitives:d});if(f.length===1)return r.extensions&&rr(s,f[0],r),f[0];let u=new Et;r.extensions&&rr(s,u,r),t.associations.set(u,{meshes:e});for(let d=0,p=f.length;d<p;d++)u.add(f[d]);return u})}loadCamera(e){let t,n=this.json.cameras[e],s=n[n.type];if(!s){console.warn("THREE.GLTFLoader: Missing camera parameters.");return}return n.type==="perspective"?t=new pn(Vl.radToDeg(s.yfov),s.aspectRatio||1,s.znear||1,s.zfar||2e6):n.type==="orthographic"&&(t=new bi(-s.xmag,s.xmag,s.ymag,-s.ymag,s.znear,s.zfar)),n.name&&(t.name=this.createUniqueName(n.name)),Wi(t,n),Promise.resolve(t)}loadSkin(e){let t=this.json.skins[e],n=[];for(let s=0,r=t.joints.length;s<r;s++)n.push(this._loadNodeShallow(t.joints[s]));return t.inverseBindMatrices!==void 0?n.push(this.getDependency("accessor",t.inverseBindMatrices)):n.push(null),Promise.all(n).then(function(s){let r=s.pop(),o=s,a=[],c=[];for(let l=0,h=o.length;l<h;l++){let f=o[l];if(f){a.push(f);let u=new rt;r!==null&&u.fromArray(r.array,l*16),c.push(u)}else console.warn('THREE.GLTFLoader: Joint "%s" could not be found.',t.joints[l])}return new Go(a,c)})}loadAnimation(e){let t=this.json,n=this,s=t.animations[e],r=s.name?s.name:"animation_"+e,o=[],a=[],c=[],l=[],h=[];for(let f=0,u=s.channels.length;f<u;f++){let d=s.channels[f],p=s.samplers[d.sampler],_=d.target,g=_.node,m=s.parameters!==void 0?s.parameters[p.input]:p.input,v=s.parameters!==void 0?s.parameters[p.output]:p.output;_.node!==void 0&&(o.push(this.getDependency("node",g)),a.push(this.getDependency("accessor",m)),c.push(this.getDependency("accessor",v)),l.push(p),h.push(_))}return Promise.all([Promise.all(o),Promise.all(a),Promise.all(c),Promise.all(l),Promise.all(h)]).then(function(f){let u=f[0],d=f[1],p=f[2],_=f[3],g=f[4],m=[];for(let M=0,y=u.length;M<y;M++){let A=u[M],S=d[M],x=p[M],b=_[M],I=g[M];if(A===void 0)continue;A.updateMatrix&&A.updateMatrix();let R=n._createAnimationTracks(A,S,x,b,I);if(R)for(let L=0;L<R.length;L++)m.push(R[L])}let v=new la(r,void 0,m);return Wi(v,s),v})}createNodeMesh(e){let t=this.json,n=this,s=t.nodes[e];return s.mesh===void 0?null:n.getDependency("mesh",s.mesh).then(function(r){let o=n._getNodeRef(n.meshCache,s.mesh,r);return s.weights!==void 0&&o.traverse(function(a){if(a.isMesh)for(let c=0,l=s.weights.length;c<l;c++)a.morphTargetInfluences[c]=s.weights[c]}),o})}loadNode(e){let t=this.json,n=this,s=t.nodes[e],r=n._loadNodeShallow(e),o=[],a=s.children||[];for(let l=0,h=a.length;l<h;l++)o.push(n.getDependency("node",a[l]));let c=s.skin===void 0?Promise.resolve(null):n.getDependency("skin",s.skin);return Promise.all([r,Promise.all(o),c]).then(function(l){let h=l[0],f=l[1],u=l[2];u!==null&&h.traverse(function(d){d.isSkinnedMesh&&d.bind(u,D1)});for(let d=0,p=f.length;d<p;d++)h.add(f[d]);if(h.userData.pivot!==void 0&&f.length>0){let d=h.userData.pivot,p=f[0];h.pivot=new P().fromArray(d),h.position.x-=d[0],h.position.y-=d[1],h.position.z-=d[2],p.position.set(0,0,0),delete h.userData.pivot}return h})}_loadNodeShallow(e){let t=this.json,n=this.extensions,s=this;if(this.nodeCache[e]!==void 0)return this.nodeCache[e];let r=t.nodes[e],o=r.name?s.createUniqueName(r.name):"",a=[],c=s._invokeOne(function(l){return l.createNodeMesh&&l.createNodeMesh(e)});return c&&a.push(c),r.camera!==void 0&&a.push(s.getDependency("camera",r.camera).then(function(l){return s._getNodeRef(s.cameraCache,r.camera,l)})),s._invokeAll(function(l){return l.createNodeAttachment&&l.createNodeAttachment(e)}).forEach(function(l){a.push(l)}),this.nodeCache[e]=Promise.all(a).then(function(l){let h;if(r.isBone===!0?h=new Br:l.length>1?h=new Et:l.length===1?h=l[0]:h=new ln,h!==l[0])for(let f=0,u=l.length;f<u;f++)h.add(l[f]);if(r.name&&(h.userData.name=r.name,h.name=o),Wi(h,r),r.extensions&&rr(n,h,r),r.matrix!==void 0){let f=new rt;f.fromArray(r.matrix),h.applyMatrix4(f)}else r.translation!==void 0&&h.position.fromArray(r.translation),r.rotation!==void 0&&h.quaternion.fromArray(r.rotation),r.scale!==void 0&&h.scale.fromArray(r.scale);if(!s.associations.has(h))s.associations.set(h,{});else if(r.mesh!==void 0&&s.meshCache.refs[r.mesh]>1){let f=s.associations.get(h);s.associations.set(h,{...f})}return s.associations.get(h).nodes=e,h}),this.nodeCache[e]}loadScene(e){let t=this.extensions,n=this.json.scenes[e],s=this,r=new Et;n.name&&(r.name=s.createUniqueName(n.name)),Wi(r,n),n.extensions&&rr(t,r,n);let o=n.nodes||[],a=[];for(let c=0,l=o.length;c<l;c++)a.push(s.getDependency("node",o[c]));return Promise.all(a).then(function(c){for(let h=0,f=c.length;h<f;h++){let u=c[h];u.parent!==null?r.add(m0(u)):r.add(u)}let l=h=>{let f=new Map;for(let[u,d]of s.associations)(u instanceof Kn||u instanceof gn)&&f.set(u,d);return h.traverse(u=>{let d=s.associations.get(u);d!=null&&f.set(u,d)}),f};return s.associations=l(r),r})}_createAnimationTracks(e,t,n,s,r){let o=[],a=e.name?e.name:e.uuid,c=[];function l(d){d.morphTargetInfluences&&c.push(d.name?d.name:d.uuid)}Ps[r.path]===Ps.weights?(l(e),e.isGroup&&e.children.forEach(l)):c.push(a);let h;switch(Ps[r.path]){case Ps.weights:h=us;break;case Ps.rotation:h=fs;break;case Ps.translation:case Ps.scale:h=Es;break;default:n.itemSize===1?h=us:h=Es;break}let f=s.interpolation!==void 0?C1[s.interpolation]:Xs,u=this._getArrayFromAccessor(n);for(let d=0,p=c.length;d<p;d++){let _=new h(c[d]+"."+Ps[r.path],t.array,u,f);s.interpolation==="CUBICSPLINE"&&this._createCubicSplineTrackInterpolant(_),o.push(_)}return o}_getArrayFromAccessor(e){let t=e.array;if(e.normalized){let n=Xf(t.constructor),s=new Float32Array(t.length);for(let r=0,o=t.length;r<o;r++)s[r]=t[r]*n;t=s}return t}_createCubicSplineTrackInterpolant(e){e.createInterpolant=function(n){let s=this instanceof fs?Hf:ch;return new s(this.times,this.values,this.getValueSize()/3,n)},e.createInterpolant.isInterpolantFactoryMethodGLTFCubicSpline=!0}};function U1(i,e,t){let n=e.attributes,s=new Sn;if(n.POSITION!==void 0){let a=t.json.accessors[n.POSITION],c=a.min,l=a.max;if(c!==void 0&&l!==void 0){if(s.set(new P(c[0],c[1],c[2]),new P(l[0],l[1],l[2])),a.normalized){let h=Xf(fo[a.componentType]);s.min.multiplyScalar(h),s.max.multiplyScalar(h)}}else{console.warn("THREE.GLTFLoader: Missing min/max properties for accessor POSITION.");return}}else return;let r=e.targets;if(r!==void 0){let a=new P,c=new P;for(let l=0,h=r.length;l<h;l++){let f=r[l];if(f.POSITION!==void 0){let u=t.json.accessors[f.POSITION],d=u.min,p=u.max;if(d!==void 0&&p!==void 0){if(c.setX(Math.max(Math.abs(d[0]),Math.abs(p[0]))),c.setY(Math.max(Math.abs(d[1]),Math.abs(p[1]))),c.setZ(Math.max(Math.abs(d[2]),Math.abs(p[2]))),u.normalized){let _=Xf(fo[u.componentType]);c.multiplyScalar(_)}a.max(c)}else console.warn("THREE.GLTFLoader: Missing min/max properties for accessor POSITION.")}}s.expandByVector(a)}i.boundingBox=s;let o=new qn;s.getCenter(o.center),o.radius=s.min.distanceTo(s.max)/2,i.boundingSphere=o}function y0(i,e,t){let n=e.attributes,s=[];function r(o,a){return t.getDependency("accessor",o).then(function(c){i.setAttribute(a,c)})}for(let o in n){let a=Wf[o]||o.toLowerCase();a in i.attributes||s.push(r(n[o],a))}if(e.indices!==void 0&&!i.index){let o=t.getDependency("accessor",e.indices).then(function(a){i.setIndex(a)});s.push(o)}return Dt.workingColorSpace!==Hn&&"COLOR_0"in n&&console.warn(`THREE.GLTFLoader: Converting vertex colors from "srgb-linear" to "${Dt.workingColorSpace}" not supported.`),Wi(i,e),U1(i,e,t),Promise.all(s).then(function(){return e.targets!==void 0?I1(i,e.targets,t):i})}var Kf=i=>/\[([a-z0-9_]+)\]/.exec(i)?.[1];async function S0(i){let e=new oh,t=new Map;return await Promise.all([...new Set(i)].map(async n=>{let s=await fetch(`mau/${n}.glb`);if(!s.ok)return;let{scene:r}=await e.parseAsync(await s.arrayBuffer(),"");r.updateMatrixWorld(!0),t.set(n,r)})),t}function Yf(i,e,t,n=!0){let s={value:0},r=[];for(let[c,l]of e){let h=t.filter(u=>u.ma===c);if(!h.length)continue;let f=[];l.traverse(u=>{if(!u.isMesh)return;let d=u.material;d.name==="kinh"&&Object.assign(d,{roughness:.06,metalness:.75}),(d.transparent||d.alphaTest>0)&&d.map&&(Object.assign(d,{transparent:!1,depthWrite:!0,alphaTest:d.alphaTest||.4,alphaToCoverage:!0,side:cn}),d.onBeforeCompile=g=>{g.uniforms.gio=s,g.fragmentShader=g.fragmentShader.replace("#include <normal_fragment_begin>",It.normal_fragment_begin.replace(/float faceDirection = [^;]+;/,"float faceDirection = 1.0;")),g.vertexShader=g.vertexShader.replace("#include <common>",`#include <common>
uniform float gio;`).replace("#include <begin_vertex>",`#include <begin_vertex>
{vec3 g=(instanceMatrix*vec4(position,1.)).xyz;transformed+=vec3(sin(gio*1.7+g.x*.6+g.y),0.,cos(gio*1.3+g.z*.6+g.y))*.012*max(position.y,0.)*.6;}`)}),d.map&&(d.map.anisotropy=8);let _=new Qn(u.geometry,d,h.length);_.castShadow=n&&!d.transparent,_.receiveShadow=!0,_.frustumCulled=!1,i.add(_),f.push([_,u.matrixWorld.clone()])}),r.push({l:h,ve:f})}let o=new rt,a=new rt;return(c,l)=>{s.value=l;for(let{l:h,ve:f}of r){let u=h.some(d=>c>d.tu);for(let[d,p]of f)d.visible=u,u&&(h.forEach((_,g)=>{let m=ft(nt(c,_.tu,_.den)),v=Math.max(1e-4,_.cay?m*(.4+.6*m):m);a.makeScale(v,Math.max(1e-4,m),v),d.setMatrixAt(g,o.copy(_.M).multiply(a).multiply(p))}),d.instanceMatrix.needsUpdate=!0)}}}var Zf=new ot().setRGB(.62,.76,.92),O1=new ot().setRGB(.4,.45,.5),lh=8;function b0(i,e){return new vt(new Si(1500,48,24),new bn({side:Tn,depthWrite:!1,fog:!1,uniforms:{sd:{value:i.clone()},hz:{value:Zf.clone()},may:{value:0}},vertexShader:"varying vec3 d;void main(){d=position;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}",fragmentShader:ao+`varying vec3 d;uniform vec3 sd,hz;uniform float may;void main(){vec3 v=normalize(d);float h=max(${e?"abs(v.y)*1.5+.05":"v.y"},0.);vec3 c=mix(hz,${e?"vec3(.17,.30,.44)":"vec3(.045,.19,.58)"},1.-exp(-h*6.));
 vec2 q=v.xz/(h+.16);float f=fbm(q*.9+3.);float m=smoothstep(.47,.70,f)*smoothstep(.0,.10,h);float l=fbm(q*.9+3.+sd.xz*.12);vec3 cl=mix(vec3(1.18),vec3(.80,.85,.92),clamp((l-.45)*2.2,0.,1.));c=mix(c,cl,m*.82);c=mix(c,hz*mix(.72,1.05,l)*mix(1.,.8,h),may*.94);
 float g=max(dot(v,sd),0.);c+=vec3(1.,.86,.62)*(pow(g,14.)*.22+pow(g,400.)*2.5)*(1.-may);gl_FragColor=vec4(c,1.);}`}))}function F1(i){let e=[],t=(s,r)=>{let o=new Float32Array(s.length);for(let a=0;a<s.length;a+=3)for(let c=0;c<3;c++)o[a+c]=r[c]+s[a]*r[3+c]+s[a+1]*r[6+c]+s[a+2]*r[9+c];return o},n=s=>{if(e[s])return e[s];let r=i.khuon[s],o=r.khoi.map(a=>[a[0],Float32Array.from(a.slice(1))]);for(let a of r.con)for(let[c,l]of n(a[0]))o.push([c,t(l,a.slice(1))]);return e[s]=o};return{lay:n,nhan:t}}async function T0(i,e){let t=new yi,n={uT:{value:0}},s={value:0},{lay:r,nhan:o}=F1(e),a=e.raTien[0]||0,c=-(e.raTien[1]||0),l=Math.hypot(a,c)||1,h=-(a/l)||(l===1&&!a&&!c?1:0),f=-(c/l)||0,u=E=>{for(let O=0;O<E.length;O+=3){let te=E[O]/1e3,se=E[O+2]/1e3,me=-E[O+1]/1e3;E[O]=te*h+me*f,E[O+1]=se,E[O+2]=-te*f+me*h}return E},d=e.lanCan===!1?[]:["xe_sedan_trang","xe_sedan_bac","xe_suv_den","xe_suv_do","xe_gam_cao_xanh","xe_van_trang"];e.banSao=e.banSao.filter(E=>!/\[(cay|bui)_/.test(E[2]));let p=await S0([...e.banSao.map(E=>Kf(E[2])).filter(Boolean),...d]),_=[];e.banSao=e.banSao.filter(E=>{let O=Kf(E[2]);if(!p.has(O))return!0;let[te,se,me,xe]=[0,1,2,3].map(de=>new P(...u(E.slice(3+de*3,6+de*3)))),Ze=de=>de.multiplyScalar(1e3);return _.push({ma:O,ten:E[2],M:new rt().makeBasis(Ze(se),Ze(xe),Ze(me).negate()).setPosition(te)}),!1});let g=e.banSao.filter(E=>!/^Xe tải/.test(E[2])).map(E=>{let O=r(E[0]).map(([me,xe])=>[me,u(o(xe,E.slice(3)))]),te=new Sn,se=new P;for(let[,me]of O)for(let xe=0;xe<me.length;xe+=3)te.expandByPoint(se.set(me[xe],me[xe+1],me[xe+2]));return{nhan:E[1],ten:E[2],hinh:O,h:te}});e.khuon=e.banSao=null;let m=E=>g.filter(E).reduce((O,te)=>O.union(te.h),new Sn),v=m(E=>/^(Cột|Panel tường|Tôn tường|Tường bao|Tôn mái|Ốp mặt ngoài)$/.test(E.nhan)),M=m(E=>E.nhan==="Nền");M.isEmpty()&&(M=v.clone());let y=m(E=>E.nhan==="Móng"),A=m(E=>/^Hàng rào/.test(E.nhan)&&E.h.min.y<9),S=m(E=>/^(Panel tường|Tôn tường|Tường bao)$/.test(E.nhan)),x=g.filter(E=>E.nhan==="Cột"&&/^Cột (biên|giữa)/.test(E.ten)),b=M.getCenter(new P),I=M.getSize(new P),R=Math.max(1,Math.hypot(I.x,I.z)/108),L=A.isEmpty()?[M.min.x-15,M.min.z-15,M.max.x+15,M.max.z+15]:[A.min.x,A.min.z,A.max.x,A.max.z],B=e.san.map(E=>E/1e3),U=E=>{if(!B.length)return 0;let O=0;return B.forEach((te,se)=>{Math.abs(E.h.max.y-te)<Math.abs(E.h.max.y-B[O])&&(O=se)}),O+2},G=B.map((E,O)=>{let te=g.filter(se=>se.nhan==="Sàn"&&U(se)===O+2).map(se=>se.h.min.y);return[te.length?Math.max(E-.6,Math.min(...te)):E-.15,E]}),W=e.btct,Q=g.find(E=>E.nhan==="Kèo, dầm mái"),k=!Q||!/bê tông/i.test(e.vatLieu[Q.hinh[0][0]].ten),J=g.filter(E=>E.nhan==="Cọc").map(({h:E,hinh:O})=>({tron:O.reduce((te,[,se])=>te+se.length/9,0)>12,x:(E.min.x+E.max.x)/2,z:(E.min.z+E.max.z)/2,dinh:E.max.y,dai:E.max.y-E.min.y,canh:E.max.x-E.min.x})),j=J.length?Math.round(J[0].canh*1e3):0,re=p0({btct:W,keoThep:k,soTang:B.length+1,coc:J.length?{ten:`Ép ${J.length} cọc ${J[0].tron?"tròn D"+j:j+"×"+j}`,tron:J[0].tron}:null,vanPhong:!B.length&&g.some(E=>E.nhan==="Sàn"),coMua:e.coMua,tienDo:e.tienDo}),Z=re.cot.map((E,O)=>new P(O?G[O-1][0]-.3:-5,O<G.length?G[O][0]-.3:99,E.do_+.05));for(;Z.length<lh;)Z.push(new P(0,0,1e6));n.uCot={value:Z.slice(0,lh)},n.uC={value:new Bt(b.x,b.z,I.x/2,I.z/2)},n.uL={value:new ye(1/I.x,-M.min.x/I.x)};let he=E=>(E.onBeforeCompile=O=>{Object.assign(O.uniforms,n),O.vertexShader=O.vertexShader.replace("#include <common>",`#include <common>
uniform float uT;uniform vec3 uCot[${lh}];attribute vec4 aD;attribute vec3 aK;varying vec3 vK;varying vec3 vP;`).replace("#include <begin_vertex>",`#include <begin_vertex>
 {float t=(uT-aD.w)/aK.x;vK=vec3(aK.y,clamp(t,0.,1.),aK.z);vP=position;float p=clamp(t,0.,1.);p=1.-pow(1.-p,3.);
 if(t<=0.)transformed=vec3(0.,-300.,0.);else if(aK.y==4.){float lv=-5.;for(int j=0;j<${lh};j++){float q=clamp((uT-uCot[j].z-aK.z*.9)/.45,0.,1.);if(q>0.)lv=max(lv,q>=1.?uCot[j].y:mix(uCot[j].x,min(uCot[j].y,uCot[j].x+14.),q));}transformed.y=min(position.y,lv);}else if(aK.y==1.)transformed.y=mix(aK.z,position.y,p);else if(aK.y==0.)transformed+=aD.xyz*(1.-p);}`),O.fragmentShader=O.fragmentShader.replace("#include <common>",`#include <common>
varying vec3 vK;varying vec3 vP;uniform vec4 uC;uniform vec2 uL;`).replace(/void main\(\) \{/,"void main() {if(abs(vK.x-2.)<.5){vec2 q=vP.xz-uC.xy;float e=length(max(abs(q)-uC.zw,0.));if(e>vK.y*vK.z)discard;}if(abs(vK.x-3.)<.5){if(1.-(vP.x*uL.x+uL.y)>vK.y*1.02)discard;}"),E.userData.them&&E.userData.them(O)},E.customProgramCacheKey=()=>"dung"+(E.userData.khoa||""),E),Re=[],V=[],ue=e.vatLieu.map(()=>[]);for(let E of g){if(E.nhan==="Cọc")continue;let O=E.h.getCenter(new P),te=E.nhan==="Cột"&&!x.includes(E),se=re.hien[te?"Cột phụ":E.nhan]??re.hien["*"];E.nhan==="Cảnh quan"&&/^(Xe|Người)/.test(E.ten)&&(se=re.hien.xe),(E.nhan==="Sàn"||E.nhan==="Dầm sàn")&&(se=re.hienSan(E.nhan,U(E)));let[me,xe,Ze,de,gt]=se,Xe=Lt(1-(O.x-M.min.x)/I.x);gt==="ra"&&(Xe=Math.min(1,Math.hypot(Math.max(Math.abs(O.x-b.x)-I.x/2,0),Math.max(Math.abs(O.z-b.z)-I.z/2,0))/45)),gt==="cao"&&(Xe=.35*Xe+.65*Lt((O.y-v.min.y)/(v.max.y-v.min.y)));let be=Ze>=2?xe-me:Math.min(1.1,xe-me),xt=Ze>=2?me:me+(xe-me-be)*Xe,Vt=[0,0,0],Ot=0;if(Ze===0)if(de==="ngoai"){let zn=[[O.x-v.min.x,-3,0],[v.max.x-O.x,3,0],[O.z-v.min.z,0,-3],[v.max.z-O.z,0,3]].sort((kn,Qt)=>kn[0]-Qt[0])[0];Vt=[zn[1],0,zn[2]]}else Vt=[0,de,0];else Ze===1?Ot=E.h.min.y:Ze===2?Ot=de*R:Ze===4&&(Ot=Xe);/^(Cột|Dầm sàn|Kèo, dầm mái|Xà gồ|Tôn mái)$/.test(E.nhan)&&Re.push({c:O,xong:xt+be*.7,dinh:E.h.max.y,doc:E.h.max.x-E.h.min.x>E.h.max.z-E.h.min.z}),W&&x.includes(E)&&V.push({x:O.x,z:O.z,bx:E.h.max.x-E.h.min.x,bz:E.h.max.z-E.h.min.z,u:Xe,dinh:E.h.max.y});for(let[zn,kn]of E.hinh)ue[zn].push([kn,[...Vt,xt],[be,Ze,Ot]])}for(let E of _){let O=/^(Xe|Người)/.test(E.ten),[te,se]=re.hien[O?"xe":"Cảnh quan"],me=E.M.elements,xe=Math.min(1,Math.hypot(Math.max(Math.abs(me[12]-b.x)-I.x/2,0),Math.max(Math.abs(me[14]-b.z)-I.z/2,0))/45);Object.assign(E,{cay:!O,tu:qe(te,se-.9,xe),den:qe(te,se-.9,xe)+.9})}let we=Yf(t,p,_),pe=new P(-.95,1.02,.85).normalize(),_e=b0(pe),ge=new yi;ge.add(_e,new vt(new Zo(1400,40).rotateX(-Math.PI/2).translate(0,-3,0),new Yn({color:9278596})));let wt=new so(i);t.environment=wt.fromScene(ge,0,1,3e3).texture,t.environmentIntensity=.62;let Ve=new yi;Ve.add(b0(pe,!0));let $e=wt.fromScene(Ve,0,1,3e3).texture;_e.scale.setScalar(R),t.add(_e),t.fog=new Bo(Zf,340*R,1700*R);let dt=new js(16772304,4.9);dt.target.position.copy(b),dt.castShadow=!0;let le=Math.max(I.x,I.z)*.5+48;Object.assign(dt.shadow.camera,{left:-le,right:le,top:le,bottom:-le,near:20,far:300+2*le}),dt.shadow.mapSize.setScalar(Math.min(5120,i.capabilities.maxTextureSize)),dt.shadow.bias=-25e-5,dt.shadow.normalBias=.06,dt.shadow.radius=2.2,t.add(dt,dt.target);let Ae=null,Te=(E,O)=>{let te=new P(-Math.cos(E)*Math.cos(O),Math.sin(O),Math.sin(E)*Math.cos(O));_e.material.uniforms.sd.value.copy(te),dt.position.copy(b).addScaledVector(te,130+le),Ae?.datNang(te,_e.material.uniforms.may.value)},Ne=new Js,Se={};for(let E of new Set(["co",...e.vatLieu.map(O=>O.van).filter(Boolean)])){let O=await Ne.loadAsync(`van/${E}.jpg`);O.wrapS=O.wrapT=Li,O.colorSpace=Yt,O.anisotropy=8,Se[E]=O}let Be=0;e.vatLieu.forEach((E,O)=>{let te=ue[O];if(!te.length)return;let se=te.reduce((Ot,zn)=>Ot+zn[0].length/3,0);Be+=se/3;let me=new Float32Array(se*3),xe=new Int8Array(se*3),Ze=new Float32Array(se*4),de=new Float32Array(se*3),gt=0;for(let[Ot,zn,kn]of te){me.set(Ot,gt*3);for(let Qt=0;Qt<Ot.length;Qt+=9){let Ls=Ot[Qt+3]-Ot[Qt],Ns=Ot[Qt+4]-Ot[Qt+1],Rn=Ot[Qt+5]-Ot[Qt+2],Ji=Ot[Qt+6]-Ot[Qt],Ds=Ot[Qt+7]-Ot[Qt+1],Us=Ot[Qt+8]-Ot[Qt+2],ji=Ns*Us-Rn*Ds,Os=Rn*Ji-Ls*Us,N=Ls*Ds-Ns*Ji,z=127/(Math.hypot(ji,Os,N)||1);for(let ee=0;ee<3;ee++)xe.set([ji*z,Os*z,N*z],gt*3+Qt+ee*3)}for(let Qt=0;Qt<Ot.length/3;Qt++,gt++)Ze.set(zn,gt*4),de.set(kn,gt*3)}te.length=0;let Xe=new Zt;Xe.setAttribute("position",new tn(me,3)),Xe.setAttribute("normal",new tn(xe,3,!0)),Xe.setAttribute("aD",new tn(Ze,4)),Xe.setAttribute("aK",new tn(de,3));let be=new Ln({color:new ot().setRGB(E.mau[0]/255,E.mau[1]/255,E.mau[2]/255,Yt),roughness:E.nham,metalness:E.kim*.7,side:cn}),xt=E.duc;if(/kính/i.test(E.ten)&&!/đố|khung/i.test(E.ten)&&(Object.assign(be,{envMap:$e,roughness:.04,metalness:0,envMapIntensity:2.2}),/phản quang/.test(E.ten)?(be.color.setRGB(.4,.5,.56),Object.assign(be,{metalness:.92,envMapIntensity:1.05,roughness:.03}),xt=.93):/tối/.test(E.ten)&&(be.color.setRGB(.2,.27,.33),Object.assign(be,{metalness:.9,envMapIntensity:1}))),xt<1&&Object.assign(be,{transparent:!0,opacity:xt,depthWrite:!1}),E.van){be.userData.khoa=E.van,E.van==="co"?be.color.setRGB(.72,.65,.86):be.color.setRGB(1,1,1);let Ot=(E.coVan/1e3).toFixed(2),zn=(E.coVan/270).toFixed(2);be.userData.them=kn=>{kn.uniforms.van={value:Se[E.van]},kn.fragmentShader=kn.fragmentShader.replace("#include <common>",ao+`
#include <common>
uniform sampler2D van;`).replace("#include <color_fragment>",`{vec3 nn=abs(normalize(cross(dFdx(vP),dFdy(vP))));vec2 u=nn.y>.6?vP.xz:nn.x>.6?vP.zy:vP.xy;vec3 a=texture2D(van,u/${Ot}).rgb;vec3 b=texture2D(van,u.yx/${zn}+.37).rgb;diffuseColor.rgb*=mix(a,b,.4)*mix(.86,1.12,fbm(u*.12));}`)}}let Vt=new vt(Xe,he(be));Vt.frustumCulled=!1,Vt.receiveShadow=!0,Vt.castShadow=xt>.8,Vt.customDepthMaterial=he(new Kr({depthPacking:Fu,side:cn})),be.transparent&&(Vt.renderOrder=5),t.add(Vt)});let{min:ie,max:ze}=M,Ue=ie.x,it=ze.x,F=ie.z,bt=ze.z,ke=2.4,st=Math.min(-.3,e.cotNgoai/1e3-.22),Me=Math.min(st-.8,(y.isEmpty()?st-1:y.min.y)-.06),St={L:re,hop:v,lo:L,nen:M,thap:W&&G.length>0};Ae=e.lanCan===!1?null:f0(i,t,St,b,st,e.rong/e.cao);let tt=(E,O=[])=>{let te=d.filter(se=>se.startsWith(E)&&p.has(se));return te.length?O.map((se,me)=>({ma:te[me*7%te.length],M:se,tu:-1e4,den:-9e3,cay:!0})):[]},ht=tt("xe_",Ae?.xe),C=Ae?.chay??[],w=tt("xe_",C.map(()=>new rt)),Y=Yf(t,p,[...ht,...w],!1),fe=(E,O)=>{w.forEach((te,se)=>{let[me,xe,Ze,de]=C[se],gt=(xe+O*Ze)%700;te.M.makeRotationY(-de*(Math.PI/2)).setPosition(me,st+.06,b.z+de*(gt-350))}),Y(E,O)},oe=1400*R,Ie=new Ui([[-oe,-oe],[oe,-oe],[oe,oe],[-oe,oe]].map(E=>new ye(E[0]+b.x,E[1]+b.z)));Ie.holes.push(new Ys([[Ue-ke,F-ke],[Ue-ke,bt+ke],[it+ke,bt+ke],[it+ke,F-ke]].map(E=>new ye(E[0],E[1]))));let Ce=(E,O)=>{let te=new Ln({roughness:.95,side:cn});return te.onBeforeCompile=se=>{se.uniforms.van={value:Se.co},se.uniforms.uot=s,se.uniforms.lo={value:new Bt(...L)},se.uniforms.dg={value:new P(Ue-38,it+12.5,bt+15)},se.vertexShader=se.vertexShader.replace("#include <common>",`#include <common>
varying vec3 vP;`).replace("#include <begin_vertex>",`#include <begin_vertex>
vP=(modelMatrix*vec4(position,1.)).xyz;`),se.fragmentShader=se.fragmentShader.replace("#include <common>",ao+`
#include <common>
varying vec3 vP;uniform sampler2D van;uniform vec4 lo;uniform vec3 dg;uniform float uot;`).replace("#include <roughnessmap_fragment>",`#include <roughnessmap_fragment>
{float vu=smoothstep(.5,.66,fbm(vP.xz*.34+9.));vu*=smoothstep(1.02,1.2,diffuseColor.r/max(diffuseColor.g,.001));diffuseColor.rgb*=1.-uot*(.2+.2*vu);roughnessFactor=mix(roughnessFactor,mix(.75,.34,vu),uot);}`).replace("#include <color_fragment>","{vec3 d=mix(vec3(.30,.215,.14),vec3(.42,.32,.22),fbm(vP.xz*.35))*mix(.8,1.12,fbm(vP.xz*2.3+vP.y));"+O+"}"),E==="datCo"&&Ae?.nhanBong(se)},te.customProgramCacheKey=()=>E,te},ae=new vt(new ra(Ie).rotateX(Math.PI/2).translate(0,st,0),Ce("datCo","vec2 q=vP.xz;float e=max(max(lo.x-q.x,q.x-lo.z),max(lo.y-q.y,q.y-lo.w));vec3 co=texture2D(van,q/2.5).rgb;float xa=smoothstep(15.,70.,e);co=mix(mix(co,vec3(.205,.275,.105),.35),vec3(.20,.27,.11),xa);co=mix(co,vec3(.36,.36,.19),smoothstep(.45,.75,fbm(q*.011+4.))*.55)*mix(.70,1.2,fbm(q*.045))*mix(.88,1.1,fbm(q*.5));co=mix(vec3(dot(co,vec3(.3,.59,.11))),co,.74)*vec3(.84,.86,.9);float ro=clamp(1.25-(fwidth(q.x)+fwidth(q.y))*2.2,0.,1.);co*=mix(1.,mix(.62,1.32,vn(q*2.6)*.55+vn(q*7.1+3.)*.45),ro*.8);d*=mix(1.,mix(.74,1.2,vn(q*3.1+7.)*.5+vn(q*9.3)*.5),ro*.7);float cx=vn(q*1.3)*.5+vn(q*4.7+2.)*.3+vn(q*13.)*.2;co*=mix(1.,mix(.55,1.35,smoothstep(.25,.75,cx)),clamp(1.1-(fwidth(q.x)+fwidth(q.y))*1.2,0.,1.)*.6);co=mix(co,d*.9,smoothstep(.66,.80,fbm(q*.07+13.)+cx*.12)*.55*xa);float vx=abs(abs(fract(vn(q*.02)*2.+q.y*.043)-.5)*23.-1.1);d*=1.-.16*smoothstep(.35,.1,vx)*smoothstep(.35,.6,fbm(q*.05+2.));float g=min(abs(q.x-dg.x)-4.5,abs(q.x-dg.y)-5.);g=max(g,q.y-dg.z);g+=fbm(q*.35)*4.-2.+(cx-.5)*2.6;co=mix(d*.95,co,smoothstep(-.25,.45,g));diffuseColor.rgb=mix(d,co,smoothstep(-.3,.6,e+fbm(q*.3)*5.-2.5+(cx-.5)*3.));"));ae.receiveShadow=!0,t.add(ae);let ce=new vt(new Wn(it-Ue+2*ke,st-Me,bt-F+2*ke).translate(b.x,(st+Me)/2,b.z),Ce("ho","diffuseColor.rgb=d*.92;"));ce.receiveShadow=!0,ce.material.side=Tn,t.add(ce);let Pe=i0(t,{x0:Ue,x1:it,z0:F,z1:bt,yd:st,yh:Me,ex:ke,TV:Re,cot:V,san:G,coc:J,dat:Ce("lop","diffuseColor.rgb=d*.95;"),cao:v.max.y,caoTuong:S.isEmpty()?v.max.y:Math.min(S.max.y,v.max.y),caoCot:V.length?Math.min(...V.map(E=>E.dinh)):v.max.y,sanTruoc:Math.max(8,Ue-L[0])},re,W),je=(E,O)=>{Pe(E,O),we(E,O),fe(E,O),n.uT.value=E;let te=re.troi(E);_e.material.uniforms.may.value=te.may,_e.material.uniforms.hz.value.lerpColors(Zf,O1,te.may),t.fog.color.copy(_e.material.uniforms.hz.value),t.fog.far=qe(1700,800,te.may)*R,dt.intensity=qe(4.9,.9,te.may),t.environmentIntensity=qe(.56,.95,te.may),s.value=te.uot;let se=Lt((E-4.7)/1.2),me=se*se*(3-2*se);ce.scale.y=Math.max(1e-4,1-me),ce.position.y=(st-.012)*me};return{s:t,...St,coMauXe:ht.length>0||_.some(E=>/^Xe/.test(E.ten)),soLanCan:Ae?.so||0,dat:je,datNang:Te,soTamGiac:Be}}var w0="rgba(12,24,38,.8)",B1="#4dbe48",z1="rgb(62,80,97)",A0="rgb(170,190,206)",hh="rgb(200,214,226)",uh=(i,e)=>`${e} ${i}px Inter, "Segoe UI", Roboto, "Noto Sans", Arial, sans-serif`,k1=["Chủ nhật","Thứ Hai","Thứ Ba","Thứ Tư","Thứ Năm","Thứ Sáu","Thứ Bảy"];function G1(i,e){let t=new Date(i+"T00:00:00Z");t.setUTCDate(t.getUTCDate()+e-1);let n=s=>String(s).padStart(2,"0");return`${k1[t.getUTCDay()]} ${n(t.getUTCDate())}/${n(t.getUTCMonth()+1)}/${t.getUTCFullYear()}`}function V1(i,e,t,n){i.save(),i.translate(e,t);let s=i.globalAlpha;i.globalAlpha=s*(1-n),i.fillStyle=i.strokeStyle="#ffc83d",i.lineWidth=4,i.lineCap="round",i.beginPath(),i.arc(0,0,13,0,7),i.fill(),i.beginPath();for(let r=0;r<8;r++){let o=Math.cos(r*Math.PI/4),a=Math.sin(r*Math.PI/4);i.moveTo(o*20,a*20),i.lineTo(o*26,a*26)}i.stroke(),i.globalAlpha=s*n,i.fillStyle="#d5e0ea";for(let[r,o,a]of[[-12,0,11],[3,-8,15],[17,1,10]])i.beginPath(),i.arc(r,o,a,0,7),i.fill();i.fillRect(-12,0,29,11),i.strokeStyle="#6fb7f2",i.beginPath();for(let r of[-10,2,14])i.moveTo(r,18),i.lineTo(r-4,27);i.stroke(),i.restore()}function E0(i,e,t,n,s){if(s<=0)return;let r=(_,g,m,v,M,y)=>{i.fillStyle=y,i.beginPath(),i.roundRect(_,g,m-_,v-g,M),i.fill()},o=(_,g,m,v,M,y,A)=>(i.font=uh(v,M),i.fillStyle=y,A?i.fillText(_,g,m,A):i.fillText(_,g,m),i.measureText(_).width),a=(_,g,m)=>{r(72,_,456,_+g,g/2,z1),r(72,_,72+Math.max(g,384*m),_+g,g/2,B1)};i.save(),i.scale(e/1080,e/1080),i.globalAlpha=Lt(s),i.textBaseline="alphabetic";let c=t.ngay(n),l=c>=t.tongNgay-.01,h=l?t.tongNgay:Math.floor(c),f=t.troi(n),u=(_,g,m)=>{i.font=uh(19,500),o(_,456-i.measureText(_).width,g,19,500,m)};r(48,44,480,236,14,w0),o("CÒN LẠI (DỰ KIẾN)",72,79,19,600,A0);let d=o(String(t.tongNgay-h),72,148,62,700,"#fff");o("ngày",84+d,148,25,600,hh),V1(i,424,90,f.may),u(f.mua>.4?"Mưa":f.may>.5?"Nhiều mây":"Nắng",150,hh),o(G1(t.khoiCong,h),72,192,22,600,"#fff"),u(`Ngày ${h}/${t.tongNgay}`,192,hh),a(212,8,c/t.tongNgay);let p=t.viec.filter(_=>_.o[0]<=n&&n<_.o[1]).slice(-3);r(48,248,480,314+Math.max(1,p.length)*62,14,w0),o(p.length?"ĐANG THI CÔNG":l?"HOÀN THÀNH":"CHUẨN BỊ",72,285,19,600,A0),p.length||o(l?"Bàn giao công trình":"Tập kết máy, vật tư",72,332,30,700,"#fff"),p.forEach((_,g)=>{let m=298+g*62,v=Lt((n-_.o[0])/(_.o[1]-_.o[0])),M=`${Math.floor(v*100)}%`;i.font=uh(21,500);let y=i.measureText(M).width;o(M,456-y,m+24,21,500,hh),o(_.ten,72,m+24,25,600,"#fff",384-y-14),a(m+38,7,v)}),i.restore()}function C0(i,e,t,n){n<=0||(i.save(),i.globalAlpha=.75*Lt(n),i.font=uh(Math.round(t/64),500),i.textAlign="right",i.shadowColor="rgba(0,0,0,.7)",i.shadowBlur=t/180,i.fillStyle="#fff",i.fillText("Mẫu xe: asam-openx-assets, Persival GmbH, CC BY 4.0",e-t/45,t-t/45),i.restore())}var od=(i,e,t)=>{if(!e.has(i))throw TypeError("Cannot "+t)},H=(i,e,t)=>(od(i,e,"read from private field"),t?t.call(i):e.get(i)),Nt=(i,e,t)=>{if(e.has(i))throw TypeError("Cannot add the same private member more than once");e instanceof WeakSet?e.add(i):e.set(i,t)},Cn=(i,e,t,n)=>(od(i,e,"write to private field"),n?n.call(i,t):e.set(i,t),t),H1=(i,e,t,n)=>({set _(s){Cn(i,e,s,t)},get _(){return H(i,e,n)}}),kt=(i,e,t)=>(od(i,e,"access private method"),t),Gt=new Uint8Array(8),Yi=new DataView(Gt.buffer),yn=i=>[(i%256+256)%256],Xt=i=>(Yi.setUint16(0,i,!1),[Gt[0],Gt[1]]),W1=i=>(Yi.setInt16(0,i,!1),[Gt[0],Gt[1]]),I0=i=>(Yi.setUint32(0,i,!1),[Gt[1],Gt[2],Gt[3]]),et=i=>(Yi.setUint32(0,i,!1),[Gt[0],Gt[1],Gt[2],Gt[3]]),X1=i=>(Yi.setInt32(0,i,!1),[Gt[0],Gt[1],Gt[2],Gt[3]]),ur=i=>(Yi.setUint32(0,Math.floor(i/2**32),!1),Yi.setUint32(4,i,!1),[Gt[0],Gt[1],Gt[2],Gt[3],Gt[4],Gt[5],Gt[6],Gt[7]]),ad=i=>(Yi.setInt16(0,2**8*i,!1),[Gt[0],Gt[1]]),qi=i=>(Yi.setInt32(0,2**16*i,!1),[Gt[0],Gt[1],Gt[2],Gt[3]]),$f=i=>(Yi.setInt32(0,2**30*i,!1),[Gt[0],Gt[1],Gt[2],Gt[3]]),di=(i,e=!1)=>{let t=Array(i.length).fill(null).map((n,s)=>i.charCodeAt(s));return e&&t.push(0),t},xh=i=>i&&i[i.length-1],cd=i=>{let e;for(let t of i)(!e||t.presentationTimestamp>e.presentationTimestamp)&&(e=t);return e},Ki=(i,e,t=!0)=>{let n=i*e;return t?Math.round(n):n},P0=i=>{let e=i*(Math.PI/180),t=Math.cos(e),n=Math.sin(e);return[t,n,0,-n,t,0,0,0,1]},L0=P0(0),N0=i=>[qi(i[0]),qi(i[1]),$f(i[2]),qi(i[3]),qi(i[4]),$f(i[5]),qi(i[6]),qi(i[7]),$f(i[8])],ka=i=>!i||typeof i!="object"?i:Array.isArray(i)?i.map(ka):Object.fromEntries(Object.entries(i).map(([e,t])=>[e,ka(t)])),xo=i=>i>=0&&i<2**32,fn=(i,e,t)=>({type:i,contents:e&&new Uint8Array(e.flat(10)),children:t}),sn=(i,e,t,n,s)=>fn(i,[yn(e),I0(t),n??[]],s),q1=i=>{let e=512;return i.fragmented?fn("ftyp",[di("iso5"),et(e),di("iso5"),di("iso6"),di("mp41")]):fn("ftyp",[di("isom"),et(e),di("isom"),i.holdsAvc?di("avc1"):[],di("mp41")])},Jf=i=>({type:"mdat",largeSize:i}),K1=i=>({type:"free",size:i}),fh=(i,e,t=!1)=>fn("moov",null,[Y1(e,i),...i.map(n=>Z1(n,e)),t?AS(i):null]),Y1=(i,e)=>{let t=Ki(Math.max(0,...e.filter(o=>o.samples.length>0).map(o=>{let a=cd(o.samples);return a.presentationTimestamp+a.duration})),ed),n=Math.max(...e.map(o=>o.id))+1,s=!xo(i)||!xo(t),r=s?ur:et;return sn("mvhd",+s,0,[r(i),r(i),et(ed),r(t),qi(1),ad(1),Array(10).fill(0),N0(L0),Array(24).fill(0),et(n)])},Z1=(i,e)=>fn("trak",null,[$1(i,e),J1(i,e)]),$1=(i,e)=>{let t=cd(i.samples),n=Ki(t?t.presentationTimestamp+t.duration:0,ed),s=!xo(e)||!xo(n),r=s?ur:et,o;return i.info.type==="video"?o=typeof i.info.rotation=="number"?P0(i.info.rotation):i.info.rotation:o=L0,sn("tkhd",+s,3,[r(e),r(e),et(i.id),et(0),r(n),Array(8).fill(0),Xt(0),Xt(0),ad(i.info.type==="audio"?1:0),Xt(0),N0(o),qi(i.info.type==="video"?i.info.width:0),qi(i.info.type==="video"?i.info.height:0)])},J1=(i,e)=>fn("mdia",null,[j1(i,e),Q1(i.info.type==="video"?"vide":"soun"),eS(i)]),j1=(i,e)=>{let t=cd(i.samples),n=Ki(t?t.presentationTimestamp+t.duration:0,i.timescale),s=!xo(e)||!xo(n),r=s?ur:et;return sn("mdhd",+s,0,[r(e),r(e),et(i.timescale),r(n),Xt(21956),Xt(0)])},Q1=i=>sn("hdlr",0,0,[di("mhlr"),di(i),et(0),et(0),et(0),di("mp4-muxer-hdlr",!0)]),eS=i=>fn("minf",null,[i.info.type==="video"?tS():nS(),iS(),oS(i)]),tS=()=>sn("vmhd",0,1,[Xt(0),Xt(0),Xt(0),Xt(0)]),nS=()=>sn("smhd",0,0,[Xt(0),Xt(0)]),iS=()=>fn("dinf",null,[sS()]),sS=()=>sn("dref",0,0,[et(1)],[rS()]),rS=()=>sn("url ",0,1),oS=i=>{let e=i.compositionTimeOffsetTable.length>1||i.compositionTimeOffsetTable.some(t=>t.sampleCompositionTimeOffset!==0);return fn("stbl",null,[aS(i),yS(i),MS(i),SS(i),bS(i),TS(i),e?wS(i):null])},aS=i=>sn("stsd",0,0,[et(1)],[i.info.type==="video"?cS(OS[i.info.codec],i):xS(BS[i.info.codec],i)]),cS=(i,e)=>fn(i,[Array(6).fill(0),Xt(1),Xt(0),Xt(0),Array(12).fill(0),Xt(e.info.width),Xt(e.info.height),et(4718592),et(4718592),et(0),Xt(1),Array(32).fill(0),Xt(24),W1(65535)],[FS[e.info.codec](e),e.info.decoderConfig.colorSpace?fS(e):null]),lS={bt709:1,bt470bg:5,smpte170m:6},hS={bt709:1,smpte170m:6,"iec61966-2-1":13},uS={rgb:0,bt709:1,bt470bg:5,smpte170m:6},fS=i=>fn("colr",[di("nclx"),Xt(lS[i.info.decoderConfig.colorSpace.primaries]),Xt(hS[i.info.decoderConfig.colorSpace.transfer]),Xt(uS[i.info.decoderConfig.colorSpace.matrix]),yn((i.info.decoderConfig.colorSpace.fullRange?1:0)<<7)]),dS=i=>i.info.decoderConfig&&fn("avcC",[...new Uint8Array(i.info.decoderConfig.description)]),pS=i=>i.info.decoderConfig&&fn("hvcC",[...new Uint8Array(i.info.decoderConfig.description)]),mS=i=>{if(!i.info.decoderConfig)return null;let e=i.info.decoderConfig;if(!e.colorSpace)throw new Error("'colorSpace' is required in the decoder config for VP9.");let t=e.codec.split("."),n=Number(t[1]),s=Number(t[2]),a=(Number(t[3])<<4)+(0<<1)+Number(e.colorSpace.fullRange);return sn("vpcC",1,0,[yn(n),yn(s),yn(a),yn(2),yn(2),yn(2),Xt(0)])},gS=()=>{let t=(1<<7)+1;return fn("av1C",[t,0,0,0])},xS=(i,e)=>fn(i,[Array(6).fill(0),Xt(1),Xt(0),Xt(0),et(0),Xt(e.info.numberOfChannels),Xt(16),Xt(0),Xt(0),qi(e.info.sampleRate)],[zS[e.info.codec](e)]),_S=i=>{let e=new Uint8Array(i.info.decoderConfig.description);return sn("esds",0,0,[et(58753152),yn(32+e.byteLength),Xt(1),yn(0),et(75530368),yn(18+e.byteLength),yn(64),yn(21),I0(0),et(130071),et(130071),et(92307584),yn(e.byteLength),...e,et(109084800),yn(1),yn(2)])},vS=i=>{let e=3840,t=0,n=i.info.decoderConfig?.description;if(n){if(n.byteLength<18)throw new TypeError("Invalid decoder description provided for Opus; must be at least 18 bytes long.");let s=ArrayBuffer.isView(n)?new DataView(n.buffer,n.byteOffset,n.byteLength):new DataView(n);e=s.getUint16(10,!0),t=s.getInt16(14,!0)}return fn("dOps",[yn(0),yn(i.info.numberOfChannels),Xt(e),et(i.info.sampleRate),ad(t),yn(0)])},yS=i=>sn("stts",0,0,[et(i.timeToSampleTable.length),i.timeToSampleTable.map(e=>[et(e.sampleCount),et(e.sampleDelta)])]),MS=i=>{if(i.samples.every(t=>t.type==="key"))return null;let e=[...i.samples.entries()].filter(([,t])=>t.type==="key");return sn("stss",0,0,[et(e.length),e.map(([t])=>et(t+1))])},SS=i=>sn("stsc",0,0,[et(i.compactlyCodedChunkTable.length),i.compactlyCodedChunkTable.map(e=>[et(e.firstChunk),et(e.samplesPerChunk),et(1)])]),bS=i=>sn("stsz",0,0,[et(0),et(i.samples.length),i.samples.map(e=>et(e.size))]),TS=i=>i.finalizedChunks.length>0&&xh(i.finalizedChunks).offset>=2**32?sn("co64",0,0,[et(i.finalizedChunks.length),i.finalizedChunks.map(e=>ur(e.offset))]):sn("stco",0,0,[et(i.finalizedChunks.length),i.finalizedChunks.map(e=>et(e.offset))]),wS=i=>sn("ctts",0,0,[et(i.compositionTimeOffsetTable.length),i.compositionTimeOffsetTable.map(e=>[et(e.sampleCount),et(e.sampleCompositionTimeOffset)])]),AS=i=>fn("mvex",null,i.map(ES)),ES=i=>sn("trex",0,0,[et(i.id),et(1),et(0),et(0),et(0)]),R0=(i,e)=>fn("moof",null,[CS(i),...e.map(RS)]),CS=i=>sn("mfhd",0,0,[et(i)]),D0=i=>{let e=0,t=0,n=0,s=0,r=i.type==="delta";return t|=+r,r?e|=1:e|=2,e<<24|t<<16|n<<8|s},RS=i=>fn("traf",null,[IS(i),PS(i),LS(i)]),IS=i=>{let e=0;e|=8,e|=16,e|=32,e|=131072;let t=i.currentChunk.samples[1]??i.currentChunk.samples[0],n={duration:t.timescaleUnitsToNextSample,size:t.size,flags:D0(t)};return sn("tfhd",0,e,[et(i.id),et(n.duration),et(n.size),et(n.flags)])},PS=i=>sn("tfdt",1,0,[ur(Ki(i.currentChunk.startTimestamp,i.timescale))]),LS=i=>{let e=i.currentChunk.samples.map(_=>_.timescaleUnitsToNextSample),t=i.currentChunk.samples.map(_=>_.size),n=i.currentChunk.samples.map(D0),s=i.currentChunk.samples.map(_=>Ki(_.presentationTimestamp-_.decodeTimestamp,i.timescale)),r=new Set(e),o=new Set(t),a=new Set(n),c=new Set(s),l=a.size===2&&n[0]!==n[1],h=r.size>1,f=o.size>1,u=!l&&a.size>1,d=c.size>1||[...c].some(_=>_!==0),p=0;return p|=1,p|=4*+l,p|=256*+h,p|=512*+f,p|=1024*+u,p|=2048*+d,sn("trun",1,p,[et(i.currentChunk.samples.length),et(i.currentChunk.offset-i.currentChunk.moofOffset||0),l?et(n[0]):[],i.currentChunk.samples.map((_,g)=>[h?et(e[g]):[],f?et(t[g]):[],u?et(n[g]):[],d?X1(s[g]):[]])])},NS=i=>fn("mfra",null,[...i.map(DS),US()]),DS=(i,e)=>sn("tfra",1,0,[et(i.id),et(63),et(i.finalizedChunks.length),i.finalizedChunks.map(n=>[ur(Ki(n.startTimestamp,i.timescale)),ur(n.moofOffset),et(e+1),et(1),et(1)])]),US=()=>sn("mfro",0,0,[et(0)]),OS={avc:"avc1",hevc:"hvc1",vp9:"vp09",av1:"av01"},FS={avc:dS,hevc:pS,vp9:mS,av1:gS},BS={aac:"mp4a",opus:"Opus"},zS={aac:_S,opus:vS};var bh=class{},ld=class extends bh{constructor(){super(...arguments),this.buffer=null}},U0=class extends bh{constructor(i){if(super(),this.options=i,typeof i!="object")throw new TypeError("StreamTarget requires an options object to be passed to its constructor.");if(i.onData){if(typeof i.onData!="function")throw new TypeError("options.onData, when provided, must be a function.");if(i.onData.length<2)throw new TypeError("options.onData, when provided, must be a function that takes in at least two arguments (data and position). Ignoring the position argument, which specifies the byte offset at which the data is to be written, can lead to broken outputs.")}if(i.chunked!==void 0&&typeof i.chunked!="boolean")throw new TypeError("options.chunked, when provided, must be a boolean.");if(i.chunkSize!==void 0&&(!Number.isInteger(i.chunkSize)||i.chunkSize<1024))throw new TypeError("options.chunkSize, when provided, must be an integer and not smaller than 1024.")}},kS=class extends bh{constructor(i,e){if(super(),this.stream=i,this.options=e,!(i instanceof FileSystemWritableFileStream))throw new TypeError("FileSystemWritableFileStreamTarget requires a FileSystemWritableFileStream instance.");if(e!==void 0&&typeof e!="object")throw new TypeError("FileSystemWritableFileStreamTarget's options, when provided, must be an object.");if(e&&e.chunkSize!==void 0&&(!Number.isInteger(e.chunkSize)||e.chunkSize<=0))throw new TypeError("options.chunkSize, when provided, must be a positive integer")}},or,po,O0=class{constructor(){this.pos=0,Nt(this,or,new Uint8Array(8)),Nt(this,po,new DataView(H(this,or).buffer)),this.offsets=new WeakMap}seek(i){this.pos=i}writeU32(i){H(this,po).setUint32(0,i,!1),this.write(H(this,or).subarray(0,4))}writeU64(i){H(this,po).setUint32(0,Math.floor(i/2**32),!1),H(this,po).setUint32(4,i,!1),this.write(H(this,or).subarray(0,8))}writeAscii(i){for(let e=0;e<i.length;e++)H(this,po).setUint8(e%8,i.charCodeAt(e)),e%8===7&&this.write(H(this,or));i.length%8!==0&&this.write(H(this,or).subarray(0,i.length%8))}writeBox(i){if(this.offsets.set(i,this.pos),i.contents&&!i.children)this.writeBoxHeader(i,i.size??i.contents.byteLength+8),this.write(i.contents);else{let e=this.pos;if(this.writeBoxHeader(i,0),i.contents&&this.write(i.contents),i.children)for(let s of i.children)s&&this.writeBox(s);let t=this.pos,n=i.size??t-e;this.seek(e),this.writeBoxHeader(i,n),this.seek(t)}}writeBoxHeader(i,e){this.writeU32(i.largeSize?1:e),this.writeAscii(i.type),i.largeSize&&this.writeU64(e)}measureBoxHeader(i){return 8+(i.largeSize?8:0)}patchBox(i){let e=this.pos;this.seek(this.offsets.get(i)),this.writeBox(i),this.seek(e)}measureBox(i){if(i.contents&&!i.children)return this.measureBoxHeader(i)+i.contents.byteLength;{let e=this.measureBoxHeader(i);if(i.contents&&(e+=i.contents.byteLength),i.children)for(let t of i.children)t&&(e+=this.measureBox(t));return e}}};or=new WeakMap;po=new WeakMap;var dh,hr,Xa,Ba,ph,jf,GS=class extends O0{constructor(i){super(),Nt(this,ph),Nt(this,dh,void 0),Nt(this,hr,new ArrayBuffer(2**16)),Nt(this,Xa,new Uint8Array(H(this,hr))),Nt(this,Ba,0),Cn(this,dh,i)}write(i){kt(this,ph,jf).call(this,this.pos+i.byteLength),H(this,Xa).set(i,this.pos),this.pos+=i.byteLength,Cn(this,Ba,Math.max(H(this,Ba),this.pos))}finalize(){kt(this,ph,jf).call(this,this.pos),H(this,dh).buffer=H(this,hr).slice(0,Math.max(H(this,Ba),this.pos))}};dh=new WeakMap;hr=new WeakMap;Xa=new WeakMap;Ba=new WeakMap;ph=new WeakSet;jf=function(i){let e=H(this,hr).byteLength;for(;e<i;)e*=2;if(e===H(this,hr).byteLength)return;let t=new ArrayBuffer(e),n=new Uint8Array(t);n.set(H(this,Xa),0),Cn(this,hr,t),Cn(this,Xa,n)};var VS=2**24,HS=2,Ga,ar,za,vs,si,_h,Qf,hd,F0,ud,B0,Va,vh,fd=class extends O0{constructor(i){super(),Nt(this,_h),Nt(this,hd),Nt(this,ud),Nt(this,Va),Nt(this,Ga,void 0),Nt(this,ar,[]),Nt(this,za,void 0),Nt(this,vs,void 0),Nt(this,si,[]),Cn(this,Ga,i),Cn(this,za,i.options?.chunked??!1),Cn(this,vs,i.options?.chunkSize??VS)}write(i){H(this,ar).push({data:i.slice(),start:this.pos}),this.pos+=i.byteLength}flush(){if(H(this,ar).length===0)return;let i=[],e=[...H(this,ar)].sort((t,n)=>t.start-n.start);i.push({start:e[0].start,size:e[0].data.byteLength});for(let t=1;t<e.length;t++){let n=i[i.length-1],s=e[t];s.start<=n.start+n.size?n.size=Math.max(n.size,s.start+s.data.byteLength-n.start):i.push({start:s.start,size:s.data.byteLength})}for(let t of i){t.data=new Uint8Array(t.size);for(let n of H(this,ar))t.start<=n.start&&n.start<t.start+t.size&&t.data.set(n.data,n.start-t.start);H(this,za)?(kt(this,_h,Qf).call(this,t.data,t.start),kt(this,Va,vh).call(this)):H(this,Ga).options.onData?.(t.data,t.start)}H(this,ar).length=0}finalize(){H(this,za)&&kt(this,Va,vh).call(this,!0)}};Ga=new WeakMap;ar=new WeakMap;za=new WeakMap;vs=new WeakMap;si=new WeakMap;_h=new WeakSet;Qf=function(i,e){let t=H(this,si).findIndex(a=>a.start<=e&&e<a.start+H(this,vs));t===-1&&(t=kt(this,ud,B0).call(this,e));let n=H(this,si)[t],s=e-n.start,r=i.subarray(0,Math.min(H(this,vs)-s,i.byteLength));n.data.set(r,s);let o={start:s,end:s+r.byteLength};if(kt(this,hd,F0).call(this,n,o),n.written[0].start===0&&n.written[0].end===H(this,vs)&&(n.shouldFlush=!0),H(this,si).length>HS){for(let a=0;a<H(this,si).length-1;a++)H(this,si)[a].shouldFlush=!0;kt(this,Va,vh).call(this)}r.byteLength<i.byteLength&&kt(this,_h,Qf).call(this,i.subarray(r.byteLength),e+r.byteLength)};hd=new WeakSet;F0=function(i,e){let t=0,n=i.written.length-1,s=-1;for(;t<=n;){let r=Math.floor(t+(n-t+1)/2);i.written[r].start<=e.start?(t=r+1,s=r):n=r-1}for(i.written.splice(s+1,0,e),(s===-1||i.written[s].end<e.start)&&s++;s<i.written.length-1&&i.written[s].end>=i.written[s+1].start;)i.written[s].end=Math.max(i.written[s].end,i.written[s+1].end),i.written.splice(s+1,1)};ud=new WeakSet;B0=function(i){let t={start:Math.floor(i/H(this,vs))*H(this,vs),data:new Uint8Array(H(this,vs)),written:[],shouldFlush:!1};return H(this,si).push(t),H(this,si).sort((n,s)=>n.start-s.start),H(this,si).indexOf(t)};Va=new WeakSet;vh=function(i=!1){for(let e=0;e<H(this,si).length;e++){let t=H(this,si)[e];if(!(!t.shouldFlush&&!i)){for(let n of t.written)H(this,Ga).options.onData?.(t.data.subarray(n.start,n.end),t.start+n.start);H(this,si).splice(e--,1)}}};var WS=class extends fd{constructor(i){super(new U0({onData:(e,t)=>i.stream.write({type:"write",data:e,position:t}),chunked:!0,chunkSize:i.options?.chunkSize}))}},ed=1e3,XS=["avc","hevc","vp9","av1"],qS=["aac","opus"],KS=2082844800,YS=["strict","offset","cross-track-offset"],mt,Mt,yh,ii,Nn,En,mo,go,dd,cr,lr,Ha,td,z0,nd,k0,pd,G0,id,V0,md,H0,mh,sd,Xi,_s,gd,W0,Wa,Mh,Sh,xd,_o,qa,gh,rd,X0=class{constructor(i){if(Nt(this,td),Nt(this,nd),Nt(this,pd),Nt(this,id),Nt(this,md),Nt(this,mh),Nt(this,Xi),Nt(this,gd),Nt(this,Wa),Nt(this,Sh),Nt(this,_o),Nt(this,gh),Nt(this,mt,void 0),Nt(this,Mt,void 0),Nt(this,yh,void 0),Nt(this,ii,void 0),Nt(this,Nn,null),Nt(this,En,null),Nt(this,mo,Math.floor(Date.now()/1e3)+KS),Nt(this,go,[]),Nt(this,dd,1),Nt(this,cr,[]),Nt(this,lr,[]),Nt(this,Ha,!1),kt(this,td,z0).call(this,i),i.video=ka(i.video),i.audio=ka(i.audio),i.fastStart=ka(i.fastStart),this.target=i.target,Cn(this,mt,{firstTimestampBehavior:"strict",...i}),i.target instanceof ld)Cn(this,Mt,new GS(i.target));else if(i.target instanceof U0)Cn(this,Mt,new fd(i.target));else if(i.target instanceof kS)Cn(this,Mt,new WS(i.target));else throw new Error(`Invalid target: ${i.target}`);kt(this,id,V0).call(this),kt(this,nd,k0).call(this)}addVideoChunk(i,e,t,n){if(!(i instanceof EncodedVideoChunk))throw new TypeError("addVideoChunk's first argument (sample) must be of type EncodedVideoChunk.");if(e&&typeof e!="object")throw new TypeError("addVideoChunk's second argument (meta), when provided, must be an object.");if(t!==void 0&&(!Number.isFinite(t)||t<0))throw new TypeError("addVideoChunk's third argument (timestamp), when provided, must be a non-negative real number.");if(n!==void 0&&!Number.isFinite(n))throw new TypeError("addVideoChunk's fourth argument (compositionTimeOffset), when provided, must be a real number.");let s=new Uint8Array(i.byteLength);i.copyTo(s),this.addVideoChunkRaw(s,i.type,t??i.timestamp,i.duration,e,n)}addVideoChunkRaw(i,e,t,n,s,r){if(!(i instanceof Uint8Array))throw new TypeError("addVideoChunkRaw's first argument (data) must be an instance of Uint8Array.");if(e!=="key"&&e!=="delta")throw new TypeError("addVideoChunkRaw's second argument (type) must be either 'key' or 'delta'.");if(!Number.isFinite(t)||t<0)throw new TypeError("addVideoChunkRaw's third argument (timestamp) must be a non-negative real number.");if(!Number.isFinite(n)||n<0)throw new TypeError("addVideoChunkRaw's fourth argument (duration) must be a non-negative real number.");if(s&&typeof s!="object")throw new TypeError("addVideoChunkRaw's fifth argument (meta), when provided, must be an object.");if(r!==void 0&&!Number.isFinite(r))throw new TypeError("addVideoChunkRaw's sixth argument (compositionTimeOffset), when provided, must be a real number.");if(kt(this,gh,rd).call(this),!H(this,mt).video)throw new Error("No video track declared.");if(typeof H(this,mt).fastStart=="object"&&H(this,Nn).samples.length===H(this,mt).fastStart.expectedVideoChunks)throw new Error(`Cannot add more video chunks than specified in 'fastStart' (${H(this,mt).fastStart.expectedVideoChunks}).`);let o=kt(this,mh,sd).call(this,H(this,Nn),i,e,t,n,s,r);if(H(this,mt).fastStart==="fragmented"&&H(this,En)){for(;H(this,lr).length>0&&H(this,lr)[0].decodeTimestamp<=o.decodeTimestamp;){let a=H(this,lr).shift();kt(this,Xi,_s).call(this,H(this,En),a)}o.decodeTimestamp<=H(this,En).lastDecodeTimestamp?kt(this,Xi,_s).call(this,H(this,Nn),o):H(this,cr).push(o)}else kt(this,Xi,_s).call(this,H(this,Nn),o)}addAudioChunk(i,e,t){if(!(i instanceof EncodedAudioChunk))throw new TypeError("addAudioChunk's first argument (sample) must be of type EncodedAudioChunk.");if(e&&typeof e!="object")throw new TypeError("addAudioChunk's second argument (meta), when provided, must be an object.");if(t!==void 0&&(!Number.isFinite(t)||t<0))throw new TypeError("addAudioChunk's third argument (timestamp), when provided, must be a non-negative real number.");let n=new Uint8Array(i.byteLength);i.copyTo(n),this.addAudioChunkRaw(n,i.type,t??i.timestamp,i.duration,e)}addAudioChunkRaw(i,e,t,n,s){if(!(i instanceof Uint8Array))throw new TypeError("addAudioChunkRaw's first argument (data) must be an instance of Uint8Array.");if(e!=="key"&&e!=="delta")throw new TypeError("addAudioChunkRaw's second argument (type) must be either 'key' or 'delta'.");if(!Number.isFinite(t)||t<0)throw new TypeError("addAudioChunkRaw's third argument (timestamp) must be a non-negative real number.");if(!Number.isFinite(n)||n<0)throw new TypeError("addAudioChunkRaw's fourth argument (duration) must be a non-negative real number.");if(s&&typeof s!="object")throw new TypeError("addAudioChunkRaw's fifth argument (meta), when provided, must be an object.");if(kt(this,gh,rd).call(this),!H(this,mt).audio)throw new Error("No audio track declared.");if(typeof H(this,mt).fastStart=="object"&&H(this,En).samples.length===H(this,mt).fastStart.expectedAudioChunks)throw new Error(`Cannot add more audio chunks than specified in 'fastStart' (${H(this,mt).fastStart.expectedAudioChunks}).`);let r=kt(this,mh,sd).call(this,H(this,En),i,e,t,n,s);if(H(this,mt).fastStart==="fragmented"&&H(this,Nn)){for(;H(this,cr).length>0&&H(this,cr)[0].decodeTimestamp<=r.decodeTimestamp;){let o=H(this,cr).shift();kt(this,Xi,_s).call(this,H(this,Nn),o)}r.decodeTimestamp<=H(this,Nn).lastDecodeTimestamp?kt(this,Xi,_s).call(this,H(this,En),r):H(this,lr).push(r)}else kt(this,Xi,_s).call(this,H(this,En),r)}finalize(){if(H(this,Ha))throw new Error("Cannot finalize a muxer more than once.");if(H(this,mt).fastStart==="fragmented"){for(let e of H(this,cr))kt(this,Xi,_s).call(this,H(this,Nn),e);for(let e of H(this,lr))kt(this,Xi,_s).call(this,H(this,En),e);kt(this,Sh,xd).call(this,!1)}else H(this,Nn)&&kt(this,Wa,Mh).call(this,H(this,Nn)),H(this,En)&&kt(this,Wa,Mh).call(this,H(this,En));let i=[H(this,Nn),H(this,En)].filter(Boolean);if(H(this,mt).fastStart==="in-memory"){let e;for(let n=0;n<2;n++){let s=fh(i,H(this,mo)),r=H(this,Mt).measureBox(s);e=H(this,Mt).measureBox(H(this,ii));let o=H(this,Mt).pos+r+e;for(let a of H(this,go)){a.offset=o;for(let{data:c}of a.samples)o+=c.byteLength,e+=c.byteLength}if(o<2**32)break;e>=2**32&&(H(this,ii).largeSize=!0)}let t=fh(i,H(this,mo));H(this,Mt).writeBox(t),H(this,ii).size=e,H(this,Mt).writeBox(H(this,ii));for(let n of H(this,go))for(let s of n.samples)H(this,Mt).write(s.data),s.data=null}else if(H(this,mt).fastStart==="fragmented"){let e=H(this,Mt).pos,t=NS(i);H(this,Mt).writeBox(t);let n=H(this,Mt).pos-e;H(this,Mt).seek(H(this,Mt).pos-4),H(this,Mt).writeU32(n)}else{let e=H(this,Mt).offsets.get(H(this,ii)),t=H(this,Mt).pos-e;H(this,ii).size=t,H(this,ii).largeSize=t>=2**32,H(this,Mt).patchBox(H(this,ii));let n=fh(i,H(this,mo));if(typeof H(this,mt).fastStart=="object"){H(this,Mt).seek(H(this,yh)),H(this,Mt).writeBox(n);let s=e-H(this,Mt).pos;H(this,Mt).writeBox(K1(s))}else H(this,Mt).writeBox(n)}kt(this,_o,qa).call(this),H(this,Mt).finalize(),Cn(this,Ha,!0)}};mt=new WeakMap;Mt=new WeakMap;yh=new WeakMap;ii=new WeakMap;Nn=new WeakMap;En=new WeakMap;mo=new WeakMap;go=new WeakMap;dd=new WeakMap;cr=new WeakMap;lr=new WeakMap;Ha=new WeakMap;td=new WeakSet;z0=function(i){if(typeof i!="object")throw new TypeError("The muxer requires an options object to be passed to its constructor.");if(!(i.target instanceof bh))throw new TypeError("The target must be provided and an instance of Target.");if(i.video){if(!XS.includes(i.video.codec))throw new TypeError(`Unsupported video codec: ${i.video.codec}`);if(!Number.isInteger(i.video.width)||i.video.width<=0)throw new TypeError(`Invalid video width: ${i.video.width}. Must be a positive integer.`);if(!Number.isInteger(i.video.height)||i.video.height<=0)throw new TypeError(`Invalid video height: ${i.video.height}. Must be a positive integer.`);let e=i.video.rotation;if(typeof e=="number"&&![0,90,180,270].includes(e))throw new TypeError(`Invalid video rotation: ${e}. Has to be 0, 90, 180 or 270.`);if(Array.isArray(e)&&(e.length!==9||e.some(t=>typeof t!="number")))throw new TypeError(`Invalid video transformation matrix: ${e.join()}`);if(i.video.frameRate!==void 0&&(!Number.isInteger(i.video.frameRate)||i.video.frameRate<=0))throw new TypeError(`Invalid video frame rate: ${i.video.frameRate}. Must be a positive integer.`)}if(i.audio){if(!qS.includes(i.audio.codec))throw new TypeError(`Unsupported audio codec: ${i.audio.codec}`);if(!Number.isInteger(i.audio.numberOfChannels)||i.audio.numberOfChannels<=0)throw new TypeError(`Invalid number of audio channels: ${i.audio.numberOfChannels}. Must be a positive integer.`);if(!Number.isInteger(i.audio.sampleRate)||i.audio.sampleRate<=0)throw new TypeError(`Invalid audio sample rate: ${i.audio.sampleRate}. Must be a positive integer.`)}if(i.firstTimestampBehavior&&!YS.includes(i.firstTimestampBehavior))throw new TypeError(`Invalid first timestamp behavior: ${i.firstTimestampBehavior}`);if(typeof i.fastStart=="object"){if(i.video){if(i.fastStart.expectedVideoChunks===void 0)throw new TypeError("'fastStart' is an object but is missing property 'expectedVideoChunks'.");if(!Number.isInteger(i.fastStart.expectedVideoChunks)||i.fastStart.expectedVideoChunks<0)throw new TypeError("'expectedVideoChunks' must be a non-negative integer.")}if(i.audio){if(i.fastStart.expectedAudioChunks===void 0)throw new TypeError("'fastStart' is an object but is missing property 'expectedAudioChunks'.");if(!Number.isInteger(i.fastStart.expectedAudioChunks)||i.fastStart.expectedAudioChunks<0)throw new TypeError("'expectedAudioChunks' must be a non-negative integer.")}}else if(![!1,"in-memory","fragmented"].includes(i.fastStart))throw new TypeError("'fastStart' option must be false, 'in-memory', 'fragmented' or an object.");if(i.minFragmentDuration!==void 0&&(!Number.isFinite(i.minFragmentDuration)||i.minFragmentDuration<0))throw new TypeError("'minFragmentDuration' must be a non-negative number.")};nd=new WeakSet;k0=function(){if(H(this,Mt).writeBox(q1({holdsAvc:H(this,mt).video?.codec==="avc",fragmented:H(this,mt).fastStart==="fragmented"})),Cn(this,yh,H(this,Mt).pos),H(this,mt).fastStart==="in-memory")Cn(this,ii,Jf(!1));else if(H(this,mt).fastStart!=="fragmented"){if(typeof H(this,mt).fastStart=="object"){let i=kt(this,pd,G0).call(this);H(this,Mt).seek(H(this,Mt).pos+i)}Cn(this,ii,Jf(!0)),H(this,Mt).writeBox(H(this,ii))}kt(this,_o,qa).call(this)};pd=new WeakSet;G0=function(){if(typeof H(this,mt).fastStart!="object")return;let i=0,e=[H(this,mt).fastStart.expectedVideoChunks,H(this,mt).fastStart.expectedAudioChunks];for(let t of e)t&&(i+=8*Math.ceil(2/3*t),i+=4*t,i+=12*Math.ceil(2/3*t),i+=4*t,i+=8*t);return i+=4096,i};id=new WeakSet;V0=function(){if(H(this,mt).video&&Cn(this,Nn,{id:1,info:{type:"video",codec:H(this,mt).video.codec,width:H(this,mt).video.width,height:H(this,mt).video.height,rotation:H(this,mt).video.rotation??0,decoderConfig:null},timescale:H(this,mt).video.frameRate??57600,samples:[],finalizedChunks:[],currentChunk:null,firstDecodeTimestamp:void 0,lastDecodeTimestamp:-1,timeToSampleTable:[],compositionTimeOffsetTable:[],lastTimescaleUnits:null,lastSample:null,compactlyCodedChunkTable:[]}),H(this,mt).audio&&(Cn(this,En,{id:H(this,mt).video?2:1,info:{type:"audio",codec:H(this,mt).audio.codec,numberOfChannels:H(this,mt).audio.numberOfChannels,sampleRate:H(this,mt).audio.sampleRate,decoderConfig:null},timescale:H(this,mt).audio.sampleRate,samples:[],finalizedChunks:[],currentChunk:null,firstDecodeTimestamp:void 0,lastDecodeTimestamp:-1,timeToSampleTable:[],compositionTimeOffsetTable:[],lastTimescaleUnits:null,lastSample:null,compactlyCodedChunkTable:[]}),H(this,mt).audio.codec==="aac")){let i=kt(this,md,H0).call(this,2,H(this,mt).audio.sampleRate,H(this,mt).audio.numberOfChannels);H(this,En).info.decoderConfig={codec:H(this,mt).audio.codec,description:i,numberOfChannels:H(this,mt).audio.numberOfChannels,sampleRate:H(this,mt).audio.sampleRate}}};md=new WeakSet;H0=function(i,e,t){let s=[96e3,88200,64e3,48e3,44100,32e3,24e3,22050,16e3,12e3,11025,8e3,7350].indexOf(e),r=t,o="";o+=i.toString(2).padStart(5,"0"),o+=s.toString(2).padStart(4,"0"),s===15&&(o+=e.toString(2).padStart(24,"0")),o+=r.toString(2).padStart(4,"0");let a=Math.ceil(o.length/8)*8;o=o.padEnd(a,"0");let c=new Uint8Array(o.length/8);for(let l=0;l<o.length;l+=8)c[l/8]=parseInt(o.slice(l,l+8),2);return c};mh=new WeakSet;sd=function(i,e,t,n,s,r,o){let a=n/1e6,c=(n-(o??0))/1e6,l=s/1e6,h=kt(this,gd,W0).call(this,a,c,i);return a=h.presentationTimestamp,c=h.decodeTimestamp,r?.decoderConfig&&(i.info.decoderConfig===null?i.info.decoderConfig=r.decoderConfig:Object.assign(i.info.decoderConfig,r.decoderConfig)),{presentationTimestamp:a,decodeTimestamp:c,duration:l,data:e,size:e.byteLength,type:t,timescaleUnitsToNextSample:Ki(l,i.timescale)}};Xi=new WeakSet;_s=function(i,e){H(this,mt).fastStart!=="fragmented"&&i.samples.push(e);let t=Ki(e.presentationTimestamp-e.decodeTimestamp,i.timescale);if(i.lastTimescaleUnits!==null){let s=Ki(e.decodeTimestamp,i.timescale,!1),r=Math.round(s-i.lastTimescaleUnits);if(i.lastTimescaleUnits+=r,i.lastSample.timescaleUnitsToNextSample=r,H(this,mt).fastStart!=="fragmented"){let o=xh(i.timeToSampleTable);o.sampleCount===1?(o.sampleDelta=r,o.sampleCount++):o.sampleDelta===r?o.sampleCount++:(o.sampleCount--,i.timeToSampleTable.push({sampleCount:2,sampleDelta:r}));let a=xh(i.compositionTimeOffsetTable);a.sampleCompositionTimeOffset===t?a.sampleCount++:i.compositionTimeOffsetTable.push({sampleCount:1,sampleCompositionTimeOffset:t})}}else i.lastTimescaleUnits=0,H(this,mt).fastStart!=="fragmented"&&(i.timeToSampleTable.push({sampleCount:1,sampleDelta:Ki(e.duration,i.timescale)}),i.compositionTimeOffsetTable.push({sampleCount:1,sampleCompositionTimeOffset:t}));i.lastSample=e;let n=!1;if(!i.currentChunk)n=!0;else{let s=e.presentationTimestamp-i.currentChunk.startTimestamp;if(H(this,mt).fastStart==="fragmented"){let r=H(this,Nn)??H(this,En),o=H(this,mt).minFragmentDuration??1;i===r&&e.type==="key"&&s>=o&&(n=!0,kt(this,Sh,xd).call(this))}else n=s>=.5}n&&(i.currentChunk&&kt(this,Wa,Mh).call(this,i),i.currentChunk={startTimestamp:e.presentationTimestamp,samples:[]}),i.currentChunk.samples.push(e)};gd=new WeakSet;W0=function(i,e,t){let n=H(this,mt).firstTimestampBehavior==="strict",s=t.lastDecodeTimestamp===-1;if(n&&s&&e!==0)throw new Error(`The first chunk for your media track must have a timestamp of 0 (received DTS=${e}).Non-zero first timestamps are often caused by directly piping frames or audio data from a MediaStreamTrack into the encoder. Their timestamps are typically relative to the age of thedocument, which is probably what you want.

If you want to offset all timestamps of a track such that the first one is zero, set firstTimestampBehavior: 'offset' in the options.
`);if(H(this,mt).firstTimestampBehavior==="offset"||H(this,mt).firstTimestampBehavior==="cross-track-offset"){t.firstDecodeTimestamp===void 0&&(t.firstDecodeTimestamp=e);let o;H(this,mt).firstTimestampBehavior==="offset"?o=t.firstDecodeTimestamp:o=Math.min(H(this,Nn)?.firstDecodeTimestamp??1/0,H(this,En)?.firstDecodeTimestamp??1/0),e-=o,i-=o}if(e<t.lastDecodeTimestamp)throw new Error(`Timestamps must be monotonically increasing (DTS went from ${t.lastDecodeTimestamp*1e6} to ${e*1e6}).`);return t.lastDecodeTimestamp=e,{presentationTimestamp:i,decodeTimestamp:e}};Wa=new WeakSet;Mh=function(i){if(H(this,mt).fastStart==="fragmented")throw new Error("Can't finalize individual chunks if 'fastStart' is set to 'fragmented'.");if(i.currentChunk){if(i.finalizedChunks.push(i.currentChunk),H(this,go).push(i.currentChunk),(i.compactlyCodedChunkTable.length===0||xh(i.compactlyCodedChunkTable).samplesPerChunk!==i.currentChunk.samples.length)&&i.compactlyCodedChunkTable.push({firstChunk:i.finalizedChunks.length,samplesPerChunk:i.currentChunk.samples.length}),H(this,mt).fastStart==="in-memory"){i.currentChunk.offset=0;return}i.currentChunk.offset=H(this,Mt).pos;for(let e of i.currentChunk.samples)H(this,Mt).write(e.data),e.data=null;kt(this,_o,qa).call(this)}};Sh=new WeakSet;xd=function(i=!0){if(H(this,mt).fastStart!=="fragmented")throw new Error("Can't finalize a fragment unless 'fastStart' is set to 'fragmented'.");let e=[H(this,Nn),H(this,En)].filter(a=>a&&a.currentChunk);if(e.length===0)return;let t=H1(this,dd)._++;if(t===1){let a=fh(e,H(this,mo),!0);H(this,Mt).writeBox(a)}let n=H(this,Mt).pos,s=R0(t,e);H(this,Mt).writeBox(s);{let a=Jf(!1),c=0;for(let h of e)for(let f of h.currentChunk.samples)c+=f.size;let l=H(this,Mt).measureBox(a)+c;l>=2**32&&(a.largeSize=!0,l=H(this,Mt).measureBox(a)+c),a.size=l,H(this,Mt).writeBox(a)}for(let a of e){a.currentChunk.offset=H(this,Mt).pos,a.currentChunk.moofOffset=n;for(let c of a.currentChunk.samples)H(this,Mt).write(c.data),c.data=null}let r=H(this,Mt).pos;H(this,Mt).seek(H(this,Mt).offsets.get(s));let o=R0(t,e);H(this,Mt).writeBox(o),H(this,Mt).seek(r);for(let a of e)a.finalizedChunks.push(a.currentChunk),H(this,go).push(a.currentChunk),a.currentChunk=null;i&&kt(this,_o,qa).call(this)};_o=new WeakSet;qa=function(){H(this,Mt)instanceof fd&&H(this,Mt).flush()};gh=new WeakSet;rd=function(){if(H(this,Ha))throw new Error("Cannot add new video or audio chunks after the file has been finalized.")};var ZS=[["avc1.640033","avc"],["avc1.640028","avc"],["avc1.4d0028","avc"],["avc1.42002a","avc"],["vp09.00.41.08","vp9"]];async function q0(i,e,t,n=1,s=null){if(!("VideoEncoder"in window))throw new Error("Trình duyệt này không ghi được video. Cập nhật Google Chrome lên bản mới rồi xuất lại.");let r=null;for(let[h,f]of ZS){let u={codec:h,width:i,height:e,framerate:t,bitrate:Math.round(i*e*t/3.9*Math.sqrt(Math.min(3,Math.max(1,n)))),latencyMode:"quality"};if(f==="avc"&&(u.avc={format:"avc"}),(await VideoEncoder.isConfigSupported(u).catch(()=>null))?.supported){r=[u,f];break}}if(!r)throw new Error("Máy này không có bộ mã hoá video cho Chrome. Cập nhật Google Chrome lên bản mới rồi xuất lại.");let o=new ld,a=new X0({target:o,video:{codec:r[1],width:i,height:e,frameRate:t},...s&&{audio:{codec:s.loai,sampleRate:s.hz,numberOfChannels:2}},fastStart:"in-memory"});for(let[h,f]of s?.manh??[])a.addAudioChunk(h,f);let c=null,l=new VideoEncoder({output:(h,f)=>a.addVideoChunk(h,f),error:h=>c=h});return l.configure(r[0]),{async them(h,f){if(c)throw c;let u=new VideoFrame(h,{timestamp:Math.round(f*1e6/t),duration:Math.round(1e6/t)});for(l.encode(u,{keyFrame:f%(t*2)===0}),u.close();l.encodeQueueSize>6&&!c;)await new Promise(d=>l.addEventListener("dequeue",d,{once:!0}))},async xong(){if(await l.flush(),c)throw c;return a.finalize(),new Blob([o.buffer],{type:"video/mp4"})}}}var $S=[["mp4a.40.2","aac",192e3],["opus","opus",16e4]];async function JS(){if("AudioEncoder"in window)for(let[i,e,t]of $S){let n={codec:i,sampleRate:48e3,numberOfChannels:2,bitrate:t};if((await AudioEncoder.isConfigSupported(n).catch(()=>null))?.supported)return[n,e]}throw new Error("Trình duyệt này không ghi được tiếng. Cập nhật Google Chrome, hoặc xuất lại với ô nhạc nền để trống.")}function jS(i){let e=0,t=0,n=0;for(let r=0;r<i.numberOfChannels;r++){let o=i.getChannelData(r);for(let a=0;a<o.length;a+=3,n++)e+=o[a]*o[a],t=Math.max(t,Math.abs(o[a]))}let s=Math.sqrt(e/Math.max(1,n));if(t<1e-4)throw new Error("Tệp nhạc không có tiếng. Chọn tệp khác rồi xuất lại.");return Math.min(.12/s,.89/t)}async function QS(i,e){let t;try{t=await new OfflineAudioContext(2,1,48e3).decodeAudioData(i)}catch{throw new Error("Không đọc được tệp nhạc. Chọn tệp MP3, M4A hoặc WAV khác rồi xuất lại.")}let n=new OfflineAudioContext(2,Math.round(e*48e3),48e3),s=n.createGain(),r=jS(t),o=Math.min(1.2,t.duration/5),a=t.duration-o;s.connect(n.destination),s.gain.setValueAtTime(0,0),s.gain.linearRampToValueAtTime(r,.4),s.gain.setValueAtTime(r,e-2.6),s.gain.linearRampToValueAtTime(0,e-.05);for(let c=0,l=0;c<e&&l<2e3;c+=a,l++){let h=n.createBufferSource(),f=n.createGain();h.buffer=t,h.connect(f).connect(s),l&&(f.gain.setValueAtTime(0,c),f.gain.linearRampToValueAtTime(1,c+o)),c+t.duration<e&&(f.gain.setValueAtTime(1,c+a),f.gain.linearRampToValueAtTime(0,c+t.duration)),h.start(c)}return n.startRendering()}async function K0(i,e){let[t,n]=await JS(),s=await QS(i,e),r=[],o=null,a=new AudioEncoder({output:(h,f)=>r.push([h,f]),error:h=>o=h});a.configure(t);let c=s.getChannelData(0),l=s.getChannelData(1);for(let h=0;h<c.length&&!o;h+=4800){let f=Math.min(4800,c.length-h),u=new Float32Array(2*f);u.set(c.subarray(h,h+f)),u.set(l.subarray(h,h+f),f);let d=new AudioData({format:"f32-planar",sampleRate:48e3,numberOfFrames:f,numberOfChannels:2,timestamp:Math.round(h*1e6/48e3),data:u});a.encode(d),d.close()}if(await a.flush(),o)throw o;return{loai:n,hz:48e3,manh:r}}var Th=30,$i=i=>document.getElementById(i),Zi=(i,e="")=>{$i("chu").textContent=i,$i("phu").textContent=e},_d=(i,e="")=>fetch(i,{method:"POST",body:e}),eb=()=>new Promise(i=>{let e=new MessageChannel;e.port1.onmessage=()=>{e.port1.close(),i()},e.port2.postMessage(0)});async function tb(i){let e=new Kl({antialias:!1,preserveDrawingBuffer:!0,powerPreference:"high-performance"});e.shadowMap.enabled=!0,e.shadowMap.type=Qs,e.toneMapping=li,e.outputColorSpace=Yt;let{rong:t,cao:n,coChu:s,giay:r}=i,o=await T0(e,i),a=r0(e,t,n),c=$i("hinh");c.width=t,c.height=n;let l=c.getContext("2d",{alpha:!1}),h=o.L.dai/r;return{N:o,cv:c,soKhung:Math.round(r*Th),ve(f){let u=f/Th,d=o.L.gio(u*h);if(o.dat(d,u*h),a(o,nh(o,d,t/n),Math.min(1,(u+1/Th)/.6,(r-u)/.9),o.L.troi(d).mua,u),e.getContext().isContextLost())throw new Error("Card màn hình ngừng giữa chừng. Đóng bớt chương trình rồi xuất lại.");l.drawImage(e.domElement,0,0),o.coMauXe&&C0(l,t,n,Math.min((u-r+3.4)/.5,1)),s&&E0(l,n,o.L,d,Math.min(u/.8,1-nt(d,38.5+o.L.d,39.6+o.L.d)))}}}var nb=i=>i<60?`${Math.max(1,Math.round(i))} giây`:`${Math.round(i/60)} phút`;async function ib(){Zi("Đang dựng cảnh…");let i=await(await fetch("canh.json")).json();document.title=`Video thi công - ${i.ten}`,$i("ten").textContent=i.ten;let e=new URLSearchParams(location.search).has("dung"),t=null;if(i.coNhac&&!e){Zi("Đang đọc nhạc nền…");let a=await fetch("nhac");if(!a.ok)throw new Error("Không mở được tệp nhạc. Chọn lại tệp rồi xuất lại.");t=await K0(await a.arrayBuffer(),i.giay),Zi("Đang dựng cảnh…")}let n=await tb(i);if(window.phim=n,e)return Zi("Đã dựng xong cảnh.");let s=await q0(i.rong,i.cao,Th,n.N.L.dai/i.giay,t),r=performance.now(),o=-1;for(let a=0;a<n.soKhung;a++){n.ve(a),await s.them(n.cv,a),await eb();let c=Math.floor((a+1)*100/n.soKhung);if(c!==o){o=c,$i("thanh").style.width=c+"%";let l=(performance.now()-r)/1e3/(a+1)*(n.soKhung-a-1);Zi(`Đang quay ${c}%`,a>45?`Còn khoảng ${nb(l)}`:""),_d("tien-do?"+c).catch(()=>{})}}Zi("Đang ghi tệp…"),sb(await s.xong(),i.ten)}async function sb(i,e){let t=URL.createObjectURL(i);$i("xem").src=t,document.body.classList.add("xong");let n=$i("tai");n.href=t,n.download=`${e||"nha_xuong"} - thi cong.mp4`;let s=async()=>{try{let r=await _d("video",i);if(r.ok)return $i("lai").hidden=!0,Zi("Đã lưu video",await r.text());Zi("Chưa lưu được video",await r.text()||"Đóng tệp video cũ nếu đang mở, rồi bấm Lưu lại.")}catch{Zi("Phần mềm đã đóng nên chưa lưu được video","Bấm Tải về để lưu vào thư mục Tải xuống.")}$i("lai").hidden=!1};$i("lai").onclick=s,await s()}ib().catch(i=>{console.error(i);let e=i?.message||String(i);Zi("Không quay được video",e),document.body.classList.add("loi"),_d("loi",e).catch(()=>{})});})();
