using System.Collections.Generic;
using GameOff2026.Common.Application;
using UniEx;
using UnityEngine;

namespace GameOff2026.Game.Application
{
    public sealed class SquareVO
    {
        public readonly int file;
        public readonly int rank;

        public SquareVO(int file, int rank)
        {
            this.file = file;
            this.rank = rank;
        }

        public float localX => file - FieldConfig.MIN_FILE - 2.5f;
        public float localZ => rank - FieldConfig.MIN_RANK - 2.5f;
        public Vector2 point => new Vector2(localX, localZ);

        public bool IsEqual(SquareVO square) => file == square.file && rank == square.rank;
    }

    public sealed class MovementVO
    {
        public readonly SquareVO square;
        public readonly float duration;

        public MovementVO(SquareVO square, float duration)
        {
            this.square = square;
            this.duration = duration;
        }
    }

    public sealed class FieldVO
    {
        public readonly FieldType type;
        public readonly Sprite sprite;
        public readonly float weight;

        public FieldVO(FieldType type, Sprite sprite, float weight)
        {
            if (type is FieldType.None) throw new QuitExceptionVO(ExceptionConfig.INVALID_FIELD);
            if (sprite == null) throw new QuitExceptionVO(ExceptionConfig.INVALID_FIELD_SPRITE);
            if (weight <= 0.0f) throw new QuitExceptionVO(ExceptionConfig.INVALID_WEIGHT);

            this.type = type;
            this.sprite = sprite;
            this.weight = weight;
        }
    }

    public sealed class FieldSquareVO
    {
        public readonly SquareVO square;
        public readonly FieldVO field;
        public readonly Direction direction;

        public FieldSquareVO(SquareVO square, FieldVO field, Direction direction)
        {
            this.square = square;
            this.field = field;
            this.direction = direction;
        }

        public static FieldSquareVO Create(int file, int rank, FieldVO field)
        {
            return new FieldSquareVO(new SquareVO(file, rank), field, Direction.None);
        }
    }

    public sealed class RenderFieldSquareVO
    {
        public readonly RenderType type;
        public readonly FieldSquareVO[] squares;

        public RenderFieldSquareVO(RenderType type, FieldSquareVO[] squares)
        {
            if (type is RenderType.None) throw new QuitExceptionVO(ExceptionConfig.INVALID_RENDER);

            this.type = type;
            this.squares = squares;
        }
    }

    public sealed class MovableDirectionVO
    {
        public readonly Direction direction;
        public readonly bool isMovable;

        public MovableDirectionVO(Direction direction, bool isMovable)
        {
            if (direction is Direction.None) throw new QuitExceptionVO(ExceptionConfig.NOT_FOUND_DIRECTION);

            this.direction = direction;
            this.isMovable = isMovable;
        }
    }

    public sealed class EventResultVO
    {
        public readonly FieldType type;
        public readonly int treasureNum;

        public EventResultVO(FieldType type, int treasureNum)
        {
            if (type is FieldType.None) throw new QuitExceptionVO(ExceptionConfig.INVALID_FIELD);

            this.type = type;
            this.treasureNum = treasureNum;
        }
    }

    public sealed class FieldPatternVO
    {
        public readonly int id;
        public readonly DateType date;
        public readonly FieldType[] types;
        public readonly Rotation rotation;

        public FieldPatternVO(int id, int date, int[] types)
            : this(id, date, types, FieldConfig.ROTATIONS.GetRandom())
        {
        }

        public FieldPatternVO(int id, int date, int[] types, Rotation rotation)
        {
            if (date == 0) throw new QuitExceptionVO(ExceptionConfig.INVALID_DATE);

            const int length = FieldConfig.HALF_FILE * FieldConfig.HALF_RANK;
            if (types.Length != length) throw new QuitExceptionVO(ExceptionConfig.INVALID_FIELD_LENGTH);

            if (rotation is Rotation.None) throw new QuitExceptionVO(ExceptionConfig.INVALID_ROTATION);

            this.id = id;
            this.date = date.ToDateType();
            this.types = new FieldType[length];
            this.rotation = rotation;

            for (int file = 0; file < FieldConfig.HALF_FILE; file++)
            {
                for (int rank = 0; rank < FieldConfig.HALF_RANK; rank++)
                {
                    var (nx, ny) = rotation.Rotate(file, rank);
                    var srcIndex = file * FieldConfig.HALF_RANK + rank;
                    var dstIndex = nx * FieldConfig.HALF_RANK + ny;
                    this.types[dstIndex] = types[srcIndex].ToFieldType();
                }
            }
        }
    }

