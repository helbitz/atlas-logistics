import {p}from'./chunk-BDXvj5Vn.js';import {W as Wo,s as st,H as Ho,S as Se$1,Q as Qe$1,n as nt,o as ot,l as le}from'./chunk-DZwGCbmq.js';import {W as We$1,$ as $e$1,A}from'./chunk-CwbD6q_V.js';import'./chunk-_d7UBidw.js';import {J as Ji,X as Xi}from'./chunk-D3i8evfd.js';import {Z as Zt,U as Ut,Q as Qt,K as Kt,W as Wt,V as Vt,X as Xt,$ as $t,q as qt$1,G as Gt,Y as Yt}from'./chunk-CzncgeuQ.js';import {y as yt,w as wt}from'./chunk-BZeKaVWT.js';import {G as Gt$1,E as Ee$1,H as Ht}from'./chunk-Uk7KViAR.js';import {P,j}from'./chunk-qt7T6I4H.js';import {M as Mn,U as Ue$1,y as yn,q as qt}from'./chunk-oRr9buAC.js';import {aj as de,a as gw,A as Am,N as Nt,b as gs,T as TC,c as cl,$ as $g,C as Cg,d as TI,an as dl,l as dg,ao as fl,B as BE,U as Ug,S as SI,m as mg,q as po,z as zn,e as Bg,ap as Vg,y as yg,Y as Yw,v as Rg,p as pl,O as Ow,k as kw,W as zw,aq as PC,g,a6 as gb,ar as br,as as cB,a1 as it,Q as w,V as aB,at as Tf,au as _f,t as gg,a0 as se,av as De$1,H as ur$1,M as $,a5 as me,aw as Bt,I as Y,P as jh,a7 as Xy,ax as B,a8 as gE,G as ho,w as Og,ay as ul,az as bg,aA as ll,J as hC,E as Sg,x as eC,D as tC,n as Lw,aB as Pw,aC as hg,o as jw,ah as df,ai as ff,aD as rC,f as NC}from'./main-YQMC5Z35.js';import {T,F}from'./chunk-BLNmNUOM.js';import {u as ur,l as lr,V as Vn,k as kn,A as At,z as zt,p as p$1,Y as Yo,S as St,G as Gn,h as ht,H,y as yi,R as Rt,W as We$2}from'./chunk-BRSVcPpM.js';var Ie=["tooltip"],De=20;var Oe=new w("mat-tooltip-scroll-strategy",{providedIn:"root",factory:()=>{let n=g(me);return ()=>le(n,{scrollThrottle:De})}}),Le=new w("mat-tooltip-default-options",{providedIn:"root",factory:()=>({showDelay:0,hideDelay:0,touchendHideDelay:1500})});var xe="tooltip-panel",Ee={passive:true},ze=8,Re=8,ke=24,Ae=200,Pe=(()=>{class n{_elementRef=g(ur$1);_ngZone=g($);_platform=g(p$1);_ariaDescriber=g(Yo);_focusMonitor=g(St);_dir=g(Gn);_injector=g(me);_viewContainerRef=g(Bt);_mediaMatcher=g(ht);_document=g(Y);_renderer=g(jh);_animationsDisabled=H();_defaultOptions=g(Le,{optional:true});_overlayRef=null;_tooltipInstance=null;_overlayPanelClass;_portal;_position="below";_positionAtOrigin=false;_disabled=false;_tooltipClass;_viewInitialized=false;_pointerExitEventsInitialized=false;_tooltipComponent=Ve;_viewportMargin=8;_currentPosition;_cssClassPrefix="mat-mdc";_ariaDescriptionPending=false;_dirSubscribed=false;get position(){return this._position}set position(t){t!==this._position&&(this._position=t,this._overlayRef&&(this._updatePosition(this._overlayRef),this._tooltipInstance?.show(0),this._overlayRef.updatePosition()));}get positionAtOrigin(){return this._positionAtOrigin}set positionAtOrigin(t){this._positionAtOrigin=yi(t),this._detach(),this._overlayRef=null;}get disabled(){return this._disabled}set disabled(t){let e=yi(t);this._disabled!==e&&(this._disabled=e,e?this.hide(0):this._setupPointerEnterEventsIfNeeded(),this._syncAriaDescription(this.message));}get showDelay(){return this._showDelay}set showDelay(t){this._showDelay=Rt(t);}_showDelay;get hideDelay(){return this._hideDelay}set hideDelay(t){this._hideDelay=Rt(t),this._tooltipInstance&&(this._tooltipInstance._mouseLeaveHideDelay=this._hideDelay);}_hideDelay;touchGestures="auto";get message(){return this._message}set message(t){let e=this._message;this._message=t!=null?String(t).trim():"",!this._message&&this._isTooltipVisible()?this.hide(0):(this._setupPointerEnterEventsIfNeeded(),this._updateTooltipMessage()),this._syncAriaDescription(e);}_message="";get tooltipClass(){return this._tooltipClass}set tooltipClass(t){this._tooltipClass=t,this._tooltipInstance&&this._setTooltipClass(this._tooltipClass);}_eventCleanups=[];_touchstartTimeout=null;_destroyed=new se;_isDestroyed=false;constructor(){let t=this._defaultOptions;t&&(this._showDelay=t.showDelay,this._hideDelay=t.hideDelay,t.position&&(this.position=t.position),t.positionAtOrigin&&(this.positionAtOrigin=t.positionAtOrigin),t.touchGestures&&(this.touchGestures=t.touchGestures),t.tooltipClass&&(this.tooltipClass=t.tooltipClass)),this._viewportMargin=ze;}ngAfterViewInit(){this._viewInitialized=true,this._setupPointerEnterEventsIfNeeded(),this._focusMonitor.monitor(this._elementRef).pipe(Xy(this._destroyed)).subscribe(t=>{t?t==="keyboard"&&this._ngZone.run(()=>this.show()):this._ngZone.run(()=>this.hide(0));});}ngOnDestroy(){let t=this._elementRef.nativeElement;this._touchstartTimeout&&clearTimeout(this._touchstartTimeout),this._overlayRef&&(this._overlayRef.dispose(),this._tooltipInstance=null),this._eventCleanups.forEach(e=>e()),this._eventCleanups.length=0,this._destroyed.next(),this._destroyed.complete(),this._isDestroyed=true,this._ariaDescriber.removeDescription(t,this.message,"tooltip"),this._focusMonitor.stopMonitoring(t);}show(t=this.showDelay,e){if(this.disabled||!this.message||this._isTooltipVisible()){this._tooltipInstance?._cancelPendingAnimations();return}let i=this._createOverlay(e);this._detach(),this._portal=this._portal||new Qe$1(this._tooltipComponent,this._viewContainerRef);let o=this._tooltipInstance=i.attach(this._portal).instance;o._triggerElement=this._elementRef.nativeElement,o._mouseLeaveHideDelay=this._hideDelay,o.afterHidden().pipe(Xy(this._destroyed)).subscribe(()=>this._detach()),this._setTooltipClass(this._tooltipClass),this._updateTooltipMessage(),o.show(t);}hide(t=this.hideDelay){let e=this._tooltipInstance;e&&(e.isVisible()?e.hide(t):(e._cancelPendingAnimations(),this._detach()));}toggle(t){this._isTooltipVisible()?this.hide():this.show(void 0,t);}_isTooltipVisible(){return !!this._tooltipInstance&&this._tooltipInstance.isVisible()}_createOverlay(t){if(this._overlayRef){let l=this._overlayRef.getConfig().positionStrategy;if((!this.positionAtOrigin||!t)&&l._origin instanceof ur$1)return this._overlayRef;this._detach();}let e=this._injector.get(j).getAncestorScrollContainers(this._elementRef),i=`${this._cssClassPrefix}-${xe}`,o=nt(this._injector,this.positionAtOrigin?t||this._elementRef:this._elementRef).withTransformOriginOn(`.${this._cssClassPrefix}-tooltip`).withFlexibleDimensions(false).withViewportMargin(this._viewportMargin).withScrollableContainers(e).withPopoverLocation("global");return o.positionChanges.pipe(Xy(this._destroyed)).subscribe(l=>{this._updateCurrentPositionClass(l.connectionPair),this._tooltipInstance&&l.scrollableViewProperties.isOverlayClipped&&this._tooltipInstance.isVisible()&&this._ngZone.run(()=>this.hide(0));}),this._overlayRef=ot(this._injector,{direction:this._dir,positionStrategy:o,panelClass:this._overlayPanelClass?[...this._overlayPanelClass,i]:i,scrollStrategy:this._injector.get(Oe)(),disableAnimations:this._animationsDisabled,eventPredicate:this._overlayEventPredicate}),this._updatePosition(this._overlayRef),this._overlayRef.detachments().pipe(Xy(this._destroyed)).subscribe(()=>this._detach()),this._overlayRef.outsidePointerEvents().pipe(Xy(this._destroyed)).subscribe(()=>this._tooltipInstance?._handleBodyInteraction()),this._overlayRef.keydownEvents().pipe(Xy(this._destroyed)).subscribe(l=>{l.preventDefault(),l.stopPropagation(),this._ngZone.run(()=>this.hide(0));}),this._defaultOptions?.disableTooltipInteractivity&&this._overlayRef.addPanelClass(`${this._cssClassPrefix}-tooltip-panel-non-interactive`),this._dirSubscribed||(this._dirSubscribed=true,this._dir.change.pipe(Xy(this._destroyed)).subscribe(()=>{this._overlayRef&&this._updatePosition(this._overlayRef);})),this._overlayRef}_detach(){this._overlayRef&&this._overlayRef.hasAttached()&&this._overlayRef.detach(),this._tooltipInstance=null;}_updatePosition(t){let e=t.getConfig().positionStrategy,i=this._getOrigin(),o=this._getOverlayPosition();e.withPositions([this._addOffset(B(B({},i.main),o.main)),this._addOffset(B(B({},i.fallback),o.fallback))]);}_addOffset(t){let e=Re,i=!this._dir||this._dir.value=="ltr";return t.originY==="top"?t.offsetY=-e:t.originY==="bottom"?t.offsetY=e:t.originX==="start"?t.offsetX=i?-e:e:t.originX==="end"&&(t.offsetX=i?e:-e),t}_getOrigin(){let t=!this._dir||this._dir.value=="ltr",e=this.position,i;e=="above"||e=="below"?i={originX:"center",originY:e=="above"?"top":"bottom"}:e=="before"||e=="left"&&t||e=="right"&&!t?i={originX:"start",originY:"center"}:(e=="after"||e=="right"&&t||e=="left"&&!t)&&(i={originX:"end",originY:"center"});let{x:o,y:l}=this._invertPosition(i.originX,i.originY);return {main:i,fallback:{originX:o,originY:l}}}_getOverlayPosition(){let t=!this._dir||this._dir.value=="ltr",e=this.position,i;e=="above"?i={overlayX:"center",overlayY:"bottom"}:e=="below"?i={overlayX:"center",overlayY:"top"}:e=="before"||e=="left"&&t||e=="right"&&!t?i={overlayX:"end",overlayY:"center"}:(e=="after"||e=="right"&&t||e=="left"&&!t)&&(i={overlayX:"start",overlayY:"center"});let{x:o,y:l}=this._invertPosition(i.overlayX,i.overlayY);return {main:i,fallback:{overlayX:o,overlayY:l}}}_updateTooltipMessage(){this._tooltipInstance&&(this._tooltipInstance.message=this.message,this._tooltipInstance._markForCheck(),gE(()=>{this._tooltipInstance&&this._overlayRef.updatePosition();},{injector:this._injector}));}_setTooltipClass(t){this._tooltipInstance&&(this._tooltipInstance.tooltipClass=t instanceof Set?Array.from(t):t,this._tooltipInstance._markForCheck());}_invertPosition(t,e){return this.position==="above"||this.position==="below"?e==="top"?e="bottom":e==="bottom"&&(e="top"):t==="end"?t="start":t==="start"&&(t="end"),{x:t,y:e}}_updateCurrentPositionClass(t){let{overlayY:e,originX:i,originY:o}=t,l;if(e==="center"?this._dir&&this._dir.value==="rtl"?l=i==="end"?"left":"right":l=i==="start"?"left":"right":l=e==="bottom"&&o==="top"?"above":"below",l!==this._currentPosition){let S=this._overlayRef;if(S){let K=`${this._cssClassPrefix}-${xe}-`;S.removePanelClass(K+this._currentPosition),S.addPanelClass(K+l);}this._currentPosition=l;}}_setupPointerEnterEventsIfNeeded(){this._disabled||!this.message||!this._viewInitialized||this._eventCleanups.length||(this._isTouchPlatform()?this.touchGestures!=="off"&&(this._disableNativeGesturesIfNecessary(),this._addListener("touchstart",t=>{let e=t.targetTouches?.[0],i=e?{x:e.clientX,y:e.clientY}:void 0;this._setupPointerExitEventsIfNeeded(),this._touchstartTimeout&&clearTimeout(this._touchstartTimeout);let o=500;this._touchstartTimeout=setTimeout(()=>{this._touchstartTimeout=null,this.show(void 0,i);},this._defaultOptions?.touchLongPressShowDelay??o);})):this._addListener("mouseenter",t=>{this._setupPointerExitEventsIfNeeded();let e;t.x!==void 0&&t.y!==void 0&&(e=t),this.show(void 0,e);}));}_setupPointerExitEventsIfNeeded(){if(!this._pointerExitEventsInitialized){if(this._pointerExitEventsInitialized=true,!this._isTouchPlatform())this._addListener("mouseleave",t=>{let e=t.relatedTarget;(!e||!this._overlayRef?.overlayElement.contains(e))&&this.hide();}),this._addListener("wheel",t=>{if(this._isTooltipVisible()){let e=this._document.elementFromPoint(t.clientX,t.clientY),i=this._elementRef.nativeElement;e!==i&&!i.contains(e)&&this.hide();}});else if(this.touchGestures!=="off"){this._disableNativeGesturesIfNecessary();let t=()=>{this._touchstartTimeout&&clearTimeout(this._touchstartTimeout),this.hide(this._defaultOptions?.touchendHideDelay);};this._addListener("touchend",t),this._addListener("touchcancel",t);}}}_addListener(t,e){this._eventCleanups.push(this._renderer.listen(this._elementRef.nativeElement,t,e,Ee));}_isTouchPlatform(){let t=this._defaultOptions?.detectHoverCapability;return typeof t=="function"?!t():this._platform.IOS||this._platform.ANDROID?true:this._platform.isBrowser?!!t&&this._mediaMatcher.matchMedia("(any-hover: none)").matches:false}_disableNativeGesturesIfNecessary(){let t=this.touchGestures;if(t!=="off"){let e=this._elementRef.nativeElement,i=e.style;(t==="on"||e.nodeName!=="INPUT"&&e.nodeName!=="TEXTAREA")&&(i.userSelect=i.msUserSelect=i.webkitUserSelect=i.MozUserSelect="none"),(t==="on"||!e.draggable)&&(i.webkitUserDrag="none"),i.touchAction="none",i.webkitTapHighlightColor="transparent";}}_syncAriaDescription(t){this._ariaDescriptionPending||(this._ariaDescriptionPending=true,this._ariaDescriber.removeDescription(this._elementRef.nativeElement,t,"tooltip"),this._isDestroyed||gE({write:()=>{this._ariaDescriptionPending=false,this.message&&!this.disabled&&this._ariaDescriber.describe(this._elementRef.nativeElement,this.message,"tooltip");}},{injector:this._injector}));}_overlayEventPredicate=t=>t.type==="keydown"?this._isTooltipVisible()&&t.keyCode===27&&!We$2(t):true;static \u0275fac=function(e){return new(e||n)};static \u0275dir=ho({type:n,selectors:[["","matTooltip",""]],hostAttrs:[1,"mat-mdc-tooltip-trigger"],hostVars:2,hostBindings:function(e,i){e&2&&Og("mat-mdc-tooltip-disabled",i.disabled);},inputs:{position:[0,"matTooltipPosition","position"],positionAtOrigin:[0,"matTooltipPositionAtOrigin","positionAtOrigin"],disabled:[0,"matTooltipDisabled","disabled"],showDelay:[0,"matTooltipShowDelay","showDelay"],hideDelay:[0,"matTooltipHideDelay","hideDelay"],touchGestures:[0,"matTooltipTouchGestures","touchGestures"],message:[0,"matTooltip","message"],tooltipClass:[0,"matTooltipClass","tooltipClass"]},exportAs:["matTooltip"]})}return n})(),Ve=(()=>{class n{_changeDetectorRef=g(gb);_elementRef=g(ur$1);_isMultiline=false;message;tooltipClass;_showTimeoutId;_hideTimeoutId;_triggerElement;_mouseLeaveHideDelay;_animationsDisabled=H();_tooltip;_closeOnInteraction=false;_isVisible=false;_onHide=new se;_showAnimation="mat-mdc-tooltip-show";_hideAnimation="mat-mdc-tooltip-hide";show(t){this._hideTimeoutId!=null&&clearTimeout(this._hideTimeoutId),this._showTimeoutId=setTimeout(()=>{this._toggleVisibility(true),this._showTimeoutId=void 0;},t);}hide(t){this._showTimeoutId!=null&&clearTimeout(this._showTimeoutId),this._hideTimeoutId=setTimeout(()=>{this._toggleVisibility(false),this._hideTimeoutId=void 0;},t);}afterHidden(){return this._onHide}isVisible(){return this._isVisible}ngOnDestroy(){this._cancelPendingAnimations(),this._onHide.complete(),this._triggerElement=null;}_handleBodyInteraction(){this._closeOnInteraction&&this.hide(0);}_markForCheck(){this._changeDetectorRef.markForCheck();}_handleMouseLeave({relatedTarget:t}){(!t||!this._triggerElement.contains(t))&&(this.isVisible()?this.hide(this._mouseLeaveHideDelay):this._finalizeAnimation(false));}_onShow(){this._isMultiline=this._isTooltipMultiline(),this._markForCheck();}_isTooltipMultiline(){let t=this._elementRef.nativeElement.getBoundingClientRect();return t.height>ke&&t.width>=Ae}_handleAnimationEnd({animationName:t}){(t===this._showAnimation||t===this._hideAnimation)&&this._finalizeAnimation(t===this._showAnimation);}_cancelPendingAnimations(){this._showTimeoutId!=null&&clearTimeout(this._showTimeoutId),this._hideTimeoutId!=null&&clearTimeout(this._hideTimeoutId),this._showTimeoutId=this._hideTimeoutId=void 0;}_finalizeAnimation(t){t?this._closeOnInteraction=true:this.isVisible()||this._onHide.next();}_toggleVisibility(t){let e=this._tooltip.nativeElement,i=this._showAnimation,o=this._hideAnimation;if(e.classList.remove(t?o:i),e.classList.add(t?i:o),this._isVisible!==t&&(this._isVisible=t,this._changeDetectorRef.markForCheck()),t&&!this._animationsDisabled&&typeof getComputedStyle=="function"){let l=getComputedStyle(e);(l.getPropertyValue("animation-duration")==="0s"||l.getPropertyValue("animation-name")==="none")&&(this._animationsDisabled=true);}t&&this._onShow(),this._animationsDisabled&&(e.classList.add("_mat-animation-noopable"),this._finalizeAnimation(t));}static \u0275fac=function(e){return new(e||n)};static \u0275cmp=gw({type:n,selectors:[["mat-tooltip-component"]],viewQuery:function(e,i){if(e&1&&Sg(Ie,7),e&2){let o;eC(o=tC())&&(i._tooltip=o.first);}},hostAttrs:["aria-hidden","true"],hostBindings:function(e,i){e&1&&Cg("mouseleave",function(l){return i._handleMouseLeave(l)});},decls:4,vars:5,consts:[["tooltip",""],[1,"mdc-tooltip","mat-mdc-tooltip",3,"animationend"],[1,"mat-mdc-tooltip-surface","mdc-tooltip__surface"]],template:function(e,i){e&1&&(ul(0,"div",1,0),bg("animationend",function(l){return i._handleAnimationEnd(l)}),ul(2,"div",2),TC(3),ll()()),e&2&&(hC(i.tooltipClass),Og("mdc-tooltip--multiline",i._isMultiline),BE(3),Bg(i.message));},styles:[`.mat-mdc-tooltip {
  position: relative;
  transform: scale(0);
  display: inline-flex;
}
.mat-mdc-tooltip::before {
  content: "";
  top: 0;
  right: 0;
  bottom: 0;
  left: 0;
  z-index: -1;
  position: absolute;
}
.mat-mdc-tooltip-panel-below .mat-mdc-tooltip::before {
  top: -8px;
}
.mat-mdc-tooltip-panel-above .mat-mdc-tooltip::before {
  bottom: -8px;
}
.mat-mdc-tooltip-panel-right .mat-mdc-tooltip::before {
  left: -8px;
}
.mat-mdc-tooltip-panel-left .mat-mdc-tooltip::before {
  right: -8px;
}
.mat-mdc-tooltip._mat-animation-noopable {
  animation: none;
  transform: scale(1);
}

.mat-mdc-tooltip-surface {
  word-break: normal;
  overflow-wrap: anywhere;
  padding: 4px 8px;
  min-width: 40px;
  max-width: 200px;
  min-height: 24px;
  max-height: 40vh;
  box-sizing: border-box;
  overflow: hidden;
  text-align: center;
  will-change: transform, opacity;
  background-color: var(--mat-tooltip-container-color, var(--mat-sys-inverse-surface));
  color: var(--mat-tooltip-supporting-text-color, var(--mat-sys-inverse-on-surface));
  border-radius: var(--mat-tooltip-container-shape, var(--mat-sys-corner-extra-small));
  font-family: var(--mat-tooltip-supporting-text-font, var(--mat-sys-body-small-font));
  font-size: var(--mat-tooltip-supporting-text-size, var(--mat-sys-body-small-size));
  font-weight: var(--mat-tooltip-supporting-text-weight, var(--mat-sys-body-small-weight));
  line-height: var(--mat-tooltip-supporting-text-line-height, var(--mat-sys-body-small-line-height));
  letter-spacing: var(--mat-tooltip-supporting-text-tracking, var(--mat-sys-body-small-tracking));
}
.mat-mdc-tooltip-surface::before {
  position: absolute;
  box-sizing: border-box;
  width: 100%;
  height: 100%;
  top: 0;
  left: 0;
  border: 1px solid transparent;
  border-radius: inherit;
  content: "";
  pointer-events: none;
}
.mdc-tooltip--multiline .mat-mdc-tooltip-surface {
  text-align: left;
}
[dir=rtl] .mdc-tooltip--multiline .mat-mdc-tooltip-surface {
  text-align: right;
}

.mat-mdc-tooltip-panel {
  line-height: normal;
}
.mat-mdc-tooltip-panel.mat-mdc-tooltip-panel-non-interactive {
  pointer-events: none;
}

@keyframes mat-mdc-tooltip-show {
  0% {
    opacity: 0;
    transform: scale(0.8);
  }
  100% {
    opacity: 1;
    transform: scale(1);
  }
}
@keyframes mat-mdc-tooltip-hide {
  0% {
    opacity: 1;
    transform: scale(1);
  }
  100% {
    opacity: 0;
    transform: scale(0.8);
  }
}
.mat-mdc-tooltip-show {
  animation: mat-mdc-tooltip-show 150ms cubic-bezier(0, 0, 0.2, 1) forwards;
}

.mat-mdc-tooltip-hide {
  animation: mat-mdc-tooltip-hide 75ms cubic-bezier(0.4, 0, 1, 1) forwards;
}
`],encapsulation:2})}return n})();var Te=(()=>{class n{static \u0275fac=function(e){return new(e||n)};static \u0275mod=po({type:n});static \u0275inj=zn({imports:[kn,st,At,P]})}return n})();function Be(n,a){if(n&1&&(gs(0,"mat-option",17),TC(1),cl()),n&2){let t=a.$implicit;mg("value",t),BE(),pl(" ",t," ");}}function Fe(n,a){if(n&1){let t=zw();gs(0,"mat-form-field",14)(1,"mat-select",16,0),Cg("selectionChange",function(i){df(t);let o=Yw(2);return ff(o._changePageSize(i.value))}),Lw(3,Be,2,2,"mat-option",17,Pw),cl(),gs(5,"div",18),Cg("click",function(){df(t);let i=rC(2);return ff(i.open())}),cl()();}if(n&2){let t=Yw(2);mg("appearance",t._formFieldAppearance)("color",t.color),BE(),mg("value",t.pageSize)("disabled",t.disabled),hg("aria-labelledby",t._pageSizeLabelId),mg("panelClass",t.selectConfig.panelClass||"")("disableOptionCentering",t.selectConfig.disableOptionCentering),BE(2),jw(t._displayedPageSizeOptions);}}function Ne(n,a){if(n&1&&(gs(0,"div",15),TC(1),cl()),n&2){let t=Yw(2);BE(),Bg(t.pageSize);}}function He(n,a){if(n&1&&(gs(0,"div",3)(1,"div",13),TC(2),cl(),Ow(3,Fe,6,7,"mat-form-field",14),Ow(4,Ne,2,1,"div",15),cl()),n&2){let t=Yw();BE(),gg("id",t._pageSizeLabelId),BE(),pl(" ",t._intl.itemsPerPageLabel," "),BE(),kw(t._displayedPageSizeOptions.length>1?3:-1),BE(),kw(t._displayedPageSizeOptions.length<=1?4:-1);}}function Ge(n,a){if(n&1){let t=zw();gs(0,"button",19),Cg("click",function(){df(t);let i=Yw();return ff(i._buttonClicked(0,i._previousButtonsDisabled()))}),Tf(),gs(1,"svg",8),yg(2,"path",20),cl()();}if(n&2){let t=Yw();mg("matTooltip",t._intl.firstPageLabel)("matTooltipDisabled",t._previousButtonsDisabled())("disabled",t._previousButtonsDisabled())("tabindex",t._previousButtonsDisabled()?-1:null),gg("aria-label",t._intl.firstPageLabel);}}function je(n,a){if(n&1){let t=zw();gs(0,"button",21),Cg("click",function(){df(t);let i=Yw();return ff(i._buttonClicked(i.getNumberOfPages()-1,i._nextButtonsDisabled()))}),Tf(),gs(1,"svg",8),yg(2,"path",22),cl()();}if(n&2){let t=Yw();mg("matTooltip",t._intl.lastPageLabel)("matTooltipDisabled",t._nextButtonsDisabled())("disabled",t._nextButtonsDisabled())("tabindex",t._nextButtonsDisabled()?-1:null),gg("aria-label",t._intl.lastPageLabel);}}var Ye=(()=>{class n{changes=new se;itemsPerPageLabel="Items per page:";nextPageLabel="Next page";previousPageLabel="Previous page";firstPageLabel="First page";lastPageLabel="Last page";getRangeLabel=(t,e,i)=>{if(i==0||e==0)return `0 of ${i}`;i=Math.max(i,0);let o=t*e,l=o<i?Math.min(o+e,i):o+e;return `${o+1} \u2013 ${l} of ${i}`};static \u0275fac=function(e){return new(e||n)};static \u0275prov=De$1({token:n,factory:n.\u0275fac})}return n})(),Xe=50;var $e=new w("MAT_PAGINATOR_DEFAULT_OPTIONS"),Ue=(()=>{class n{_intl=g(Ye);_changeDetectorRef=g(gb);_formFieldAppearance;_pageSizeLabelId=g(zt).getId("mat-paginator-page-size-label-");_intlChanges;_isInitialized=false;_initializedStream=new br(1);color;get pageIndex(){return this._pageIndex}set pageIndex(t){this._pageIndex=Math.max(t||0,0),this._changeDetectorRef.markForCheck();}_pageIndex=0;get length(){return this._length}set length(t){this._length=t||0,this._changeDetectorRef.markForCheck();}_length=0;get pageSize(){return this._pageSize}set pageSize(t){this._pageSize=Math.max(t||0,0),this._updateDisplayedPageSizeOptions();}_pageSize;get pageSizeOptions(){return this._pageSizeOptions}set pageSizeOptions(t){this._pageSizeOptions=(t||[]).map(e=>cB(e,0)),this._updateDisplayedPageSizeOptions();}_pageSizeOptions=[];hidePageSize=false;showFirstLastButtons=false;selectConfig={};disabled=false;page=new it;_displayedPageSizeOptions;initialized=this._initializedStream;constructor(){let t=this._intl,e=g($e,{optional:true});if(this._intlChanges=t.changes.subscribe(()=>this._changeDetectorRef.markForCheck()),e){let{pageSize:i,pageSizeOptions:o,hidePageSize:l,showFirstLastButtons:S}=e;i!=null&&(this._pageSize=i),o!=null&&(this._pageSizeOptions=o),l!=null&&(this.hidePageSize=l),S!=null&&(this.showFirstLastButtons=S);}this._formFieldAppearance=e?.formFieldAppearance||"outline";}ngOnInit(){this._isInitialized=true,this._updateDisplayedPageSizeOptions(),this._initializedStream.next();}ngOnDestroy(){this._initializedStream.complete(),this._intlChanges.unsubscribe();}nextPage(){this.hasNextPage()&&this._navigate(this.pageIndex+1);}previousPage(){this.hasPreviousPage()&&this._navigate(this.pageIndex-1);}firstPage(){this.hasPreviousPage()&&this._navigate(0);}lastPage(){this.hasNextPage()&&this._navigate(this.getNumberOfPages()-1);}hasPreviousPage(){return this.pageIndex>=1&&this.pageSize!=0}hasNextPage(){let t=this.getNumberOfPages()-1;return this.pageIndex<t&&this.pageSize!=0}getNumberOfPages(){return this.pageSize?Math.ceil(this.length/this.pageSize):0}_changePageSize(t){let e=this.pageIndex*this.pageSize,i=this.pageIndex;this.pageIndex=Math.floor(e/t)||0,this.pageSize=t,this._emitPageEvent(i);}_nextButtonsDisabled(){return this.disabled||!this.hasNextPage()}_previousButtonsDisabled(){return this.disabled||!this.hasPreviousPage()}_updateDisplayedPageSizeOptions(){this._isInitialized&&(this.pageSize||(this._pageSize=this.pageSizeOptions.length!=0?this.pageSizeOptions[0]:Xe),this._displayedPageSizeOptions=this.pageSizeOptions.slice(),this._displayedPageSizeOptions.indexOf(this.pageSize)===-1&&this._displayedPageSizeOptions.push(this.pageSize),this._displayedPageSizeOptions.sort((t,e)=>t-e),this._changeDetectorRef.markForCheck());}_emitPageEvent(t){this.page.emit({previousPageIndex:t,pageIndex:this.pageIndex,pageSize:this.pageSize,length:this.length});}_navigate(t){let e=this.pageIndex;t!==e&&(this.pageIndex=t,this._emitPageEvent(e));}_buttonClicked(t,e){e||this._navigate(t);}static \u0275fac=function(e){return new(e||n)};static \u0275cmp=gw({type:n,selectors:[["mat-paginator"]],hostAttrs:["role","group",1,"mat-mdc-paginator"],inputs:{color:"color",pageIndex:[2,"pageIndex","pageIndex",cB],length:[2,"length","length",cB],pageSize:[2,"pageSize","pageSize",cB],pageSizeOptions:"pageSizeOptions",hidePageSize:[2,"hidePageSize","hidePageSize",aB],showFirstLastButtons:[2,"showFirstLastButtons","showFirstLastButtons",aB],selectConfig:"selectConfig",disabled:[2,"disabled","disabled",aB]},outputs:{page:"page"},exportAs:["matPaginator"],decls:14,vars:14,consts:[["selectRef",""],[1,"mat-mdc-paginator-outer-container"],[1,"mat-mdc-paginator-container"],[1,"mat-mdc-paginator-page-size"],[1,"mat-mdc-paginator-range-actions"],["aria-atomic","true","aria-live","polite","role","status",1,"mat-mdc-paginator-range-label"],["matIconButton","","type","button","matTooltipPosition","above","disabledInteractive","",1,"mat-mdc-paginator-navigation-first",3,"matTooltip","matTooltipDisabled","disabled","tabindex"],["matIconButton","","type","button","matTooltipPosition","above","disabledInteractive","",1,"mat-mdc-paginator-navigation-previous",3,"click","matTooltip","matTooltipDisabled","disabled","tabindex"],["viewBox","0 0 24 24","focusable","false","aria-hidden","true",1,"mat-mdc-paginator-icon"],["d","M15.41 7.41L14 6l-6 6 6 6 1.41-1.41L10.83 12z"],["matIconButton","","type","button","matTooltipPosition","above","disabledInteractive","",1,"mat-mdc-paginator-navigation-next",3,"click","matTooltip","matTooltipDisabled","disabled","tabindex"],["d","M10 6L8.59 7.41 13.17 12l-4.58 4.59L10 18l6-6z"],["matIconButton","","type","button","matTooltipPosition","above","disabledInteractive","",1,"mat-mdc-paginator-navigation-last",3,"matTooltip","matTooltipDisabled","disabled","tabindex"],["aria-hidden","true",1,"mat-mdc-paginator-page-size-label"],[1,"mat-mdc-paginator-page-size-select",3,"appearance","color"],[1,"mat-mdc-paginator-page-size-value"],["hideSingleSelectionIndicator","",3,"selectionChange","value","disabled","aria-labelledby","panelClass","disableOptionCentering"],[3,"value"],[1,"mat-mdc-paginator-touch-target",3,"click"],["matIconButton","","type","button","matTooltipPosition","above","disabledInteractive","",1,"mat-mdc-paginator-navigation-first",3,"click","matTooltip","matTooltipDisabled","disabled","tabindex"],["d","M18.41 16.59L13.82 12l4.59-4.59L17 6l-6 6 6 6zM6 6h2v12H6z"],["matIconButton","","type","button","matTooltipPosition","above","disabledInteractive","",1,"mat-mdc-paginator-navigation-last",3,"click","matTooltip","matTooltipDisabled","disabled","tabindex"],["d","M5.59 7.41L10.18 12l-4.59 4.59L7 18l6-6-6-6zM16 6h2v12h-2z"]],template:function(e,i){e&1&&(gs(0,"div",1)(1,"div",2),Ow(2,He,5,4,"div",3),gs(3,"div",4)(4,"div",5),TC(5),cl(),Ow(6,Ge,3,5,"button",6),gs(7,"button",7),Cg("click",function(){return i._buttonClicked(i.pageIndex-1,i._previousButtonsDisabled())}),Tf(),gs(8,"svg",8),yg(9,"path",9),cl()(),_f(),gs(10,"button",10),Cg("click",function(){return i._buttonClicked(i.pageIndex+1,i._nextButtonsDisabled())}),Tf(),gs(11,"svg",8),yg(12,"path",11),cl()(),Ow(13,je,3,5,"button",12),cl()()()),e&2&&(BE(2),kw(i.hidePageSize?-1:2),BE(3),pl(" ",i._intl.getRangeLabel(i.pageIndex,i.pageSize,i.length)," "),BE(),kw(i.showFirstLastButtons?6:-1),BE(),mg("matTooltip",i._intl.previousPageLabel)("matTooltipDisabled",i._previousButtonsDisabled())("disabled",i._previousButtonsDisabled())("tabindex",i._previousButtonsDisabled()?-1:null),gg("aria-label",i._intl.previousPageLabel),BE(3),mg("matTooltip",i._intl.nextPageLabel)("matTooltipDisabled",i._nextButtonsDisabled())("disabled",i._nextButtonsDisabled())("tabindex",i._nextButtonsDisabled()?-1:null),gg("aria-label",i._intl.nextPageLabel),BE(3),kw(i.showFirstLastButtons?13:-1));},dependencies:[Gt$1,Ho,Se$1,Vn,Pe],styles:[`.mat-mdc-paginator {
  display: block;
  -moz-osx-font-smoothing: grayscale;
  -webkit-font-smoothing: antialiased;
  color: var(--mat-paginator-container-text-color, var(--mat-sys-on-surface));
  background-color: var(--mat-paginator-container-background-color, var(--mat-sys-surface));
  font-family: var(--mat-paginator-container-text-font, var(--mat-sys-body-small-font));
  line-height: var(--mat-paginator-container-text-line-height, var(--mat-sys-body-small-line-height));
  font-size: var(--mat-paginator-container-text-size, var(--mat-sys-body-small-size));
  font-weight: var(--mat-paginator-container-text-weight, var(--mat-sys-body-small-weight));
  letter-spacing: var(--mat-paginator-container-text-tracking, var(--mat-sys-body-small-tracking));
  --mat-form-field-container-height: var(--mat-paginator-form-field-container-height, 40px);
  --mat-form-field-container-vertical-padding: var(--mat-paginator-form-field-container-vertical-padding, 8px);
}
.mat-mdc-paginator .mat-mdc-select-value {
  font-size: var(--mat-paginator-select-trigger-text-size, var(--mat-sys-body-small-size));
}
.mat-mdc-paginator .mat-mdc-form-field-subscript-wrapper {
  display: none;
}
.mat-mdc-paginator .mat-mdc-select {
  line-height: 1.5;
}

.mat-mdc-paginator-outer-container {
  display: flex;
}

.mat-mdc-paginator-container {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding: 0 8px;
  flex-wrap: wrap;
  width: 100%;
  min-height: var(--mat-paginator-container-size, 56px);
}

.mat-mdc-paginator-page-size {
  display: flex;
  align-items: baseline;
  margin-right: 8px;
}
[dir=rtl] .mat-mdc-paginator-page-size {
  margin-right: 0;
  margin-left: 8px;
}

.mat-mdc-paginator-page-size-label {
  margin: 0 4px;
}

.mat-mdc-paginator-page-size-select {
  margin: 0 4px;
  width: var(--mat-paginator-page-size-select-width, 84px);
}

.mat-mdc-paginator-range-label {
  margin: 0 32px 0 24px;
}

.mat-mdc-paginator-range-actions {
  display: flex;
  align-items: center;
}

.mat-mdc-paginator-icon {
  display: inline-block;
  width: 28px;
  fill: var(--mat-paginator-enabled-icon-color, var(--mat-sys-on-surface-variant));
}
.mat-mdc-icon-button[aria-disabled] .mat-mdc-paginator-icon {
  fill: var(--mat-paginator-disabled-icon-color, color-mix(in srgb, var(--mat-sys-on-surface) 38%, transparent));
}
[dir=rtl] .mat-mdc-paginator-icon {
  transform: rotate(180deg);
}

@media (forced-colors: active) {
  .mat-mdc-icon-button[aria-disabled] .mat-mdc-paginator-icon,
  .mat-mdc-paginator-icon {
    fill: currentColor;
  }
  .mat-mdc-paginator-range-actions .mat-mdc-icon-button {
    outline: solid 1px;
  }
  .mat-mdc-paginator-range-actions .mat-mdc-icon-button[aria-disabled] {
    color: GrayText;
  }
}
.mat-mdc-paginator-touch-target {
  display: var(--mat-paginator-touch-target-display, block);
  position: absolute;
  top: 50%;
  left: 50%;
  width: var(--mat-paginator-page-size-select-width, 84px);
  height: var(--mat-paginator-page-size-select-touch-target-height, 48px);
  background-color: transparent;
  transform: translate(-50%, -50%);
  cursor: pointer;
}
`],encapsulation:2})}return n})(),Se=(()=>{class n{static \u0275fac=function(e){return new(e||n)};static \u0275mod=po({type:n});static \u0275inj=zn({imports:[ur,Wo,Te,Ue]})}return n})();var Qe=n=>["/fleet/vehicles",n,"edit"];function Ze(n,a){n&1&&(gs(0,"th",20),TC(1,"Plate"),cl());}function We(n,a){if(n&1&&(gs(0,"td",21),TC(1),cl()),n&2){let t=a.$implicit;BE(),Bg(t.licensePlate);}}function qe(n,a){n&1&&(gs(0,"th",20),TC(1,"Make / Model"),cl());}function Ke(n,a){if(n&1&&(gs(0,"td",21),TC(1),cl()),n&2){let t=a.$implicit;BE(),Vg("",t.make," ",t.model);}}function Je(n,a){n&1&&(gs(0,"th",20),TC(1,"Year"),cl());}function ti(n,a){if(n&1&&(gs(0,"td",21),TC(1),cl()),n&2){let t=a.$implicit;BE(),Bg(t.year);}}function ei(n,a){n&1&&(gs(0,"th",20),TC(1,"Type"),cl());}function ii(n,a){if(n&1&&(gs(0,"td",21)(1,"mat-chip"),TC(2),cl()()),n&2){let t=a.$implicit;BE(2),Bg(t.type);}}function ni(n,a){n&1&&(gs(0,"th",20),TC(1,"Status"),cl());}function oi(n,a){if(n&1&&(gs(0,"td",21),yg(1,"span",22),TC(2),cl()),n&2){let t=a.$implicit,e=Yw();BE(),Rg("background",e.getStatusColor(t.status)),BE(),pl(" ",t.status," ");}}function ai(n,a){n&1&&(gs(0,"th",20),TC(1,"Last Position"),cl());}function si(n,a){if(n&1&&TC(0),n&2){let t=Yw().$implicit;Vg(" ",t.currentLatitude.toFixed(4),", ",t.currentLongitude.toFixed(4)," ");}}function ri(n,a){n&1&&TC(0," -- ");}function li(n,a){if(n&1&&(gs(0,"td",21),Ow(1,si,1,2)(2,ri,1,0),cl()),n&2){let t=a.$implicit;BE(),kw(t.currentLatitude?1:2);}}function di(n,a){n&1&&(gs(0,"th",20),TC(1,"Actions"),cl());}function ci(n,a){if(n&1){let t=zw();gs(0,"td",21)(1,"button",23)(2,"mat-icon"),TC(3,"edit"),cl()(),gs(4,"button",24),Cg("click",function(){let i=df(t).$implicit,o=Yw();return ff(o.deleteVehicle(i.id))}),gs(5,"mat-icon"),TC(6,"delete"),cl()()();}if(n&2){let t=a.$implicit;BE(),mg("routerLink",PC(1,Qe,t.id));}}function mi(n,a){n&1&&yg(0,"tr",25);}function pi(n,a){n&1&&yg(0,"tr",26);}var Me=class n{constructor(a){this.vehicleService=a;}vehicleService;vehicles=[];displayedColumns=["licensePlate","make","model","year","type","status","lastPosition","actions"];searchQuery="";ngOnInit(){this.loadVehicles();}loadVehicles(){this.vehicleService.getVehicles(1,50,this.searchQuery).subscribe(a=>{this.vehicles=a.items;});}getStatusColor(a){return {Active:"#22c55e",Inactive:"#9ca3af",UnderMaintenance:"#f59e0b",OutOfService:"#ef4444"}[a]||"#6b7280"}deleteVehicle(a){confirm("Are you sure you want to remove this vehicle?")&&this.vehicleService.deleteVehicle(a).subscribe(()=>this.loadVehicles());}static \u0275fac=function(t){return new(t||n)(de(p))};static \u0275cmp=gw({type:n,selectors:[["app-vehicle-list"]],decls:41,vars:4,consts:[[1,"page"],[1,"page-header"],["mat-raised-button","","color","primary","routerLink","/fleet/vehicles/new"],[1,"table-card"],[1,"toolbar"],["appearance","outline",1,"search-field"],["matInput","",3,"ngModelChange","keyup.enter","ngModel"],["mat-icon-button","","matSuffix","",3,"click"],["mat-table","",1,"data-table",3,"dataSource"],["matColumnDef","licensePlate"],["mat-header-cell","",4,"matHeaderCellDef"],["mat-cell","",4,"matCellDef"],["matColumnDef","make"],["matColumnDef","year"],["matColumnDef","type"],["matColumnDef","status"],["matColumnDef","lastPosition"],["matColumnDef","actions"],["mat-header-row","",4,"matHeaderRowDef"],["mat-row","",4,"matRowDef","matRowDefColumns"],["mat-header-cell",""],["mat-cell",""],[1,"status-dot"],["mat-icon-button","",3,"routerLink"],["mat-icon-button","","color","warn",3,"click"],["mat-header-row",""],["mat-row",""]],template:function(t,e){t&1&&(gs(0,"div",0)(1,"div",1)(2,"h1"),TC(3,"Fleet Vehicles"),cl(),gs(4,"a",2)(5,"mat-icon"),TC(6,"add"),cl(),TC(7,"Add Vehicle "),cl()(),gs(8,"mat-card",3)(9,"div",4)(10,"mat-form-field",5)(11,"mat-label"),TC(12,"Search vehicles..."),cl(),gs(13,"input",6),$g("ngModelChange",function(o){return NC(e.searchQuery,o)||(e.searchQuery=o),o}),Cg("keyup.enter",function(){return e.loadVehicles()}),cl(),TI(),gs(14,"button",7),Cg("click",function(){return e.loadVehicles()}),gs(15,"mat-icon"),TC(16,"search"),cl()()()(),gs(17,"table",8),dl(18,9),dg(19,Ze,2,0,"th",10)(20,We,2,1,"td",11),fl(),dl(21,12),dg(22,qe,2,0,"th",10)(23,Ke,2,2,"td",11),fl(),dl(24,13),dg(25,Je,2,0,"th",10)(26,ti,2,1,"td",11),fl(),dl(27,14),dg(28,ei,2,0,"th",10)(29,ii,3,1,"td",11),fl(),dl(30,15),dg(31,ni,2,0,"th",10)(32,oi,3,3,"td",11),fl(),dl(33,16),dg(34,ai,2,0,"th",10)(35,li,3,1,"td",11),fl(),dl(36,17),dg(37,di,2,0,"th",10)(38,ci,7,3,"td",11),fl(),dg(39,mi,1,0,"tr",18)(40,pi,1,0,"tr",19),cl()()()),t&2&&(BE(13),Ug("ngModel",e.searchQuery),SI(),BE(4),mg("dataSource",e.vehicles),BE(22),mg("matHeaderRowDef",e.displayedColumns),BE(),mg("matRowDefColumns",e.displayedColumns));},dependencies:[Am,Mn,Ue$1,yn,qt,Nt,ur,lr,Vn,T,F,Zt,Ut,Qt,Kt,Wt,Vt,Xt,$t,qt$1,Gt,Yt,Se,yt,wt,We$1,$e$1,Gt$1,Ee$1,Ht,A,Ji,Xi],styles:[".page[_ngcontent-%COMP%]   .page-header[_ngcontent-%COMP%]{display:flex;justify-content:space-between;align-items:center;margin-bottom:24px}.page[_ngcontent-%COMP%]   .page-header[_ngcontent-%COMP%]   h1[_ngcontent-%COMP%]{font-size:24px;color:#1f2937}.table-card[_ngcontent-%COMP%]{padding:0!important;overflow:hidden}.table-card[_ngcontent-%COMP%]   .toolbar[_ngcontent-%COMP%]{padding:16px;border-bottom:1px solid #e5e7eb}.table-card[_ngcontent-%COMP%]   .toolbar[_ngcontent-%COMP%]   .search-field[_ngcontent-%COMP%]{width:300px}.data-table[_ngcontent-%COMP%]{width:100%}.data-table[_ngcontent-%COMP%]   th[_ngcontent-%COMP%]{background:#f9fafb;font-weight:600;color:#374151}.data-table[_ngcontent-%COMP%]   td[_ngcontent-%COMP%]{color:#1f2937}.data-table[_ngcontent-%COMP%]   .status-dot[_ngcontent-%COMP%]{display:inline-block;width:8px;height:8px;border-radius:50%;margin-right:8px;vertical-align:middle}"]})};export{Me as VehicleListComponent};