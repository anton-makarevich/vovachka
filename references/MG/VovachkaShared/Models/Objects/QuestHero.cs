using Microsoft.Xna.Framework;
using Sanet.XNAEngine;
using Sanet.XNAEngine.Animations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Vovachka.Models.Objects
{
    public class QuestHero:GameSprite
    {
        #region Constructor
        public QuestHero(UserItem user):base("EmptyPixel")
        {
            _user = user;

            _static = new GameSprite("Textures/hero");
            AddChild(_static);

            _left = new GameSprite("Animations/hero/left");
            _left.FrameAnimation = new FrameAnimation(XElement.Parse(_animation));
            AddChild(_left);

            _right = new GameSprite("Animations/hero/right");
            _right.FrameAnimation = new FrameAnimation(XElement.Parse(_animation));
            AddChild(_right);

            _up = new GameSprite("Animations/hero/up");
            _up.FrameAnimation = new FrameAnimation(XElement.Parse(_animation));
            AddChild(_up);

            _down = new GameSprite("Animations/hero/down");
            _down.FrameAnimation = new FrameAnimation(XElement.Parse(_animation));
            AddChild(_down);

            Z = 105;
            IsLocalContent = false;
        }
        #endregion

        #region Fields
        UserItem _user;
        GameSprite _down;
        GameSprite _up;
        GameSprite _left;
        GameSprite _right;

        GameSprite _static;

        Vector2 _footPos = new Vector2(22, 85);

        MoveDirection _direction;

        MoveDirection Direction
        {
            get
            {
                return _direction;
            }
            set
            {
                _direction = value;
                StopAnimation();
                _static.CanDraw = false;
                switch (_direction)
                {
                    case MoveDirection.down:
                        _down.CanDraw = true;
                        _down.FrameAnimation.PlayAnimation();
                        break;
                    case MoveDirection.left:
                        _left.CanDraw = true;
                        _left.FrameAnimation.PlayAnimation();
                        break;
                    case MoveDirection.righ:
                        _right.CanDraw = true;
                        _right.FrameAnimation.PlayAnimation();
                        break;
                    case MoveDirection.top:
                        _up.CanDraw = true;
                        _up.FrameAnimation.PlayAnimation();
                        break;
                }
            }
        }

        string _animation = @"<Animation
              Type=""FrameAnimation""
              FrameInterval=""105""
              Frames=""5""
              FramesOrder=""0,1,2,3,4""
              IsLooping=""true""
              FramesInRow=""5""
              AutoPlay=""false""
              PlayOnClick=""false""
              />";
        #endregion

        #region Events
        public event Action MoveCompleted;
        #endregion

        #region Properties
        public Vector2 FootPos
        {
            get
            {
                return LocalPosition + _footPos;
            }
            set 
            {
                Translate(value - _footPos);
            }
        }
        #endregion

        #region Methods
        public void Stop()
        {
            StopAnimation();
            if (MoveCompleted != null /*&& PathAnimation!=null && PathAnimation.IsPlaying*/)
                MoveCompleted();
        }

        void StopAnimation()
        {
            _left.CanDraw = false;
            _right.CanDraw = false;
            _up.CanDraw = false;
            _down.CanDraw = false;

            _static.CanDraw = true;
        }

        public void MoveTo(Vector2 moveTo, bool isWalk=true)
        {
            if (isWalk)
                moveTo = moveTo / (SceneManager.RenderContext.DeviceScale*1.2f);
            var d= (moveTo)-FootPos;

            if (d==Vector2.Zero)
            {
                Stop();
                return;
            }

            if (d.X>0)
            {
                if (Math.Abs(d.X) > Math.Abs(d.Y))
                {
                    Direction = MoveDirection.righ;
                }
                else if (d.Y < 0)
                    Direction = MoveDirection.top;
                else
                    Direction = MoveDirection.down;
            }
            else
            {
                if (Math.Abs(d.X) > Math.Abs(d.Y))
                {
                    Direction = MoveDirection.left;
                }
                else if (d.Y < 0)
                    Direction = MoveDirection.top;
                else
                    Direction = MoveDirection.down;
            }

            PathAnimationPoint p1 = new PathAnimationPoint(LocalPosition, Vector2.One, 0, 50);
            PathAnimationPoint p2 = new PathAnimationPoint(moveTo - _footPos, Vector2.One, 0, 50);

            if (PathAnimation != null)
                PathAnimation.Completed -= Stop;

            PathAnimation = new PathAnimation(new List<PathAnimationPoint> { p1, p2 });
            PathAnimation.Completed += Stop;
            PathAnimation.PlayAnimation();
        }
        #endregion
    }

    enum MoveDirection
    {
        left,
        righ,
        top,
        down
    }
}