    public sealed class DateTransitionVO
    {
        public readonly DateType date;
        public readonly TransitionVO transition;

        public DateTransitionVO(DateType date, TransitionVO transition)
        {
            if (date is DateType.None) throw new QuitExceptionVO(ExceptionConfig.INVALID_DATE);

            this.date = date;
            this.transition = transition;
        }

        public static DateTransitionVO Create(DateType date, Fade fade, float duration)
        {
            var transition = new TransitionVO(fade, duration);
            return new DateTransitionVO(date, transition);
        }
    }

    public sealed class InputVO
    {
        public readonly InputType input;
        public readonly Direction direction;

        public InputVO(InputType input, Direction direction)
        {
            if (input is InputType.None) throw new QuitExceptionVO(ExceptionConfig.INVALID_INPUT);
            if (input is InputType.Move && direction is Direction.None)
                throw new QuitExceptionVO(ExceptionConfig.NOT_FOUND_DIRECTION);

            this.input = input;
            this.direction = direction;
        }
    }

    public sealed class FinishTransitionVO
    {
        public readonly FinishType type;
        public readonly TransitionVO transition;

        public FinishTransitionVO(FinishType type, TransitionVO transition)
        {
            if (type is FinishType.None)
                throw new QuitExceptionVO(ExceptionConfig.INVALID_FINISH);

            this.type = type;
            this.transition = transition;
        }

        public static FinishTransitionVO Create(FinishType type, Fade fade, float duration)
        {
            var transition = new TransitionVO(fade, duration);
            return new FinishTransitionVO(type, transition);
        }
    }

    public sealed class TreasurePriceVO
    {
        public readonly int floor;
        public readonly int price;

        public TreasurePriceVO(int floor, int price)
        {
            this.floor = floor;
            this.price = price;
        }
    }

    public sealed class HudRootTransitionVO
    {
        public readonly TransitionVO transition;

        public HudRootTransitionVO(TransitionVO transition)
        {
            this.transition = transition;
        }

        public static HudRootTransitionVO Create(Fade fade, float duration)
        {
            var transition = new TransitionVO(fade, duration);
            return new HudRootTransitionVO(transition);
        }
    }

    public sealed class TapScreenTransitionVO
    {
        public readonly TransitionVO transition;

        public TapScreenTransitionVO(TransitionVO transition)
        {
            this.transition = transition;
        }

        public static TapScreenTransitionVO Create(Fade fade, float duration)
        {
            var transition = new TransitionVO(fade, duration);
            return new TapScreenTransitionVO(transition);
        }
    }

    public sealed class GameModalVO : BaseModalVO<GameModalType>
    {
        public GameModalVO(GameModalType type, Fade fade) : base(type, fade)
        {
            if (type is GameModalType.None)
                throw new QuitExceptionVO(ExceptionConfig.INVALID_GAME_MODAL);
        }
    }

    public sealed class GameModalTransitionVO : BaseModalTransitionVO<GameModalType>
    {
        public GameModalTransitionVO(GameModalType type, TransitionVO transition) : base(type, transition)
        {
            if (type is GameModalType.None)
                throw new QuitExceptionVO(ExceptionConfig.INVALID_GAME_MODAL);
        }

        public static GameModalTransitionVO Create(GameModalType type, Fade fade, float duration)
        {
            var transition = new TransitionVO(fade, duration);
            return new GameModalTransitionVO(type, transition);
        }

        public static GameModalTransitionVO Create(GameModalVO gameModal, float duration)
        {
            var transition = new TransitionVO(gameModal.fade, duration);
            return new GameModalTransitionVO(gameModal.type, transition);
        }
    }

