import {h,L as Li,a as gw,u as ur,N as Nt,i as bo,A as Am,j as Yb,b as gs,T as TC,c as cl,l as dg,n as Lw,F as Fw,C as Cg,y as yg,B as BE,m as mg,o as jw,e as Bg,q as po,z as zn,R as Rp,r as ug,K as Kw,X as Xw,s as kC,t as gg,v as Rg,w as Og,O as Ow,k as kw,_ as _g,x as eC,D as tC,E as Sg,G as ho,g,H as ur$2,I as Y,J as hC,M as $,P as jh,Q as w,V as aB,W as zw,Y as Yw,Z as FC,a0 as se$1,a1 as it$1,a2 as nn,a3 as ae,a4 as Ca,a5 as me$1,a6 as gb,a7 as Xy,a8 as gE,a9 as Hn,aa as ns,ab as Ky,ac as Hy,ad as By,ae as Uy,af as H$1,ag as AC,ah as df,ai as ff}from'./main-YQMC5Z35.js';import {h as h$1}from'./chunk-_d7UBidw.js';import {y as yt$1,w as wt$1}from'./chunk-BZeKaVWT.js';import {P,K as Ke$1,X as Xe$1}from'./chunk-qt7T6I4H.js';import'./chunk-oRr9buAC.js';import {u as ur$1,l as lr,V as Vn,A as At,y as yi,R as Rt,L as Le$1,c as cn,Q as Qa,p,k as kn,Y as Yo,H,z as zt,a as ze$1,C,f as ft,T as Tn,S as St,W as We,G as Gn,o as on,b as Wt,J}from'./chunk-BRSVcPpM.js';var lt=["*"],ye=["content"],re=[[["mat-drawer"],["mat-sidenav"]],[["mat-drawer-content"],["mat-sidenav-content"]],"*"],se=["mat-drawer, mat-sidenav","mat-drawer-content, mat-sidenav-content","*"];function ke(i,l){if(i&1){let t=zw();gs(0,"div",1),Cg("click",function(){df(t);let n=Yw();return ff(n._onBackdropClicked())}),cl();}if(i&2){let t=Yw();Og("mat-drawer-shown",t._isShowingBackdrop());}}function Ce(i,l){i&1&&(gs(0,"mat-drawer-content"),Xw(1,2),cl());}function Me(i,l){if(i&1){let t=zw();gs(0,"div",1),Cg("click",function(){df(t);let n=Yw();return ff(n._onBackdropClicked())}),cl();}if(i&2){let t=Yw();Og("mat-drawer-shown",t._isShowingBackdrop());}}function De(i,l){i&1&&(gs(0,"mat-sidenav-content"),Xw(1,2),cl());}var Ee=`.mat-drawer-container {
  position: relative;
  z-index: 1;
  color: var(--mat-sidenav-content-text-color, var(--mat-sys-on-background));
  background-color: var(--mat-sidenav-content-background-color, var(--mat-sys-background));
  box-sizing: border-box;
  display: block;
  overflow: hidden;
}
.mat-drawer-container[fullscreen] {
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  position: absolute;
}
.mat-drawer-container[fullscreen].mat-drawer-container-has-open {
  overflow: hidden;
}
.mat-drawer-container.mat-drawer-container-explicit-backdrop .mat-drawer-side {
  z-index: 3;
}
.mat-drawer-container.ng-animate-disabled .mat-drawer-backdrop,
.mat-drawer-container.ng-animate-disabled .mat-drawer-content, .ng-animate-disabled .mat-drawer-container .mat-drawer-backdrop,
.ng-animate-disabled .mat-drawer-container .mat-drawer-content {
  transition: none;
}

.mat-drawer-backdrop {
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  position: absolute;
  display: block;
  z-index: 3;
  visibility: hidden;
}
.mat-drawer-backdrop.mat-drawer-shown {
  visibility: visible;
  background-color: var(--mat-sidenav-scrim-color, color-mix(in srgb, var(--mat-sys-neutral-variant20) 40%, transparent));
}
.mat-drawer-transition .mat-drawer-backdrop {
  transition-duration: 400ms;
  transition-timing-function: cubic-bezier(0.25, 0.8, 0.25, 1);
  transition-property: background-color, visibility;
}
@media (forced-colors: active) {
  .mat-drawer-backdrop {
    opacity: 0.5;
  }
}

.mat-drawer-content {
  position: relative;
  z-index: 1;
  display: block;
  height: 100%;
  overflow: auto;
}
.mat-drawer-content.mat-drawer-content-hidden {
  opacity: 0;
}
.mat-drawer-transition .mat-drawer-content {
  transition-duration: 400ms;
  transition-timing-function: cubic-bezier(0.25, 0.8, 0.25, 1);
  transition-property: transform, margin-left, margin-right;
}

.mat-drawer {
  position: relative;
  z-index: 4;
  color: var(--mat-sidenav-container-text-color, var(--mat-sys-on-surface-variant));
  box-shadow: var(--mat-sidenav-container-elevation-shadow, none);
  background-color: var(--mat-sidenav-container-background-color, var(--mat-sys-surface));
  border-top-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  width: var(--mat-sidenav-container-width, 360px);
  display: block;
  position: absolute;
  top: 0;
  bottom: 0;
  z-index: 3;
  outline: 0;
  box-sizing: border-box;
  overflow-y: auto;
  transform: translate3d(-100%, 0, 0);
}
@media (forced-colors: active) {
  .mat-drawer, [dir=rtl] .mat-drawer.mat-drawer-end {
    border-right: solid 1px currentColor;
  }
}
@media (forced-colors: active) {
  [dir=rtl] .mat-drawer, .mat-drawer.mat-drawer-end {
    border-left: solid 1px currentColor;
    border-right: none;
  }
}
.mat-drawer.mat-drawer-side {
  z-index: 2;
}
.mat-drawer.mat-drawer-end {
  right: 0;
  transform: translate3d(100%, 0, 0);
  border-top-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
}
[dir=rtl] .mat-drawer {
  border-top-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
  transform: translate3d(100%, 0, 0);
}
[dir=rtl] .mat-drawer.mat-drawer-end {
  border-top-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-top-left-radius: 0;
  border-bottom-left-radius: 0;
  left: 0;
  right: auto;
  transform: translate3d(-100%, 0, 0);
}
.mat-drawer-transition .mat-drawer {
  transition: transform 400ms cubic-bezier(0.25, 0.8, 0.25, 1);
}
.mat-drawer:not(.mat-drawer-opened):not(.mat-drawer-animating) {
  visibility: hidden;
  box-shadow: none;
}
.mat-drawer:not(.mat-drawer-opened):not(.mat-drawer-animating) .mat-drawer-inner-container {
  display: none;
}
.mat-drawer.mat-drawer-opened.mat-drawer-opened {
  transform: none;
}

.mat-drawer-side {
  box-shadow: none;
  border-right-color: var(--mat-sidenav-container-divider-color, transparent);
  border-right-width: 1px;
  border-right-style: solid;
}
.mat-drawer-side.mat-drawer-end {
  border-left-color: var(--mat-sidenav-container-divider-color, transparent);
  border-left-width: 1px;
  border-left-style: solid;
  border-right: none;
}
[dir=rtl] .mat-drawer-side {
  border-left-color: var(--mat-sidenav-container-divider-color, transparent);
  border-left-width: 1px;
  border-left-style: solid;
  border-right: none;
}
[dir=rtl] .mat-drawer-side.mat-drawer-end {
  border-right-color: var(--mat-sidenav-container-divider-color, transparent);
  border-right-width: 1px;
  border-right-style: solid;
  border-left: none;
}

.mat-drawer-inner-container {
  width: 100%;
  height: 100%;
  overflow: auto;
}

.mat-sidenav-fixed {
  position: fixed;
}
`;var Ie=new w("MAT_DRAWER_DEFAULT_AUTOSIZE",{providedIn:"root",factory:()=>false}),kt=new w("MAT_DRAWER_CONTAINER"),it=(()=>{class i extends Ke$1{_platform=g(p);_changeDetectorRef=g(gb);_element=g(ur$2);_ngZone=g($);_isInert=false;_container=g(yt);ngAfterContentInit(){this._container._contentMarginChanges.subscribe(()=>this._changeDetectorRef.markForCheck());}_drawerToggled(t){t.opened?this._ngZone.runOutsideAngular(()=>{t._animationEnd.pipe(Uy(50),Hn(1)).subscribe(()=>this._updateInert());}):this._updateInert();}_drawerModeChanged(){this._updateInert();}_updateInert(){let t=this._container._isShowingBackdrop();if(t!==this._isInert){let e=this._element.nativeElement;this._isInert=t,t?e.setAttribute("inert","true"):e.removeAttribute("inert");}}_shouldBeHidden(){if(this._platform.isBrowser)return  false;let{start:t,end:e}=this._container;return t!=null&&t.mode!=="over"&&t.opened||e!=null&&e.mode!=="over"&&e.opened}static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275cmp=gw({type:i,selectors:[["mat-drawer-content"]],hostAttrs:[1,"mat-drawer-content"],hostVars:6,hostBindings:function(e,n){e&2&&(Rg("margin-left",n._container._contentMargins.left,"px")("margin-right",n._container._contentMargins.right,"px"),Og("mat-drawer-content-hidden",n._shouldBeHidden()));},features:[kC([{provide:Ke$1,useExisting:i}]),ug],ngContentSelectors:lt,decls:1,vars:0,template:function(e,n){e&1&&(Kw(),Xw(0));},encapsulation:2})}return i})(),wt=(()=>{class i{_elementRef=g(ur$2);_focusTrapFactory=g(Tn);_focusMonitor=g(St);_platform=g(p);_ngZone=g($);_renderer=g(jh);_interactivityChecker=g(ze$1);_doc=g(Y);_container=g(kt,{optional:true});_focusTrap=null;_elementFocusedBeforeDrawerWasOpened=null;_eventCleanups;_isAttached=false;_anchor=null;get position(){return this._position}set position(t){t=t==="end"?"end":"start",t!==this._position&&(this._isAttached&&this._updatePositionInParent(t),this._position=t,this.onPositionChanged.emit());}_position="start";get mode(){return this._mode}set mode(t){this._mode=t,this._updateFocusTrapState(),this._modeChanged.next(),this._getContent()?._drawerModeChanged();}_mode="over";get disableClose(){return this._disableClose}set disableClose(t){this._disableClose=yi(t);}_disableClose=false;get autoFocus(){let t=this._autoFocus;return t??(this.mode==="side"?"dialog":"first-tabbable")}set autoFocus(t){(t==="true"||t==="false"||t==null)&&(t=yi(t)),this._autoFocus=t;}_autoFocus;get opened(){return this._opened()}set opened(t){this.toggle(yi(t));}_opened=Li(false);_openedVia=null;_animationStarted=new se$1;_animationEnd=new se$1;openedChange=new it$1(true);_openedStream=this.openedChange.pipe(nn(t=>t),ae(()=>{}));openedStart=this._animationStarted.pipe(nn(()=>this.opened),Ca(void 0));_closedStream=this.openedChange.pipe(nn(t=>!t),ae(()=>{}));closedStart=this._animationStarted.pipe(nn(()=>!this.opened),Ca(void 0));_destroyed=new se$1;onPositionChanged=new it$1;_content;_modeChanged=new se$1;_injector=g(me$1);_changeDetectorRef=g(gb);constructor(){this.openedChange.pipe(Xy(this._destroyed)).subscribe(t=>{t?(this._elementFocusedBeforeDrawerWasOpened=this._doc.activeElement,this._takeFocus()):this._isFocusWithinDrawer()&&this._restoreFocus(this._openedVia||"program");}),this._eventCleanups=this._ngZone.runOutsideAngular(()=>{let t=this._renderer,e=this._elementRef.nativeElement;return [t.listen(e,"keydown",n=>{n.keyCode===27&&!this.disableClose&&!We(n)&&this._ngZone.run(()=>{this.close(),n.stopPropagation(),n.preventDefault();});}),t.listen(e,"transitionend",this._handleTransitionEvent),t.listen(e,"transitioncancel",this._handleTransitionEvent)]}),this._animationEnd.subscribe(()=>{this.openedChange.emit(this.opened);});}_focusByCssSelector(t,e){let n=this._elementRef.nativeElement.querySelector(t);n&&(this._interactivityChecker.isFocusable(n)||(n.tabIndex=-1,this._ngZone.runOutsideAngular(()=>{let o=()=>{c(),xe(),n.removeAttribute("tabindex");},c=this._renderer.listen(n,"blur",o),xe=this._renderer.listen(n,"mousedown",o);})),n.focus(e));}_takeFocus(){if(!this._focusTrap)return;let t=this._elementRef.nativeElement;switch(this.autoFocus){case  false:case "dialog":return;case  true:case "first-tabbable":gE(()=>{!this._focusTrap.focusInitialElement()&&typeof t.focus=="function"&&t.focus();},{injector:this._injector});break;case "first-heading":this._focusByCssSelector('h1, h2, h3, h4, h5, h6, [role="heading"]');break;default:this._focusByCssSelector(this.autoFocus);break}}_restoreFocus(t){this.autoFocus!=="dialog"&&(this._elementFocusedBeforeDrawerWasOpened?this._focusMonitor.focusVia(this._elementFocusedBeforeDrawerWasOpened,t):this._elementRef.nativeElement.blur(),this._elementFocusedBeforeDrawerWasOpened=null);}_isFocusWithinDrawer(){let t=this._doc.activeElement;return !!t&&this._elementRef.nativeElement.contains(t)}ngAfterViewInit(){this._isAttached=true,this._position==="end"&&this._updatePositionInParent("end"),this._platform.isBrowser&&(this._focusTrap=this._focusTrapFactory.create(this._elementRef.nativeElement),this._updateFocusTrapState());}ngOnDestroy(){this._eventCleanups.forEach(t=>t()),this._focusTrap?.destroy(),this._anchor?.remove(),this._anchor=null,this._animationStarted.complete(),this._animationEnd.complete(),this._modeChanged.complete(),this._destroyed.next(),this._destroyed.complete();}open(t){return this.toggle(true,t)}close(){return this.toggle(false)}_closeViaBackdropClick(){return this._setOpen(false,true,"mouse")}toggle(t=!this.opened,e){t&&e&&(this._openedVia=e);let n=this._setOpen(t,!t&&this._isFocusWithinDrawer(),this._openedVia||"program");return t||(this._openedVia=null),n}_setOpen(t,e,n){return t===this.opened?Promise.resolve(t?"open":"close"):(this._opened.set(t),this._getContent()?._drawerToggled(this),this._container?._transitionsEnabled?(this._setIsAnimating(true),setTimeout(()=>this._animationStarted.next())):setTimeout(()=>{this._animationStarted.next(),this._animationEnd.next();}),this._elementRef.nativeElement.classList.toggle("mat-drawer-opened",t),!t&&e&&this._restoreFocus(n),this._changeDetectorRef.markForCheck(),this._updateFocusTrapState(),new Promise(o=>{this.openedChange.pipe(Hn(1)).subscribe(c=>o(c?"open":"close"));}))}_getContent(){return this._container?._content||this._container?._userContent}_setIsAnimating(t){this._elementRef.nativeElement.classList.toggle("mat-drawer-animating",t);}_getWidth(){return this._elementRef.nativeElement.offsetWidth||0}_updateFocusTrapState(){this._focusTrap&&(this._focusTrap.enabled=this.opened&&!!this._container?._isShowingBackdrop());}_updatePositionInParent(t){if(!this._platform.isBrowser)return;let e=this._elementRef.nativeElement,n=e.parentNode;t==="end"?(this._anchor||(this._anchor=this._doc.createComment("mat-drawer-anchor"),n.insertBefore(this._anchor,e)),n.appendChild(e)):this._anchor&&this._anchor.parentNode.insertBefore(e,this._anchor);}_handleTransitionEvent=t=>{let e=this._elementRef.nativeElement;t.target===e&&this._ngZone.run(()=>{t.type==="transitionend"&&this._setIsAnimating(false),this._animationEnd.next(t);});};static \u0275fac=function(e){return new(e||i)};static \u0275cmp=gw({type:i,selectors:[["mat-drawer"]],viewQuery:function(e,n){if(e&1&&Sg(ye,5),e&2){let o;eC(o=tC())&&(n._content=o.first);}},hostAttrs:[1,"mat-drawer"],hostVars:12,hostBindings:function(e,n){e&2&&(gg("align",null)("tabIndex",n.mode!=="side"?"-1":null),Rg("visibility",!n._container&&!n.opened?"hidden":null),Og("mat-drawer-end",n.position==="end")("mat-drawer-over",n.mode==="over")("mat-drawer-push",n.mode==="push")("mat-drawer-side",n.mode==="side"));},inputs:{position:"position",mode:"mode",disableClose:"disableClose",autoFocus:"autoFocus",opened:"opened"},outputs:{openedChange:"openedChange",_openedStream:"opened",openedStart:"openedStart",_closedStream:"closed",closedStart:"closedStart",onPositionChanged:"positionChanged"},exportAs:["matDrawer"],ngContentSelectors:lt,decls:3,vars:0,consts:[["content",""],["cdkScrollable","",1,"mat-drawer-inner-container"]],template:function(e,n){e&1&&(Kw(),gs(0,"div",1,0),Xw(2),cl());},dependencies:[Ke$1],encapsulation:2})}return i})(),yt=(()=>{class i{_dir=g(Gn,{optional:true});_element=g(ur$2);_ngZone=g($);_changeDetectorRef=g(gb);_animationDisabled=H();_transitionsEnabled=false;_allDrawers;_drawers=new ns;_content;_userContent;get start(){return this._start}get end(){return this._end}get autosize(){return this._autosize}set autosize(t){this._autosize=yi(t);}_autosize=g(Ie);get hasBackdrop(){return this._drawerHasBackdrop(this._start)||this._drawerHasBackdrop(this._end)}set hasBackdrop(t){this._backdropOverride=t==null?null:yi(t);}_backdropOverride=null;backdropClick=new it$1;_start=null;_end=null;_left=null;_right=null;_destroyed=new se$1;_doCheckSubject=new se$1;_contentMargins={left:null,right:null};_contentMarginChanges=new se$1;get scrollable(){return this._userContent||this._content}_injector=g(me$1);constructor(){let t=g(p),e=g(Xe$1);this._dir?.change.pipe(Xy(this._destroyed)).subscribe(()=>{this._validateDrawers(),this.updateContentMargins();}),e.change().pipe(Xy(this._destroyed)).subscribe(()=>this.updateContentMargins()),!this._animationDisabled&&t.isBrowser&&this._ngZone.runOutsideAngular(()=>{setTimeout(()=>{this._element.nativeElement.classList.add("mat-drawer-transition"),this._transitionsEnabled=true;},200);});}ngAfterContentInit(){this._allDrawers.changes.pipe(Ky(this._allDrawers),Xy(this._destroyed)).subscribe(t=>{this._drawers.reset(t.filter(e=>!e._container||e._container===this)),this._drawers.notifyOnChanges();}),this._drawers.changes.pipe(Ky(null)).subscribe(()=>{this._validateDrawers(),this._drawers.forEach(t=>{this._watchDrawerToggle(t),this._watchDrawerPosition(t),this._watchDrawerMode(t);}),(!this._drawers.length||this._isDrawerOpen(this._start)||this._isDrawerOpen(this._end))&&this.updateContentMargins(),this._changeDetectorRef.markForCheck();}),this._ngZone.runOutsideAngular(()=>{this._doCheckSubject.pipe(Hy(10),Xy(this._destroyed)).subscribe(()=>this.updateContentMargins());});}ngOnDestroy(){this._contentMarginChanges.complete(),this._doCheckSubject.complete(),this._drawers.destroy(),this._destroyed.next(),this._destroyed.complete();}open(){this._drawers.forEach(t=>t.open());}close(){this._drawers.forEach(t=>t.close());}updateContentMargins(){let t=0,e=0;if(this._left&&this._left.opened){if(this._left.mode=="side")t+=this._left._getWidth();else if(this._left.mode=="push"){let n=this._left._getWidth();t+=n,e-=n;}}if(this._right&&this._right.opened){if(this._right.mode=="side")e+=this._right._getWidth();else if(this._right.mode=="push"){let n=this._right._getWidth();e+=n,t-=n;}}t=t||null,e=e||null,(t!==this._contentMargins.left||e!==this._contentMargins.right)&&(this._contentMargins={left:t,right:e},this._ngZone.run(()=>this._contentMarginChanges.next(this._contentMargins)));}ngDoCheck(){this._autosize&&this._isPushed()&&this._ngZone.runOutsideAngular(()=>this._doCheckSubject.next());}_watchDrawerToggle(t){t._animationStarted.pipe(Xy(this._drawers.changes)).subscribe(()=>{this.updateContentMargins(),this._changeDetectorRef.markForCheck();}),t.mode!=="side"&&t.openedChange.pipe(Xy(this._drawers.changes)).subscribe(()=>this._setContainerClass(t.opened));}_watchDrawerPosition(t){t.onPositionChanged.pipe(Xy(this._drawers.changes)).subscribe(()=>{gE({read:()=>this._validateDrawers()},{injector:this._injector});});}_watchDrawerMode(t){t._modeChanged.pipe(Xy(By(this._drawers.changes,this._destroyed))).subscribe(()=>{this.updateContentMargins(),this._changeDetectorRef.markForCheck();});}_setContainerClass(t){let e=this._element.nativeElement.classList,n="mat-drawer-container-has-open";t?e.add(n):e.remove(n);}_validateDrawers(){this._start=this._end=null,this._drawers.forEach(t=>{t.position=="end"?(this._end!=null,this._end=t):(this._start!=null,this._start=t);}),this._right=this._left=null,this._dir&&this._dir.value==="rtl"?(this._left=this._end,this._right=this._start):(this._left=this._start,this._right=this._end);}_isPushed(){return this._isDrawerOpen(this._start)&&this._start.mode!="over"||this._isDrawerOpen(this._end)&&this._end.mode!="over"}_onBackdropClicked(){this.backdropClick.emit(),this._closeModalDrawersViaBackdrop();}_closeModalDrawersViaBackdrop(){[this._start,this._end].filter(t=>t&&!t.disableClose&&this._drawerHasBackdrop(t)).forEach(t=>t._closeViaBackdropClick());}_isShowingBackdrop(){return this._isDrawerOpen(this._start)&&this._drawerHasBackdrop(this._start)||this._isDrawerOpen(this._end)&&this._drawerHasBackdrop(this._end)}_isDrawerOpen(t){return t!=null&&t.opened}_drawerHasBackdrop(t){return this._backdropOverride==null?!!t&&t.mode!=="side":this._backdropOverride}static \u0275fac=function(e){return new(e||i)};static \u0275cmp=gw({type:i,selectors:[["mat-drawer-container"]],contentQueries:function(e,n,o){if(e&1&&_g(o,it,5)(o,wt,5),e&2){let c;eC(c=tC())&&(n._content=c.first),eC(c=tC())&&(n._allDrawers=c);}},viewQuery:function(e,n){if(e&1&&Sg(it,5),e&2){let o;eC(o=tC())&&(n._userContent=o.first);}},hostAttrs:[1,"mat-drawer-container"],hostVars:2,hostBindings:function(e,n){e&2&&Og("mat-drawer-container-explicit-backdrop",n._backdropOverride);},inputs:{autosize:"autosize",hasBackdrop:"hasBackdrop"},outputs:{backdropClick:"backdropClick"},exportAs:["matDrawerContainer"],features:[kC([{provide:kt,useExisting:i}])],ngContentSelectors:se,decls:4,vars:2,consts:[[1,"mat-drawer-backdrop",3,"mat-drawer-shown"],[1,"mat-drawer-backdrop",3,"click"]],template:function(e,n){e&1&&(Kw(re),Ow(0,ke,1,2,"div",0),Xw(1),Xw(2,1),Ow(3,Ce,2,0,"mat-drawer-content")),e&2&&(kw(n.hasBackdrop?0:-1),BE(3),kw(n._content?-1:3));},dependencies:[it],styles:[`.mat-drawer-container {
  position: relative;
  z-index: 1;
  color: var(--mat-sidenav-content-text-color, var(--mat-sys-on-background));
  background-color: var(--mat-sidenav-content-background-color, var(--mat-sys-background));
  box-sizing: border-box;
  display: block;
  overflow: hidden;
}
.mat-drawer-container[fullscreen] {
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  position: absolute;
}
.mat-drawer-container[fullscreen].mat-drawer-container-has-open {
  overflow: hidden;
}
.mat-drawer-container.mat-drawer-container-explicit-backdrop .mat-drawer-side {
  z-index: 3;
}
.mat-drawer-container.ng-animate-disabled .mat-drawer-backdrop,
.mat-drawer-container.ng-animate-disabled .mat-drawer-content, .ng-animate-disabled .mat-drawer-container .mat-drawer-backdrop,
.ng-animate-disabled .mat-drawer-container .mat-drawer-content {
  transition: none;
}

.mat-drawer-backdrop {
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  position: absolute;
  display: block;
  z-index: 3;
  visibility: hidden;
}
.mat-drawer-backdrop.mat-drawer-shown {
  visibility: visible;
  background-color: var(--mat-sidenav-scrim-color, color-mix(in srgb, var(--mat-sys-neutral-variant20) 40%, transparent));
}
.mat-drawer-transition .mat-drawer-backdrop {
  transition-duration: 400ms;
  transition-timing-function: cubic-bezier(0.25, 0.8, 0.25, 1);
  transition-property: background-color, visibility;
}
@media (forced-colors: active) {
  .mat-drawer-backdrop {
    opacity: 0.5;
  }
}

.mat-drawer-content {
  position: relative;
  z-index: 1;
  display: block;
  height: 100%;
  overflow: auto;
}
.mat-drawer-content.mat-drawer-content-hidden {
  opacity: 0;
}
.mat-drawer-transition .mat-drawer-content {
  transition-duration: 400ms;
  transition-timing-function: cubic-bezier(0.25, 0.8, 0.25, 1);
  transition-property: transform, margin-left, margin-right;
}

.mat-drawer {
  position: relative;
  z-index: 4;
  color: var(--mat-sidenav-container-text-color, var(--mat-sys-on-surface-variant));
  box-shadow: var(--mat-sidenav-container-elevation-shadow, none);
  background-color: var(--mat-sidenav-container-background-color, var(--mat-sys-surface));
  border-top-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  width: var(--mat-sidenav-container-width, 360px);
  display: block;
  position: absolute;
  top: 0;
  bottom: 0;
  z-index: 3;
  outline: 0;
  box-sizing: border-box;
  overflow-y: auto;
  transform: translate3d(-100%, 0, 0);
}
@media (forced-colors: active) {
  .mat-drawer, [dir=rtl] .mat-drawer.mat-drawer-end {
    border-right: solid 1px currentColor;
  }
}
@media (forced-colors: active) {
  [dir=rtl] .mat-drawer, .mat-drawer.mat-drawer-end {
    border-left: solid 1px currentColor;
    border-right: none;
  }
}
.mat-drawer.mat-drawer-side {
  z-index: 2;
}
.mat-drawer.mat-drawer-end {
  right: 0;
  transform: translate3d(100%, 0, 0);
  border-top-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
}
[dir=rtl] .mat-drawer {
  border-top-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-left-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
  transform: translate3d(100%, 0, 0);
}
[dir=rtl] .mat-drawer.mat-drawer-end {
  border-top-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-bottom-right-radius: var(--mat-sidenav-container-shape, var(--mat-sys-corner-large));
  border-top-left-radius: 0;
  border-bottom-left-radius: 0;
  left: 0;
  right: auto;
  transform: translate3d(-100%, 0, 0);
}
.mat-drawer-transition .mat-drawer {
  transition: transform 400ms cubic-bezier(0.25, 0.8, 0.25, 1);
}
.mat-drawer:not(.mat-drawer-opened):not(.mat-drawer-animating) {
  visibility: hidden;
  box-shadow: none;
}
.mat-drawer:not(.mat-drawer-opened):not(.mat-drawer-animating) .mat-drawer-inner-container {
  display: none;
}
.mat-drawer.mat-drawer-opened.mat-drawer-opened {
  transform: none;
}

.mat-drawer-side {
  box-shadow: none;
  border-right-color: var(--mat-sidenav-container-divider-color, transparent);
  border-right-width: 1px;
  border-right-style: solid;
}
.mat-drawer-side.mat-drawer-end {
  border-left-color: var(--mat-sidenav-container-divider-color, transparent);
  border-left-width: 1px;
  border-left-style: solid;
  border-right: none;
}
[dir=rtl] .mat-drawer-side {
  border-left-color: var(--mat-sidenav-container-divider-color, transparent);
  border-left-width: 1px;
  border-left-style: solid;
  border-right: none;
}
[dir=rtl] .mat-drawer-side.mat-drawer-end {
  border-right-color: var(--mat-sidenav-container-divider-color, transparent);
  border-right-width: 1px;
  border-right-style: solid;
  border-left: none;
}

.mat-drawer-inner-container {
  width: 100%;
  height: 100%;
  overflow: auto;
}

.mat-sidenav-fixed {
  position: fixed;
}
`],encapsulation:2})}return i})(),dt=(()=>{class i extends it{static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275cmp=gw({type:i,selectors:[["mat-sidenav-content"]],hostAttrs:[1,"mat-drawer-content","mat-sidenav-content"],features:[kC([{provide:Ke$1,useExisting:i},{provide:it,useExisting:i}]),ug],ngContentSelectors:lt,decls:1,vars:0,template:function(e,n){e&1&&(Kw(),Xw(0));},encapsulation:2})}return i})(),Ct=(()=>{class i extends wt{get fixedInViewport(){return this._fixedInViewport}set fixedInViewport(t){this._fixedInViewport=yi(t);}_fixedInViewport=false;get fixedTopGap(){return this._fixedTopGap}set fixedTopGap(t){this._fixedTopGap=Rt(t);}_fixedTopGap=0;get fixedBottomGap(){return this._fixedBottomGap}set fixedBottomGap(t){this._fixedBottomGap=Rt(t);}_fixedBottomGap=0;static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275cmp=gw({type:i,selectors:[["mat-sidenav"]],hostAttrs:[1,"mat-drawer","mat-sidenav"],hostVars:16,hostBindings:function(e,n){e&2&&(gg("tabIndex",n.mode!=="side"?"-1":null)("align",null),Rg("top",n.fixedInViewport?n.fixedTopGap:null,"px")("bottom",n.fixedInViewport?n.fixedBottomGap:null,"px"),Og("mat-drawer-end",n.position==="end")("mat-drawer-over",n.mode==="over")("mat-drawer-push",n.mode==="push")("mat-drawer-side",n.mode==="side")("mat-sidenav-fixed",n.fixedInViewport));},inputs:{fixedInViewport:"fixedInViewport",fixedTopGap:"fixedTopGap",fixedBottomGap:"fixedBottomGap"},exportAs:["matSidenav"],features:[kC([{provide:wt,useExisting:i}]),ug],ngContentSelectors:lt,decls:3,vars:0,consts:[["content",""],["cdkScrollable","",1,"mat-drawer-inner-container"]],template:function(e,n){e&1&&(Kw(),gs(0,"div",1,0),Xw(2),cl());},dependencies:[Ke$1],encapsulation:2})}return i})(),ce=(()=>{class i extends yt{_allDrawers=void 0;_content=void 0;static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275cmp=gw({type:i,selectors:[["mat-sidenav-container"]],contentQueries:function(e,n,o){if(e&1&&_g(o,dt,5)(o,Ct,5),e&2){let c;eC(c=tC())&&(n._content=c.first),eC(c=tC())&&(n._allDrawers=c);}},hostAttrs:[1,"mat-drawer-container","mat-sidenav-container"],hostVars:2,hostBindings:function(e,n){e&2&&Og("mat-drawer-container-explicit-backdrop",n._backdropOverride);},exportAs:["matSidenavContainer"],features:[kC([{provide:kt,useExisting:i},{provide:yt,useExisting:i}]),ug],ngContentSelectors:se,decls:4,vars:2,consts:[[1,"mat-drawer-backdrop",3,"mat-drawer-shown"],[1,"mat-drawer-backdrop",3,"click"]],template:function(e,n){e&1&&(Kw(re),Ow(0,Me,1,2,"div",0),Xw(1),Xw(2,1),Ow(3,De,2,0,"mat-sidenav-content")),e&2&&(kw(n.hasBackdrop?0:-1),BE(3),kw(n._content?-1:3));},dependencies:[dt],styles:[Ee],encapsulation:2})}return i})(),de=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275mod=po({type:i});static \u0275inj=zn({imports:[P,At,P]})}return i})();var le=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275mod=po({type:i});static \u0275inj=zn({imports:[At]})}return i})();var Le=["unscopedContent"],Te=["text"],Se=[[["","matListItemAvatar",""],["","matListItemIcon",""]],[["","matListItemTitle",""]],[["","matListItemLine",""]],"*",[["","matListItemMeta",""]],[["mat-divider"]]],ze=["[matListItemAvatar],[matListItemIcon]","[matListItemTitle]","[matListItemLine]","*","[matListItemMeta]","mat-divider"];var Ae=new w("ListOption"),Mt=(()=>{class i{_elementRef=g(ur$2);static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,selectors:[["","matListItemTitle",""]],hostAttrs:[1,"mat-mdc-list-item-title","mdc-list-item__primary-text"]})}return i})(),Be=(()=>{class i{_elementRef=g(ur$2);static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,selectors:[["","matListItemLine",""]],hostAttrs:[1,"mat-mdc-list-item-line","mdc-list-item__secondary-text"]})}return i})(),Fe=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,selectors:[["","matListItemMeta",""]],hostAttrs:[1,"mat-mdc-list-item-meta","mdc-list-item__end"]})}return i})(),me=(()=>{class i{_listOption=g(Ae,{optional:true});_isAlignedAtStart(){return !this._listOption||this._listOption?._getTogglePosition()==="after"}static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,hostVars:4,hostBindings:function(e,n){e&2&&Og("mdc-list-item__start",n._isAlignedAtStart())("mdc-list-item__end",!n._isAlignedAtStart());}})}return i})(),Pe=(()=>{class i extends me{static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275dir=ho({type:i,selectors:[["","matListItemAvatar",""]],hostAttrs:[1,"mat-mdc-list-item-avatar"],features:[ug]})}return i})(),Dt=(()=>{class i extends me{static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275dir=ho({type:i,selectors:[["","matListItemIcon",""]],hostAttrs:[1,"mat-mdc-list-item-icon"],features:[ug]})}return i})(),Re=new w("MAT_LIST_CONFIG"),je=(()=>{class i{_isNonInteractive=true;get disableRipple(){return this._disableRipple}set disableRipple(t){this._disableRipple=yi(t);}_disableRipple=false;get disabled(){return this._disabled()}set disabled(t){this._disabled.set(yi(t));}_disabled=Li(false);_defaultOptions=g(Re,{optional:true});static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,hostVars:1,hostBindings:function(e,n){e&2&&gg("aria-disabled",n.disabled);},inputs:{disableRipple:"disableRipple",disabled:"disabled"}})}return i})(),Ne=(()=>{class i{_elementRef=g(ur$2);_ngZone=g($);_listBase=g(je,{optional:true});_platform=g(p);_hostElement;_isButtonElement;_noopAnimations=H();_avatars;_icons;set lines(t){this._explicitLines=Rt(t,null),this._updateItemLines(false);}_explicitLines=null;get disableRipple(){return this.disabled||this._disableRipple||this._noopAnimations||!!this._listBase?.disableRipple}set disableRipple(t){this._disableRipple=yi(t);}_disableRipple=false;get disabled(){return this._disabled()||!!this._listBase?.disabled}set disabled(t){this._disabled.set(yi(t));}_disabled=Li(false);_subscriptions=new H$1;_rippleRenderer=null;_hasUnscopedTextContent=false;rippleConfig;get rippleDisabled(){return this.disableRipple||!!this.rippleConfig.disabled}constructor(){g(C).load(on);let t=g(Wt,{optional:true});this.rippleConfig=t||{},this._hostElement=this._elementRef.nativeElement,this._isButtonElement=this._hostElement.nodeName.toLowerCase()==="button",this._listBase&&!this._listBase._isNonInteractive&&this._initInteractiveListItem(),this._isButtonElement&&!this._hostElement.hasAttribute("type")&&this._hostElement.setAttribute("type","button");}ngAfterViewInit(){this._monitorProjectedLinesAndTitle(),this._updateItemLines(true);}ngOnDestroy(){this._subscriptions.unsubscribe(),this._rippleRenderer!==null&&this._rippleRenderer._removeTriggerEvents();}_hasIconOrAvatar(){return !!(this._avatars.length||this._icons.length)}_initInteractiveListItem(){this._hostElement.classList.add("mat-mdc-list-item-interactive"),this._rippleRenderer=new J(this,this._ngZone,this._hostElement,this._platform,g(me$1)),this._rippleRenderer.setupTriggerEvents(this._hostElement);}_monitorProjectedLinesAndTitle(){this._ngZone.runOutsideAngular(()=>{this._subscriptions.add(By(this._lines.changes,this._titles.changes).subscribe(()=>this._updateItemLines(false)));});}_updateItemLines(t){if(!this._lines||!this._titles||!this._unscopedContent)return;t&&this._checkDomForUnscopedTextContent();let e=this._explicitLines??this._inferLinesFromContent(),n=this._unscopedContent.nativeElement;if(this._hostElement.classList.toggle("mat-mdc-list-item-single-line",e<=1),this._hostElement.classList.toggle("mdc-list-item--with-one-line",e<=1),this._hostElement.classList.toggle("mdc-list-item--with-two-lines",e===2),this._hostElement.classList.toggle("mdc-list-item--with-three-lines",e===3),this._hasUnscopedTextContent){let o=this._titles.length===0&&e===1;n.classList.toggle("mdc-list-item__primary-text",o),n.classList.toggle("mdc-list-item__secondary-text",!o);}else n.classList.remove("mdc-list-item__primary-text"),n.classList.remove("mdc-list-item__secondary-text");}_inferLinesFromContent(){let t=this._titles.length+this._lines.length;return this._hasUnscopedTextContent&&(t+=1),t}_checkDomForUnscopedTextContent(){this._hasUnscopedTextContent=Array.from(this._unscopedContent.nativeElement.childNodes).filter(t=>t.nodeType!==t.COMMENT_NODE).some(t=>!!(t.textContent&&t.textContent.trim()));}static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,contentQueries:function(e,n,o){if(e&1&&_g(o,Pe,4)(o,Dt,4),e&2){let c;eC(c=tC())&&(n._avatars=c),eC(c=tC())&&(n._icons=c);}},hostVars:4,hostBindings:function(e,n){e&2&&(gg("aria-disabled",n.disabled)("disabled",n._isButtonElement&&n.disabled||null),Og("mdc-list-item--disabled",n.disabled));},inputs:{lines:"lines",disableRipple:"disableRipple",disabled:"disabled"}})}return i})();var he=(()=>{class i extends Ne{_lines;_titles;_meta;_unscopedContent;_itemText;get activated(){return this._activated}set activated(t){this._activated=yi(t);}_activated=false;_getAriaCurrent(){return this._hostElement.nodeName==="A"&&this._activated?"page":null}_hasBothLeadingAndTrailing(){return this._meta.length!==0&&(this._avatars.length!==0||this._icons.length!==0)}static \u0275fac=(()=>{let t;return function(n){return (t||(t=Rp(i)))(n||i)}})();static \u0275cmp=gw({type:i,selectors:[["mat-list-item"],["a","mat-list-item",""],["button","mat-list-item",""]],contentQueries:function(e,n,o){if(e&1&&_g(o,Be,5)(o,Mt,5)(o,Fe,5),e&2){let c;eC(c=tC())&&(n._lines=c),eC(c=tC())&&(n._titles=c),eC(c=tC())&&(n._meta=c);}},viewQuery:function(e,n){if(e&1&&Sg(Le,5)(Te,5),e&2){let o;eC(o=tC())&&(n._unscopedContent=o.first),eC(o=tC())&&(n._itemText=o.first);}},hostAttrs:[1,"mat-mdc-list-item","mdc-list-item"],hostVars:13,hostBindings:function(e,n){e&2&&(gg("aria-current",n._getAriaCurrent()),Og("mdc-list-item--activated",n.activated)("mdc-list-item--with-leading-avatar",n._avatars.length!==0)("mdc-list-item--with-leading-icon",n._icons.length!==0)("mdc-list-item--with-trailing-meta",n._meta.length!==0)("mat-mdc-list-item-both-leading-and-trailing",n._hasBothLeadingAndTrailing())("_mat-animation-noopable",n._noopAnimations));},inputs:{activated:"activated"},exportAs:["matListItem"],features:[ug],ngContentSelectors:ze,decls:10,vars:0,consts:[["unscopedContent",""],[1,"mdc-list-item__content"],[1,"mat-mdc-list-item-unscoped-content",3,"cdkObserveContent"],[1,"mat-focus-indicator"]],template:function(e,n){e&1&&(Kw(Se),Xw(0),gs(1,"span",1),Xw(2,1),Xw(3,2),gs(4,"span",2,0),Cg("cdkObserveContent",function(){return n._updateItemLines(true)}),Xw(6,3),cl()(),Xw(7,4),Xw(8,5),yg(9,"div",3));},dependencies:[Qa],encapsulation:2})}return i})();var pe=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275mod=po({type:i});static \u0275inj=zn({imports:[Le$1,cn,h$1,At,le]})}return i})();var Qe=["*",[["mat-toolbar-row"]]],Ge=["*","mat-toolbar-row"],He=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,selectors:[["mat-toolbar-row"]],hostAttrs:[1,"mat-toolbar-row"],exportAs:["matToolbarRow"]})}return i})(),_e=(()=>{class i{_elementRef=g(ur$2);_platform=g(p);_document=g(Y);color;_toolbarRows;ngAfterViewInit(){this._platform.isBrowser&&(this._checkToolbarMixedModes(),this._toolbarRows.changes.subscribe(()=>this._checkToolbarMixedModes()));}_checkToolbarMixedModes(){this._toolbarRows.length;}static \u0275fac=function(e){return new(e||i)};static \u0275cmp=gw({type:i,selectors:[["mat-toolbar"]],contentQueries:function(e,n,o){if(e&1&&_g(o,He,5),e&2){let c;eC(c=tC())&&(n._toolbarRows=c);}},hostAttrs:[1,"mat-toolbar"],hostVars:6,hostBindings:function(e,n){e&2&&(hC(n.color?"mat-"+n.color:""),Og("mat-toolbar-multiple-rows",n._toolbarRows.length>0)("mat-toolbar-single-row",n._toolbarRows.length===0));},inputs:{color:"color"},exportAs:["matToolbar"],ngContentSelectors:Ge,decls:2,vars:0,template:function(e,n){e&1&&(Kw(Qe),Xw(0),Xw(1,1));},styles:[`.mat-toolbar {
  background: var(--mat-toolbar-container-background-color, var(--mat-sys-surface));
  color: var(--mat-toolbar-container-text-color, var(--mat-sys-on-surface));
}
.mat-toolbar, .mat-toolbar h1, .mat-toolbar h2, .mat-toolbar h3, .mat-toolbar h4, .mat-toolbar h5, .mat-toolbar h6 {
  font-family: var(--mat-toolbar-title-text-font, var(--mat-sys-title-large-font));
  font-size: var(--mat-toolbar-title-text-size, var(--mat-sys-title-large-size));
  line-height: var(--mat-toolbar-title-text-line-height, var(--mat-sys-title-large-line-height));
  font-weight: var(--mat-toolbar-title-text-weight, var(--mat-sys-title-large-weight));
  letter-spacing: var(--mat-toolbar-title-text-tracking, var(--mat-sys-title-large-tracking));
  margin: 0;
}
@media (forced-colors: active) {
  .mat-toolbar {
    outline: solid 1px;
  }
}
.mat-toolbar .mat-form-field-underline,
.mat-toolbar .mat-form-field-ripple,
.mat-toolbar .mat-focused .mat-form-field-ripple {
  background-color: currentColor;
}
.mat-toolbar .mat-form-field-label,
.mat-toolbar .mat-focused .mat-form-field-label,
.mat-toolbar .mat-select-value,
.mat-toolbar .mat-select-arrow,
.mat-toolbar .mat-form-field.mat-focused .mat-select-arrow {
  color: inherit;
}
.mat-toolbar .mat-input-element {
  caret-color: currentColor;
}
.mat-toolbar .mat-mdc-button-base.mat-mdc-button-base.mat-unthemed {
  --mat-button-text-label-text-color: var(--mat-toolbar-container-text-color, var(--mat-sys-on-surface));
  --mat-button-outlined-label-text-color: var(--mat-toolbar-container-text-color, var(--mat-sys-on-surface));
}

.mat-toolbar-row, .mat-toolbar-single-row {
  display: flex;
  box-sizing: border-box;
  padding: 0 16px;
  width: 100%;
  flex-direction: row;
  align-items: center;
  white-space: nowrap;
  height: var(--mat-toolbar-standard-height, 64px);
}
@media (max-width: 599px) {
  .mat-toolbar-row, .mat-toolbar-single-row {
    height: var(--mat-toolbar-mobile-height, 56px);
  }
}

.mat-toolbar-multiple-rows {
  display: flex;
  box-sizing: border-box;
  flex-direction: column;
  width: 100%;
  min-height: var(--mat-toolbar-standard-height, 64px);
}
@media (max-width: 599px) {
  .mat-toolbar-multiple-rows {
    min-height: var(--mat-toolbar-mobile-height, 56px);
  }
}
`],encapsulation:2})}return i})();var ge=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275mod=po({type:i});static \u0275inj=zn({imports:[At]})}return i})();var Ze=new w("MAT_BADGE_CONFIG"),be="mat-badge-content",qe=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275cmp=gw({type:i,selectors:[["ng-component"]],decls:0,vars:0,template:function(e,n){},styles:[`.mat-badge {
  position: relative;
}
.mat-badge.mat-badge {
  overflow: visible;
}

.mat-badge-content {
  position: absolute;
  text-align: center;
  display: inline-block;
  transition: transform 200ms ease-in-out;
  transform: scale(0.6);
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  box-sizing: border-box;
  pointer-events: none;
  background-color: var(--mat-badge-background-color, var(--mat-sys-error));
  color: var(--mat-badge-text-color, var(--mat-sys-on-error));
  font-family: var(--mat-badge-text-font, var(--mat-sys-label-small-font));
  font-weight: var(--mat-badge-text-weight, var(--mat-sys-label-small-weight));
  border-radius: var(--mat-badge-container-shape, var(--mat-sys-corner-full));
}
.mat-badge-above .mat-badge-content {
  bottom: 100%;
}
.mat-badge-below .mat-badge-content {
  top: 100%;
}
.mat-badge-before .mat-badge-content {
  right: 100%;
}
[dir=rtl] .mat-badge-before .mat-badge-content {
  right: auto;
  left: 100%;
}
.mat-badge-after .mat-badge-content {
  left: 100%;
}
[dir=rtl] .mat-badge-after .mat-badge-content {
  left: auto;
  right: 100%;
}
@media (forced-colors: active) {
  .mat-badge-content {
    outline: solid 1px;
    border-radius: 0;
  }
}

.mat-badge-disabled .mat-badge-content {
  background-color: var(--mat-badge-disabled-state-background-color, color-mix(in srgb, var(--mat-sys-error) 38%, transparent));
  color: var(--mat-badge-disabled-state-text-color, var(--mat-sys-on-error));
}

.mat-badge-hidden .mat-badge-content {
  display: none;
}

.ng-animate-disabled .mat-badge-content,
.mat-badge-content._mat-animation-noopable {
  transition: none;
}

.mat-badge-content.mat-badge-active {
  transform: none;
}

.mat-badge-small .mat-badge-content {
  width: var(--mat-badge-legacy-small-size-container-size, unset);
  height: var(--mat-badge-legacy-small-size-container-size, unset);
  min-width: var(--mat-badge-small-size-container-size, 6px);
  min-height: var(--mat-badge-small-size-container-size, 6px);
  line-height: var(--mat-badge-small-size-line-height, 6px);
  padding: var(--mat-badge-small-size-container-padding, 0);
  font-size: var(--mat-badge-small-size-text-size, 0);
  margin: var(--mat-badge-small-size-container-offset, -6px 0);
}
.mat-badge-small.mat-badge-overlap .mat-badge-content {
  margin: var(--mat-badge-small-size-container-overlap-offset, -6px);
}

.mat-badge-medium .mat-badge-content {
  width: var(--mat-badge-legacy-container-size, unset);
  height: var(--mat-badge-legacy-container-size, unset);
  min-width: var(--mat-badge-container-size, 16px);
  min-height: var(--mat-badge-container-size, 16px);
  line-height: var(--mat-badge-line-height, 16px);
  padding: var(--mat-badge-container-padding, 0 4px);
  font-size: var(--mat-badge-text-size, var(--mat-sys-label-small-size));
  margin: var(--mat-badge-container-offset, -12px 0);
}
.mat-badge-medium.mat-badge-overlap .mat-badge-content {
  margin: var(--mat-badge-container-overlap-offset, -12px);
}

.mat-badge-large .mat-badge-content {
  width: var(--mat-badge-legacy-large-size-container-size, unset);
  height: var(--mat-badge-legacy-large-size-container-size, unset);
  min-width: var(--mat-badge-large-size-container-size, 16px);
  min-height: var(--mat-badge-large-size-container-size, 16px);
  line-height: var(--mat-badge-large-size-line-height, 16px);
  padding: var(--mat-badge-large-size-container-padding, 0 4px);
  font-size: var(--mat-badge-large-size-text-size, var(--mat-sys-label-small-size));
  margin: var(--mat-badge-large-size-container-offset, -12px 0);
}
.mat-badge-large.mat-badge-overlap .mat-badge-content {
  margin: var(--mat-badge-large-size-container-overlap-offset, -12px);
}
`],encapsulation:2})}return i})(),ue=(()=>{class i{_ngZone=g($);_elementRef=g(ur$2);_ariaDescriber=g(Yo);_renderer=g(jh);_animationsDisabled=H();_idGenerator=g(zt);get color(){return this._color}set color(t){this._setColor(t),this._color=t;}_color;overlap;disabled=false;position;get content(){return this._content}set content(t){this._updateRenderedContent(t);}_content;get description(){return this._description}set description(t){this._updateDescription(t);}_description;size;hidden=false;_badgeElement;_inlineBadgeDescription;_isInitialized=false;_interactivityChecker=g(ze$1);_document=g(Y);constructor(){let t=g(Ze,{optional:true}),e=g(C);e.load(qe),e.load(ft),this._color=t?.color||"primary",this.overlap=t?.overlap??true,this.position=t?.position||"above after",this.size=t?.size||"medium";}isAbove(){return this.position.indexOf("below")===-1}isAfter(){return this.position.indexOf("before")===-1}getBadgeElement(){return this._badgeElement}ngOnInit(){this._clearExistingBadges(),this.content&&!this._badgeElement&&(this._badgeElement=this._createBadgeElement(),this._updateRenderedContent(this.content)),this._isInitialized=true;}ngAfterViewInit(){}ngOnDestroy(){this._renderer.destroyNode&&(this._renderer.destroyNode(this._badgeElement),this._inlineBadgeDescription?.remove()),this._ariaDescriber.removeDescription(this._elementRef.nativeElement,this.description);}_isHostInteractive(){return this._interactivityChecker.isFocusable(this._elementRef.nativeElement,{ignoreVisibility:true})}_createBadgeElement(){let t=this._renderer.createElement("span"),e="mat-badge-active";return t.setAttribute("id",this._idGenerator.getId("mat-badge-content-")),t.setAttribute("aria-hidden","true"),t.classList.add(be),this._animationsDisabled&&t.classList.add("_mat-animation-noopable"),this._elementRef.nativeElement.appendChild(t),typeof requestAnimationFrame=="function"&&!this._animationsDisabled?this._ngZone.runOutsideAngular(()=>{requestAnimationFrame(()=>{t.classList.add(e);});}):t.classList.add(e),t}_updateRenderedContent(t){let e=`${t??""}`.trim();this._isInitialized&&e&&!this._badgeElement&&(this._badgeElement=this._createBadgeElement()),this._badgeElement&&(this._badgeElement.textContent=e),this._content=e;}_updateDescription(t){this._ariaDescriber.removeDescription(this._elementRef.nativeElement,this.description),(!t||this._isHostInteractive())&&this._removeInlineDescription(),this._description=t,this._isHostInteractive()?this._ariaDescriber.describe(this._elementRef.nativeElement,t):this._updateInlineDescription();}_updateInlineDescription(){this._inlineBadgeDescription||(this._inlineBadgeDescription=this._document.createElement("span"),this._inlineBadgeDescription.classList.add("cdk-visually-hidden")),this._inlineBadgeDescription.textContent=this.description,this._badgeElement?.appendChild(this._inlineBadgeDescription);}_removeInlineDescription(){this._inlineBadgeDescription?.remove(),this._inlineBadgeDescription=void 0;}_setColor(t){let e=this._elementRef.nativeElement.classList;e.remove(`mat-badge-${this._color}`),t&&e.add(`mat-badge-${t}`);}_clearExistingBadges(){let t=this._elementRef.nativeElement.querySelectorAll(`:scope > .${be}`);for(let e of Array.from(t))e!==this._badgeElement&&e.remove();}static \u0275fac=function(e){return new(e||i)};static \u0275dir=ho({type:i,selectors:[["","matBadge",""]],hostAttrs:[1,"mat-badge"],hostVars:20,hostBindings:function(e,n){e&2&&Og("mat-badge-overlap",n.overlap)("mat-badge-above",n.isAbove())("mat-badge-below",!n.isAbove())("mat-badge-before",!n.isAfter())("mat-badge-after",n.isAfter())("mat-badge-small",n.size==="small")("mat-badge-medium",n.size==="medium")("mat-badge-large",n.size==="large")("mat-badge-hidden",n.hidden||!n.content)("mat-badge-disabled",n.disabled);},inputs:{color:[0,"matBadgeColor","color"],overlap:[2,"matBadgeOverlap","overlap",aB],disabled:[2,"matBadgeDisabled","disabled",aB],position:[0,"matBadgePosition","position"],content:[0,"matBadge","content"],description:[0,"matBadgeDescription","description"],size:[0,"matBadgeSize","size"],hidden:[2,"matBadgeHidden","hidden",aB]}})}return i})(),fe=(()=>{class i{static \u0275fac=function(e){return new(e||i)};static \u0275mod=po({type:i});static \u0275inj=zn({imports:[kn,At]})}return i})();var $e=()=>({exact:true}),Ke=()=>["PlatformOwner"],Xe=(i,l)=>l.path;function Ye(i,l){if(i&1){let t=zw();gs(0,"button",20),Cg("click",function(){df(t);let n=Yw();return ff(n.toggleSidebar())}),gs(1,"mat-icon"),TC(2,"chevron_left"),cl()();}}function Je(i,l){if(i&1&&(gs(0,"span",25),TC(1),cl()),i&2){let t=Yw(2).$implicit;BE(),Bg(t.label);}}function ti(i,l){if(i&1&&(gs(0,"a",21)(1,"mat-icon",23),TC(2),cl(),dg(3,Je,2,1,"span",24),cl()),i&2){let t=Yw().$implicit,e=Yw();mg("routerLink",AC(t.path))("routerLinkActiveOptions",FC(5,$e)),BE(2),Bg(t.icon),BE(),mg("ngIf",e.isSidebarOpen());}}function ei(i,l){i&1&&yg(0,"div",22);}function ii(i,l){if(i&1&&dg(0,ei,1,0,"div",26),i&2){let t=Yw(2);mg("ngIf",t.isSidebarOpen());}}function ni(i,l){if(i&1&&(gs(0,"div",29),TC(1),cl()),i&2){let t=Yw(2).$implicit;BE(),Bg(t.group);}}function ai(i,l){if(i&1&&(gs(0,"span",25),TC(1),cl()),i&2){let t=Yw().$implicit;BE(),Bg(t.label);}}function oi(i,l){if(i&1&&(gs(0,"a",28)(1,"mat-icon",23),TC(2),cl(),dg(3,ai,2,1,"span",24),cl()),i&2){let t=l.$implicit,e=Yw(3);mg("routerLink",AC(t.path)),BE(2),Bg(t.icon),BE(),mg("ngIf",e.isSidebarOpen());}}function ri(i,l){if(i&1&&(dg(0,ni,2,1,"div",27),Lw(1,oi,4,4,"a",28,Xe)),i&2){let t=Yw().$implicit,e=Yw();mg("ngIf",e.isSidebarOpen()),BE(),jw(t.items);}}function si(i,l){if(i&1&&(Ow(0,ti,4,6,"a",21),Ow(1,ii,1,1,"div",22),Ow(2,ri,3,1)),i&2){let t=l.$implicit;kw(t.path?0:-1),BE(),kw(t.separator?1:-1),BE(),kw(t.group?2:-1);}}function ci(i,l){if(i&1&&(gs(0,"div",30)(1,"div",31)(2,"div",32),TC(3),cl(),gs(4,"div",33)(5,"div",34),TC(6),cl(),gs(7,"div",35),TC(8),cl()()()()),i&2){let t=Yw();BE(3),Bg(t.authService.user()?.fullName?.charAt(0)||"A"),BE(3),Bg(t.authService.user()?.fullName||"Admin"),BE(2),Bg((t.authService.user()?.roles||FC(3,Ke))[0]);}}var ve=class i{authService=new h;isSidebarOpen=Li(true);menuItems=[{path:"/dashboard",label:"Dashboard",icon:"dashboard"},{separator:true},{group:"Fleet Management",items:[{path:"/fleet/vehicles",label:"Vehicles",icon:"directions_car"},{path:"/drivers",label:"Drivers",icon:"people"}]},{separator:true},{group:"Operations",items:[{path:"/dispatch/deliveries",label:"Deliveries",icon:"local_shipping"},{path:"/tracking",label:"Live Tracking",icon:"my_location"}]},{separator:true},{group:"Maintenance",items:[{path:"/maintenance/work-orders",label:"Work Orders",icon:"build"},{path:"/maintenance/inspections",label:"Inspections",icon:"fact_check"}]},{separator:true},{group:"Warehouse",items:[{path:"/warehouse",label:"Warehouses",icon:"warehouse"}]},{separator:true},{group:"Business",items:[{path:"/customers",label:"Customers",icon:"business"},{path:"/reports",label:"Reports",icon:"assessment"}]},{separator:true},{group:"Administration",items:[{path:"/admin/settings",label:"Settings",icon:"settings"},{path:"/admin/users",label:"Users & Roles",icon:"admin_panel_settings"}]}];toggleSidebar(){this.isSidebarOpen.update(l=>!l);}logout(){this.authService.logout();}static \u0275fac=function(t){return new(t||i)};static \u0275cmp=gw({type:i,selectors:[["app-layout"]],decls:33,vars:4,consts:[["sidebar",""],[1,"layout-container"],["mode","side",1,"sidebar",3,"opened"],[1,"sidebar-header"],[1,"logo"],[1,"logo-icon"],[1,"logo-text"],["mat-icon-button","","class","collapse-btn",3,"click",4,"ngIf"],[1,"sidebar-nav"],["class","sidebar-footer",4,"ngIf"],[1,"main-content"],[1,"top-bar"],["mat-icon-button","",3,"click"],[1,"toolbar-spacer"],["mat-icon-button",""],["matBadge","3","matBadgeColor","warn"],[1,"search-bar"],["type","text","placeholder","Search..."],["mat-button","",3,"click"],[1,"page-content"],["mat-icon-button","",1,"collapse-btn",3,"click"],["mat-list-item","","routerLinkActive","active-link",3,"routerLink","routerLinkActiveOptions"],[1,"nav-separator"],["matListItemIcon",""],["matListItemTitle","",4,"ngIf"],["matListItemTitle",""],["class","nav-separator",4,"ngIf"],["class","group-label",4,"ngIf"],["mat-list-item","","routerLinkActive","active-link",3,"routerLink"],[1,"group-label"],[1,"sidebar-footer"],[1,"user-info"],[1,"avatar"],[1,"user-details"],[1,"user-name"],[1,"user-role"]],template:function(t,e){t&1&&(gs(0,"mat-sidenav-container",1)(1,"mat-sidenav",2,0)(3,"div",3)(4,"div",4)(5,"span",5),TC(6,"\u25C6"),cl(),gs(7,"span",6),TC(8,"ATLAS"),cl()(),dg(9,Ye,3,0,"button",7),cl(),gs(10,"nav",8),Lw(11,si,3,3,null,null,Fw),cl(),dg(13,ci,9,4,"div",9),cl(),gs(14,"mat-sidenav-content",10)(15,"mat-toolbar",11)(16,"button",12),Cg("click",function(){return e.toggleSidebar()}),gs(17,"mat-icon"),TC(18),cl()(),yg(19,"span",13),gs(20,"button",14)(21,"mat-icon",15),TC(22,"notifications"),cl()(),gs(23,"div",16)(24,"mat-icon"),TC(25,"search"),cl(),yg(26,"input",17),cl(),gs(27,"button",18),Cg("click",function(){return e.logout()}),gs(28,"mat-icon"),TC(29,"logout"),cl(),TC(30," Logout "),cl()(),gs(31,"main",19),yg(32,"router-outlet"),cl()()()),t&2&&(BE(),mg("opened",e.isSidebarOpen()),BE(8),mg("ngIf",e.isSidebarOpen()),BE(2),jw(e.menuItems),BE(2),mg("ngIf",e.isSidebarOpen()),BE(5),Bg(e.isSidebarOpen()?"menu":"menu_open"));},dependencies:[ur,Nt,bo,Am,Yb,de,Ct,ce,dt,pe,he,Dt,Mt,yt$1,wt$1,ur$1,lr,Vn,ge,_e,fe,ue],styles:[".layout-container[_ngcontent-%COMP%]{height:100vh}.sidebar[_ngcontent-%COMP%]{width:260px;background:#1a1d23;color:#fff;display:flex;flex-direction:column;transition:width .3s ease}.sidebar[_ngcontent-%COMP%]   mat-sidenav-content[_ngcontent-%COMP%]{overflow-y:auto}.sidebar[_ngcontent-%COMP%]::-webkit-scrollbar{width:4px}.sidebar[_ngcontent-%COMP%]::-webkit-scrollbar-thumb{background:#ffffff1a;border-radius:2px}.sidebar-header[_ngcontent-%COMP%]{padding:20px 16px;display:flex;align-items:center;justify-content:space-between;border-bottom:1px solid rgba(255,255,255,.08)}.sidebar-header[_ngcontent-%COMP%]   .logo[_ngcontent-%COMP%]{display:flex;align-items:center;gap:10px}.sidebar-header[_ngcontent-%COMP%]   .logo[_ngcontent-%COMP%]   .logo-icon[_ngcontent-%COMP%]{font-size:24px;color:#6366f1}.sidebar-header[_ngcontent-%COMP%]   .logo[_ngcontent-%COMP%]   .logo-text[_ngcontent-%COMP%]{font-size:20px;font-weight:700;letter-spacing:2px}.sidebar-header[_ngcontent-%COMP%]   .collapse-btn[_ngcontent-%COMP%]{color:#ffffff80}.sidebar-nav[_ngcontent-%COMP%]{flex:1;padding:8px 0}.sidebar-nav[_ngcontent-%COMP%]   a[mat-list-item][_ngcontent-%COMP%]{color:#ffffffb3!important;margin:2px 8px;border-radius:8px}.sidebar-nav[_ngcontent-%COMP%]   a[mat-list-item][_ngcontent-%COMP%]:hover{background:#ffffff0f!important}.sidebar-nav[_ngcontent-%COMP%]   a[mat-list-item].active-link[_ngcontent-%COMP%]{background:#6366f133!important;color:#818cf8!important}.sidebar-nav[_ngcontent-%COMP%]   a[mat-list-item].active-link[_ngcontent-%COMP%]   mat-icon[_ngcontent-%COMP%]{color:#818cf8}.sidebar-nav[_ngcontent-%COMP%]   a[mat-list-item][_ngcontent-%COMP%]   .mat-mdc-list-item-icon[_ngcontent-%COMP%]{margin-right:12px}.sidebar-nav[_ngcontent-%COMP%]   .group-label[_ngcontent-%COMP%]{padding:16px 16px 4px;font-size:11px;text-transform:uppercase;letter-spacing:1.5px;color:#ffffff4d;font-weight:600}.sidebar-nav[_ngcontent-%COMP%]   .nav-separator[_ngcontent-%COMP%]{height:1px;background:#ffffff0f;margin:8px 16px}.sidebar-footer[_ngcontent-%COMP%]{padding:16px;border-top:1px solid rgba(255,255,255,.08)}.sidebar-footer[_ngcontent-%COMP%]   .user-info[_ngcontent-%COMP%]{display:flex;align-items:center;gap:10px}.sidebar-footer[_ngcontent-%COMP%]   .user-info[_ngcontent-%COMP%]   .avatar[_ngcontent-%COMP%]{width:36px;height:36px;border-radius:50%;background:#6366f1;display:flex;align-items:center;justify-content:center;font-weight:600;font-size:14px}.sidebar-footer[_ngcontent-%COMP%]   .user-info[_ngcontent-%COMP%]   .user-name[_ngcontent-%COMP%]{font-size:13px;font-weight:500}.sidebar-footer[_ngcontent-%COMP%]   .user-info[_ngcontent-%COMP%]   .user-role[_ngcontent-%COMP%]{font-size:11px;color:#fff6}.main-content[_ngcontent-%COMP%]{display:flex;flex-direction:column;background:#f3f4f6}.top-bar[_ngcontent-%COMP%]{position:sticky;top:0;z-index:100;background:#fff!important;border-bottom:1px solid #e5e7eb}.top-bar[_ngcontent-%COMP%]   .toolbar-spacer[_ngcontent-%COMP%]{flex:1}.top-bar[_ngcontent-%COMP%]   .search-bar[_ngcontent-%COMP%]{display:flex;align-items:center;gap:8px;background:#f3f4f6;padding:6px 16px;border-radius:8px;margin:0 16px}.top-bar[_ngcontent-%COMP%]   .search-bar[_ngcontent-%COMP%]   mat-icon[_ngcontent-%COMP%]{font-size:18px;color:#9ca3af}.top-bar[_ngcontent-%COMP%]   .search-bar[_ngcontent-%COMP%]   input[_ngcontent-%COMP%]{border:none;background:transparent;outline:none;font-size:14px;width:200px}.page-content[_ngcontent-%COMP%]{flex:1;padding:24px;overflow-y:auto}"]})};export{ve as LayoutComponent};