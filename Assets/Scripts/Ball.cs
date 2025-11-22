using UnityEngine;

public class Ball : MonoBehaviour
{
    public BallType currentBallType;
    public Sprite[] Balls;
    public SpriteRenderer ballSprite;

    public void InitBall(BallType type)
    {
        switch (type)
        {
            case BallType.Blue:
                {
                    currentBallType = BallType.Blue;
                    ballSprite.sprite = Balls[0];
                }
                break;
            case BallType.Purple:
                {
                    currentBallType = BallType.Purple;
                    ballSprite.sprite = Balls[1];
                }
                break;
            case BallType.Green:
                {
                    currentBallType = BallType.Green;
                    ballSprite.sprite = Balls[2];
                }
                break;
            case BallType.Orange:
                {
                    currentBallType = BallType.Orange;
                    ballSprite.sprite = Balls[3];
                }
                break;
            case BallType.Yellow:
                {
                    currentBallType = BallType.Yellow;
                    ballSprite.sprite = Balls[4];
                }
                break;
            case BallType.Pink:
                {
                    currentBallType = BallType.Pink;
                    ballSprite.sprite = Balls[5];
                }
                break;

        }
    }

}

public enum BallType
{
    Blue, Purple, Green, Orange, Yellow, Pink
}