    public sealed class ShopItemVO
    {
        public readonly int id;
        public readonly string name;
        public readonly string description;
        public readonly int price;
        public readonly bool isUniq;
        public readonly int effectValue;

        public ShopItemVO(int id, string name, string description, int price, bool isUniq, int effectValue)
        {
            this.id = id;
            this.name = name;
            this.description = description;
            this.price = price;
            this.isUniq = isUniq;
            this.effectValue = effectValue;
        }

        public static ShopItemVO Create(ShopItemVO shopItem, string name, string description, int price)
        {
            return new ShopItemVO(
                shopItem.id,
                name,
                description,
                price,
                shopItem.isUniq,
                shopItem.effectValue
            );
        }
    }

    public sealed class PurchasedItemVO
    {
        public readonly int id;
        public readonly int count;

        public PurchasedItemVO(int id, int count)
        {
            this.id = id;
            this.count = count;
        }
    }

    public sealed class ShopVO
    {
        public readonly ShopItemVO shopItem;
        public readonly PurchasedItemVO purchasedItem;
        public readonly bool isEnoughMoney;

        public ShopVO(ShopItemVO shopItem, PurchasedItemVO purchasedItem, bool isEnoughMoney)
        {
            this.shopItem = shopItem;
            this.purchasedItem = purchasedItem;
            this.isEnoughMoney = isEnoughMoney;
        }

        public bool isSoldOut => shopItem.isUniq && purchasedItem.count > 0;
        public bool canBuy => !isSoldOut && isEnoughMoney;
    }

    public sealed class RankingVO
    {
        public readonly IEnumerable<RankingEntryVO> entries;

        public RankingVO(IEnumerable<RankingEntryVO> entries)
        {
            this.entries = entries;
        }
    }

    public sealed class RankingEntryVO
    {
        public readonly int rank;
        public readonly string displayName;
        public readonly string score;
        public readonly bool isSelf;

        public RankingEntryVO(int rank, string displayName, string score, bool isSelf)
        {
            this.rank = rank;
            this.displayName = displayName;
            this.score = score;
            this.isSelf = isSelf;
        }
    }

    public sealed class AchievementVO
    {
        public readonly AchievementType type;
        public readonly AchievementRankType rank;
        public readonly int value;

        public AchievementVO(int type, int rank, int value)
        {
            this.type = type.ToAchievementType();
            this.rank = rank.ToAchievementRankType();
            this.value = value;
        }
    }

    public sealed class AchievementContentVO
    {
        public readonly AchievementVO achievement;
        public readonly bool isAchieve;
        public readonly string content;

        public AchievementContentVO(AchievementVO achievement, bool isAchieve, string content)
        {
            this.achievement = achievement;
            this.isAchieve = isAchieve;
            this.content = content;
        }
    }

    public sealed class AchievementEffectVO
    {
        public readonly Color gradationColor1;
        public readonly Color gradationColor2;
        public readonly Color gradationColor3;
        public readonly Color gradationColor4;
        public readonly Color edgeColor;
        public readonly Color shadowColor;
        public readonly float gradationIntensity;
        public readonly float edgeWidth;
        public readonly float edgeShinyWidth;
        public readonly bool edgeShiny;
        public readonly bool transitionShiny;

        public AchievementEffectVO(Color gradationColor1, Color gradationColor2, Color gradationColor3,
            Color gradationColor4, Color edgeColor, Color shadowColor, float gradationIntensity, float edgeWidth,
            float edgeShinyWidth, bool edgeShiny, bool transitionShiny)
        {
            this.gradationColor1 = gradationColor1;
            this.gradationColor2 = gradationColor2;
            this.gradationColor3 = gradationColor3;
            this.gradationColor4 = gradationColor4;
            this.edgeColor = edgeColor;
            this.shadowColor = shadowColor;
            this.gradationIntensity = gradationIntensity;
            this.edgeWidth = edgeWidth;
            this.edgeShinyWidth = edgeShinyWidth;
            this.edgeShiny = edgeShiny;
            this.transitionShiny = transitionShiny;
        }
    }
}