using GraphQLDemo.API.Schema.Mutations;
using GraphQLDemo.API.Schema.Queries;
using HotChocolate.Execution;
using HotChocolate.Subscriptions;

namespace GraphQLDemo.API.Schema.Subscriptions
{
    public class Subscription
    {
        [Subscribe]
        public CourseResult CourseCreate([EventMessage] CourseResult course) => course;

        [Subscribe(With = nameof(SubscribeToCourseUpdated))]
        public CourseResult CourseUpdated([EventMessage] CourseResult courseResult) => courseResult;

        public ValueTask<ISourceStream<CourseResult>> SubscribeToCourseUpdated(Guid courseId, [Service]ITopicEventReceiver topicEventReceiver)
        {
            var topicName = $"{courseId}_{nameof(Subscription.CourseUpdated)}";
            return topicEventReceiver.SubscribeAsync<CourseResult>(topicName);
        }
    }
}
